using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 释放工具
{
    public class SnowflakeIdGenerator
    {
        private const long twepoch = 687888001000L; // 自定义起始时间（如2015-01-01）的时间戳，单位为毫秒
        private static readonly long workerIdBits = 5L; // 机器ID所占的位数
        private static readonly long datacenterIdBits = 5L; // 数据中心ID所占的位数
        private static readonly long maxWorkerId = -1L ^ (-1L << (int)workerIdBits); // 机器ID最大值
        private static readonly long maxDatacenterId = -1L ^ (-1L << (int)datacenterIdBits); // 数据中心ID最大值
        private static readonly long sequenceBits = 12L; // 序列号所占的位数
        private static readonly long workerIdShift = sequenceBits; // 机器ID偏移量
        private static readonly long datacenterIdShift = sequenceBits + workerIdBits; // 数据中心ID偏移量
        private static readonly long timestampLeftShift = sequenceBits + workerIdBits + datacenterIdBits; // 时间戳偏移量
        private static readonly long sequenceMask = -1L ^ (-1L << (int)sequenceBits); // 生成序列的掩码，这里为4095（0b111111111111=0xFFF）

        private long lastTimestamp = -1L; // 上次生成ID的时间戳
        private long sequence = 0L; // 序列号
        private readonly long workerId; // 机器ID
        private readonly long datacenterId; // 数据中心ID

        public SnowflakeIdGenerator(long workerId, long datacenterId)
        {
            if (workerId > maxWorkerId || workerId < 0)
            {
                throw new ArgumentException($"worker Id can't be greater than {maxWorkerId} or less than 0");
            }
            if (datacenterId > maxDatacenterId || datacenterId < 0)
            {
                throw new ArgumentException($"datacenter Id can't be greater than {maxDatacenterId} or less than 0");
            }
            this.workerId = workerId;
            this.datacenterId = datacenterId;
        }

        public long NextId()
        {
            lock (this) // 确保多线程安全
            {
                long timestamp = TimeGen();
                if (timestamp < lastTimestamp) // 时钟回拨问题处理
                {
                    throw new Exception("Clock moved backwards. Refusing to generate id");
                }
                if (timestamp == lastTimestamp) // 在同一毫秒内，递增序列号
                {
                    sequence = (sequence + 1) & sequenceMask; // 使用掩码保证不超过最大值
                    if (sequence == 0) // 如果序列号溢出，则等待到下一毫秒
                    {
                        timestamp = TilNextMillis(lastTimestamp);
                    }
                }
                else // 时间戳改变，重置序列号
                {
                    sequence = 0L;
                }
                lastTimestamp = timestamp;
                return ((timestamp - twepoch) << (int)timestampLeftShift) | (datacenterId << (int)datacenterIdShift) | (workerId << (int)workerIdShift) | sequence;
            }
        }

        private long TilNextMillis(long lastTimestamp) // 等待到下一毫秒的方法
        {
            long timestamp = TimeGen();
            while (timestamp <= lastTimestamp) { timestamp = TimeGen(); }
            return timestamp;
        }
        private long TimeGen() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); // 获取当前时间戳（毫秒）
    }
}

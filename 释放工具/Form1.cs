using Snowflake;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;


 


namespace 释放工具
{
    public partial class Form1 : Form
    {
 
        private System.Windows.Forms.Timer timer;
        private System.Timers.Timer timer2;
        private System.Timers.Timer timer4;
        public Form1()
        {
            InitializeComponent(); InitializeTimer();
            InitializeTimer2();
            InitializeTimer3();
         }



        private void InitializeTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000 * 60; // 24小时的毫秒数
            timer.Tick += new EventHandler(OnTimeEvent);
            timer.Start();
        }


        //一分钟一次
        private void InitializeTimer2()
        {
            timer2 = new System.Timers.Timer(60000); // 设置间隔时间为60000毫秒（1分钟）
            timer2.Elapsed += OnTimedEvent; // 指定事件触发时调用的方法
            timer2.AutoReset = true; // 设置是否重复执行
            timer2.Enabled = true; // 启动定时器
        }



        //2分钟一次
        private void InitializeTimer3()
        {
            timer4 = new System.Timers.Timer(300000); // 设置间隔时间为60000毫秒（1分钟）
            timer4.Elapsed += OnTimedEvent2; // 指定事件触发时调用的方法
            timer4.AutoReset = true; // 设置是否重复执行
            timer4.Enabled = true; // 启动定时器
        }

        private void  OnTimedEvent(Object source, ElapsedEventArgs e)
        {
            licaishifang2();
            jiedianshifang2();
            zhiya2();
        }

        private void OnTimedEvent2(Object source, ElapsedEventArgs e)
        {
            dengji();
        }




        private async void OnTimeEvent(object sender, EventArgs e)
        {

            DateTime now = DateTime.Now;

            //专家排3，3d，排5计算
            if (now.Hour == 00 && now.Minute == 15) // 检查是否为22:00
            {
                await DailyCallback();
            }


            //专家排3，3d，排5计算
            if (now.Hour == 23 && now.Minute == 58) // 检查是否为22:00
            {
                licaishifang();
                jiedianshifang();
                zhiya();
            }

        }



        public void dengji()
        {
            DataTable  list = SqlHelper.ExcuteTable("select * from cq_user");


            int index = 0;

           for(int i=0; i<list.Rows.Count; i++) 
            {


         


                DataTable dtzt= SqlHelper.ExcuteTable("select * from cq_user where zt_id='"+ list.Rows[i]["id"].ToString() + "'");

                List<decimal> values = new List<decimal>();

             


                for(int cq = 0; cq < dtzt.Rows.Count; cq++)
                {

                    decimal zhituimoney = 0;
                    decimal zhituituanduimoney = 0;
                    var zttdmoney =SqlHelper.ExecScalar("select sum(yuanjia) from Cq_order a,cq_user b where a.user_id=b.Id and b.f_id like'%" + dtzt.Rows[cq]["id"].ToString() + "%' and a.type=2 and a.state=1").ToString();

                    if (zttdmoney != "")
                    {
                        zhituituanduimoney = decimal.Parse(zttdmoney);
                    }


                    var ztmoney = SqlHelper.ExecScalar("select sum(yuanjia) from Cq_order  where user_id='" + dtzt.Rows[cq]["id"] + "' and type=2 and state=1").ToString();

                    if(ztmoney != "")
                    {
                        zhituimoney = decimal.Parse(ztmoney);
                    }





                        values.Add(zhituimoney+zhituituanduimoney);

                    
                }


            




                var sortedAndRemoved = values.OrderByDescending(n => n).Skip(1).ToList();


                decimal yeji = 0;


                foreach (var item2 in sortedAndRemoved)
                {
                    yeji += item2;

                }

                int dengji = 0;

                if (yeji >= 3000 && yeji < 10000)
                {
                    dengji = 1;
                }

                if (yeji >= 10000 && yeji < 30000)
                {
                    dengji = 2;
                }

                if (yeji >= 30000 && yeji < 80000)
                {
                    dengji = 3;
                }

                if (yeji >= 80000 && yeji < 200000)
                {
                    dengji = 4;
                }

                if (yeji >= 200000 && yeji < 600000)
                {
                    dengji = 5;
                }

                if (yeji >= 600000 && yeji < 1000000)
                {
                    dengji = 6;
                }

                if (yeji >= 1000000 && yeji <= 1000000000)
                {
                    dengji = 7;
                }


                int dj = dengji;



                if (int.Parse(list.Rows[i]["jibie"].ToString()) < dj)
                {
                    index += 1;
                    SqlHelper.ExcuteNoQuery("update cq_user set jibie='" + dj + "' where id='" + list.Rows[i]["id"].ToString() + "'");


                    this.Invoke(new Action(() =>
                    {
                        this.textBox4.AppendText("成功升级" +index+ "条数据" + "");
                    }));
                }


 
            }

        }




        public void jiedianshifang()
        {
        
                var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);
                DataTable dt = new DataTable();
                dt = SqlHelper.ExcuteTable("select * from cq_kuang_list where  DATEDIFF(MINUTE, datetime,'"+DateTime.Now+"') = 1440 and state=1");
                //一、团队长福利，USDT入金2倍出局(5000＄/ 单)投资按照5 % 每天释放USDK，20天回本40天翻倍

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //释放金额
                    double sf_money = double.Parse(dt.Rows[i]["money"].ToString()) * 0.05;

                    if ((decimal)sf_money > decimal.Parse(dt.Rows[i]["wsf_money"].ToString()))
                    {
                        sf_money = double.Parse(dt.Rows[i]["wsf_money"].ToString());

                        SqlHelper.ExcuteNoQuery("update  Cq_kuang_list set wsf_money-='" + sf_money + "',sf_money+='" + sf_money + "',sf_datetime='" + DateTime.Now + "',state=2 where id='" + dt.Rows[i]["id"].ToString() + "'");

                    }
                    else
                    {
                        SqlHelper.ExcuteNoQuery("update  Cq_kuang_list set wsf_money-='" + sf_money + "',sf_money+='" + sf_money + "',sf_datetime='" + DateTime.Now + "'where id='" + dt.Rows[i]["id"].ToString() + "'");

                    }



                    SqlHelper.ExcuteNoQuery("update cq_money set usdk+='" + sf_money + "' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");
                    SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                       new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                       new System.Data.SqlClient.SqlParameter("@pay_type", "USDK"),
                       new System.Data.SqlClient.SqlParameter("@type", 1),
                       new System.Data.SqlClient.SqlParameter("@title", "节点释放"),
                       new System.Data.SqlClient.SqlParameter("@money", sf_money),
                       new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                       new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                       );



                    this.Invoke(new Action(() =>
                    {
                        this.textBox1.AppendText("成功释放" + i + "条数据" + "\r\n");
                    }));

                }


            
        }



        public void jiedianshifang2()
        {

            var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);
            DataTable dt = new DataTable();
            dt = SqlHelper.ExcuteTable("select * from cq_kuang_list where  DATEDIFF(MINUTE, datetime,'" + DateTime.Now + "') = 1440 and state=1");
            //一、团队长福利，USDT入金2倍出局(5000＄/ 单)投资按照5 % 每天释放USDK，20天回本40天翻倍

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                //释放金额
                double sf_money = double.Parse(dt.Rows[i]["money"].ToString()) * 0.05;

                if ((decimal)sf_money > decimal.Parse(dt.Rows[i]["wsf_money"].ToString()))
                {
                    sf_money = double.Parse(dt.Rows[i]["wsf_money"].ToString());

                    SqlHelper.ExcuteNoQuery("update  Cq_kuang_list set wsf_money-='" + sf_money + "',sf_money+='" + sf_money + "',sf_datetime='" + DateTime.Now + "',state=2 where id='" + dt.Rows[i]["id"].ToString() + "'");

                }
                else
                {
                    SqlHelper.ExcuteNoQuery("update  Cq_kuang_list set wsf_money-='" + sf_money + "',sf_money+='" + sf_money + "',sf_datetime='" + DateTime.Now + "'where id='" + dt.Rows[i]["id"].ToString() + "'");

                }



                SqlHelper.ExcuteNoQuery("update cq_money set usdk+='" + sf_money + "' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");
                SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                   new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                   new System.Data.SqlClient.SqlParameter("@pay_type", "USDK"),
                   new System.Data.SqlClient.SqlParameter("@type", 1),
                   new System.Data.SqlClient.SqlParameter("@title", "节点释放"),
                   new System.Data.SqlClient.SqlParameter("@money", sf_money),
                   new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                   new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                   );



                this.Invoke(new Action(() =>
                {
                    this.textBox1.AppendText("成功释放" + i + "条数据" + "\r\n");
                }));

            }



        }



        private async void button2_Click(object sender, EventArgs e)
        {
             jiedianshifang();

        }

        private  void button3_Click(object sender, EventArgs e)
        {
            licaishifang();

        }


        public void licai(string user_id, double money)
        {
            var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);



            //释放金额100
            double dingyimoney = money;

            DataTable dt = new DataTable();
            dt = SqlHelper.ExcuteTable("select * from cq_user where id='" + user_id + "'");


            DataTable dtxgt = new DataTable();
            dtxgt = SqlHelper.ExcuteTable("select top(1) * from cq_xgt order by datetime desc");


            double xgtmoney = double.Parse(dtxgt.Rows[0]["money"].ToString());


            string[] shuzu = dt.Rows[0]["f_id"].ToString().Split(',');

            //倒叙
            Array.Reverse(shuzu);

            //释放率
            double shifanglv = 0;

            //记录释放倍率

            double jilushifang = 0;

            //释放金额

            double shifangmoney = 0;

            //记录层级

            int index = 0;


            double fanusdt = 0;
            double fanxgt = 0;

            double jilupingjimoney = 0;


            foreach (string shuz in shuzu)
            {
                string title = "团队奖励";

                //截至到1用户
                if (shuz != "1")
                {
                    DataTable dt2 = new DataTable();
                    dt2 = SqlHelper.ExcuteTable("select * from cq_user where id='" + shuz + "'");

                    if (dt2.Rows[0]["dongjie"].ToString() == "0")
                    {
                        if (int.Parse(dt2.Rows[0]["jibie"].ToString()) > 0)
                        {
                            switch (dt2.Rows[0]["jibie"].ToString())
                            {
                                case "1":
                                    shifanglv = 0.1;
                                    break;

                                case "2":
                                    shifanglv = 0.15;
                                    break;


                                case "3":
                                    shifanglv = 0.2;
                                    break;


                                case "4":
                                    shifanglv = 0.25;
                                    break;


                                case "5":
                                    shifanglv = 0.3;
                                    break;

                                case "6":
                                    shifanglv = 0.35;
                                    break;


                                case "7":
                                    shifanglv = 0.4;

                                    break;

                                default:
                                    shifanglv = 0;

                                    break;

                            }

                            //判断上级用户是否入金、

                            DataTable lc = SqlHelper.ExcuteTable("select * from cq_licai_order where user_id='" + shuz + "'");

                            //有入金
                            if (lc.Rows.Count > 0)
                            {
                                index += 1;



                                //index>1才是两级以上的
                                if (index > 1)
                                {
                                    if (shuz == "4") ;
                                    if (jilushifang <= shifanglv)
                                    {
                                        //平级
                                        if (jilushifang == shifanglv)
                                        {
                                            string id = shuz;
                                            shifangmoney = jilupingjimoney * 0.2;
                                            title = "平级奖励";
                                        }
                                        //不是平级  高与上级
                                        else
                                        {
                                            shifangmoney = dingyimoney * (shifanglv - jilushifang);

                                        }

                                    }

                                }
                                else
                                {
                                    shifangmoney = dingyimoney * shifanglv;


                                }

                                //释放到理财加速包里面去

                                DataTable licaidt = SqlHelper.ExcuteTable("select * from cq_licai_order where user_id='" + shuz + "' and state=1 order by datetime desc");


                                fanusdt = shifangmoney * 0.7;
                                fanxgt = shifangmoney * 0.3;

                                //有多个加速包
                                if (licaidt.Rows.Count > 1)
                                {
                                    for (int i = 0; i < licaidt.Rows.Count; i++)
                                    {
                                        //释放总金额 够包加速
                                        if (double.Parse(licaidt.Rows[i]["wsf_money"].ToString()) > shifangmoney)
                                        {


                                            //修改用户钱包

                                            SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + shifangmoney + "' where user_id='" + shuz + "'");

                                            //修改订单释放数据

                                            SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+='" + shifangmoney + "',wsf_money-='" + shifangmoney + "' where id='" + licaidt.Rows[i]["id"].ToString() + "'");

                                            //添加释放USDT明细

                                            SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                               new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                               new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                               new System.Data.SqlClient.SqlParameter("@type", 1),
                                               new System.Data.SqlClient.SqlParameter("@title", title),
                                               new System.Data.SqlClient.SqlParameter("@money", shifangmoney),
                                               new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                               new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[i]["user_id"].ToString()))
                                               );

                                            break;


                                        }
                                        else
                                        {
                                            shifangmoney = shifangmoney - double.Parse(licaidt.Rows[i]["wsf_money"].ToString());

                                            //修改用户钱包

                                            SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + shifangmoney + "' where user_id='" + shuz + "'");

                                            //修改订单释放数据

                                            SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+=wsf_money,wsf_money=0 ,state=2 where id='" + licaidt.Rows[i]["id"].ToString() + "'");

                                            //添加释放USDT明细

                                            SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                               new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                               new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                               new System.Data.SqlClient.SqlParameter("@type", 1),
                                               new System.Data.SqlClient.SqlParameter("@title", title),
                                               new System.Data.SqlClient.SqlParameter("@money", shifangmoney),
                                               new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                               new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[i]["user_id"].ToString()))
                                               );


                                        }

                                    }



                                }
                                //只有一个加速包
                                else
                                {

                                    for (int i = 0; i < licaidt.Rows.Count; i++)
                                    {
                                        //释放总金额 够包加速
                                        if (double.Parse(licaidt.Rows[i]["wsf_money"].ToString()) > shifangmoney)
                                        {
                                            //修改用户钱包
                                            SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + shifangmoney + "'  where user_id='" + shuz + "'");
                                            //修改订单释放数据
                                            SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+='" + shifangmoney + "',wsf_money-='" + shifangmoney + "'  where id='" + licaidt.Rows[i]["id"].ToString() + "'");

                                            //添加释放USDT明细

                                            SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                               new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                               new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                               new System.Data.SqlClient.SqlParameter("@type", 1),
                                               new System.Data.SqlClient.SqlParameter("@title", title),
                                               new System.Data.SqlClient.SqlParameter("@money", shifangmoney),
                                               new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                               new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[i]["user_id"].ToString()))
                                               );

                                        }
                                        else
                                        {



                                            //修改用户钱包

                                            SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + double.Parse(licaidt.Rows[i]["wsf_money"].ToString()) + "' where user_id='" + shuz + "'");

                                            //修改订单释放数据

                                            SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+=wsf_money,wsf_money=0 ,state=2 where id='" + licaidt.Rows[i]["id"].ToString() + "'");

                                            //添加释放USDT明细

                                            SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                               new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                               new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                               new System.Data.SqlClient.SqlParameter("@type", 1),
                                               new System.Data.SqlClient.SqlParameter("@title", title),
                                               new System.Data.SqlClient.SqlParameter("@money", double.Parse(licaidt.Rows[i]["wsf_money"].ToString())),
                                               new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                               new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[i]["user_id"].ToString()))
                                               );

                                        }

                                    }

                                }




                                jilushifang = shifanglv;

                                jilupingjimoney = shifangmoney;


                            }
                        }

                    }
                    //判断上级是否有团队级

                 }
            }
        }


        public void zhiya()
        {


             


            string dateString =DateTime.Now.ToString();
            string inputFormat = "yyyy/M/d H:m:s"; // 输入的日期时间格式
            string outputFormat = "yyyy-MM-dd HH:mm:ss"; // 输出的日期时间格式

            // 使用DateTime.ParseExact解析输入字符串
            DateTime dateTime = DateTime.ParseExact(dateString, inputFormat, CultureInfo.InvariantCulture);

            // 将解析后的DateTime对象转换为指定的输出格式字符串
            string sj = dateTime.ToString(outputFormat);

            DataTable dt = new DataTable();

           //  dt = SqlHelper.ExcuteTable("select * from cq_zhiya_order where  DATEDIFF(MINUTE, sf_datetime,'" + sj + "') = 1440 and state=1");


            dt = SqlHelper.ExcuteTable("select * from cq_zhiya_order where  CAST(sf_datetime AS DATE) = CAST(GETDATE() - 1 AS DATE) and state =1");
            //dt = SqlHelper.ExcuteTable("select * from cq_zhiya_order where  id=883389565744717824");



            DataTable dtxgtmoney = SqlHelper.ExcuteTable("select top(1) * from cq_xgt where DateDiff(dd,datetime,'" + sj + "')=0  order by datetime desc");

             var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                double beilv = 0;

                decimal money = decimal.Parse(dt.Rows[i]["money"].ToString());

                int day = int.Parse(dt.Rows[i]["Day"].ToString());

                switch (day)
                {
                    case 7:
                        beilv = 0.01;
                        break;
                    case 15:
                        beilv = 0.011;
                        break;
                    case 30:
                        beilv = 0.013;
                        break;
                    case 90:
                        beilv = 0.015;
                        break;
                    case 180:
                        beilv = 0.018;
                        break;

                    case 360:
                        beilv = 0.02;
                        break;
                }




                //一起返多少


                double yinggaifanduoshao = (double)money * beilv;

                double fandian = (double)money * beilv/double.Parse( dtxgtmoney.Rows[0]["money"].ToString());


                //加权分红

                double jiaquanzongjine = fandian * 0.05;


                DataTable dtv5 = SqlHelper.ExcuteTable("select * from cq_user where jibie=5");


                if (dtv5.Rows.Count > 0)
                {
                    double jiquanmoney = jiaquanzongjine / dtv5.Rows.Count;



                    for (int c = 0; c < dtv5.Rows.Count; c++)
                    {

                        SqlHelper.ExcuteNoQuery("update cq_money set XGT+='" + jiquanmoney + "' where user_id='" + dtv5.Rows[c]["id"].ToString() + "'");

                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                      new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                      new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                      new System.Data.SqlClient.SqlParameter("@type", 1),
                      new System.Data.SqlClient.SqlParameter("@title", "加权分红"),
                      new System.Data.SqlClient.SqlParameter("@money", jiquanmoney),
                      new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                      new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dtv5.Rows[c]["id"].ToString()))
                      );
                    }

                }






                if ((decimal)yinggaifanduoshao >= decimal.Parse(dt.Rows[i]["wsf_money"].ToString()))
                {
                    fandian = double.Parse(dt.Rows[i]["wsf_money"].ToString());

                    SqlHelper.ExcuteNoQuery("update  cq_zhiya_order set wsf_money-='" + yinggaifanduoshao + "',sf_money+='" + yinggaifanduoshao + "',sf_datetime='" + sj + "',state=2 where id='" + dt.Rows[i]["id"].ToString() + "'");

                    SqlHelper.ExcuteNoQuery("update cq_money set xgt+='" + fandian + "',usdt+='" + money + "' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");



                    SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                       new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                       new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                       new System.Data.SqlClient.SqlParameter("@type", 1),
                       new System.Data.SqlClient.SqlParameter("@title", "质押释放"),
                       new System.Data.SqlClient.SqlParameter("@money", fandian),
                       new System.Data.SqlClient.SqlParameter("@datetime", sj),
                       new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                       );




                    SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                       new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                       new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                       new System.Data.SqlClient.SqlParameter("@type", 1),
                       new System.Data.SqlClient.SqlParameter("@title", "质押赎回"),
                       new System.Data.SqlClient.SqlParameter("@money", money),
                       new System.Data.SqlClient.SqlParameter("@datetime", sj),
                       new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                       );



                }
                else
                {
                    SqlHelper.ExcuteNoQuery("update  cq_zhiya_order set wsf_money-='" + yinggaifanduoshao + "',sf_money+='" + yinggaifanduoshao + "',sf_datetime='" + sj + "'where id='" + dt.Rows[i]["id"].ToString() + "'");

                }



                SqlHelper.ExcuteNoQuery("update cq_money set xgt+='" + fandian + "' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");
                SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                   new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                   new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                   new System.Data.SqlClient.SqlParameter("@type", 1),
                   new System.Data.SqlClient.SqlParameter("@title", "质押释放"),
                   new System.Data.SqlClient.SqlParameter("@money", fandian),
                   new System.Data.SqlClient.SqlParameter("@datetime", sj),
                   new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                   );

 
                this.Invoke(new Action(() =>
                {
                    this.textBox3.AppendText("成功释放" + i + "条数据" + "\r\n");
                }));


                zhiyatuandui(dt.Rows[i]["user_id"].ToString(), fandian,DateTime.Parse(sj));


            

            }


        }


        public void zhiya2()
        {





            string dateString = DateTime.Now.ToString();
            string inputFormat = "yyyy/M/d H:m:s"; // 输入的日期时间格式
            string outputFormat = "yyyy-MM-dd HH:mm:ss"; // 输出的日期时间格式

            // 使用DateTime.ParseExact解析输入字符串
            DateTime dateTime = DateTime.ParseExact(dateString, inputFormat, CultureInfo.InvariantCulture);

            // 将解析后的DateTime对象转换为指定的输出格式字符串
            string sj = dateTime.ToString(outputFormat);

            DataTable dt = new DataTable();

           dt = SqlHelper.ExcuteTable("select * from cq_zhiya_order where  DATEDIFF(MINUTE, sf_datetime,'" + sj + "') = 1440 and state=1");


            //  dt = SqlHelper.ExcuteTable("select * from cq_zhiya_order where  CAST(sf_datetime AS DATE) = CAST(GETDATE() - 1 AS DATE) and state =1");



            DataTable dtxgtmoney = SqlHelper.ExcuteTable("select top(1) * from cq_xgt where DateDiff(dd,datetime,'" + sj + "')=0  order by datetime desc");

            var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                double beilv = 0;

                decimal money = decimal.Parse(dt.Rows[i]["money"].ToString());

                int day = int.Parse(dt.Rows[i]["Day"].ToString());

                switch (day)
                {
                    case 7:
                        beilv = 0.01;
                        break;
                    case 15:
                        beilv = 0.011;
                        break;
                    case 30:
                        beilv = 0.013;
                        break;
                    case 90:
                        beilv = 0.015;
                        break;
                    case 180:
                        beilv = 0.018;
                        break;

                    case 360:
                        beilv = 0.02;
                        break;
                }




                //一起返多少


                double yinggaifanduoshao = (double)money * beilv;

                double fandian = (double)money * beilv / double.Parse(dtxgtmoney.Rows[0]["money"].ToString());




                //加权分红

                double jiaquanzongjine = fandian * 0.05;


                DataTable dtv5 = SqlHelper.ExcuteTable("select * from cq_user where jibie=5");


                if (dtv5.Rows.Count > 0)
                {
                    double jiquanmoney = jiaquanzongjine / dtv5.Rows.Count;



                    for (int c = 0; c < dtv5.Rows.Count; c++)
                    {

                        SqlHelper.ExcuteNoQuery("update cq_money set XGT+='" + jiquanmoney + "' where user_id='" + dtv5.Rows[c]["id"].ToString() + "'");

                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                      new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                      new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                      new System.Data.SqlClient.SqlParameter("@type", 1),
                      new System.Data.SqlClient.SqlParameter("@title", "加权分红"),
                      new System.Data.SqlClient.SqlParameter("@money", jiquanmoney),
                      new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                      new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dtv5.Rows[c]["id"].ToString()))
                      );
                    }

                }






                if ((decimal)yinggaifanduoshao >= decimal.Parse(dt.Rows[i]["wsf_money"].ToString()))
                {
                    fandian = double.Parse(dt.Rows[i]["wsf_money"].ToString());

                    SqlHelper.ExcuteNoQuery("update  cq_zhiya_order set wsf_money-='" + yinggaifanduoshao + "',sf_money+='" + yinggaifanduoshao + "',sf_datetime='" + sj + "',state=2 where id='" + dt.Rows[i]["id"].ToString() + "'");

                    SqlHelper.ExcuteNoQuery("update cq_money set xgt+='" + fandian + "',usdt+='"+ money + "' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");



                    SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                       new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                       new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                       new System.Data.SqlClient.SqlParameter("@type", 1),
                       new System.Data.SqlClient.SqlParameter("@title", "质押释放"),
                       new System.Data.SqlClient.SqlParameter("@money", fandian),
                       new System.Data.SqlClient.SqlParameter("@datetime", sj),
                       new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                       );




                    SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                       new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                       new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                       new System.Data.SqlClient.SqlParameter("@type", 1),
                       new System.Data.SqlClient.SqlParameter("@title", "质押赎回"),
                       new System.Data.SqlClient.SqlParameter("@money", money),
                       new System.Data.SqlClient.SqlParameter("@datetime", sj),
                       new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                       );



                }
                else
                {
                    SqlHelper.ExcuteNoQuery("update  cq_zhiya_order set wsf_money-='" + yinggaifanduoshao + "',sf_money+='" + yinggaifanduoshao + "',sf_datetime='" + sj + "'where id='" + dt.Rows[i]["id"].ToString() + "'");

                }



                SqlHelper.ExcuteNoQuery("update cq_money set xgt+='" + fandian + "' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");
                SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                   new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                   new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                   new System.Data.SqlClient.SqlParameter("@type", 1),
                   new System.Data.SqlClient.SqlParameter("@title", "质押释放"),
                   new System.Data.SqlClient.SqlParameter("@money", fandian),
                   new System.Data.SqlClient.SqlParameter("@datetime", sj),
                   new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                   );


                this.Invoke(new Action(() =>
                {
                    this.textBox3.AppendText("成功释放" + i + "条数据" + "\r\n");
                }));


                zhiyatuandui(dt.Rows[i]["user_id"].ToString(), fandian, DateTime.Parse(sj));




            }


        }


        public void zhiyatuandui(string user_id, double money,DateTime sj)
        {
          
            var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);
      
            //释放金额100
            double dingyimoney = money;

            DataTable dt = new DataTable();
            dt = SqlHelper.ExcuteTable("select * from cq_user where id='" + user_id + "'");


            DataTable dtxgt = new DataTable();
            dtxgt = SqlHelper.ExcuteTable("select top(1) * from cq_xgt order by datetime desc");


            double xgtmoney = double.Parse(dtxgt.Rows[0]["money"].ToString());


            string[] shuzu = dt.Rows[0]["f_id"].ToString().Split(',');

            //倒叙
            Array.Reverse(shuzu);

            //释放率
            double shifanglv = 0;

            //记录释放倍率

            double jilushifang = 0;

            //释放金额

            double shifangmoney = 0;

            //记录层级

            int index = 0;


            double fanusdt = 0;
            double fanxgt = 0;

            double jilupingjimoney = 0;


            foreach (string shuz in shuzu)
            {
                string title = "团队奖励";
                //截至到1用户
                if (shuz != "1")
                {
                    DataTable dt2 = new DataTable();
                    dt2 = SqlHelper.ExcuteTable("select * from cq_user where id='" + shuz + "'");

                    //判断用户是否被冻结
                    if (dt2.Rows[0]["dongjie"].ToString() == "0")
                    {
                        if (int.Parse(dt2.Rows[0]["jibie"].ToString()) > 0)
                        {
                            switch (dt2.Rows[0]["jibie"].ToString())
                            {
                                case "1":
                                    shifanglv = 0.1;
                                    break;

                                case "2":
                                    shifanglv = 0.15;
                                    break;


                                case "3":
                                    shifanglv = 0.2;
                                    break;


                                case "4":
                                    shifanglv = 0.25;
                                    break;


                                case "5":
                                    shifanglv = 0.3;
                                    break;

                                case "6":
                                    shifanglv = 0.35;
                                    break;


                                case "7":
                                    shifanglv = 0.4;

                                    break;

                                default:
                                    shifanglv = 0;

                                    break;

                            }

                            //判断上级用户是否入金、

                            DataTable lc = SqlHelper.ExcuteTable("select * from cq_licai_order where user_id='" + shuz + "'");

                            //有入金
                            if (lc.Rows.Count > 0)
                            {
                                index += 1;



                                //index>1才是两级以上的
                                if (index > 1)
                                {
                                    if (jilushifang <= shifanglv)
                                    {
                                        //平级
                                        if (jilushifang == shifanglv)
                                        {
                                            string id = shuz;
                                            shifangmoney = jilupingjimoney * 0.2;
                                            title = "平级奖励";
                                        }
                                        //不是平级  高与上级
                                        else
                                        {
                                            shifangmoney = dingyimoney * (shifanglv - jilushifang);

                                        }

                                    }

                                }
                                else
                                {
                                    shifangmoney = dingyimoney * shifanglv;


                                }




                                //修改用户钱包

                                SqlHelper.ExcuteNoQuery("update cq_money set XGT+='" + shifangmoney + "' where user_id='" + shuz + "'");

                                //修改订单释放数据



                                //添加释放USDT明细

                                SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                   new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                   new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                                   new System.Data.SqlClient.SqlParameter("@type", 1),
                                   new System.Data.SqlClient.SqlParameter("@title", title),
                                   new System.Data.SqlClient.SqlParameter("@money", shifangmoney),
                                   new System.Data.SqlClient.SqlParameter("@datetime", sj),
                                   new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(shuz)
                                   ));









                                jilushifang = shifanglv;

                                jilupingjimoney = shifangmoney;


                            }
                        }

                    }

                    //判断上级是否有团队级







                }
            }
        }


        public void shifangzhitui(string user_id,double money)
        {
            var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);

            DataTable dt = new DataTable();
            dt = SqlHelper.ExcuteTable("select * from cq_user where id='" + user_id + "'");


          

                string[] shuzu = dt.Rows[0]["f_id"].ToString().Split(',');

                //倒叙
                Array.Reverse(shuzu);


                int jiluindex = 0;

                //返点比例
                double fandianbili = 0;

                //返点需要人数

                int fandianrenshu = 0;



                for (int i = 0; i < shuzu.Length; i++)
                {
                    int youxiaozhitui = 0;
                    DataTable dtzt = new DataTable();
                    dtzt = SqlHelper.ExcuteTable("select * from  cq_user  where zt_id='" + shuzu[i].ToString() + "'");

                if (dtzt.Rows[0]["dongjie"].ToString() == "0")
                {
                    for (int ii = 0; ii < dtzt.Rows.Count; ii++)
                    {
                        DataTable dts = new DataTable();
                        dts = SqlHelper.ExcuteTable("select * from cq_licai_order where user_id='" + dtzt.Rows[ii]["Id"].ToString() + "' ");

                        if (dts.Rows.Count > 0)

                        {
                            youxiaozhitui += 1;
                        }

                    }

                    jiluindex += 1;

                    switch (jiluindex)
                    {
                        case 1:
                            fandianbili = 0.1;
                            fandianrenshu = 1;
                            //返点



                            break;

                        case 2:
                            fandianbili = 0.08; fandianrenshu = 2;

                            break;

                        case 3:
                            fandianbili = 0.06; fandianrenshu = 3;

                            break;

                        case 4:
                            fandianbili = 0.05; fandianrenshu = 4;

                            break;

                        case 5:
                            fandianbili = 0.1; fandianrenshu = 5;

                            break;

                        case 6:
                            fandianbili = 0.08; fandianrenshu = 5;

                            break;
                        case 7:
                            fandianbili = 0.05; fandianrenshu = 5;

                            break;
                        case 8:
                            fandianbili = 0.05; fandianrenshu = 5;

                            break;
                        case 9:
                            fandianbili = 0.05; fandianrenshu = 5;

                            break;

                        case 10:
                            fandianbili = 0.05; fandianrenshu = 5;

                            break;
                    }

                    DataTable rujin = new DataTable();

                    rujin = SqlHelper.ExcuteTable("select * from cq_licai_order where user_id='" + shuzu[i].ToString() + "'");


                    if (youxiaozhitui >= fandianrenshu)
                    {
                        //自己入金了可以拿了
                        if (rujin.Rows.Count > 0)
                        {
                            //释放到理财加速包里面去

                            DataTable licaidt = SqlHelper.ExcuteTable("select * from cq_licai_order where user_id='" + shuzu[i].ToString() + "' and state=1 order by datetime desc");


                            double fanusdt = money * fandianbili;


                            //有多个加速包
                            if (licaidt.Rows.Count > 1)
                            {
                                for (int iii = 0; iii < licaidt.Rows.Count; iii++)
                                {
                                    //释放总金额 够包加速
                                    if (double.Parse(licaidt.Rows[iii]["wsf_money"].ToString()) > fanusdt)
                                    {


                                        //修改用户钱包

                                        SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + fanusdt + "' where user_id='" + shuzu[i].ToString() + "'");

                                        //修改订单释放数据

                                        SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+='" + fanusdt + "',wsf_money-='" + fanusdt + "' where id='" + licaidt.Rows[iii]["id"].ToString() + "'");

                                        //添加释放USDT明细

                                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                           new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                           new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                           new System.Data.SqlClient.SqlParameter("@type", 1),
                                           new System.Data.SqlClient.SqlParameter("@title", "分享奖励"),
                                           new System.Data.SqlClient.SqlParameter("@money", fanusdt),
                                           new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                           new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[iii]["user_id"].ToString()))
                                           );

                                        break;


                                    }
                                    else
                                    {
                                        fanusdt = fanusdt - double.Parse(licaidt.Rows[iii]["wsf_money"].ToString());

                                        //修改用户钱包

                                        SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + fanusdt + "' where user_id='" + licaidt.Rows[iii]["id"].ToString() + "'");

                                        //修改订单释放数据

                                        SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+=wsf_money,wsf_money=0 ,state=2 where id='" + licaidt.Rows[iii]["id"].ToString() + "'");

                                        //添加释放USDT明细

                                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                           new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                           new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                           new System.Data.SqlClient.SqlParameter("@type", 1),
                                           new System.Data.SqlClient.SqlParameter("@title", "分享奖励"),
                                           new System.Data.SqlClient.SqlParameter("@money", fanusdt),
                                           new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                           new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[iii]["user_id"].ToString()))
                                           );


                                    }

                                }



                            }
                            //只有一个加速包
                            else
                            {

                                for (int iii = 0; iii < licaidt.Rows.Count; iii++)
                                {
                                    //释放总金额 够包加速
                                    if (double.Parse(licaidt.Rows[iii]["wsf_money"].ToString()) > fanusdt)
                                    {
                                        //修改用户钱包
                                        SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + fanusdt + "'  where user_id='" + long.Parse(licaidt.Rows[iii]["user_id"].ToString()) + "'");
                                        //修改订单释放数据
                                        SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+='" + fanusdt + "',wsf_money-='" + fanusdt + "'  where id='" + licaidt.Rows[iii]["id"].ToString() + "'");

                                        //添加释放USDT明细

                                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                           new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                           new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                           new System.Data.SqlClient.SqlParameter("@type", 1),
                                           new System.Data.SqlClient.SqlParameter("@title", "分享奖励"),
                                           new System.Data.SqlClient.SqlParameter("@money", fanusdt),
                                           new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                           new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[iii]["user_id"].ToString()))
                                           );

                                    }
                                    else
                                    {



                                        //修改用户钱包

                                        SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + double.Parse(licaidt.Rows[iii]["wsf_money"].ToString()) + "' where user_id='" + long.Parse(licaidt.Rows[iii]["user_id"].ToString()) + "'");

                                        //修改订单释放数据

                                        SqlHelper.ExcuteNoQuery("update cq_licai_order set sf_money+=wsf_money,wsf_money=0 ,state=2 where id='" + licaidt.Rows[iii]["id"].ToString() + "'");

                                        //添加释放USDT明细

                                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                                           new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                                           new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                                           new System.Data.SqlClient.SqlParameter("@type", 1),
                                           new System.Data.SqlClient.SqlParameter("@title", "分享奖励"),
                                           new System.Data.SqlClient.SqlParameter("@money", double.Parse(licaidt.Rows[iii]["wsf_money"].ToString())),
                                           new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                                           new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(licaidt.Rows[iii]["user_id"].ToString()))
                                           );

                                    }

                                }

                            }

                        }





                        if (jiluindex > 10)
                        {
                            break;
                        }
                    }

                }







            }
        }


        public void  licaishifang()
        {

        
                DataTable dt = new DataTable();
            // dt = SqlHelper.ExcuteTable("select * from cq_licai_order where  DATEDIFF(MINUTE, sf_datetime,'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"') = 1440 and state=1");
            dt = SqlHelper.ExcuteTable("select * from cq_licai_order where  CAST(sf_datetime AS DATE) = CAST(GETDATE() - 1 AS DATE) and state =1");
            // dt = SqlHelper.ExcuteTable("select * from cq_licai_order where  id=883762344805539840");

            DataTable dtxgtmoney = SqlHelper.ExcuteTable("select top(1) * from cq_xgt  order by datetime desc");

                double jinrixgt = double.Parse(dtxgtmoney.Rows[0]["money"].ToString());
                var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    double beilv = 0;

                    decimal money = decimal.Parse(dt.Rows[i]["money"].ToString());

                    if (money >= 100 && money <= 499)
                    {
                        beilv = 0.009;
                    }


                    else if (money >= 500 && money < 1000)
                    {
                        beilv = 0.01;
                    }


                    else if (money >= 1000 && money < 3000)
                    {
                        beilv = 0.011;
                    }

                    else if (money >= 3000 && money < 5000)
                    {
                        beilv = 0.012;
                    }

                    else if (money >= 5000 && money < 9999)
                    {
                        beilv = 0.013;
                    }

                    else
                    {
                        beilv = 0.015;
                    }

                    //一起返多少

                    double fandian = (double)money * beilv;


                //加权分红

                double jiaquanzongjine = fandian * 0.05;


                DataTable dtv5 = SqlHelper.ExcuteTable("select * from cq_user where jibie=5");


                if (dtv5.Rows.Count > 0)
                {
                    double jiquanmoney = jiaquanzongjine / dtv5.Rows.Count;



                    for (int c = 0; c < dtv5.Rows.Count; c++)
                    {

                        SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + jiquanmoney + "' where user_id='" + dtv5.Rows[c]["id"].ToString() + "'");

                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                      new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                      new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                      new System.Data.SqlClient.SqlParameter("@type", 1),
                      new System.Data.SqlClient.SqlParameter("@title", "加权分红"),
                      new System.Data.SqlClient.SqlParameter("@money", jiquanmoney),
                      new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                      new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dtv5.Rows[c]["id"].ToString()))
                      );
                    }

                }


                //70%USDT

                //返USDT

                double fanUsdt = fandian * 0.7;

                    //30%xgt
                    double shengxiaxgt = fandian - fanUsdt;

                    //返XGT
                    double fandianXGT = shengxiaxgt / jinrixgt;



                    if ((decimal)fandian >= decimal.Parse(dt.Rows[i]["wsf_money"].ToString()))
                    {
                        fandian = double.Parse(dt.Rows[i]["wsf_money"].ToString());

                        SqlHelper.ExcuteNoQuery("update  cq_licai_order set wsf_money-='" + fandian + "',sf_money+='" + fandian + "',sf_datetime='" + DateTime.Now + "',state=2 where id='" + dt.Rows[i]["id"].ToString() + "'");

                    }
                    else
                    {
                        SqlHelper.ExcuteNoQuery("update  cq_licai_order set wsf_money-='" + fandian + "',sf_money+='" + fandian + "',sf_datetime='" + DateTime.Now + "'where id='" + dt.Rows[i]["id"].ToString() + "'");

                    }



                    SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + fanUsdt + "',xgt+='"+fandianXGT+"' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");
                    SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                       new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                       new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                       new System.Data.SqlClient.SqlParameter("@type", 1),
                       new System.Data.SqlClient.SqlParameter("@title", "理财释放"),
                       new System.Data.SqlClient.SqlParameter("@money", fanUsdt),
                       new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                       new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                       );


                    SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                    new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                    new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                    new System.Data.SqlClient.SqlParameter("@type", 1),
                    new System.Data.SqlClient.SqlParameter("@title", "理财释放"),
                    new System.Data.SqlClient.SqlParameter("@money", fandianXGT),
                    new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                    new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                    );
                    this.Invoke(new Action(() =>
                    {
                        this.textBox2.AppendText("成功释放" + i + "条数据" + "\r\n");
                    }));


                    licai(dt.Rows[i]["user_id"].ToString(), fandian);


                    shifangzhitui(dt.Rows[i]["user_id"].ToString(), fandian);

                }


     


        }


        public void licaishifang2()
        {


            DataTable dt = new DataTable();

              dt = SqlHelper.ExcuteTable("select * from cq_licai_order where  DATEDIFF(MINUTE, sf_datetime,'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"') = 1440 and state=1");
            //dt = SqlHelper.ExcuteTable("select * from cq_licai_order where  CAST(sf_datetime AS DATE) = CAST(GETDATE() - 1 AS DATE) and state =1");
            DataTable dtxgtmoney = SqlHelper.ExcuteTable("select top(1) * from cq_xgt  order by datetime desc");

            double jinrixgt = double.Parse(dtxgtmoney.Rows[0]["money"].ToString());
            var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                double beilv = 0;

                decimal money = decimal.Parse(dt.Rows[i]["money"].ToString());

                if (money >= 100 && money <= 499)
                {
                    beilv = 0.009;
                }


                else if (money >= 500 && money < 1000)
                {
                    beilv = 0.01;
                }


                else if (money >= 1000 && money < 3000)
                {
                    beilv = 0.011;
                }

                else if (money >= 3000 && money < 5000)
                {
                    beilv = 0.012;
                }

                else if (money >= 5000 && money < 9999)
                {
                    beilv = 0.013;
                }

                else
                {
                    beilv = 0.015;
                }

                //一起返多少

                double fandian = (double)money * beilv;

                //加权分红

                double jiaquanzongjine = fandian * 0.05;


                DataTable dtv5= SqlHelper.ExcuteTable("select * from cq_user where jibie=5");


                if (dtv5.Rows.Count > 0)
                {
                    double jiquanmoney = jiaquanzongjine / dtv5.Rows.Count;



                    for (int c = 0; c < dtv5.Rows.Count; c++)
                    {

                        SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + jiquanmoney + "' where user_id='" + dtv5.Rows[c]["id"].ToString() + "'");

                        SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                      new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                      new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                      new System.Data.SqlClient.SqlParameter("@type", 1),
                      new System.Data.SqlClient.SqlParameter("@title", "加权分红"),
                      new System.Data.SqlClient.SqlParameter("@money", jiquanmoney),
                      new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                      new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dtv5.Rows[c]["id"].ToString()))
                      );
                    }

                }




                //70%USDT

                //返USDT

                double fanUsdt = fandian * 0.7;

                //30%xgt
                double shengxiaxgt = fandian - fanUsdt;

                //返XGT
                double fandianXGT = shengxiaxgt / jinrixgt;



                if ((decimal)fandian >= decimal.Parse(dt.Rows[i]["wsf_money"].ToString()))
                {
                    fandian = double.Parse(dt.Rows[i]["wsf_money"].ToString());

                    SqlHelper.ExcuteNoQuery("update  cq_licai_order set wsf_money-='" + fandian + "',sf_money+='" + fandian + "',sf_datetime='" + DateTime.Now + "',state=2 where id='" + dt.Rows[i]["id"].ToString() + "'");

                }
                else
                {
                    SqlHelper.ExcuteNoQuery("update  cq_licai_order set wsf_money-='" + fandian + "',sf_money+='" + fandian + "',sf_datetime='" + DateTime.Now + "'where id='" + dt.Rows[i]["id"].ToString() + "'");

                }



                SqlHelper.ExcuteNoQuery("update cq_money set usdt+='" + fanUsdt + "',xgt+='" + fandianXGT + "' where user_id='" + dt.Rows[i]["user_id"].ToString() + "'");
                SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                   new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                   new System.Data.SqlClient.SqlParameter("@pay_type", "USDT"),
                   new System.Data.SqlClient.SqlParameter("@type", 1),
                   new System.Data.SqlClient.SqlParameter("@title", "理财释放"),
                   new System.Data.SqlClient.SqlParameter("@money", fanUsdt),
                   new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                   new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                   );


                SqlHelper.ExcuteNoQuery("insert into Cq_mx (Id,pay_type,type,title,money,datetime,user_id)values(@Id,@pay_type,@type,@title,@money,@datetime,@user_id)",

                new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
                new System.Data.SqlClient.SqlParameter("@pay_type", "XGT"),
                new System.Data.SqlClient.SqlParameter("@type", 1),
                new System.Data.SqlClient.SqlParameter("@title", "理财释放"),
                new System.Data.SqlClient.SqlParameter("@money", fandianXGT),
                new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
                new System.Data.SqlClient.SqlParameter("@user_id", long.Parse(dt.Rows[i]["user_id"].ToString()))
                );
                this.Invoke(new Action(() =>
                {
                    this.textBox2.AppendText("成功释放" + i + "条数据" + "\r\n");
                }));


                licai(dt.Rows[i]["user_id"].ToString(), fandian);


                shifangzhitui(dt.Rows[i]["user_id"].ToString(), fandian);

            }





        }


        static decimal CalculateGrowth(decimal amount)
        {
            // 向下取整到0.1的倍数
            decimal baseValue = Math.Floor(amount * 10) / 10;
            // 确保最小基数为0.1
            baseValue = Math.Max(baseValue, 0.1m);
            return baseValue * 0.05m; // 5%增长
        }


        //每天晚上12.00执行修改XGT价格

        private async Task DailyCallback()
        {
            var snowflakeIdGenerator = new SnowflakeIdGenerator(0, 1);


            var list = SqlHelper.ExecScalar("select top(1) money  from cq_xgt order by datetime desc");

 

            decimal growth = CalculateGrowth((decimal)list);

            decimal jieguo = growth + (decimal)list;




            SqlHelper.ExcuteNoQuery("insert into cq_xgt (Id,datetime,money)values(@Id,@datetime,@money)",

               new System.Data.SqlClient.SqlParameter("@Id", snowflakeIdGenerator.NextId()),
               new System.Data.SqlClient.SqlParameter("@datetime", DateTime.Now),
               new System.Data.SqlClient.SqlParameter("@money", jieguo)
 
               );
 





        }


 

 

        private void button6_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = SqlHelper.ExcuteTable("select * from cq_zhiya_order ");


            for (int i = 0; i < dt.Rows.Count; i++)
            {

                double wsf = double.Parse(dt.Rows[i]["wsf_money"].ToString()) / 100;
                double ysf = double.Parse(dt.Rows[i]["sf_money"].ToString()) / 100;


                SqlHelper.ExcuteNoQuery("update cq_zhiya_order set sf_money='" + ysf + "',wsf_money='" + wsf + "' where id='" + dt.Rows[i]["id"].ToString() + "'");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            zhiya();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dengji();
        }
    }
}

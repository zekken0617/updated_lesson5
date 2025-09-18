using System.Diagnostics;

namespace ChoicePayroll
{
    public partial class Form1 : Form
    {
        double deduction;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }


        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double birate, bihours, biincome,
                honorate, honohours, honoincome,
                otherrate, otherhours, otherincome,
                grossincome;

            birate = Convert.ToDouble(bi_rate.Text);
            bihours = Convert.ToDouble(bi_hours.Text);
            honorate = Convert.ToDouble(hono_rate.Text);
            honohours = Convert.ToDouble(hono_hours.Text);
            otherrate = Convert.ToDouble(oth_rate.Text);
            otherhours = Convert.ToDouble(oth_hours.Text);

            biincome = birate * bihours;
            honoincome = honorate * honohours;
            otherincome = otherrate * otherhours;
            grossincome = biincome + honoincome + otherincome;
            gross_income.Text = grossincome.ToString("0.00");
            bi_income.Text = biincome.ToString("0.00");
            hono_income.Text = honoincome.ToString("0.00");
            oth_income.Text = otherincome.ToString("0.00");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double sssloan, pagibigloan, fsdeposit, fsloan, salaryloan, otherloan,
                totaldeduction, netincome, grossincome,
                phcon, pagibigcon, ssscon, incometaxcon,
                regularss, mpf,
                deduction;

            sssloan = Convert.ToDouble(sss_loan.Text);
            pagibigloan = Convert.ToDouble(pagibig_loan.Text);
            fsdeposit = Convert.ToDouble(fs_deposit.Text);
            fsloan = Convert.ToDouble(fs_loan.Text);
            salaryloan = Convert.ToDouble(salary_loan.Text);
            otherloan = Convert.ToDouble(other_loan.Text);
            grossincome = Convert.ToDouble(gross_income.Text);
            //philhealth contribution value
            if (grossincome == 10000)
            {
                phcon = 250;
            }
            else if (grossincome > 10000 && grossincome < 100000)
            {
                phcon = grossincome * 0.025;
            }
            else if (grossincome >= 100000)
            {
                phcon = 2500;
            }
            else
            {
                phcon = 0;
            }


            //income tax contribution value
            if (grossincome > 10416.68 && grossincome < 16666.67)
            {
                incometaxcon = (grossincome - 10416.67) * 0.015;
            }
            else if (grossincome > 16666.68 && grossincome < 33333.33)
            {
                incometaxcon = ((grossincome - 16666.67) * 0.2) + 937.5;
            }
            else if (grossincome > 33333.34 && grossincome < 83333.33)
            {
                incometaxcon = ((grossincome - 33333.33) * 0.25) + 4270.83;
            }
            else if (grossincome >= 83333.34 && grossincome < 333333.33)
            {
                incometaxcon = ((grossincome - 83333.33) * 0.30) + 16770.83;
            }
            else if (grossincome > 333333.34)
            {
                incometaxcon = ((grossincome - 333333.33) * 0.35) + 91770.83;
            }
            else
            {
                incometaxcon = 0;
            }


            //sss contribution value - regularss - mpf
            if (grossincome >= 34750)
            {
                regularss = 1000;
                mpf = 750;
                ssscon = regularss + mpf;
            }
            else if (grossincome >= 34250 && grossincome < 34749.99)
            {
                regularss = 1000; mpf = 725; ssscon = regularss;
            }
            else if (grossincome >= 33750 && grossincome < 34249.99)
            {
                regularss = 1000; mpf = 700; ssscon = regularss;
            }
            else if (grossincome >= 33250 && grossincome < 33749.99)
            {
                regularss = 1000; mpf = 675; ssscon = regularss;
            }
            else if (grossincome >= 32750 && grossincome < 33249.99)
            {
                regularss = 1000; mpf = 650; ssscon = regularss;
            }
            else if (grossincome >= 32250 && grossincome < 32749.99)
            {
                regularss = 1000; mpf = 625; ssscon = regularss;
            }
            else if (grossincome >= 31750 && grossincome < 32249.99)
            {
                regularss = 1000; mpf = 600; ssscon = regularss;
            }
            else if (grossincome >= 31250 && grossincome < 31749.99)
            {
                regularss = 1000; mpf = 575; ssscon = regularss;
            }
            else if (grossincome >= 30750 && grossincome < 31249.99)
            {
                regularss = 1000; mpf = 550; ssscon = regularss;
            }
            else if (grossincome >= 30250 && grossincome < 30749.99)
            {
                regularss = 1000; mpf = 525; ssscon = regularss;
            }
            else if (grossincome >= 29750 && grossincome < 30249.99)
            {
                regularss = 1000; mpf = 500; ssscon = regularss;
            }
            else if (grossincome >= 29250 && grossincome < 29749.99)
            {
                regularss = 1000; mpf = 475; ssscon = regularss;
            }
            else if (grossincome >= 28750 && grossincome < 29249.99)
            {
                regularss = 1000; mpf = 450; ssscon = regularss;
            }
            else if (grossincome >= 28250 && grossincome < 28749.99)
            {
                regularss = 1000; mpf = 425; ssscon = regularss;
            }
            else if (grossincome >= 27750 && grossincome < 28249.99)
            {
                regularss = 1000; mpf = 375; ssscon = regularss;
            }
            else if (grossincome >= 27250 && grossincome < 27749.99)
            {
                regularss = 1000; mpf = 350; ssscon = regularss;
            }
            else if (grossincome >= 26750 && grossincome < 27249.99)
            {
                regularss = 1000; mpf = 325; ssscon = regularss;
            }
            else if (grossincome >= 26250 && grossincome < 26749.99)
            {
                regularss = 1000; mpf = 300; ssscon = regularss;
            }
            else if (grossincome >= 25750 && grossincome < 26249.99)
            {
                regularss = 1000; mpf = 275; ssscon = regularss;
            }
            else if (grossincome >= 25250 && grossincome < 25749.99)
            {
                regularss = 1000; mpf = 250; ssscon = regularss;
            }
            else if (grossincome >= 24750 && grossincome < 25249.99)
            {
                regularss = 1000; mpf = 225; ssscon = regularss;
            }
            else if (grossincome >= 24250 && grossincome < 24749.99)
            {
                regularss = 1000; mpf = 200; ssscon = regularss;
            }
            else if (grossincome >= 23750 && grossincome < 24249.99)
            {
                regularss = 1000; mpf = 175; ssscon = regularss;
            }
            else if (grossincome >= 23250 && grossincome < 23749.99)
            {
                regularss = 1000; mpf = 150; ssscon = regularss;
            }
            else if (grossincome >= 22750 && grossincome < 23249.99)
            {
                regularss = 1000; mpf = 125; ssscon = regularss;
            }
            else if (grossincome >= 22250 && grossincome < 22749.99)
            {
                regularss = 1000; mpf = 100; ssscon = regularss;
            }
            else if (grossincome >= 21750 && grossincome < 22249.99)
            {
                regularss = 1000; mpf = 75; ssscon = regularss;
            }
            else if (grossincome >= 21250 && grossincome < 21749.99)
            {
                regularss = 1000; mpf = 50; ssscon = regularss;
            }
            else if (grossincome >= 20750 && grossincome < 21249.99)
            {
                regularss = 1000; mpf = 25; ssscon = regularss;
            }
            else if (grossincome >= 19250 && grossincome < 20249.99)
            {
                regularss = 975; ssscon = regularss;
            }
            else if (grossincome >= 18750 && grossincome < 19249.99)
            {
                regularss = 950; ssscon = regularss;
            }
            else if (grossincome >= 18250 && grossincome < 18749.99)
            {
                regularss = 925; ssscon = regularss;
            }
            else if (grossincome >= 17750 && grossincome < 18249.99)
            {
                regularss = 900; ssscon = regularss;
            }
            else if (grossincome >= 17250 && grossincome < 17549.99)
            {
                regularss = 875; ssscon = regularss;
            }
            else if (grossincome >= 16750 && grossincome < 17249.99)
            {
                regularss = 850; ssscon = regularss;
            }
            else if (grossincome >= 16250 && grossincome < 16749.99)
            {
                regularss = 825; ssscon = regularss;
            }
            else if (grossincome >= 15750 && grossincome < 16249.99)
            {
                regularss = 800; ssscon = regularss;
            }
            else if (grossincome >= 15250 && grossincome < 15549.99)
            {
                regularss = 775; ssscon = regularss;
            }
            else if (grossincome >= 14750 && grossincome < 15249.99)
            {
                regularss = 750; ssscon = regularss;
            }
            else if (grossincome >= 14250 && grossincome < 14749.99)
            {
                regularss = 725; ssscon = regularss;
            }
            else if (grossincome >= 13750 && grossincome < 14249.99)
            {
                regularss = 700; ssscon = regularss;
            }
            else if (grossincome >= 13250 && grossincome < 13749.99)
            {
                regularss = 675; ssscon = regularss;
            }
            else if (grossincome >= 12750 && grossincome < 13249.99)
            {
                regularss = 650; ssscon = regularss;
            }
            else if (grossincome >= 12250 && grossincome < 12749.99)
            {
                regularss = 625; ssscon = regularss;
            }
            else if (grossincome >= 11750 && grossincome < 12249.99)
            {
                regularss = 600; ssscon = regularss;
            }
            else if (grossincome >= 11250 && grossincome < 11749.99)
            {
                regularss = 575; ssscon = regularss;
            }
            else if (grossincome >= 10750 && grossincome < 11249.99)
            {
                regularss = 550; ssscon = regularss;
            }
            else if (grossincome >= 10250 && grossincome < 10749.99)
            {
                regularss = 500; ssscon = regularss;
            }
            else if (grossincome >= 9750 && grossincome < 10249.99)
            {
                regularss = 475; ssscon = regularss;
            }
            else if (grossincome >= 9250 && grossincome < 8749.99)
            {
                regularss = 450; ssscon = regularss;
            }
            else if (grossincome >= 8750 && grossincome < 9249.99)
            {
                regularss = 425; ssscon = regularss;
            }
            else if (grossincome >= 8250 && grossincome < 8749.99)
            {
                regularss = 400; ssscon = regularss;
            }
            else if (grossincome >= 7750 && grossincome < 8249.99)
            {
                regularss = 375; ssscon = regularss;
            }
            else if (grossincome >= 7250 && grossincome < 7749.99)
            {
                regularss = 350; ssscon = regularss;
            }
            else if (grossincome >= 6750 && grossincome < 7249.99)
            {
                regularss = 325; ssscon = regularss;
            }
            else if (grossincome >= 6250 && grossincome < 6749.99)
            {
                regularss = 300; ssscon = regularss;
            }
            else if (grossincome >= 5750 && grossincome < 6249.99)
            {
                regularss = 275; ssscon = regularss;
            }
            else if (grossincome >= 5250 && grossincome < 5749.99)
            {
                regularss = 250; ssscon = regularss;
            }
            else
            {
                regularss = 0; ssscon = regularss;
            }



            pagibigcon = Convert.ToDouble(pagibig_con.Text);
            totaldeduction = sssloan + pagibigloan + fsdeposit + fsloan + salaryloan + otherloan + pagibigcon + ssscon + incometaxcon + phcon;

            //window 2 deduction computation
            deduction = incometaxcon + phcon + ssscon + pagibigcon + 750;
            textBox1.Text = deduction.ToString("0.00");
            inc_con.Text = incometaxcon.ToString("0.00");
            ph_con.Text = phcon.ToString("0.00");
            total.Text = totaldeduction.ToString("0.00");
            netincome = grossincome - totaldeduction;
            net_income.Text = netincome.ToString("0.00");
            sss_con.Text = ssscon.ToString("0.00");

        }


        private void button4_Click(object sender, EventArgs e)
        {
            bi_rate.Text = "0.00";
            bi_hours.Text = "0.00";
            bi_income.Clear();
            hono_rate.Text = "0.00";
            hono_hours.Text = "0.00";
            hono_income.Clear();
            oth_rate.Text = "0.00";
            oth_hours.Text = "0.00";
            oth_income.Clear();
            gross_income.Clear();
            net_income.Clear();
            sss_loan.Text = "0.00";
            pagibig_loan.Text = "0.00";
            fs_deposit.Text = "0.00";
            fs_loan.Text = "0.00";
            salary_loan.Text = "0.00";
            other_loan.Text = "0.00";
            sss_con.Clear();
            ph_con.Clear();
            pagibig_con.Text = "200.00";
            inc_con.Clear();
            total.Clear();
            employee_num.Clear();
            department.Clear();
            first_name.Clear();
            middle_name.Clear();
            surname.Clear();
            civil_status.Clear();
            dependent.Clear();
            paydate.Clear();
            employee.Clear();
            designation.Clear();
        }


        private void button6_Click_1(object sender, EventArgs e)
        {
            Form1_SAVE payrollSlip = new Form1_SAVE();

            // Transfer basic employee information
            payrollSlip.txt_company.Text = "Lyceum of the Philippines University Cavite";
            payrollSlip.txt_empcode.Text = employee_num.Text;
            payrollSlip.txt_department.Text = "College of Engineering, Computer Studies and Architecture";
            payrollSlip.txt_cutoff.Text = paydate.Text;
            payrollSlip.txt_payperiod.Text = paydate.Text;

            // Combine employee name (First, Middle, Last)
            string fullName = first_name.Text.Trim() + ", " + middle_name.Text.Trim() + " " + surname.Text.Trim();
            payrollSlip.txt_empname.Text = fullName;

            // Transfer earnings data
            payrollSlip.txt_birate.Text = bi_rate.Text;
            payrollSlip.txt_othrate.Text = oth_rate.Text;
            payrollSlip.txt_honorate.Text = hono_rate.Text;
            payrollSlip.txt_basicpay.Text = bi_income.Text;
            payrollSlip.txt_overtime.Text = oth_income.Text;
            payrollSlip.txt_honorarium.Text = hono_income.Text;
            payrollSlip.txt_honoadjust.Text = "0.00"; // Static value
            payrollSlip.txt_substitution.Text = "0.00"; // Static value
            payrollSlip.txt_tardy.Text = "0.00"; // Static value
            payrollSlip.txt_earnings_total.Text = gross_income.Text;

            // Transfer deductions data
            payrollSlip.txt_withtax.Text = inc_con.Text;
            payrollSlip.txt_sss.Text = sss_con.Text;
            payrollSlip.txt_hdmf.Text = pagibig_con.Text;
            payrollSlip.txt_philhealth.Text = ph_con.Text;
            payrollSlip.txt_ssswisp.Text = "750.00"; // Static value
            payrollSlip.txt_deductions_total.Text = textBox1.Text;

            // Transfer summary data
            payrollSlip.txt_grossearnings.Text = gross_income.Text;
            payrollSlip.txt_totaldeductions.Text = total.Text;
            payrollSlip.txt_netpay.Text = net_income.Text;

            // Show the payroll slip window
            payrollSlip.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Hide();
        }
    }
}


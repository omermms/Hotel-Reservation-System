using System;
using Npgsql;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HomeworkDBMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        NpgsqlConnection connection = new NpgsqlConnection("server=localhost; port=5432; " +
            " user ID=postgres; password=kursat1125; Database=HW1");

        void FillDepartments()
        {

            connection.Open();
                    string query = "SELECT department_id, department_name FROM \"Departments\"";

                    NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapt.Fill(dt);

                    comboBox1.DataSource = dt;         
                    comboBox1.DisplayMember = "department_name"; 
                    comboBox1.ValueMember = "department_id";

            connection.Close();
        }
        void FillStatuses()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Empty");       
            comboBox2.Items.Add("Occupied");    
            comboBox2.Items.Add("Cleaning");    
            comboBox2.Items.Add("Maintenance"); 
            comboBox2.SelectedIndex = 0;
        }
        void FillRoomTypes()
        {
            NpgsqlDataAdapter da = new NpgsqlDataAdapter("SELECT * FROM \"RoomTypes\"", connection);
            DataTable dt = new DataTable();
            da.Fill(dt);

            comboBox3.DataSource = dt;
            comboBox3.DisplayMember = "type_name";  
            comboBox3.ValueMember = "room_type_id"; 
        }

        private void UpdateDashboard()
        {
            connection.Open();

            NpgsqlCommand cmdRevenue = new NpgsqlCommand("SELECT get_total_revenue()", connection);
            object revenueResult = cmdRevenue.ExecuteScalar();
            labelCiro.Text = Convert.ToDecimal(revenueResult).ToString("C2");

            NpgsqlCommand cmdOccupancy = new NpgsqlCommand("SELECT get_occupancy_rate()", connection);
            int occupancyRate = Convert.ToInt32(cmdOccupancy.ExecuteScalar());

            progressBar1.Value = occupancyRate;
            labelOccupancyRate.Text = "%" + occupancyRate;

            connection.Close();
        }

        private void LoadComboBoxes()
        {
            FillRoomTypes();

            string sqlCustomers = "SELECT person_id, first_name || ' ' || last_name || " +
                                  "(CASE WHEN vip_status THEN ' (⭐ VIP)' ELSE '' END) as full_name " +
                                  "FROM \"Customers\"";

            NpgsqlDataAdapter daCustomers = new NpgsqlDataAdapter(sqlCustomers, connection);
            DataTable dtCustomers = new DataTable();
            daCustomers.Fill(dtCustomers);
            comboBoxCostomers.DataSource = dtCustomers;
            comboBoxCostomers.DisplayMember = "full_name";
            comboBoxCostomers.ValueMember = "person_id";
            
        }

        private void LoadReservationsGrid()
        {
            string sql = "SELECT * FROM \"Reservations\"";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView8.DataSource = dt;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FillDepartments();
            FillRoomTypes();
            FillStatuses(); 
            UpdateDashboard();
            LoadComboBoxes();
            LoadReservationsGrid();
        }
        private void button26_Click(object sender, EventArgs e)
        {
            connection.Open();
            string sql = "SELECT * FROM get_available_rooms(@check_in_date::date, @check_out_date::date)";

            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            da.SelectCommand.Parameters.AddWithValue("@check_in_date", dateTimePicker1.Value);
            da.SelectCommand.Parameters.AddWithValue("@check_out_date", dateTimePicker2.Value);

            DataTable dt = new DataTable();
            da.Fill(dt);

            comboBoxFreeRooms.DisplayMember = "room_number";
            comboBoxFreeRooms.ValueMember = "room_id";
            comboBoxFreeRooms.DataSource = dt;
            connection.Close();
        }

        private void button27_Click(object sender, EventArgs e)
        {
            connection.Open();

            string sql = "INSERT INTO \"Reservations\" " +
                         "(room_id, customer_id, check_in_date, check_out_date, status) " +
                         "VALUES (@room_id, @customer_id, @check_in_date::date, @check_out_date::date, 'Active') " +
                         "RETURNING total_amount";

            NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@room_id", (int)comboBoxFreeRooms.SelectedValue);
            cmd.Parameters.AddWithValue("@customer_id", (int)comboBoxCostomers.SelectedValue);
            cmd.Parameters.AddWithValue("@check_in_date", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@check_out_date", dateTimePicker2.Value);

            object result = cmd.ExecuteScalar();

            connection.Close();

            MessageBox.Show("Reservation Created Successfully. Total Amount: " + Convert.ToDecimal(result).ToString("C2"));
            LoadReservationsGrid();

        }

        private void button28_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand("SELECT func_who_is_in_room(@room_Number)", connection);
            cmd.Parameters.AddWithValue("@room_Number", textBox9.Text);

            string resultName = cmd.ExecuteScalar().ToString();

            if (resultName != null)
                label.Text = resultName.ToString();
            else
                label.Text = "Oda Boş";

            connection.Close();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            string query = "select * from \"Departments\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }
        private void button2_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command1 = new NpgsqlCommand("INSERT INTO \"Departments\" (\"department_name\", " +
                "\"description\") VALUES (@department_name, @description)", connection);
            command1.Parameters.AddWithValue("@department_name", textBox2.Text);
            command1.Parameters.AddWithValue("@description", textBox3.Text);
            command1.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Department Added Successfully");

            string query = "select * from \"Departments\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void button3_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command2 = new NpgsqlCommand("DELETE FROM \"Departments\" WHERE \"department_id\"=@department_id", connection);
            command2.Parameters.AddWithValue("@department_id", int.Parse(textBox1.Text));
            command2.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Department Deleted Successfully");

            string query = "select * from \"Departments\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

        }

        private void button4_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command3 = new NpgsqlCommand("UPDATE \"Departments\" SET \"department_name\"=@department_name, " +
                "\"description\"=@description WHERE \"department_id\"=@department_id", connection);
            command3.Parameters.AddWithValue("@department_id", int.Parse(textBox1.Text));
            command3.Parameters.AddWithValue("@department_name", textBox2.Text);
            command3.Parameters.AddWithValue("@description", textBox3.Text);
            command3.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Department Updated Successfully");

            string query = "select * from \"Departments\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string query = "select * from \"RoomTypes\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView2.DataSource = ds.Tables[0];
        }
        private void button6_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command6 = new NpgsqlCommand("INSERT INTO \"RoomTypes\" (\"type_name\", \"base_price\", \"capacity\", \"description\") " +
               "VALUES (@type_name, @base_price, @capacity, @description)", connection);
            command6.Parameters.AddWithValue("@type_name", textBox5.Text);
            command6.Parameters.AddWithValue("@base_price", Convert.ToDecimal(textBox6.Text));
            command6.Parameters.AddWithValue("@capacity", int.Parse(textBox7.Text));
            command6.Parameters.AddWithValue("@description", textBox8.Text);
            command6.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Room Type Added Successfully");

            string query = "select * from \"RoomTypes\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView2.DataSource = ds.Tables[0];


        }

        private void button7_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command7 = new NpgsqlCommand("DELETE FROM \"RoomTypes\" WHERE \"room_type_id\" = @room_type_id", connection);
            command7.Parameters.AddWithValue("@room_type_id", int.Parse(textBox4.Text));
            command7.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Room Type Deleted Successfully");

            string query = "select * from \"RoomTypes\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView2.DataSource = ds.Tables[0];
        }

        private void button8_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command8 = new NpgsqlCommand("UPDATE \"RoomTypes\" SET " +
               "\"type_name\" = @type_name, " +
               "\"base_price\" = @base_price, " +
               "\"capacity\" = @capacity, " +
               "\"description\" = @description " +
               "WHERE \"room_type_id\" = @room_type_id", connection);
            command8.Parameters.AddWithValue("@room_type_id", int.Parse(textBox4.Text));
            command8.Parameters.AddWithValue("@type_name", textBox5.Text);
            command8.Parameters.AddWithValue("@base_price", Convert.ToDecimal(textBox6.Text));
            command8.Parameters.AddWithValue("@capacity", Convert.ToInt32(textBox7.Text));
            command8.Parameters.AddWithValue("@description", textBox8.Text);
            command8.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Room Type Updated Successfully");

            string query = "select * from \"RoomTypes\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView2.DataSource = ds.Tables[0];

        }

        private void button9_Click(object sender, EventArgs e)
        {
            string query = "select * from \"Services\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView3.DataSource = ds.Tables[0];
        }

        private void button10_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command10 = new NpgsqlCommand("INSERT INTO \"Services\" (\"service_name\", \"unit_price\") " +
                   "VALUES (@service_name, @unit_price)",connection);
            command10.Parameters.AddWithValue("@service_name", textBox12.Text);
            command10.Parameters.AddWithValue("@unit_price", Convert.ToDecimal(textBox13.Text));
            command10.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Service Added Successfully");

            string query = "select * from \"Services\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView3.DataSource = ds.Tables[0];
        }
        private void button11_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command11 = new NpgsqlCommand("DELETE FROM \"Services\" WHERE \"service_id\" = @service_id" , connection);
            command11.Parameters.AddWithValue("@service_id", int.Parse(textBox11.Text));
            command11.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Service Deleted Successfully");

            string query = "select * from \"Services\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView3.DataSource = ds.Tables[0];
        }

        private void button12_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command12 = new NpgsqlCommand("UPDATE \"Services\" SET " +
                   "\"service_name\" = @service_name, " +
                   "\"unit_price\" = @unit_price " +
                   "WHERE \"service_id\" = @id", connection);
            command12.Parameters.AddWithValue("@id", int.Parse(textBox11.Text));
            command12.Parameters.AddWithValue("@service_name", textBox12.Text);
            command12.Parameters.AddWithValue("@unit_price", Convert.ToDecimal(textBox13.Text));
            command12.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Service Updated Successfully");

            string query = "select * from \"Services\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView3.DataSource = ds.Tables[0];
        }

        private void button13_Click(object sender, EventArgs e)
        {
            string query = "select * from \"Persons\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView4.DataSource = ds.Tables[0];
        }

        private void button14_Click(object sender, EventArgs e)
        {
            string query = "select * from \"Employees\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView5.DataSource = ds.Tables[0];
        }
        private void button15_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command14 = new NpgsqlCommand("INSERT INTO \"Employees\" " +
               "(\"first_name\", \"last_name\", \"citizen_id\", \"phone_number\", \"email\", \"address\", \"salary\", \"department_id\", \"hire_date\") " +
               "VALUES " +
               "(@first_name, @last_name, @citizen_id, @phone_number, @email, @address, @salary, @department_id, @hire_date)", connection);
            command14.Parameters.AddWithValue("@first_name", textBox15.Text);       
            command14.Parameters.AddWithValue("@last_name", textBox16.Text);     
            command14.Parameters.AddWithValue("@citizen_id", textBox17.Text);  
            command14.Parameters.AddWithValue("@phone_number", textBox18.Text);    
            command14.Parameters.AddWithValue("@email", textBox19.Text);           
            command14.Parameters.AddWithValue("@address", textBox20.Text);
            command14.Parameters.AddWithValue("@salary", Convert.ToInt32(textBox21.Text));
            command14.Parameters.AddWithValue("@department_id", Convert.ToInt32(comboBox1.SelectedValue));
            command14.Parameters.AddWithValue("@hire_date", DateTime.Now);
            command14.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Employee Added Successfully");

            string query = "select * from \"Employees\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView5.DataSource = ds.Tables[0];
        }
        private void button17_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command16 = new NpgsqlCommand("UPDATE \"Employees\" SET " +
               "\"first_name\" = @first_name, " +
               "\"last_name\" = @last_name, " +
               "\"citizen_id\" = @citizen_id, " +
               "\"phone_number\" = @phone_number, " +
               "\"email\" = @email, " +
               "\"address\" = @address, " +
               "\"salary\" = @salary, " +
               "\"department_id\" = @department_id " +
               "WHERE \"person_id\" = @person_id", connection);
            command16.Parameters.AddWithValue("@person_id", int.Parse(textBox14.Text));
            command16.Parameters.AddWithValue("@first_name", textBox15.Text);
            command16.Parameters.AddWithValue("@last_name", textBox16.Text);
            command16.Parameters.AddWithValue("@citizen_id", textBox17.Text);
            command16.Parameters.AddWithValue("@phone_number", textBox18.Text);
            command16.Parameters.AddWithValue("@email", textBox19.Text);
            command16.Parameters.AddWithValue("@address", textBox20.Text);
            command16.Parameters.AddWithValue("@salary", Convert.ToInt32(textBox21.Text));
            command16.Parameters.AddWithValue("@department_id", Convert.ToInt32(comboBox1.SelectedValue));
            command16.Parameters.AddWithValue("@hire_date", DateTime.Now);
            command16.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Employee Updated Successfully");

            string query = "select * from \"Employees\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView5.DataSource = ds.Tables[0];
        }

        private void button16_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command15 = new NpgsqlCommand("DELETE FROM \"Employees\" WHERE \"person_id\" = @person_id", connection);
            command15.Parameters.AddWithValue("@person_id", int.Parse(textBox14.Text));
            command15.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Employee Deleted Successfully");

            string query = "select * from \"Employees\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView5.DataSource = ds.Tables[0];
        }

        

        private void button18_Click(object sender, EventArgs e)
        {
            string query = "select * from \"Customers\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView6.DataSource = ds.Tables[0];
        }

        private void button19_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command19 = new NpgsqlCommand("INSERT INTO \"Customers\" " +
               "(\"first_name\", \"last_name\", \"citizen_id\", \"phone_number\", \"email\", \"address\", \"passport_number\", \"nationality\", \"vip_status\") " +
               "VALUES " +
               "(@first_name, @last_name, @citizen_id, @phone_number, @email, @address, @passport_number, @nationality, @vip_status)", connection);
            command19.Parameters.AddWithValue("@first_name", textBox23.Text);
            command19.Parameters.AddWithValue("@last_name", textBox24.Text);
            command19.Parameters.AddWithValue("@citizen_id", textBox25.Text);
            command19.Parameters.AddWithValue("@phone_number", textBox26.Text);
            command19.Parameters.AddWithValue("@email", textBox27.Text);
            command19.Parameters.AddWithValue("@address", textBox28.Text);
            command19.Parameters.AddWithValue("@passport_number", textBox29.Text);
            command19.Parameters.AddWithValue("@nationality", textBox30.Text);
            command19.Parameters.AddWithValue("@vip_status", checkBox1.Checked);
            command19.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Customers Added Successfully");

            string query = "select * from \"Customers\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView6.DataSource = ds.Tables[0];
        }

        private void button20_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command20 = new NpgsqlCommand("DELETE FROM \"Customers\" WHERE \"person_id\" = @person_id", connection);
            command20.Parameters.AddWithValue("@person_id", int.Parse(textBox22.Text));
            command20.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Customer Deleted Successfully");

            string query = "select * from \"Customers\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView6.DataSource = ds.Tables[0];
        }

        private void button21_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command21 = new NpgsqlCommand("UPDATE \"Customers\" SET " +
               "\"first_name\" = @first_name, " +
               "\"last_name\" = @last_name, " +
               "\"citizen_id\" = @citizen_id, " +
               "\"phone_number\" = @phone_number, " +
               "\"email\" = @email, " +
               "\"address\" = @address, " +
               "\"passport_number\" = @passport_number, " +
               "\"nationality\" = @nationality, " +
               "\"vip_status\" = @vip_status " +
               "WHERE \"person_id\" = @person_id", connection);
            command21.Parameters.AddWithValue("@person_id", int.Parse(textBox22.Text));
            command21.Parameters.AddWithValue("@first_name", textBox23.Text);
            command21.Parameters.AddWithValue("@last_name", textBox24.Text);
            command21.Parameters.AddWithValue("@citizen_id", textBox25.Text);
            command21.Parameters.AddWithValue("@phone_number", textBox26.Text);
            command21.Parameters.AddWithValue("@email", textBox27.Text);
            command21.Parameters.AddWithValue("@address", textBox28.Text);
            command21.Parameters.AddWithValue("@passport_number", textBox29.Text);
            command21.Parameters.AddWithValue("@nationality", textBox30.Text);
            command21.Parameters.AddWithValue("@vip_status", checkBox1.Checked);
            command21.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Customer Updated Successfully");

            string query = "select * from \"Customers\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView6.DataSource = ds.Tables[0];
        }

        private void button22_Click(object sender, EventArgs e)
        {
            string query = "select * from \"Rooms\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView7.DataSource = ds.Tables[0];
        }

        private void button23_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command23 = new NpgsqlCommand("INSERT INTO \"Rooms\" (\"room_number\", \"floor_number\", \"status\", \"room_type_id\") " +
                       "VALUES (@room_number, @floor_number, @status, @room_type_id)", connection);
            command23.Parameters.AddWithValue("@room_number", textBox36.Text);
            command23.Parameters.AddWithValue("@floor_number", int.Parse(textBox37.Text));
            command23.Parameters.AddWithValue("@status", comboBox2.SelectedItem.ToString());
            command23.Parameters.AddWithValue("@room_type_id", Convert.ToInt32(comboBox3.SelectedValue));
            command23.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Room Added Successfully");

            string query = "select * from \"Rooms\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView7.DataSource = ds.Tables[0];
        }

        private void button24_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command24 = new NpgsqlCommand("DELETE FROM \"Rooms\" WHERE \"room_id\" = @room_id", connection);
            command24.Parameters.AddWithValue("@room_id", int.Parse(textBox35.Text));
            command24.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Room Deleted Successfully");

            string query = "select * from \"Rooms\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView7.DataSource = ds.Tables[0];
        }

        private void button25_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command25 = new NpgsqlCommand("UPDATE \"Rooms\" SET " +
                       "\"room_number\" = @room_number, " +
                       "\"floor_number\" = @floor_number, " +
                       "\"status\" = @status, " +
                       "\"room_type_id\" = @room_type_id " +
                       "WHERE \"room_id\" = @room_id", connection);
            command25.Parameters.AddWithValue("@room_id", int.Parse(textBox35.Text));
            command25.Parameters.AddWithValue("@room_number", textBox36.Text);
            command25.Parameters.AddWithValue("@floor_number", int.Parse(textBox37.Text));
            command25.Parameters.AddWithValue("@status", comboBox2.SelectedItem.ToString());
            command25.Parameters.AddWithValue("@room_type_id", Convert.ToInt32(comboBox3.SelectedValue));
            command25.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Room Updated Successfully");

            string query = "select * from \"Rooms\"";
            NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            adapt.Fill(ds);
            dataGridView7.DataSource = ds.Tables[0];
        }           
    }
}

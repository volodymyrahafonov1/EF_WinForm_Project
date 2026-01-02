namespace PZ_2_NET
{
    public partial class Form1 : Form
    {
        WeaponContext WeaponDB;
        LocationContext LocationDB;
        CustomersContext CustomerDB;

        List<Customer> customers;

        Customer updateCustomer;

        public Form1()
        {
            WeaponDB = new WeaponContext();
            LocationDB = new LocationContext();
            CustomerDB = new CustomersContext();

            InitializeComponent();

            updateCustomersField();

            List<Weapon> weapons = WeaponDB.Weapons.Select(w => w).ToList();
            List<Location> locations = LocationDB.Locations.Select(l => l).ToList();

            tableLabel.Text = "Довідники:\nДовідник зброї:\n";

            createCustomerWeaponBox.Text = "1";
            updateCustomerWeaponBox.Text = "1";

            createCustomerLocationBox.Text = "1";
            updateCustomerLocationBox.Text = "1";

            foreach (Weapon weapon in weapons)
            {
                tableLabel.Text += weapon.ToString();
                createCustomerWeaponBox.Items.Add(weapon.WeaponID);
                updateCustomerWeaponBox.Items.Add(weapon.WeaponID);
            }

            tableLabel.Text += "\nДовідник локацій тиру:\n";

            foreach (Location location in locations)
            {
                tableLabel.Text += location.ToString();
                createCustomerLocationBox.Items.Add(location.LocationID);
                updateCustomerLocationBox.Items.Add(location.LocationID);
            }


        }

        private void validateNumberInput(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void updateCustomersField()
        {
            customers = CustomerDB.Customers.Select(c => c).ToList();

            updateCustomerIDBox.Items.Clear();

            foreach (Customer customer in customers)
            {
                updateCustomerIDBox.Items.Add(customer.CustomerID.ToString());
            }
        }

        private void createCustomerButton_Click(object sender, EventArgs e)
        {
            if (createCustomerNameBox.Text == "")
            {
                MessageBox.Show("Пусте значення у полі ім'я", "Помилка вводу даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (createCustomerSessionsBox.Text == "")
            {
                MessageBox.Show("Пусте значення у полі кількість сесій", "Помилка вводу даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Customer newCustomer = new()
            {
                CustomerName = createCustomerNameBox.Text,
                FavoriteWeaponID = int.Parse(createCustomerWeaponBox.Text),
                NumberOfSessions = int.Parse(createCustomerSessionsBox.Text),
                LocationID = int.Parse(createCustomerLocationBox.Text)
            };

            try {
                CustomerDB.Customers.Add(newCustomer);
                CustomerDB.SaveChanges();

                updateCustomersField();

                MessageBox.Show("Успішно створенно профіль клієнта", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString(), "Помилка бази даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            createCustomerNameBox.Text = "";
            createCustomerSessionsBox.Text = "";
            createCustomerWeaponBox.Text = "1";
            createCustomerLocationBox.Text = "1";
        }

        private void updateCustomerIDBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void lockInput(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void clearUpdateBlock() {
            updateCustomerLocationBox.Text = "";
            updateCustomerNameBox.Text = "";
            updateCustomerSessionsBox.Text = "";
            updateCustomerWeaponBox.Text = "";

            updateCustomerButton.Enabled = false;
            deleteCustomerButton.Enabled = false;
        }

        private void searchForUpdateCustomer() {
            if (updateCustomerIDBox.Text == "") {
                clearUpdateBlock();
                return;
            }

            int customerIdSearch = int.Parse(updateCustomerIDBox.Text);

            updateCustomer = CustomerDB.Customers.Find(customerIdSearch);

            if (updateCustomer == null) { 
                clearUpdateBlock();
                return;
            }

            updateCustomerLocationBox.Text = updateCustomer.LocationID.ToString();
            updateCustomerNameBox.Text = updateCustomer.CustomerName;
            updateCustomerSessionsBox.Text = updateCustomer.NumberOfSessions.ToString();
            updateCustomerWeaponBox.Text = updateCustomer.FavoriteWeaponID.ToString();

            updateCustomerButton.Enabled = true;
            deleteCustomerButton.Enabled = true;
        }

        private void updateCustomerIDBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            searchForUpdateCustomer();
        }

        private void updateCustomerButton_Click(object sender, EventArgs e)
        {
            if (updateCustomer == null) return;

            updateCustomer.CustomerName = updateCustomerNameBox.Text;
            updateCustomer.NumberOfSessions = int.Parse(updateCustomerSessionsBox.Text);
            updateCustomer.FavoriteWeaponID = int.Parse(updateCustomerWeaponBox.Text);
            updateCustomer.LocationID = int.Parse(updateCustomerLocationBox.Text);

            try
            {
                CustomerDB.Customers.Update(updateCustomer);
                CustomerDB.SaveChanges();

                MessageBox.Show("Успішно онолено дані клієнта", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Помилка бази даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteCustomerButton_Click(object sender, EventArgs e)
        {
            int deleteCustomerID = int.Parse(updateCustomerIDBox.Text);
            Customer deleteCustomer = CustomerDB.Customers.Find(deleteCustomerID);

            if (deleteCustomer == null) return;

            try
            {
                CustomerDB.Customers.Remove(deleteCustomer);
                CustomerDB.SaveChanges();

                updateCustomersField();
                clearUpdateBlock();
                updateCustomerIDBox.Text = "";

                deleteCustomerButton.Enabled = false;
                updateCustomerButton.Enabled = false;

                MessageBox.Show("Успішно видалено дані користувача", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Помилка бази даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        string createCustomerDescription(Customer customer)
        {
            string res = "";

            Weapon customerWeapon = WeaponDB.Weapons.Find(customer.FavoriteWeaponID);
            string weaponName = (customerWeapon == null) ? "ніяка" : customerWeapon.WeaponName;

            Location customerLocation = LocationDB.Locations.Find(customer.LocationID);
            string locationName = (customerLocation == null) ? "ніяка" : customerLocation.LocationName;

            res = $"ID Клієнта: {customer.CustomerID}, Ім'я клієнта: {customer.CustomerName}, Кількість відвідувань: {customer.NumberOfSessions}, Улюблена зброя: {weaponName}, Локація тиру: {locationName}.\n";

            return res;
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string nameSearch = searchCustomerNameBox.Text;

            List<Customer> searchedCustomers = CustomerDB.Customers.Where(c => c.CustomerName == nameSearch).Select(c => c).ToList();

            string searchResult = "Результати пошуку:\n";

            foreach (Customer customer in searchedCustomers)
            {
                searchResult += createCustomerDescription(customer);
            }

            if (searchResult == "") searchResult = "Не було знайдено жодного клієнта за ім'ям...";

            MessageBox.Show(searchResult, "Результат", MessageBoxButtons.OK);
        }

        private void updateCustomerIDBox_KeyUp(object sender, KeyEventArgs e)
        {
            searchForUpdateCustomer();
        }
    }
}

using OrderDetailsMaintenance.Models.DataLayer;
using System.Configuration;

namespace OrderDetailsMaintenance
{
    public partial class frmCustomerMaintenance : Form
    {
        private NorthwindContext _context;
        private Customer? _currentCustomer;

        public frmCustomerMaintenance()
        {
            InitializeComponent();
            _context = new NorthwindContext();
            
            // Wire up event handlers
            btnFind.Click += BtnFind_Click;
            btnSave.Click += BtnSave_Click;
            btnExit.Click += BtnExit_Click;
            
            // Initially disable Save button until a customer is found
            btnSave.Enabled = false;
        }

        // Krish Sah
        private void BtnFind_Click(object? sender, EventArgs e)
        {
            try
            {
                string customerId = txtCustomerId.Text.Trim();
                
                if (string.IsNullOrEmpty(customerId))
                {
                    MessageBox.Show("Please enter a Customer ID to search.", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Find customer by ID
                _currentCustomer = _context.Customers.Find(customerId);
                
                if (_currentCustomer != null)
                {
                    // Populate text boxes with customer data
                    txtContact.Text = _currentCustomer.ContactName ?? "";
                    txtAddress.Text = _currentCustomer.Address ?? "";
                    txtCity.Text = _currentCustomer.City ?? "";
                    txtCountry.Text = _currentCustomer.Country ?? "";
                    
                    btnSave.Enabled = true;
                }
                else
                {
                    // Clear text boxes and show message
                    ClearCustomerFields();
                    MessageBox.Show($"Customer with ID '{customerId}' was not found.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while searching for the customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Krish Sah
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_currentCustomer == null)
                {
                    MessageBox.Show("No customer is currently loaded. Please find a customer first.", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Update customer properties with text box values
                _currentCustomer.ContactName = txtContact.Text.Trim();
                _currentCustomer.Address = txtAddress.Text.Trim();
                _currentCustomer.City = txtCity.Text.Trim();
                _currentCustomer.Country = txtCountry.Text.Trim();

                // Update the entity and save changes
                _context.Customers.Update(_currentCustomer);
                _context.SaveChanges();

                MessageBox.Show("Customer information has been successfully updated.", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving the customer: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Krish Sah
        private void BtnExit_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearCustomerFields()
        {
            txtContact.Clear();
            txtAddress.Clear();
            txtCity.Clear();
            txtCountry.Clear();
            _currentCustomer = null;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
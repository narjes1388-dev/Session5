using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session5
{
    public partial class FrmPerson : Form
    {
        PersonManager personManager;
        public Person Person { get; set; }
        public FrmPerson()
        {
            InitializeComponent();
            personManager = new PersonManager();
        }

        private void FrmPerson_Load(object sender, EventArgs e)
        {
            if (Person != null)
            {
                txtFirstName.Text = Person.FirstName;
                txtLastName.Text = Person.LastName;
                txtNationalCode.Text = Person.NationalCode;

                if (Person.Gender == Genders.Man)
                    rbtnMan.Checked = true;
                else if (Person.Gender == Genders.Woman)
                    rbtnWoman.Checked = true;
                else
                    rbtnUnknown.Checked = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isEdit = false;
            if (Person == null)
            {
                Person = new Person();
            }
            else
            {
                isEdit = true;
            }
            Person.FirstName = txtFirstName.Text;
            Person.LastName = txtLastName.Text;
            Person.NationalCode = txtNationalCode.Text;


            if (rbtnMan.Checked)
                Person.Gender = Genders.Man;
            else if (rbtnWoman.Checked)
                Person.Gender = Genders.Woman;
            else
                Person.Gender = Genders.Unknown;

            if (!isEdit)
                personManager.Add(Person);

            DialogResult = DialogResult.OK;
        }

    }
}

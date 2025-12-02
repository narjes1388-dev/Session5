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
    public partial class FrmPersons : Form
    {
        PersonManager personManager = new PersonManager();
        public FrmPersons()
        {
            InitializeComponent();
        }

        private void FrmPersons_Load(object sender, EventArgs e)
        {
            FillDgv();
        }

        private void FillDgv()
        {
            dgvPersons.DataSource = personManager.GetPersons().ToList();
        }

        private void btnNewPerson_Click(object sender, EventArgs e)
        {
            var frmNewPerson = new FrmPerson()
            {
                Text = "شخص جدید"
            };

            if (frmNewPerson.ShowDialog() == DialogResult.OK)
            {
                FillDgv();
            }
        }

        private void dgvPersons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == dgvPersons.Columns[ColDelete.Name].Index)
            {
                var result = AlertHelper.Question("Are you sure to delete this person?");
                if (result == DialogResult.No)
                    return;

                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                if (person != null)
                {
                    personManager.RemovePerson(person);
                    FillDgv();
                }
            }

            else if (e.ColumnIndex == dgvPersons.Columns[ColEdit.Name].Index)
            {

                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                var frmNewPerson = new FrmPerson()
                {
                    Text = $"ویرایش {person.FullName}",
                    Person = person
                };

                if (frmNewPerson.ShowDialog() == DialogResult.OK)
                {
                    FillDgv();
                }
            }
        }
    }
}

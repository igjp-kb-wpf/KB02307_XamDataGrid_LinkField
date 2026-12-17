using KB2307_LinkFieldInXamDataGrid.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB2307_LinkFieldInXamDataGrid.Model
{
    public class SampleDataItem : ObservableObject
    {
		private int _id;

		public int ID
		{
			get { return _id; }
			set { _id = value; OnPropertyChanged(); }
		}

		private String _name;

		public String Name
		{
			get { return _name; }
			set { _name = value; OnPropertyChanged(); }
		}


		private String _link;

		public String Link
		{
			get { return _link; }
			set { _link = value; OnPropertyChanged(); }
		}

		public SampleDataItem()
		{
		}
	}
}

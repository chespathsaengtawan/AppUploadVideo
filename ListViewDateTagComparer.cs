using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUploadVideo
{
    public class ListViewDateTagComparer : IComparer
    {

        private bool ascending;

        public ListViewDateTagComparer(bool ascending = true)
        {
            this.ascending = ascending;
        }

        public int Compare(object x, object y)
        {
            ListViewItem item1 = x as ListViewItem;
            ListViewItem item2 = y as ListViewItem;

            DateTime date1 = (DateTime)item1.Tag;
            DateTime date2 = (DateTime)item2.Tag;

            return ascending ? DateTime.Compare(date1, date2) : DateTime.Compare(date2, date1);
        }

    }
}

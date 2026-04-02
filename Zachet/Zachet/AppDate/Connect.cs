using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zachet.AppDate
{
    internal class Connect
    {
        public static PopovaZachetEntities e;

        public static PopovaZachetEntities econtext
        {
            get
            {
                if (e == null)
                    e = new PopovaZachetEntities();
                return e;
            }
        }
    }
}

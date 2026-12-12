using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeDrive
{
    internal class Core
    {
        public static BikeDriveEntities DB = new BikeDriveEntities();

        public static Users CurrentUser;
    }
}

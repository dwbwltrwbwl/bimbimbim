using bimbimbim.ApplicationData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace bimbimbim.Statics
{
    public static class CurrentSession
    {
        public static users CurrentUser { get; set; }
    }
}

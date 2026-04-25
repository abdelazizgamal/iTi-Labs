using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab01
{
    internal class Track
    {
        /*------------------------------------------------------------------*/
        public int TrackId { get; set; }
        public string TrackName { get; set; }

        override public string ToString()
        {
            return $"TrackId: {TrackId}, TrackName: {TrackName}";
        }
        /*------------------------------------------------------------------*/
    }
}

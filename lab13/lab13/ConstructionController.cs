using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab13
{
    public class ConstructionController
    {
        public ConstructionEventManager events = new ConstructionEventManager();
        private int stage = 0;

        public void NextStep()
        {
            stage++;
            events.Notify(stage);
        }

        public bool HasBuildings()
        {
            foreach (var b in events.GetListeners())
                return true;

            return false;
        }

        public bool AllFinished()
        {
            bool hasBuildings = false;

            foreach (var b in events.GetListeners())
            {
                hasBuildings = true;

                if (!b.IsFinished())
                    return false;
            }

            return hasBuildings;
        }

    }
}

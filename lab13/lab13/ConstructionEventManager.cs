using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab13
{
    public class ConstructionEventManager
    {
        private List<IBuildingListener> listeners = new List<IBuildingListener>();

        public void Subscribe(IBuildingListener listener)
        {
            listeners.Add(listener);
        }

        public void Unsubscribe(IBuildingListener listener)
        {
            listeners.Remove(listener);
        }

        public void Notify(int stage)
        {
            foreach (var listener in listeners)
            {
                listener.Update(stage);
            }
        }

        public List<IBuildingListener> GetListeners()
        {
            return listeners;
        }
    }

}


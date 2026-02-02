using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab13
{
    public interface IBuildingListener
    {
        void Update(int stage);
        string GetStatus();
        bool IsFinished();
    }
}

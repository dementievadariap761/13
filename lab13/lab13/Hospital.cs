using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab13
{
    public class Hospital : IBuildingListener
    {
        private int currentStage = 0;

        public void Update(int stage)
        {
            if (currentStage < 4)
                currentStage++;
        }

        public bool IsFinished() => currentStage >= 4;
        public string GetStatus()
        {
            switch (currentStage)
            {
                case 1:
                    return "Лікарня: Фундамент";
                case 2:
                    return "Лікарня: Стіни";
                case 3:
                    return "Лікарня: Дах";
                case 4:
                    return "Лікарню збудовано ";
                default:
                    return "Очікує будівництва";
            }
        }
    }
}

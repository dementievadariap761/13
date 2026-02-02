using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab13
{
    public class House : IBuildingListener
    {
        private int currentStage = 0;

        public void Update(int stage)
        {
            if (currentStage >= 4)
                return;

            currentStage++;

        }

        public bool IsFinished()
        {
            return currentStage >= 4;
        }

        public string GetStatus()
        {
            switch (currentStage)
            {
                case 1:
                    return "Будинок: Фундамент";
                case 2:
                    return "Будинок: Стіни";
                case 3:
                    return "Будинок: Дах";
                case 4:
                    return "Будинок: Завершено ";
                default:
                    return "Очікує будівництва";
            }
        }
    }
}

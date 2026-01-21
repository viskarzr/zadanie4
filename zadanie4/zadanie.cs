using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace zadanie4
{
    internal class zadanie
    {
        public static int LastMaxRow(int[,] matr)
        {
            int lastRow = -1;
            int maxCount = 0;

            for (int i = 0; i < matr.GetLength(0); i++)
            {
                int rowMax = 0;
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    int count = 0;
                    for (int k = 0; k < matr.GetLength(1); k++)
                    {
                        if (matr[i, j] == matr[i, k])
                            count++;
                    }
                    if (count > rowMax)
                        rowMax = count;
                }


                if (rowMax > maxCount)
                {
                    maxCount = rowMax;
                    lastRow = i;
                }
                else if (rowMax == maxCount && rowMax > 1)
                {
                    lastRow = i;
                }
            }

            if (lastRow != -1)
                return lastRow+1;
            else
                return 0;
        }
    
    }
}

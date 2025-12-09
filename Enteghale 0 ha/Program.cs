using System;

namespace MovingZeros
{
    public class arrT
    {
        public static void Main(string[] args)
        {
            int[] t = { 1416, 3534, 4475, 1156, 9994, 0, 422, 5926, 2327, 7725,
                        7138, 0, 7138, 3660, 0, 5251, 4161, 7574, 4783, 0, 3906 };
            Console.WriteLine("befor sort: {" + string.Join(", ", t) + "}");
            int[] r = new int[t.Length];
            int n = 0;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] != 0)
                {
                    r[n++] = t[i];
                }
            }
            while (n < r.Length)
            {
                r[n++] = 0;
            }
            Console.WriteLine("after sort: {" + string.Join(", ", r) + "}");
        }
    }
}
using System;

namespace Demo
{

    internal static class SortingAlgorihms<T>
    {
       
        public static void BubbleSort(T[] Arr, Func<T,T, bool> sortingTypes)
        {
            if (Arr?.Length > 0 && sortingTypes is not null)
                for (int i = 0; i < Arr.Length - 1; i++)
                    for (int j = 0; j < Arr.Length - 1 - i; j++)
                        if (sortingTypes(Arr[j], Arr[j + 1]))
                            SWAP(ref Arr[j], ref Arr[j + 1]); 
        }

      
        private static void SWAP(ref T X, ref T Y)
        {
            T temp = X;
            X = Y;
            Y = temp;
        }
    }

}

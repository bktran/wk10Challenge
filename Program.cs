namespace wk10Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Question 1
            string s1 = "abcd";
            string t1 = "abcde";

            string s2 = "";
            string t2 = "y";

            AddedLetter(s1, t1);
            AddedLetter(s2, t2);

            Console.WriteLine();
            //Question2
            int[] nums1 = new int[] { 1, 2, 3, 0, 0, 0 };
            int m = 3;
            int[] nums2 = new int[] { 2, 5, 6 };
            int n = 3;
            int[] result = MergeArray(nums1, nums2, m, n);
            foreach (int i in result)
            {
                Console.Write(i + " ");

            }
        }


        //Question 1
        public static void AddedLetter(string t, string s)
        {
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (char c in t)
            {
                if (!dict.ContainsKey(c))
                {
                    dict.Add(c, 1);
                }
                else
                {
                    dict[c]++;
                }
            }

            foreach (char c in s)
            {
                if (dict.ContainsKey(c))
                {
                    dict[c]--;
                }
                else
                {
                    dict.Add(c, 1);
                }
            }

            foreach (char c in dict.Keys)
            { 
                if (dict[c] > 0)
                {
                    Console.WriteLine(c);
                }
            }
            
        }

        public static void MergeArray(int[] nums1, int[] nums2, int m, int n)
        {
            int i = m - 1; //last index with non zero for nums1
            int j = n - 1; //last index for nums2
            int k = m + n - 1; //last position of nums1

            while (j >= 0)
            {
                //compare last elements of nums1 and nums2 and place the larger of the two into unused index of nums1
                if (i >= 0 && nums1[i] > nums2[j]) 
                {
                    nums1[k] = nums1[i];
                    k--;
                    i--;
                }
                else
                {
                    nums1[k] = nums2[j];
                    k--;
                    j--;
                }

            }
        }
    }
}

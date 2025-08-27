using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;

namespace Assignment02
{
    internal class Program
    {
        #region Q1: Count numbers greater than X
        public static void CountNumbersGreaterThanQueries() {
            int n, m;
            Console.WriteLine("Enter array size : ");
            n = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the Nummber of Queries : ");
            m = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            int[] queries = new int[m];
            for (int i = 0; i < arr.Length; i++) {
                Console.WriteLine($"Enter Element {i + 1} of the array : ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < queries.Length; i++)
            {
                Console.WriteLine($"Enter the Query Number {i + 1}: ");
                queries[i] = int.Parse(Console.ReadLine());
            }
            foreach (int q in queries)
            {
                int count = arr.Count(n => n > q);
                Console.WriteLine(count);
            }
        }
        #endregion

        #region Q2: Palindrome check
        public static void CheckPalindrome(int[] arr)
        {
            bool isPalindrome = true;
            for (int i = 0; i < arr.Length / 2; i++)
            {
                if (arr[i] != arr[arr.Length - 1 - i])
                {
                    isPalindrome = false;
                    break;
                }
            }
            Console.WriteLine(isPalindrome ? "YES" : "NO");
        }
        #endregion

        #region Q3: Reverse queue using stack
        public static void ReverseQueue(Queue<int> q)
        {
            Stack<int> stack = new Stack<int>();
            while (q.Count > 0)
                stack.Push(q.Dequeue());
            while (stack.Count > 0)
                q.Enqueue(stack.Pop());
            Console.WriteLine("Reversed Queue : " + string.Join(",", q));
        }
        #endregion

        #region Q4: Balanced parentheses
        static void IsBalanced(string str)
        {
            Stack<char> stack = new Stack<char>();
            Dictionary<char, char> pairs = new Dictionary<char, char>
            {
                {')','('}, {']','['}, {'}','{'}
            };
            bool flag = false;
            foreach (char ch in str)
            {
                if (pairs.Values.Contains(ch)) stack.Push(ch);
                else if (pairs.ContainsKey(ch))
                {
                    if (stack.Count == 0 || stack.Pop() != pairs[ch])
                        flag = false;
                }
            }
            flag = (stack.Count == 0);
            Console.WriteLine(flag ? "Balanced" : "Not Balanced");
        }
        #endregion

        #region Q5: Remove duplicates from array
        public static void RemoveDuplications(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++) { }
            int[] unique = arr.Distinct().ToArray();
            Console.WriteLine("Unique: " + string.Join(",", unique));
        }
        #endregion

        #region Q6: Remove odd numbers from ArrayList
        public static void RemoveOddNumbers(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
                if ((int)list[i] % 2 != 0) list.RemoveAt(i);
            Console.WriteLine("Even numbers : " + string.Join(",", list.ToArray()));
        }
        #endregion

        #region Q8: Search in stack
        public static void SearchInStack(Stack<int> st, int target)
        {
            int checkedCount = 0;
            bool found = false;
            foreach (int item in st)
            {
                checkedCount++;
                if (item == target)
                {
                    found = true;
                    break;
                }
            }
            Console.WriteLine(found ? $"Target was found successfully and the count = {checkedCount}" : "Target was not found");
        }
        #endregion

        #region Q9: Intersection of two arrays
        public static void FindIntersect(int[] arr1, int[] arr2) {
            int[] result = new int[arr1.Length];
            int i = 0;
            foreach (int item1 in arr1) {
                foreach (int item2 in arr2)
                {
                    if (item1 == item2)
                    {
                        result[i++] = item1;
                    }
                }
            }
            RemoveDuplications(result);
        }
        #endregion

        #region Q10: Subarray sum equals target
        #endregion

        #region Q11: Reverse first K elements in queue
        public static void ReverseKelementFromQueue(Queue<int> q, int k)
        {
            Stack<int> st = new Stack<int>();
            for (int i = 0; i < k; i++) st.Push(q.Dequeue());
            while (st.Count > 0) q.Enqueue(st.Pop());
            int size = q.Count;
            for (int i = 0; i < size - k; i++) q.Enqueue(q.Dequeue());
            Console.WriteLine("Queue after reversing first K: " + string.Join(",", q));
        }
        #endregion


        static void Main(string[] args)
        {

            //CountNumbersGreaterThanQueries();

            //int[] arr = { 1, 3, 2, 3, 1 };
            //CheckPalindrome(arr);

            //Queue<int> queue = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            //ReverseQueue(queue);

            //string input = "[()]{ }";
            //IsBalanced(input);

            //int[] arr = { 1, 2, 2, 3, 4, 4, 5 };
            //RemoveDuplications(arr);

            //ArrayList list = new ArrayList { 1, 2, 3, 4, 5, 6 };
            //RemoveOddNumbers(list);

            //Stack<int> stack = new Stack<int>(new[] { 10, 20, 30, 40, 50 });
            //SearchInStack(stack, 30);

            //int[] arrA = { 1, 2, 3, 4, 4 };
            //int[] arrB = { 10, 4, 4 };
            //FindIntersect(arrA, arrB);

            //Queue<int> q = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            //ReverseKelementFromQueue(q, 3);

            #region Q7: Queue with different datatypes
            Queue<object> mixedQueue = new Queue<object>();
            mixedQueue.Enqueue(1);
            mixedQueue.Enqueue("Apple");
            mixedQueue.Enqueue(5.28);
            foreach (object item in mixedQueue) Console.WriteLine(item);
            #endregion

        }
    }
}
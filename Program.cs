using System.Collections;
using System.ComponentModel;
using System.Drawing;


namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Question1();

            //Question2();

            //Question3();

            //Question4();

            //5
            //Console.Write("Enter the size: ");
            //int[] arr = new int[int.Parse(Console.ReadLine())];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.Write($"Enter the element number {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //Question5(ref arr);

            //Q6
            //ArrayList arrayList = new ArrayList();
            //arrayList.Add(1);
            //arrayList.Add(2);
            //arrayList.Add(3);
            //arrayList.Add(4);
            //Question6(arrayList);

            //Q7
            //Question7();

            //Q8
            //Question8();

            //Q9
            //Question9();

            //Q10
            //Question10();

            //Q11
            Question11();
            


        }
        public static void Question1()
        {
            Console.WriteLine("Please input the size of the array then space then the number of queries");
            string[] input = Console.ReadLine().Split(' ');
            int[] array = new int[int.Parse(input[0])];
            Console.WriteLine("Please input the elements of the array split them with: one space ");
            string[] elements = Console.ReadLine().Split(' ');
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = int.Parse(elements[i]);
            }
            int[] queries = new int[int.Parse(input[1])];
            for (int i = 0; i < queries.Length; i++)
            {
                Console.WriteLine($"Please enter the query number{i + 1}: ");
                queries[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Output");
            for (int i = 0; i < queries.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < array.Length; j++)
                {
                    if (array[j] > queries[i])
                    {
                        count++;
                    }
                }
                Console.WriteLine(count);
            }
        }
        public static void Question2()
        {
            Console.WriteLine("Please input the size of the array: ");
            int size = int.Parse(Console.ReadLine());
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Please enter the element number {i + 1}: ");
                array[i] = int.Parse(Console.ReadLine());
            }
            int[] rev = array.Reverse().ToArray();
            bool isPalindrome = true;
            for (int i = 0; i < size; i++)
            {
                if (array[i] != rev[i])
                {
                    isPalindrome = false;
                    break;
                }
            }
            Console.WriteLine((isPalindrome ? "YES" : "NO"));
        }
        public void Question3()
        {
            Queue<int> Queue = new Queue<int>();
            Stack<int> Stack = new Stack<int>();
            Console.WriteLine("Enter the size: ");
            int size = int.Parse(Console.ReadLine());
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Please enter the element number {i + 1}: ");
                Queue.Enqueue(int.Parse(Console.ReadLine()));
            }


            for (int i = 0; i < size; i++)
            {
                Stack.Push(Queue.Dequeue());

            }
            for (int i = 0; i < size; i++)
            {
                Queue.Enqueue(Stack.Pop());
            }
            Console.WriteLine("Queue after reversed: ");
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine(Queue.Dequeue());
            }
        }
        public static void Question4()
        {
            Console.WriteLine("Enter the parentheses string: ");
            string str = Console.ReadLine();
            Stack<char> stack = new Stack<char>();
            foreach (char c in str)
            {
                if (c == '(' || c == '{' || c == '[' || c == ')' || c == '}' || c == ']')
                {
                    if (c == '(' || c == '{' || c == '[')
                    {
                        stack.Push(c);
                    }
                    else if (stack.Count > 0 && ((c == ')' && stack.Peek() == '(') || (c == '}' && stack.Peek() == '{') || (c == ']' && stack.Peek() == '[')))
                    {
                        stack.Pop();
                    }
                    else
                    {
                        stack.Push(c);
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input");
                    return;
                }

            }
            Console.WriteLine(stack.Count == 0 ? "Balanced" : "Not Balanced");
        }
        public static void Question5<T>(ref T[] arr)
        {
            List<T> List = new List<T>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (!List.Contains(arr[i]))
                {
                    List.Add(arr[i]);
                }

            }
            arr = List.ToArray();
            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
        }
        public static void Question6(ArrayList arrayList)
        {
            for (int i = 0; i < arrayList.Count; i++)
            {
                if ((int)arrayList[i] % 2 != 0)
                {
                    arrayList.RemoveAt(i);
                }
            }
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }
        }
        public static void Question7()
        {
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue("Apple");
            queue.Enqueue(5.28);
        }
        public static void Question8()
        {
            Stack<int> stack = new Stack<int>();
            Console.Write("Enter the number of integers: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter integer {i + 1}: ");
                int num = int.Parse(Console.ReadLine());
                stack.Push(num);
            }
            Console.Write("enter the target: ");
            int target = int.Parse(Console.ReadLine());
            int c = 0;
            bool found = false;
            if (stack.Any())
            {

                while (stack.Count > 0)
                {
                    c += 1;
                    if (stack.Pop() == target)
                    {
                        Console.WriteLine($"Target was found successfully and the count = {c}");
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Target was not found");
                }
            }
        }
        public static void Question9()
        {
            Console.WriteLine("Please input the size of the array then space then the number of queries");
            string[] input = Console.ReadLine().Split(' ');
            int[] array1 = new int[int.Parse(input[0])];
            Console.WriteLine("enter the elements in arr1");
            for (int i = 0; i < array1.Length; i++)
            {
                array1[i] = int.Parse(Console.ReadLine());
            }
            int[] array2 = new int[int.Parse(input[1])];
            Console.WriteLine("enter the elements in arr2");
            for (int i = 0; i < array2.Length; i++)
            {
                array2[i] = int.Parse(Console.ReadLine());
            }
            List<int> list = array2.ToList<int>();

            List<int> intersection = new List<int>();
            for (int i = 0; i < array1.Length; i++)
            {
                if (list.Contains(array1[i]))
                {
                    intersection.Add(array1[i]);
                    list.Remove(array1[i]);
                }
            }
            Console.WriteLine("Output:");
            foreach (var item in intersection)
            {
                Console.WriteLine(item);
            }
        }
        public static void Question10()
        {
            int[] arr = new int[] { 1, 2, 3, 7, 5 };
            int target = 12;

            List<int> sub = new List<int>();
            int currentSum = 0;
            int start = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                currentSum += arr[i];
                sub.Add(arr[i]);

                while (currentSum > target && sub.Count > 0)
                {
                    currentSum -= sub[0];
                    sub.RemoveAt(0);
                }

                if (currentSum == target)
                {
                    Console.WriteLine("Sub list found:");
                    Console.WriteLine(string.Join(", ", sub));
                    return;
                }
            }

            Console.WriteLine("No contiguous sub list found with the target sum.");
        }
        public static void Question11()
        {
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);
            queue.Enqueue(5);
            Console.Write("Enter the count of numbers to be reversed:  ");
            int k = int.Parse(Console.ReadLine());
            Stack<int> stack = new Stack<int>(k);
            Queue<int> remaining;
            remaining = new Queue<int>(queue.Count - k);
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }
            int QSize = queue.Count;
            for (int i = 0; i < QSize; i++)
            {
                remaining.Enqueue(queue.Dequeue());
            }
            int StackSize = stack.Count;
            for (int i = 0; i < StackSize; i++)
            {
                queue.Enqueue(stack.Pop());
            }
            int QremainingSize = remaining.Count;
            for (int i = 0; i < QremainingSize; i++)
            {
                queue.Enqueue(remaining.Dequeue());
            }
            QSize = queue.Count;
            Console.WriteLine("the queue after reverse: ");
            for (int i = 0; i < QSize; i++)
            {
                Console.WriteLine(queue.Dequeue());
            }
           
        }
    }
}

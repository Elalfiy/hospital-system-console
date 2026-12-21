using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qeue
{
    class Queue<T>
    {

        public T[] arr;
        public int rear;
        public int front ;
        public int count ;

        public  Queue (int size)
        {
            rear = -1;
            front = 0;
            count = 0;
            arr = new T[size];

        }

        public void enqu(T item)
        {
            if (rear == arr.Length - 1)
            {
                Console.WriteLine(" queue is full");
                return;
            }
            arr[++rear] = item;
            count++;
        }
        public T dequ()
        {
            if (front > rear)
            {
                Console.WriteLine(" queue is Empty");
                return default;
            }
            count--;
            return arr[front++];
        }
        public bool isemp()
        {
            return front > rear;
        }
        public void Print()
        {
            for (int i = front; i <=rear; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6._3._1
{
    public class Customer
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }

        public Customer(string name, string phoneNumber)
        {
            Name = name;
            PhoneNumber = phoneNumber;
        }

        public override string ToString() => $"{Name} ({PhoneNumber})";
    }
    public class LinkedQueue<T> : Queue<T>
    {
        public class Node
        {
            public T Data;
            public Node Next;
            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }
        private Node front;
        private Node back;
        
        public int Count { get; set; }

        public bool IsEmpty()
        {
            return front == null;
        }

        
        public void Enqueue(T item)
        {
            Node newNode = new Node(item);

            if (back == null)
            {
                front = newNode;
                back = newNode;
            }
            else
            {
                back.Next = newNode;
                back = newNode;
            }
            Count++;
        }
        
        public T Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Queue is Empty");
            }

            T dequeuedValue = front.Data;
            front = front.Next;

            if (front == null)
            {
                back = null;
            }
            Count--;
            return dequeuedValue;
        }

        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("The queue is empty.");
            return front.Data;
        }

    }
    
}

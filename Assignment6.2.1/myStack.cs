using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6._2._1
{
    public class myStack
    {
        public int[] stackArray;
        public int top;
        public myStack(int size)
        {
            stackArray = new int[size];
            top = -1;
        }

        public void Push(int value)
        {
            if (top == stackArray.Length - 1)
            {
                throw new InvalidOperationException("Stack overflow");
            }
            stackArray[++top] = value;
        }
        public int Pop()
        {
            if (top == -1)
            {
                throw new InvalidOperationException("Stack underflow");
            }
            return stackArray[top--];
        }
        public int Peek()
        {
            if (top == -1)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return stackArray[top];
        }
    }
}

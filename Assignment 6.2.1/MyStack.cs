using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._2._1
{
    public class Node<T>
    {
        public T Data { get; set; }
        public Node<T> Next { get; set; }
        public Node(T data)
        {
            Data = data;
            Next = null;
        }
    }
    public class MyStack <T>
    {

        Node <T> top; // Pointer to the top of the stack
        int size; // Size of the stack

        public MyStack()
        {
            top = null;
            size = 0;
        }

        public bool IsEmpty()
        {
            return size == 0; // If top is null, stack is empty
        }
        public void Push(T item)
        {
            Node<T> newNode = new Node<T>(item); // Convert T to int for Node
            newNode.Next = top; // Point new node to the current top
            top = newNode; 
            size++; 
        }
        public T Pop() 
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            top = top.Next; // Move top to the next node
            size--; // Decrement size
            return top.Data; // Return the data of the popped node
        }
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return top.Data; // Return the data of the top node
        }
        public void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is empty");
                return;
            }
            Console.WriteLine("Stack elements:");
            Node<T> current = top; // Start from the top
            while (current != null)
            {
                Console.WriteLine(current.Data); // Print the data of each node
                current = current.Next; // Move to the next node
            }
        }

        //private T[] data;
        //private int top;

        //public MyStack(int size)
        //{
        //    data = new T[size];
        //    top = -1; // Stack is initially empty

        //}
        //public bool IsEmpty()
        //{
        //    return this.top == -1; // If top is -1, stack is empty
        //}
        //public bool IsFull()
        //{
        //    return this.top == data.Length - 1; // If top is at the last index, stack is full
        //}
        //public void Push(T item)
        //{
        //    if (IsFull())
        //    {
        //        throw new InvalidOperationException("Stack is full");
        //    }
        //    data[++top] = item; // Increment top and add item
        //}

        //public T Pop()
        //{
        //    if (IsEmpty())
        //    {
        //        throw new InvalidOperationException("Stack is empty");
        //    }
        //    return data[top--]; // Return item and decrement top
        //}

        //public T Peek()
        //{
        //    if (IsEmpty())
        //    {
        //        throw new InvalidOperationException("Stack is empty");
        //    }
        //    return data[top]; // Return the item at the top without removing it
        //}

        //public void Display()
        //{
        //    if (IsEmpty())
        //    {
        //        Console.WriteLine("Stack is empty");
        //        return;
        //    }
        //    Console.WriteLine("Stack elements:");
        //    for (int i = top; i >= 0; i--)
        //    {
        //        Console.WriteLine(data[i]);
        //    }
        //}

    }
}

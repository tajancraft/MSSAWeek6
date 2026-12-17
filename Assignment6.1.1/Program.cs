/*
Implement a single linked list with each node representing a house. 
You may add data in it like house number, brief address, type of house ( like Ranch, Colonial) . 
each house (node) will be linked to next .Give facility to the user to search a house by 
its number and then display the details. ( Windows / Console)
*/

using System;
using System.Collections.Generic;

LinkedList<House> house = new LinkedList<House>();
house.AddLast(new House(101, "123 Main St", "Ranch"));
house.AddLast(new House(102, "456 Oak St", "Colonial"));
house.AddLast(new House(103, "789 Myway St", "Victorian"));

bool houseFound = false;
do
{
    Console.WriteLine("Enter the house number to search: eg. 101");
    int houseNumber = Convert.ToInt32(Console.ReadLine());

    House foundHouse = house.FindHouse(houseNumber);
    if (foundHouse != null)
    {
        foundHouse.DisplayHouseDetails();
        houseFound = true;
    }
    else
    {
        Console.WriteLine("House not found.");
    }
} while (!houseFound);

public class LinkedListNode<T>
{
    public T Data { get; set; }
    public LinkedListNode<T> Next { get; set; }
    
}
public class LinkedList<T> 
{
    private LinkedListNode<T> head { get; set; }
    public void AddLast(T data)
    {
        LinkedListNode<T> node = new LinkedListNode<T> { Data = data };
        if (head == null)
        {
            head = node;
            return;
        }
        
        LinkedListNode<T> current = head;
        while (current.Next != null)
        {
            current = current.Next;
        }
        current.Next = node;
        
    }
    public T FindHouse(int houseNumber)
    {
        
        LinkedListNode<T> current = head;
        while (current != null)
        {
            if (current.Data is House house && house.Number == houseNumber)
            {
                return current.Data;
            }
            current = current.Next;
        }
        return default(T);
    }

}

class House
{
    public int Number { get; }
    public string Address { get; }
    public string Type { get; }

    public House(int number, string address, string type)
    {
        Number = number;
        Address = address;
        Type = type;
    }

    public void DisplayHouseDetails()
    {
        Console.WriteLine($"House Number : {Number}");
        Console.WriteLine($"Address      : {Address}");
        Console.WriteLine($"Type         : {Type}");
    }
}

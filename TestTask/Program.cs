using System;
using System.Diagnostics;

using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TestTask
{
    abstract class ListNode
    {
        public int val;
        public abstract void Print();
        public ListNode next;
    }

    class NameNode : ListNode
    {
        public string name;
        public NameNode(int value, string Name)
        {
            val = value;
            name = Name;
        }
        public override void Print()
        {
            Console.WriteLine($"{val} - {name}");
        }
    }

    class PhoneNode : ListNode
    {
        public int phone;
        public PhoneNode(int value, int phone)
        {
            val = value;
            this.phone = phone;
        }
        public override void Print()
        {
            Console.WriteLine($"{val} - {phone}");
        }
    }

    class LastNameNode : NameNode
    {
        public string lastname;
        public LastNameNode(int value, string Name, string lastname) :base(value, Name)
        {
            val = value;

            this.name = Name;
            this.lastname = lastname;
        }
        public override void Print()
        {
            Console.WriteLine($"{val} - {name}, {lastname}");
        }
    }

    internal class Program
    {

        static void Main(string[] args)
        {
            

            ListNode node1 = new NameNode(1, "Tom");
            ListNode node2 = new PhoneNode(2, 809483280);
            ListNode node3 = new LastNameNode(3, "Bob", "Marlie");
            ListNode node4 = new NameNode(4, "Lara");
            ListNode node5 = new LastNameNode(5, "John", "Russel");

            ListNode node6 = new NameNode(6, "Tom");
            ListNode node7 = new PhoneNode(7, 809483280);
            ListNode node8 = new LastNameNode(8, "Bob", "Marlie");
            ListNode node9 = new NameNode(9, "Lara");
            ListNode node10 = new LastNameNode(10, "John", "Russel");

            node1.next = node2;
            node2.next = node3;
            node3.next = node4;
            node4.next = node5;

            node5.next = node6;
            node6.next = node7;
            node7.next = node8;
            node8.next = node9;
            node9.next = node10;

            ListNode head = node1;
            Console.WriteLine("Исходный список");
            PrintNode(node1);

            Stopwatch stopwatch = Stopwatch.StartNew();
            reorderList(node1);
            stopwatch.Stop();

            Console.WriteLine("Изменённый список");
            PrintNode(node1);


            Console.WriteLine($"Затраченное время: {stopwatch.Elapsed}");
            Console.ReadLine();
        }

        static void PrintNode(ListNode head)
        { 
            var elem = head;
            while (elem != null)
            {
                elem.Print();
                elem = elem.next;
            }
            Console.ReadLine();
        }

        static void reorderList(ListNode head)
        {
            if (head == null || head.next == null) { return; }

            ListNode predLast = null;
            ListNode elem = head;

            while (elem.next != null) 
            {
                predLast = elem;
                elem = elem.next; 
            }
            predLast.next = null;
            elem.next = head.next;
            head.next = elem;
        }
    }
}



/* ListNode[] nodes =
   {
       new AddNode(1),
       new AddNode(2),
       new AddNode(3),
       new AddNode(4)
   };

   for (int i = 0; i < nodes.Length-1; i++) { nodes[i].next = nodes[i + 1]; }

   ListNode head = nodes[0];

   for (int i = 0; i < nodes.Length+1; i++) { nodes[i].Print(); }*/
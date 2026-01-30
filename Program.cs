using System.Runtime.Versioning;
using System.Security.AccessControl;

namespace ConsoleApp64
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Printagol(CreateListagol());
        }
        public static Node<int> CreateList()
        {
            Node<int> first = new Node<int>(0);
            Node<int> last = first;
            for (int i = 1; i < 5; i++)
            {
                last.SetNext(new Node<int>(i));
                last = last.GetNext();
            }
            return first;
        }
        public static void Print(Node<int> lst)
        {
            while (lst != null)
            {
                Console.WriteLine(lst);
                lst = lst.GetNext();
            }
        }
        public static Node<int> CreateListagol()
        {
            Node<int> lst = new Node<int>(0);
            Node<int> first = lst;
            for (int i = 1; i < 5; i++)
            {
                lst.SetNext(new Node<int>(i));
                lst = lst.GetNext();
            }
            lst.SetNext(first);
            return first;
        }
        public static void Printagol(Node<int> lst)
        {
            Node <int> first = lst;
            Console.WriteLine(first.GetValue());
            lst = lst.GetNext();
            while (lst != first)
            {
                Console.WriteLine(lst);
                lst = lst.GetNext();
            }
        }
        public static void Add(Node<Item> lst,int num)
        {
            Node<Item> temp = lst;
            while(lst != null) 
            {
                if(lst.GetValue().GetKey()==num)
                    lst.GetValue().SetAmount(lst.GetValue().GetAmount() + 1); 
                lst = lst.GetNext();
            }
            lst = temp;
            while(lst != null)
            {
                if(lst.HasNext())
                {
                    if(lst.GetNext().GetValue().GetKey()<num)
                    {
                        lst = lst.GetNext();
                    }
                    lst.SetNext(new Node<Item>());
                }
            }
        }
    }
}
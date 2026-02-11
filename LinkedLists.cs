using System.Runtime.Serialization;

public class Node()
{
    Node prev;
    Node next;
    int value;
}
public class SingleLinkedList()
{
    Node head;
    Node tail;
    public int Insert(Node x, int Y)
    {
        Node temp = new Node();
        if (head == null)
            head = new Node();   
        else 
            temp = head;

        while (temp.next != null)
        {
            temp = temp.next;
        }
        temp.next = new Node();
        temp = temp.next;
        temp.value = Y;
        temp = tail;
        return temp;
    }

    public int Search_List(Node x, int key)
    {
        Node temp = new Node();
        if (head != null)
            temp = head;
        else
            head = new Node();
        
        while(temp.next != null)
        {
            if (temp.value == key)
                break;
            temp = temp.next;
        }

        return temp.value;
    }
    public void delete(Node X, int key)
    {
        Node temp = new Node();
        if (head != null)
            temp = head;
        else
            head = new Node();

        while (temp.next != null)
        {
            if (temp.value == key)
                break;
            temp = temp.next;
        }
        
        if (temp.prev != null)
            temp.prev.next = temp.next;
        if (temp.next != null)
            temp.next.prev = temp.prev;
    }

}
public class Reservation_Node()
{
    int time;
    string time_placeholder;
    reservation_node next_reservation;
    reservation_node prev_reservation;
}

public class Reservations()
{
    Node Head = new Node();
    Node Tail = new Node();

    public void Time_Sanitycheck(int time, Node x)
    {
        if (time < 0 || time > 2359)
        {
            throw new System.ArgumentOutOfRangeException("Time must be between 0000 and 2359");
        }
    }
    public void Insert_Reservation(Node x, int time)
    {
        Node temp = new Node();
        if (Head == null)
        { Head = new Node();
            temp = Head;
        }
        else
            temp = Head;

        while (temp.next != null)
        {
            if(temp.time > temp.prev.time)
               temp = temp.next;
        }
        temp.next = new Node();
        temp.value = time;
        temp.string_placeholder = time.ToString();

    }
}
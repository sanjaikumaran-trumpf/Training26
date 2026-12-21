// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------

class Program {
   public static void Main () {
      DoubleEndedQueue<int> deque = new ();
      Print ("Enqueue Rear: 10, 20");
      deque.EnqueueRear (10);
      deque.EnqueueRear (20);
      PrintQueue (deque);
      Print ("Enqueue Front: 1, 2");
      deque.EnqueueFront (1);
      deque.EnqueueFront (2);
      PrintQueue (deque);
      Print ("Enqueue Rear: 30");
      deque.EnqueueRear (30);
      Print ("Enqueue Front: 3");
      deque.EnqueueFront (3);
      PrintQueue (deque);
      Print ("Count: " + deque.Count); // Expected: 6
      Print ("Dequeue Front: " + deque.DequeueFront ()); // Expected: 3
      Print ("Dequeue Rear: " + deque.DequeueRear ());   // Expected: 30
      PrintQueue (deque);
      Print ("Count: " + deque.Count); // Expected: 4
      Print ("Dequeue Front: " + deque.DequeueFront ()); // Expected: 2
      Print ("Dequeue Rear: " + deque.DequeueRear ());  // Expected: 20
      PrintQueue (deque);
      Print ("Count: " + deque.Count); // Expected: 2
      Print ("Dequeue Front: " + deque.DequeueFront ()); // Expected: 1
      Print ("Count: " + deque.Count); // Expected: 1
      Print ("Dequeue Rear: " + deque.DequeueRear ()); // Expected: 10
      PrintQueue (deque);
      Print ("Count: " + deque.Count); // Expected: 0
   }

   static void Print (string msg) => Console.WriteLine (msg);

   static void PrintQueue<T> (DoubleEndedQueue<T> queue) {
      Console.WriteLine ("\nQueue:");
      foreach (var item in queue) Console.Write (item + " ");
      Console.WriteLine ('\n');
   }
}
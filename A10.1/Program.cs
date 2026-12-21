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
      deque.EnqueueRear (10);
      deque.EnqueueRear (20);
      deque.EnqueueFront (1);
      deque.EnqueueFront (2);
      deque.EnqueueRear (30);
      deque.EnqueueFront (3);
      Print ("Count: " + deque.Count); // Expected: 6
      Print ("Delete Front: " + deque.DequeueFront ()); // Expected: 3
      Print ("Delete Rear: " + deque.DequeueRear ());   // Expected: 30
      Print ("Count: " + deque.Count); // Expected: 4
      Print ("Delete Front: " + deque.DequeueFront ()); // Expected: 2
      Print ("Delete Rear: " + deque.DequeueRear ());  // Expected: 20
      Print ("Count: " + deque.Count); // Expected: 2
      Print ("Delete Front: " + deque.DequeueFront ()); // Expected: 1
      Print ("Count: " + deque.Count); // Expected: 1
      Print ("Delete Rear: " + deque.DequeueRear ()); // Expected: 10
      Print ("Count: " + deque.Count); // Expected: 0
      Print ("Delete Rear: " + deque.DequeueRear ()); // Expected: Queue is empty
   }

   static void Print (string msg) => Console.WriteLine (msg);
}
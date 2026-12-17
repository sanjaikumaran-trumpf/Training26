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
      deque.InsertRear (10);
      deque.InsertRear (20);
      deque.InsertFront (1);
      deque.InsertFront (2);
      deque.InsertRear (30);
      deque.InsertFront (3);
      Console.WriteLine ("Count: " + deque.Count); // Expected: 6
      Console.WriteLine ("Delete Front: " + deque.DeleteFront ()); // Expected: 3
      Console.WriteLine ("Delete Rear: " + deque.DeleteRear ());   // Expected: 30
      Console.WriteLine ("Count: " + deque.Count); // Expected: 4
      Console.WriteLine ("Delete Front: " + deque.DeleteFront ()); // Expected: 2
      Console.WriteLine ("Delete Rear: " + deque.DeleteRear ());  // Expected: 20
      Console.WriteLine ("Count: " + deque.Count); // Expected: 2
      Console.WriteLine ("Delete Front: " + deque.DeleteFront ()); // Expected: 1
      Console.WriteLine ("Count: " + deque.Count); // Expected: 1
      Console.WriteLine ("Delete Rear: " + deque.DeleteRear ()); // Expected: 10
      Console.WriteLine ("Count: " + deque.Count); // Expected: 0
      Console.WriteLine ("Delete Rear: " + deque.DeleteRear ()); // Expected: Error
   }
}
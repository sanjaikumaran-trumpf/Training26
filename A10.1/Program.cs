// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------

#region Class Program -----------------------------------------------------------------------------
class Program {
   #region Methods --------------------------------------------------
   public static void Main () {
      DoubleEndedQueue<int> queue = new ();
      Print ("Enqueue Rear: 10, 20");
      queue.EnqueueRear (10);
      queue.EnqueueRear (20);
      PrintQueue (queue);
      Print ("Enqueue Front: 1, 2");
      queue.EnqueueFront (1);
      queue.EnqueueFront (2);
      PrintQueue (queue);
      Print ("Count: " + queue.Count); // Expected: 4
      Print ("Capacity: " + queue.Capacity); // Expected: 4
      Print ("Enqueue Rear: 30");
      queue.EnqueueRear (30);
      Print ("Enqueue Front: 3");
      queue.EnqueueFront (3);
      PrintQueue (queue);
      Print ("Count: " + queue.Count); // Expected: 6
      Print ("Capacity: " + queue.Capacity); // Expected: 8
      Print ("Dequeue Front: " + queue.DequeueFront ()); // Expected: 3
      Print ("Dequeue Rear: " + queue.DequeueRear ());   // Expected: 30
      PrintQueue (queue);
      Print ("Count: " + queue.Count); // Expected: 4
      Print ("Dequeue Front: " + queue.DequeueFront ()); // Expected: 2
      Print ("Dequeue Rear: " + queue.DequeueRear ());  // Expected: 20
      PrintQueue (queue);
      Print ("Count: " + queue.Count); // Expected: 2
      Print ("Dequeue Front: " + queue.DequeueFront ()); // Expected: 1
      Print ("Count: " + queue.Count); // Expected: 1
      Print ("Dequeue Rear: " + queue.DequeueRear ()); // Expected: 10
      PrintQueue (queue);
      Print ("Count: " + queue.Count); // Expected: 0
      Print ("Capacity: " + queue.Capacity); // Expected: 8
   }
   #endregion

   #region Implementation -------------------------------------------
   // Prints the given message in the console
   static void Print (string msg = "") => Console.WriteLine (msg);

   // Enumerates and prints the queue elements in the console
   static void PrintQueue<T> (DoubleEndedQueue<T> queue) {
      Print ("\nQueue:");
      foreach (var item in queue) Console.Write (item + " ");
      Print ("\n");
   }
   #endregion
}
#endregion
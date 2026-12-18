// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Custom Queue
// Implement a Custom Queue for all types
// ------------------------------------------------------------------------------------------------
using static System.Console;

// Test queue initialization
WriteLine ("Initializing Queue with: 10 20 30 40");
TQueue<int> queue = new (10, 20, 30, 40);
queue.Display ();
// Test Dequeue
WriteLine ("Dequeued: " + queue.Dequeue ());
WriteLine ("Dequeued: " + queue.Dequeue ());
queue.Display ();
WriteLine ("Enqueued: 50");
queue.Enqueue (50);
WriteLine ("Enqueued: 60");
queue.Enqueue (60);
queue.Display ();
WriteLine ("Dequeued: " + queue.Dequeue ());
WriteLine ("Dequeued: " + queue.Dequeue ());
queue.Display ();
WriteLine ("Enqueued: 70");
queue.Enqueue (70);
WriteLine ("Enqueued: 80");
queue.Enqueue (80);
queue.Display ();
WriteLine ("Enqueued: 90");
queue.Enqueue (90);
queue.Display ();
// Drain the queue
WriteLine ("\nDequeuing all items:");
while (!queue.IsEmpty)
   WriteLine ("Dequeued: " + queue.Dequeue ());
queue.Display ();
// Test dequeue on an empty queue
try {
   queue.Dequeue ();
} catch (InvalidOperationException ex) {
   WriteLine ("Exception: " + ex.Message);
}

#region class TQueue ------------------------------------------------------------------------------
class TQueue<T> {
   #region Constructor ----------------------------------------------
   public TQueue (params T[] data) {
      foreach (T item in data) Enqueue (item);
   }
   #endregion

   #region Properties -----------------------------------------------
   public bool IsEmpty => mCount == 0;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds an item to the queue and doubles the queue if full</summary>
   public void Enqueue (T a) {
      if (mCount == mQueue.Length) Resize ();
      mQueue[mTail] = a;
      mTail = (mTail + 1) % mQueue.Length;
      mCount++;
   }

   /// <summary>Removes and returns the item at the head of the queue</summary>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("Queue is empty.");
      T item = mQueue[mHead];
      mQueue[mHead] = default!;
      mHead = (mHead + 1) % mQueue.Length;
      mCount--;
      return item;
   }

   /// <summary>Displays queue elements in FIFO order</summary>
   public void Display () {
      Write ("\nPhysical Array: ");
      for (int i = 0; i < mQueue.Length; i++)
         if (!EqualityComparer<T>.Default.Equals (mQueue[i], default!))
            Write (mQueue[i] + " ");
      Write ("\nLogical Queue: ");
      for (int i = 0; i < mCount; i++)
         Write (mQueue[(mHead + i) % mQueue.Length] + " ");
      WriteLine ("\n");
   }
   #endregion

   #region Implementation -------------------------------------------
   // Doubles the queue capacity and rearranges elements
   void Resize () {
      T[] newQueue = new T[mQueue.Length * 2];
      for (int i = 0; i < mCount; i++)
         newQueue[i] = mQueue[(mHead + i) % mQueue.Length];
      mQueue = newQueue;
      mHead = 0;
      mTail = mCount;
   }
   #endregion

   #region Private Data ---------------------------------------------
   T[] mQueue = new T[4];
   int mHead, mTail, mCount;
   #endregion
}
#endregion
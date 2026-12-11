// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------

class Program {
   public static void Main (String[] args) {
      Deque<int> deque = new (3);
      deque.InsertRear (10);
      deque.InsertRear (20);
      deque.InsertFront (1);
      deque.InsertFront (2);
      deque.Display ();
      deque.InsertRear (30);
      deque.InsertFront (3);
      deque.Display ();
      Console.WriteLine ("Count: " + deque.Count);
      Console.WriteLine ("Front: " + deque.DeleteFront ());
      Console.WriteLine ("Rear: " + deque.DeleteRear ());
      deque.Display ();
   }
}

class Deque<T> {
   #region Constructor ---------------------------------------------------
   public Deque (int capacity = 4) {
      if (capacity <= 0)
         throw new ArgumentException ("Capacity must be greater than zero.");
      mArr = new T[capacity];
   }
   #endregion

   #region Public Methods ------------------------------------------------
   /// <summary>Inserts an element at the front of the deque.</summary>
   public void InsertFront (T value) {
      if (mSize == mArr.Length) Resize ();
      if (IsEmpty)
         mFront = mRear = 0;
      else
         mFront = (mFront - 1 + mArr.Length) % mArr.Length;
      mArr[mFront] = value;
      mSize++;
   }

   /// <summary>Inserts an element at the rear of the deque.</summary>
   public void InsertRear (T value) {
      if (mSize == mArr.Length) Resize ();
      if (IsEmpty)
         mFront = mRear = 0;
      else
         mRear = (mRear + 1) % mArr.Length;
      mArr[mRear] = value;
      mSize++;
   }

   /// <summary>Deletes and returns the front element.</summary>
   public T DeleteFront () {
      if (IsEmpty)
         throw new InvalidOperationException ("Deque is empty.");
      T value = mArr[mFront];
      if (mSize == 1)
         mFront = mRear = -1;
      else
         mFront = (mFront + 1) % mArr.Length;
      mSize--;
      return value;
   }

   /// <summary>Deletes and returns the rear element.</summary>
   public T DeleteRear () {
      if (IsEmpty)
         throw new InvalidOperationException ("Deque is empty.");
      T value = mArr[mRear];
      if (mSize == 1)
         mFront = mRear = -1;
      else
         mRear = (mRear - 1 + mArr.Length) % mArr.Length;
      mSize--;
      return value;
   }

   /// <summary>Displays all elements from front to rear.</summary>
   public void Display () {
      if (IsEmpty) {
         Console.WriteLine ("Deque is empty.");
         return;
      }
      Console.Write ("Deque: ");
      for (int i = 0; i < mSize; i++)
         Console.Write (mArr[(mFront + i) % mArr.Length] + " ");
      Console.WriteLine ();
   }
   #endregion

   #region Private Methods -----------------------------------------------
   /// <summary>Doubles the capacity when the deque becomes full.</summary>
   void Resize () {
      int newCapacity = mArr.Length * 2;
      T[] newArr = new T[newCapacity];
      for (int i = 0; i < mSize; i++)
         newArr[i] = mArr[(mFront + i) % mArr.Length];
      mArr = newArr;
      mFront = 0;
      mRear = mSize - 1;
   }
   #endregion

   #region Public Properties ---------------------------------------------
   public int Count => mSize;
   public bool IsEmpty => mSize == 0;
   #endregion

   #region Private Fields ------------------------------------------------
   T[] mArr;
   int mFront = -1;
   int mRear = -1;
   int mSize = 0;
   #endregion
}
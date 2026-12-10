// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------

Deque<int> deque = new (3);
deque.InsertRear (10);
deque.InsertRear (20);
deque.InsertFront (5);
deque.InsertFront (6);
deque.Display ();
deque.InsertRear (30);
deque.Display ();
Console.WriteLine ("Count: " + deque.Count);
Console.WriteLine ("Capacity: " + deque.Capacity);
Console.WriteLine ("Front: " + deque.DeleteFront ());
Console.WriteLine ("Rear: " + deque.DeleteRear ());
deque.Display ();

public class Deque<T> {
   #region Constructor
   public Deque (int capacity = 4) {
      if (capacity <= 0)
         throw new ArgumentException ("Capacity must be greater than zero.");
      mArr = new T[capacity];
   }
   #endregion

   #region Private Methods
   /// <summary>Doubles the capacity when the deque becomes full.</summary>
   private void Resize () {
      int newCapacity = mArr.Length * 2;
      T[] newArr = new T[newCapacity];
      for (int i = 0; i < mSize; i++)
         newArr[i] = mArr[(mFront + i) % mArr.Length];
      mArr = newArr;
      mFront = 0;
      mRear = mSize - 1;
   }
   #endregion


   #region Public Methods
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


   #region Public Properties
   public int Count => mSize;
   public int Capacity => mArr.Length;
   public bool IsEmpty => mSize == 0;
   #endregion

   #region Private Fields
   private T[] mArr;
   private int mFront = -1;
   private int mRear = -1;
   private int mSize = 0;
   #endregion
}
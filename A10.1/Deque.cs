// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Deque.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------

class Deque<T> {
   #region Implementation ------------------------------------------------
   /// <summary>Inserts an element at the front of the deque.</summary>
   public void InsertFront (T value) {
      Resize ();
      if (IsEmpty) mFront = mRear = 0;
      else mFront = (mFront - 1 + mData.Length) % mData.Length;
      mData[mFront] = value;
      mSize++;
   }

   /// <summary>Inserts an element at the rear of the deque.</summary>
   public void InsertRear (T value) {
      Resize ();
      if (IsEmpty) mFront = mRear = 0;
      else mRear = (mRear + 1) % mData.Length;
      mData[mRear] = value;
      mSize++;
   }

   /// <summary>Deletes and returns the front element.</summary>
   public T DeleteFront () {
      Error ();
      T value = mData[mFront];
      if (mSize == 1) mFront = mRear = -1;
      else mFront = (mFront + 1) % mData.Length;
      mSize--;
      return value;
   }

   /// <summary>Deletes and returns the rear element.</summary>
   public T DeleteRear () {
      Error ();
      T value = mData[mRear];
      if (mSize == 1) mFront = mRear = -1;
      else mRear = (mRear - 1 + mData.Length) % mData.Length;
      mSize--;
      return value;
   }

   /// <summary>Doubles the capacity when the deque becomes full.</summary>
   void Resize () {
      if (mSize < mData.Length) return;
      int newCapacity = mData.Length * 2;
      T[] tmp = new T[newCapacity];
      for (int i = 0; i < mSize; i++)
         tmp[i] = mData[(mFront + i) % mData.Length];
      mData = tmp;
      mFront = 0;
      mRear = mSize - 1;
   }

   /// <summary>Throws error if the queue is empty.</summary>
   void Error () {
      if (IsEmpty) throw new InvalidOperationException ("Queue is empty.");
   }
   #endregion

   #region Properties ----------------------------------------------------
   public int Count => mSize;
   public bool IsEmpty => mSize == 0;
   #endregion

   #region Private Data --------------------------------------------------
   T[] mData = new T[4];
   int mSize = 0, mFront = -1, mRear = -1;
   #endregion
}
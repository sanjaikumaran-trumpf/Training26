// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// DoubleEndedQueue.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------

#region Class -------------------------------------------------------------------------------------
class DoubleEndedQueue<T> {
   #region Constructor ----------------------------------------------
   public DoubleEndedQueue () {
      mData = new T[4];
      mSize = 0;
      mFront = -1;
      mRear = -1;
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Deletes and returns the front element</summary>
   public T DeleteFront () => Delete (EDirection.Front);

   /// <summary>Deletes and returns the rear element</summary>
   public T DeleteRear () => Delete (EDirection.Rear);

   /// <summary>Inserts an element at the front of the deque</summary>
   public void InsertFront (T value) => Insert (value, EDirection.Front);

   /// <summary>Inserts an element at the rear of the deque</summary>
   public void InsertRear (T value) => Insert (value, EDirection.Rear);
   #endregion

   #region Implementation -------------------------------------------
   // Deletes and returns an element from the specified end
   T Delete (EDirection direction) {
      Error ();
      int index = direction == EDirection.Front ? mFront : mRear;
      T value = mData[index];
      if (mSize == 1) mFront = mRear = -1;
      else if (direction == EDirection.Front) mFront = (mFront + 1) % mData.Length;
      else mRear = (mRear - 1 + mData.Length) % mData.Length;
      mSize--;
      return value;
   }

   // Throws error if the queue is empty
   void Error () {
      if (IsEmpty) throw new InvalidOperationException ("Queue is empty.");
   }

   // Inserts an element at the specified end of the deque
   void Insert (T value, EDirection direction) {
      Resize ();
      if (IsEmpty) mFront = mRear = 0;
      else if (direction == EDirection.Front) mFront = (mFront - 1 + mData.Length) % mData.Length;
      else mRear = (mRear + 1) % mData.Length;
      mData[direction == EDirection.Front ? mFront : mRear] = value;
      mSize++;
   }

   // Doubles the capacity when the deque becomes full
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
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Gets the total number of elements in the queue</summary>
   public int Count => mSize;

   /// <summary>Gets a value indicating whether the queue is empty</summary>
   public bool IsEmpty => mSize == 0;
   #endregion

   #region Private Data ---------------------------------------------
   int mSize, mFront, mRear;
   T[] mData;
   #endregion

   #region Enum -----------------------------------------------------
   enum EDirection { Front, Rear };
   #endregion
}
#endregion
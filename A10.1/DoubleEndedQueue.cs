// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// DoubleEndedQueue.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------

#region Class DoubleEndedQueue --------------------------------------------------------------------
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
   /// <summary>Removes and returns the front element or an message if the queue is empty</summary>
   public object DequeueFront () => Dequeue (EDirection.Front);

   /// <summary>Removes and returns the rear element or an message if the queue is empty</summary>
   public object DequeueRear () => Dequeue (EDirection.Rear);

   /// <summary>Inserts an element at the front of the queue</summary>
   public void EnqueueFront (T value) => Enqueue (value, EDirection.Front);

   /// <summary>Inserts the element at the rear of the queue</summary>
   public void EnqueueRear (T value) => Enqueue (value, EDirection.Rear);
   #endregion

   #region Implementation -------------------------------------------
   // Removes and returns an element from the specified end, or an error message if the queue is empty
   object Dequeue (EDirection dir) {
      if (IsEmpty) return "Queue is empty.";
      var isFront = dir == EDirection.Front;
      T value = mData[isFront ? mFront : mRear];
      if (mSize == 1) mFront = mRear = -1;
      else if (isFront) mFront = (mFront + 1) % mData.Length;
      else mRear = (mRear - 1 + mData.Length) % mData.Length;
      mSize--;
      return value!;
   }

   // Inserts an element at the specified end of the queue
   void Enqueue (T value, EDirection dir) {
      Resize ();
      var isFront = dir == EDirection.Front;
      if (IsEmpty) mFront = mRear = 0;
      else if (isFront) mFront = (mFront - 1 + mData.Length) % mData.Length;
      else mRear = (mRear + 1) % mData.Length;
      mData[isFront ? mFront : mRear] = value;
      mSize++;
   }

   // Doubles the capacity when the data is full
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
   /// <summary>Returns the total number of elements in the queue</summary>
   public int Count => mSize;

   /// <summary>Returns true if the queue is empty</summary>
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
// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// DoubleEndedQueue.cs
// Double-ended Queue
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------
using System.Collections;

#region Class DoubleEndedQueue --------------------------------------------------------------------
class DoubleEndedQueue<T> : IEnumerable<T> {
   #region Constructor ----------------------------------------------
   public DoubleEndedQueue () {
      mData = new T[4];
      mCount = 0;
      mFront = -1;
      mRear = -1;
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Removes and returns the element at front of the queue</summary>
   public T DequeueFront () => Dequeue (EDirection.Front);

   /// <summary>Removes and returns the element at rear of the queue</summary>
   public T DequeueRear () => Dequeue (EDirection.Rear);

   /// <summary>Inserts the element at the front of the queue</summary>
   public void EnqueueFront (T value) => Enqueue (value, EDirection.Front);

   /// <summary>Inserts the element at the rear of the queue</summary>
   public void EnqueueRear (T value) => Enqueue (value, EDirection.Rear);
   #endregion

   #region Implementation -------------------------------------------
   // Removes and returns the element at the specified end of the queue
   T Dequeue (EDirection dir) {
      var isFront = dir == EDirection.Front;
      T value = mData[isFront ? mFront : mRear];
      mData[isFront ? mFront : mRear] = default!;
      if (mCount == 1) mFront = mRear = -1;
      else if (isFront) mFront = (mFront + 1) % Capacity;
      else mRear = (mRear - 1 + Capacity) % Capacity;
      mCount--;
      return value!;
   }

   // Inserts the element at the specified end of the queue
   void Enqueue (T value, EDirection dir) {
      Resize ();
      var isFront = dir == EDirection.Front;
      if (IsEmpty) mFront = mRear = 0;
      else if (isFront) mFront = (mFront - 1 + Capacity) % Capacity;
      else mRear = (mRear + 1) % Capacity;
      mData[isFront ? mFront : mRear] = value;
      mCount++;
   }

   // Doubles the capacity when the data is full
   void Resize () {
      if (mCount < Capacity) return;
      T[] tmp = new T[Capacity * 2];
      for (int i = 0; i < mCount; i++)
         tmp[i] = mData[(mFront + i) % Capacity];
      (mData, mFront, mRear) = (tmp, 0, mCount - 1);
   }
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Returns the total capacity the queue data array</summary>
   public int Capacity => mData.Length;

   /// <summary>Returns the total number of elements in the queue</summary>
   public int Count => mCount;

   /// <summary>Returns true if the queue is empty</summary>
   public bool IsEmpty => mCount == 0;
   #endregion

   #region Private Data ---------------------------------------------
   int mFront, mRear, mCount;
   T[] mData;
   #endregion

   #region Enum -----------------------------------------------------
   enum EDirection { Front, Rear };
   #endregion

   #region Interface Implementation ---------------------------------
   /// <summary>Returns the enumerator that iterates through the queue elements</summary>
   public IEnumerator<T> GetEnumerator () => ((IEnumerable<T>)mData).GetEnumerator ();

   // Implements non-generic IEnumerable enumeration
   IEnumerator IEnumerable.GetEnumerator () => GetEnumerator ();
   #endregion
}
#endregion
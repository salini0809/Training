// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// PriorityQueue.cs
// Custom implementation of a priority queue
// ------------------------------------------------------------------------------------------------
namespace PriorityQueue;

#region class PriorityQueue -----------------------------------------------------------------------
/// <summary>A generic priority queue implemented using a min-heap</summary>
public class PriorityQueue<T> where T : IComparable<T> {
   #region Properties -----------------------------------------------
   /// <summary>Number of elements currently in the queue</summary>
   public int Count => mItems.Count;

   /// <summary>True if the queue has no elements</summary>
   public bool IsEmpty => mItems.Count == 0;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Removes all elements from the queue</summary>
   public void Clear () => mItems.Clear ();

   /// <summary>Removes and returns the smallest value</summary>
   /// <exception cref="InvalidOperationException">If the queue is empty</exception>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("The priority queue is empty.");
      T top = mItems[0];
      T item = mItems[^1];
      mItems.RemoveAt (mItems.Count - 1);
      if (!IsEmpty) {
         int index = 0;
         int count = mItems.Count;
         int child = 2 * index + 1;
         bool settled = false;
         while (!settled && child < count) {
            if (child + 1 < count && mItems[child + 1].CompareTo (mItems[child]) < 0) child++;
            if (mItems[child].CompareTo (item) < 0) {
               mItems[index] = mItems[child];
               index = child;
               child = 2 * index + 1;
            } else settled = true;
         }
         mItems[index] = item;
      }
      return top;
   }

   /// <summary>Adds a value to the queue</summary>
   public void Enqueue (T value) {
      mItems.Add (value);
      T item = value;
      int index = mItems.Count - 1;
      int parent = (index - 1) / 2;
      while (index > 0 && mItems[parent].CompareTo (item) > 0) {
         mItems[index] = mItems[parent];
         index = parent;
         parent = (index - 1) / 2;
      }
      mItems[index] = item;
   }
   #endregion

   #region Private data ---------------------------------------------
   readonly List<T> mItems = [];   // Stores the heap elements in level order
   #endregion
}
#endregion
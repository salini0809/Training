// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// PriorityQueueTests.cs
// MSTest tests for custom implementation of priority queue
// ------------------------------------------------------------------------------------------------
using PriorityQueue;

#region class PriorityQueueTests ------------------------------------------------------------------
[TestClass]
public sealed class PriorityQueueTests {
   #region Tests ----------------------------------------------------
   /// <summary>Tests dequeue behaviour when the queue is empty</summary>
   [TestMethod]
   public void TestEmptyDequeue () {
      Assert.IsTrue (mQueue.IsEmpty);
      Assert.AreEqual (0, mQueue.Count);
      mQueue.Enqueue (10);
      bool thrown = false;
      for (int i = 0; i < 2; i++) {
         try { mQueue.Dequeue (); } catch (InvalidOperationException) { thrown = true; }
      }
      Assert.IsTrue (thrown);
      mQueue.Enqueue (45);
      Assert.IsFalse (mQueue.IsEmpty);
      Assert.AreEqual (1, mQueue.Count);
      Assert.AreEqual (45, mQueue.Dequeue ());
      Assert.IsTrue (mQueue.IsEmpty);
   }

   /// <summary>Tests that randomly enqueued elements are dequeued in sorted order</summary>
   [TestMethod]
   public void TestRandom () {
      Random random = new ();
      List<int> nums = [];
      for (int i = 0; i < 100; i++) {
         int n = random.Next (-100, 100);
         mQueue.Enqueue (n);
         nums.Add (n);
      }
      Assert.AreEqual (nums.Count, mQueue.Count);
      nums.Sort ();
      for (int i = 0; i < nums.Count; i++) {
         Assert.AreEqual (nums.Count - i, mQueue.Count);
         Assert.AreEqual (nums[i], mQueue.Dequeue ());
      }
      Assert.IsTrue (mQueue.IsEmpty);
   }

   /// <summary>Tests enqueue and dequeue operations performed in an alternating order</summary>
   [TestMethod]
   public void TestInterleavedOperations () {
      mQueue.Enqueue (10);
      mQueue.Enqueue (2);
      Assert.AreEqual (2, mQueue.Dequeue ());
      mQueue.Enqueue (-1);
      mQueue.Enqueue (-3);
      mQueue.Enqueue (0);
      Assert.AreEqual (-3, mQueue.Dequeue ());
      Assert.AreEqual (-1, mQueue.Dequeue ());
      Assert.AreEqual (0, mQueue.Dequeue ());
      Assert.AreEqual (10, mQueue.Dequeue ());
      Assert.AreEqual (0, mQueue.Count);
      Assert.IsTrue (mQueue.IsEmpty);
   }

   /// <summary>Tests edge cases including sorted inputs, duplicates, negative values and clearing the queue</summary>
   [TestMethod]
   public void TestEdgeCases () {
      int[][] inputs = [
         [1, 2, 3, 4, 5],
         [5, 4, 3, 2, 1],
         [7, 7, 7, 3, 3, 7],
         [0, -5, int.MaxValue, int.MinValue, -1]
      ];
      foreach (int[] input in inputs) {
         foreach (int n in input) mQueue.Enqueue (n);
         foreach (int n in input.Order ()) Assert.AreEqual (n, mQueue.Dequeue ());
         Assert.IsTrue (mQueue.IsEmpty);
      }
      for (int i = 0; i < 10; i++) mQueue.Enqueue (i);
      mQueue.Clear ();
      Assert.IsTrue (mQueue.IsEmpty);
      Assert.AreEqual (0, mQueue.Count);
   }
   #endregion

   #region Private data ---------------------------------------------
   PriorityQueue<int> mQueue = new ();
   #endregion
}
#endregion
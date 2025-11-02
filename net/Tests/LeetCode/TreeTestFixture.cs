using System.Collections.Generic;
using Models.Resource.LeetCode;
using Models.Structures.Tree;
using NUnit.Framework;

namespace Tests
{
	[TestFixture]
	[Parallelizable(ParallelScope.All)]
	public class TreeTestFixture
	{
		private static IEnumerable<TestCaseData> AddInput100()
		{
			// Test case 1: [1,2,3] and [1,2,3] => true
			yield return new TestCaseData(
				new int?[] { 1, 2, 3 },
				new int?[] { 1, 2, 3 },
				true
			);

			// Test case 2: [1,2] and [1,null,2] => false
			yield return new TestCaseData(
				new int?[] { 1, 2 },
				new int?[] { 1, null, 2 },
				false
			);

			// Test case 3: [1,2,1] and [1,1,2] => false
			yield return new TestCaseData(
				new int?[] { 1, 2, 1 },
				new int?[] { 1, 1, 2 },
				false
			);

			// Test case 4: both null trees => true
			yield return new TestCaseData(
				new int?[] { },
				new int?[] { },
				true
			);
		}

		[Test, TestCaseSource(nameof(AddInput100))]
		public void P100TestEquality(int?[] p, int?[] q, bool expected)
		{
			BinaryTreeNode<int> pTree = p.Length > 0 ? new BinaryTreeNode<int>(p) : null;
			BinaryTreeNode<int> qTree = q.Length > 0 ? new BinaryTreeNode<int>(q) : null;
			bool result = P100.IsSameTree(pTree, qTree);
			Assert.AreEqual(expected, result);
		}
	}
}

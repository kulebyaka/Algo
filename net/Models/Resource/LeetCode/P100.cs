using Models.Attributes;
using Models.Structures.Tree;

namespace Models.Resource.LeetCode
{
	/// <summary>
	/// https://leetcode.com/problems/same-tree/ (Easy) [BinaryTree, Tree]
	/// Given the roots of two binary trees p and q, write a function to check if they are the same or not.
	/// Two binary trees are considered the same if they are structurally identical, and the nodes have the same value.
	/// </summary>
	[Tag(new[] { Tags.BinaryTree, Tags.Tree })]
	public class P100
	{
		public static string Run()
		{
			// Test case 1: [1,2,3] and [1,2,3] => true
			var p1 = new BinaryTreeNode<int>(new int?[] { 1, 2, 3 });
			var q1 = new BinaryTreeNode<int>(new int?[] { 1, 2, 3 });
			bool result1 = IsSameTree(p1, q1);

			// Test case 2: [1,2] and [1,null,2] => false
			var p2 = new BinaryTreeNode<int>(new int?[] { 1, 2 });
			var q2 = new BinaryTreeNode<int>(new int?[] { 1, null, 2 });
			bool result2 = IsSameTree(p2, q2);

			// Test case 3: [1,2,1] and [1,1,2] => false
			var p3 = new BinaryTreeNode<int>(new int?[] { 1, 2, 1 });
			var q3 = new BinaryTreeNode<int>(new int?[] { 1, 1, 2 });
			bool result3 = IsSameTree(p3, q3);

			return $"Test 1: {result1}, Test 2: {result2}, Test 3: {result3}";
		}

		public static bool IsSameTree(BinaryTreeNode<int> p, BinaryTreeNode<int> q)
		{
			// Both null - same
			if (p == null && q == null)
				return true;

			// One null, one not - different
			if (p == null || q == null)
				return false;

			// Both non-null - check value and recurse
			if (p.Value != q.Value)
				return false;

			return IsSameTree(p.Left, q.Left) && IsSameTree(p.Right, q.Right);
		}
	}
}

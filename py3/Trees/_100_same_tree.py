"""
LeetCode Problem 100: Same Tree (Easy)
https://leetcode.com/problems/same-tree/

Given the roots of two binary trees p and q, write a function to check if they are the same or not.
Two binary trees are considered the same if they are structurally identical, and the nodes have the same value.

Time Complexity: O(min(n, m)) where n and m are the number of nodes in the two trees
Space Complexity: O(min(h1, h2)) where h1 and h2 are the heights of the two trees (recursion stack)
"""
from typing import Optional


class TreeNode:
    """Definition for a binary tree node."""
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


class Solution:
    def isSameTree(self, p: Optional[TreeNode], q: Optional[TreeNode]) -> bool:
        """
        Check if two binary trees are identical.

        Args:
            p: Root of the first binary tree
            q: Root of the second binary tree

        Returns:
            True if the trees are identical, False otherwise
        """
        # Both trees are empty
        if not p and not q:
            return True

        # One tree is empty, the other is not
        if not p or not q:
            return False

        # Check if current nodes have the same value
        # and recursively check left and right subtrees
        return (p.val == q.val and
                self.isSameTree(p.left, q.left) and
                self.isSameTree(p.right, q.right))


def test_same_tree():
    """Test cases for the Same Tree problem."""
    solution = Solution()

    # Test case 1: [1,2,3] and [1,2,3] => True
    p1 = TreeNode(1, TreeNode(2), TreeNode(3))
    q1 = TreeNode(1, TreeNode(2), TreeNode(3))
    assert solution.isSameTree(p1, q1) == True, "Test case 1 failed"
    print("Test case 1 passed: [1,2,3] == [1,2,3]")

    # Test case 2: [1,2] and [1,null,2] => False
    p2 = TreeNode(1, TreeNode(2), None)
    q2 = TreeNode(1, None, TreeNode(2))
    assert solution.isSameTree(p2, q2) == False, "Test case 2 failed"
    print("Test case 2 passed: [1,2] != [1,null,2]")

    # Test case 3: [1,2,1] and [1,1,2] => False
    p3 = TreeNode(1, TreeNode(2), TreeNode(1))
    q3 = TreeNode(1, TreeNode(1), TreeNode(2))
    assert solution.isSameTree(p3, q3) == False, "Test case 3 failed"
    print("Test case 3 passed: [1,2,1] != [1,1,2]")

    # Test case 4: Both trees are None => True
    assert solution.isSameTree(None, None) == True, "Test case 4 failed"
    print("Test case 4 passed: null == null")

    # Test case 5: One tree is None => False
    p5 = TreeNode(1)
    assert solution.isSameTree(p5, None) == False, "Test case 5 failed"
    print("Test case 5 passed: [1] != null")

    print("\nAll test cases passed!")


if __name__ == "__main__":
    test_same_tree()

/*
Given an integer array nums, return an array answer such that answer[i] is equal 
to the product of all the elements of nums except nums[i].

The product of any prefix or suffix of nums is guaranteed to fit in a 32-bit integer.

You must write an algorithm that runs in O(n) time and without using the division operation.

Example 1:

Input: nums = [1,2,3,4]

Output: [24,12,8,6]

Example 2:

Input: nums = [-1,1,0,-3,3]

Output: [0,0,9,0,0]
*/

using System.Reflection;

int[] nums1 = { 1, 2, 3, 4 };
int[] nums2 = { -1, 1, 0, -3, 3 };


int[] result = ProductExceptSelf(nums1);
Console.WriteLine("nums = [" + string.Join(",", nums1) + "] -> [" + string.Join(",", result) + "]");
int[] result2 = ProductExceptSelf(nums2);
Console.WriteLine("nums = [" + string.Join(",", nums2) + "] -> [" + string.Join(",", result2) + "]");

int[] ProductExceptSelf(int[] nums)
{
    
    int[] answer = new int[nums.Length];

    int left = 1;
    for (int i = 0; i < nums.Length ; i++)
    {
        answer[i] = left;   // answer[0] = 1 , answer[1] = 1, answer[2] = 2, answer[3] = 6
        left *= nums[i];    // left = nums[0] = 1 , left = 1 * nums[1] = 2, left = 2 * nuum[2] = 6, left = 6 * nums[3] = 24
    }

    int right = 1;
    for (int i = nums.Length - 1; i >= 0; i--)
    {
        answer[i] *= right; // answer[3] = 6, answer[2] = 8, answer[1] = 12, answer[0] = 24
        right *= nums[i];   // right = 4, right =  12, right = 24, right = 24
    }

    return answer;

}
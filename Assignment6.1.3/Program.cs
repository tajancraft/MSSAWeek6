/*
Given an integer array nums, move all 0's to the end of it while maintaining 
the relative order of the non-zero elements.
Note that you must do this in-place without making a copy of the array.

Example 1:

Input: nums = [0,1,0,3,12]
Output: [1,3,12,0,0]
Example 2:

Input: nums = [0]
Output: [0]
*/

int[] nums = { 0, 1, 0, 3, 12 };

MoveZeroToEnd(nums);

foreach (var num in nums)
{
    Console.Write(num + " ");
}

void MoveZeroToEnd(int[] numsArr)
{
    int index = 0;
    for (int i = 0; i < numsArr.Length; i++)
    {
        if (numsArr[i] != 0)
        {
            int temp = numsArr[index];
            numsArr[index] = numsArr[i];
            numsArr[i] = temp;

            index++;
        }
    }
    
}


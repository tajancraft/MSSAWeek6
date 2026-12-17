/*You are given an n x n 2D matrix representing an image, rotate the image by 90 degrees (clockwise).

You have to rotate the image in-place, which means you have to modify the input 2D matrix directly. DO NOT allocate another 2D matrix and do the rotation.

Example 1:

Input: matrix = [[1,2,3], 
                 [4,5,6],
                 [7,8,9]]

Output: [[7,4,1],[8,5,2],[9,6,3]]

Example 2:

Input: matrix = [[5,1,9,11],[2,4,8,10],[13,3,6,7],[15,14,12,16]]

Output: [[15,13,2,5],[14,3,4,1],[12,6,8,9],[16,7,10,11]]
*/

int[][] myMatrix1 = new int[][]
{
    new int[] { 1, 2, 3 },              
    new int[] { 4, 5, 6,},              
    new int[] { 7, 8, 9 }               
};

int[][] myMatrix2 = new int[][]
{
    new int[] { 5, 1, 9, 11 },      //  00  01  02  03
    new int[] { 2, 4, 8, 10 },      //  10  11  12  13
    new int[] { 13, 3, 6, 7 },      //  20  21  22  23
    new int[] { 15, 14, 12, 16 }    //  30  31  32  33
};

Console.WriteLine($"Input: Matrix {PrintMatrix(myMatrix1)}");
Console.WriteLine($"Input: Matrix {PrintMatrix(myMatrix2)}");

RotateMatrix(myMatrix1);
RotateMatrix(myMatrix2);

Console.WriteLine($"First matrix rotation: {PrintMatrix(myMatrix1)}");
Console.WriteLine($"Second matrix rotation: {PrintMatrix(myMatrix2)}");

string PrintMatrix(int[][] matrix) =>
    "[" + string.Join(",", matrix.Select(row => $"[{string.Join(",", row)}]")) + "]";

void RotateMatrix(int[][] matrix)
{
    int n = matrix.Length;

    // Transpose (swap across the main diagonal)
    for (int i = 0; i < n; i++)                          // 00 01 02       00 10 20                       
    {                                                    // 10 11 12       01 11 21
        for (int j = i + 1; j < n; j++)                  // 20 21 22       02 12 22
        {                                        
            int temp = matrix[i][j];             
            matrix[i][j] = matrix[j][i];
            matrix[j][i] = temp;
        }
    }

    // Step 2: Reverse each row using two pointers
    for (int i = 0; i < n; i++)                             
    {
        int left = 0;
        int right = n - 1;

        while (left < right)
        {
            int temp = matrix[i][left];
            matrix[i][left] = matrix[i][right];
            matrix[i][right] = temp;

            left++;
            right--;
        }
    }

}
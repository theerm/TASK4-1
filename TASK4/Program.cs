int[][] mat = {
	new int[] {11, 2, 4},
	new int[] {4, 5, 6},
	new int[] {10, 8, -12}
};

Console.WriteLine(DiagonalDifference(mat));  
int DiagonalDifference(int[][] matrix)
{
	int n = matrix.Length;
	int primary = 0, secondary = 0;

	for (int i = 0; i < n; i++)
	{
		primary += matrix[i][i];
		secondary += matrix[i][n - 1 - i];
	}

	return Math.Abs(primary - secondary);
}

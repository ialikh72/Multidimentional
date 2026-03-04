📘 Matrix Addition Program (C#)
📌 Description

This C# program:

Takes input for two 3×3 matrices

Displays both matrices

Calculates their sum

Prints the resulting matrix

Matrix addition means:

𝐶
[
𝑖
,
𝑗
]
=
𝐴
[
𝑖
,
𝑗
]
+
𝐵
[
𝑖
,
𝑗
]
C[i,j]=A[i,j]+B[i,j]

Each element of Matrix 1 is added to the corresponding element of Matrix 2.

🧠 How the Program Works
1️⃣ Declaration of Arrays
int[,] arr1 = new int[3,3];   // First matrix
int[,] arr2 = new int[3,3];   // Second matrix
int[,] arr3 = new int[3,3];   // Result matrix
2️⃣ Taking Input

The program uses nested for loops to input values for both matrices:

arr1[i,j] = int.Parse(Console.ReadLine());
3️⃣ Displaying Matrices

Each matrix is printed using nested loops and:

Console.Write(arr[i,j] + " ");
4️⃣ Adding the Matrices
arr3[i, j] = arr1[i, j] + arr2[i, j];

The result is stored in arr3 and printed immediately.

🖥️ Sample Input

Matrix 1:

1
2
3
4
5
6
7
8
9

Matrix 2:

9
8
7
6
5
4
3
2
1
🖥️ Sample Output
Matrix 1 is:
1 2 3
4 5 6
7 8 9

Matrix 2 is:
9 8 7
6 5 4
3 2 1

addition is:
10 10 10
10 10 10
10 10 10
📂 Concepts Used

2D Arrays

Nested for loops

GetLength() method

Matrix Addition Logic

User Input with int.Parse()

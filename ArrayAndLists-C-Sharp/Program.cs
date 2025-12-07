// See https://aka.ms/new-console-template for more information

Console.WriteLine("---------------------------------------------------");
Console.WriteLine("----------------- Arrays -----------------");
int[] numbers;
numbers = new int [10];

string[] names = {"John ", "David", "Sarah", "1", "Brad"};
Console.WriteLine($"names[1] is => {names[1]}");
Console.WriteLine($"Array names has {names.Length} items");
Console.WriteLine($"The last item in names is=> {names[names.Length - 1]}");
Console.WriteLine($"The last item in names is=> {names[^1]}");
names[^1] = "Gary";
Console.WriteLine($"The last item in names is=> {names[^1]}");


string[] fruits = new string[4] {"Cherry", "Banana", "Melon", "Blueberry"};

float[] scores = new float[] {35.4F, 12.3F, 16.7F};
Array.Sort(scores);
Console.WriteLine($"first score is => {scores[0]}\tlast score: {scores[^1]}");
Console.WriteLine($"Maximum score is => {scores.Max()}");
Console.WriteLine($"Minimum score is => {scores.Min()}");
Console.WriteLine($"Sum of scores is => {scores.Sum()}");

var colors = new string[] {"Red", "Green", "Blue"};
Array.Sort(colors);
Console.WriteLine($"first color is => {colors[0]}\tlast color: {colors[^1]}");
Console.WriteLine($"Maximum color is => {colors.Max()}");
Console.WriteLine($"Minimum color is => {colors.Min()}");


var productName = new string[8];


Console.WriteLine("---------------------------------------------------");
Console.WriteLine("----------------- 2D Arrays -----------------");
// int[,] matrix;
int[,] matrix = { 
  {5, 6, 2}, 
  {8, 3, 10},
  {7, 15, 30}
};
Console.WriteLine($"Length of matrix is: {matrix.Length}");
Console.WriteLine($"Number of rows for matrix is: {matrix.GetLength(0)}");
Console.WriteLine($"Number of columns for matrix is: {matrix.GetLength(1)}");
Console.WriteLine($"matrix[1,2]=> {matrix[1,2]}");
matrix[1,2] = 20;
Console.WriteLine($"matrix[1,2] after change=> {matrix[1, 2]}");
// Console.WriteLine($"matrix[1,2] after change=> {matrix[6]}");//error

// double[,,] threeDimArray;

Console.WriteLine("---------------------------------------------------");
Console.WriteLine("----------------- Lists In C# -----------------");
List<string> colors2 = new List<string>();
var names2 = new List<string>();
var numbers2 = new List<int>();
numbers2.Add(45);

colors2.Add("Red");
colors2.Add("Blue");
colors2.Add("Green");
colors2.Add("Yellow");

Console.WriteLine($"The first item in colors2 is {colors2[0]}");
Console.WriteLine($"The last item in colors2 is {colors2[colors2.Count - 1]}");
Console.WriteLine($"The last item in colors2 is {colors2[^1]}");

// colors2[0] = "Pink";
// Console.WriteLine($"The first item in colors2 is {colors2[0]}");
colors2.Remove("Red");
Console.WriteLine($"The first item in colors2 is {colors2[0]}");

colors2.RemoveAt(colors2.Count - 1);
Console.WriteLine($"The last item in colors2 after removing is {colors2[^1]}");

Console.WriteLine($"The count items in colors2 before clear is {colors2.Count}");
colors2.Clear();
Console.WriteLine($"The count items in colors2 after clear is {colors2.Count}");


Console.WriteLine("---------------------------------------------------");

var scores2 = new List<float>(2)
{
  1.0f,
  3.5f,
  8.4F,
  12.3F
};
Console.WriteLine($"The count of the items in scores is: {scores2.Count}");
Console.WriteLine($"The capacity of scores is: {scores2.Capacity}");
scores2.Add(12.5f);
scores2.Add(13.5F);
scores2.Add(15.5F);
Console.WriteLine($"The count of the items in scores after adding items is: {scores2.Count}");
Console.WriteLine($"The capacity of scores after adding items is: {scores2.Capacity}");
Console.WriteLine($"The index of 13.5 in scores is: {scores2.IndexOf(13.5F)}");
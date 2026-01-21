// task1
// var numbers = new List<int>() { 1, 2, 3, 2, 5, 2 };
// var a = numbers.LastIndexOf(2);
// System.Console.WriteLine(a);
// task2
//  var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
// var numbersB = new List<int>() { 2, 3, 5 };
//  bool a= numbersB.All(x=>numbersA.Contains(x));
//  System.Console.WriteLine(a);
// task3
//  var letters = new List<string>() { "A", "B", "C", "D" };
//  letters.Sort();
//  letters.Reverse();
//  foreach (var item in letters)
//  {
//      System.Console.WriteLine(item);
//  }
//  task5
//  var values = new List<int>() { 10, 20, 30, 40, 50 };
//   List <int> subject=values.GetRange(1,3);
  
//   foreach (var item in subject)
//   {
//     System.Console.WriteLine(item);
//   }
//   task6
//  var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };
//  mixedNumbers.Sort();
//  foreach (var item in mixedNumbers)
//  {
//  System.Console.WriteLine(item);    
//  }
//  mixedNumbers.Reverse();
//  foreach (var item1 in mixedNumbers)
//  {
//      System.Console.WriteLine(item1);
//  }

//  var clearList = new List<int>() { 1, 2, 3 };
// task4
// System.Console.WriteLine(clearList.Count()==0);
// clearList.Clear();
// System.Console.WriteLine(clearList.Count()==0);
// task7
//  System.Console.WriteLine(clearList.Count());
//  clearList.Clear();
//  System.Console.WriteLine(clearList.Count());
// task8
//  var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };
//  var j= minMaxList.Min();
//  var b= minMaxList.Max();
//  System.Console.WriteLine(j+"       "+b);
// task9
//  var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };
//  conditionList.RemoveAll(x=>x%2==0);
//  foreach (var item in conditionList)
//  {
//  System.Console.WriteLine(item);
//  }
// task10
// var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };
//         Random rng = new Random();

//         for (int i=shuffleList.Count - 1; i > 0; i--)
//         {
//             int j = rng.Next(i + 1);
//             int temp = shuffleList[i];
//             shuffleList[i] = shuffleList[j];
//             shuffleList[j] = temp;
//     }
//     foreach (var item in shuffleList)
//     {
        
//     System.Console.WriteLine(item);
//     }

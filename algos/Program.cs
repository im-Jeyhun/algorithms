// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using algos;
using static System.Runtime.InteropServices.JavaScript.JSType;

var wordPatternResult = WordPattern("he", "unit");

var sresult = squares(3, 9);

var re1sult = appendAndDelete("hackerhappy", "hackerrank", 9);

var saseeae = findDigits(124);

var saeqer = getPowerOfTwo(new List<int>() { });

var rerer = permutationEquation(new List<int>() { 5, 2, 1, 3, 4 });

TestYield();

var sas = GenerateSiganture("/artemis/api/resource/v1/person/personCode/personInfo");

var circularArrayRotatione = circularArrayRotation(new List<int> { 3, 4, 5 }, 2, new List<int> { 1, 2 });
var savePerson = saveThePrisoner(n: 7, m: 19, s: 2);
var rev = ReverseInt(123456);


extraLongFactorials(25);

var minimalOperationsResult = minimalOperations(new List<string>() { "aaabc", "abbbcc", "bccc", "bd" });

var hourglassSuem = hourglassSum(new List<List<int>>()
{
    new List<int>(){1,1,1,0,0,0 },
    new List<int>(){0,1,0,0,0,0 },
    new List<int>(){1,1,1,0,0,0 },
    new List<int>(){0,0,2,4,4,0 },
    new List<int>(){0,0,0,2,0,0 },
    new List<int>(){0,0,1,2,4,0 }
});

var angr = angryProfessor(3, new List<int>() { -1, -3, 4, 2 });

var up = utopianTree(4);

var saeqe = superReducedString("baab");
var s = pickingNumbers(new List<int>() { 1, 2, 2, 3, 1, 2 });
var keyboards = new int[] { 3, 1 };
var de = new int[] { 5, 2, 8 };
var sa = getMoneySpent(keyboards, de, 10);
var vCount = countingValleys(12, "DDUUDDUDUUUD");



Console.WriteLine("Hello, World!");

var se = pageCount(5, 4);

var sockCount = sockMerchant(9, new List<int>() { 10, 20, 20, 10, 10, 30, 50, 10, 20 });

bonAppetit(new List<int>() { 3, 10, 2, 9 }, 1, 12);

var sum = sumGivenIntWithoutArray(12345);


var r = reverseIntWihtoutStringOrArray(17869);


var date = dayOfProgrammer(1918
);

var n = 6;

var k = 3;

var ar = new List<int>() { 1, 3, 2, 6, 1, 2 };

var divisiblePairsCount = divisibleSumPairs(n, k, ar);


var a = new List<int>() { 2, 4 };
var b = new List<int>() { 16, 32, 96 };

var seae = new List<int>() { 1, 2, 1, 3, 2 };

var d = 3;
var m = 2;

var birthdayCount = birthday(seae, d, m);

var totalX = getTotalX(a, b);

var cw = breakingRecords(new List<int>() { 0, 9, 3, 10, 2, 20 });

foreach (var item in cw)
{
    Console.WriteLine(item);
}



static List<int> breakingRecords(List<int> scores)
{
    List<int> result = new List<int>();
    int firstMinDeyer = 0;
    int maxDeyer = 0;
    int minDeyer = 0;

    int maxCount = 0;
    int minCount = 0;
    foreach (int score in scores)
    {
        if (maxDeyer == 0 && minDeyer == 0 && firstMinDeyer == 0)
        {
            maxDeyer = score; minDeyer = score;
        }

        if (minDeyer == 0) { firstMinDeyer = 1; }

        if (score > maxDeyer)
        {
            maxDeyer = score;
            maxCount += 1;
        }
        if (score < minDeyer && firstMinDeyer != 1)
        {
            minDeyer = score;
            minCount += 1;
        }

    }
    result.Add(maxCount);
    result.Add(minCount);

    return result;
}



static int getTotalX(List<int> a, List<int> b)
{
    int count = 0;
    int startCount = a[0];
    int endCount = b[0];
    int checkCount = a.Count;
    int checkBCount = b.Count;
    for (int i = startCount; i <= endCount; i++)
    {

        for (int j = 0; j < a.Count; j++)
        {
            if (i % a[j] == 0)
            {
                checkCount--;
            }

        }

        if (checkCount == 0)
        {
            for (int r = 0; r < b.Count; r++)
            {
                if (b[r] % i == 0)
                {
                    checkBCount--;
                }
            }
            if (checkBCount == 0)
            {
                count++;
            }
            checkBCount = b.Count;
        }
        checkCount = a.Count;

    }

    return count;
}

static int birthday(List<int> s, int d, int m)
{
    int count = 0;

    for (int i = 0; i <= s.Count - m; i++)
    {
        int sum = 0;

        for (int j = i; j < i + m; j++)
        {
            sum += s[j];
        }

        if (sum == d)
        {
            count++;
        }
    }

    return count;
}
static int divisibleSumPairs(int n, int k, List<int> ar)
{
    int count = 0;
    for (int i = 0; i < ar.Count - 1; i++)
    {
        for (int f = i + 1; f < ar.Count; f++)
        {
            int d = ar[i] + ar[f];

            if (d % k == 0)
            {
                count++;
            }
        }
    }

    return count;
}

static int migratoryBirds(List<int> arr)
{
    return arr
    .GroupBy(x => x)
    .OrderByDescending(g => g.Count())
    .ThenBy(g => g.Key)
    .First().Key;

}

static string dayOfProgrammer(int year)
{
    string date = "";
    Dictionary<string, int> MonthAndDates = new Dictionary<string, int>()
    {
        { "January", 31 },
        {"February", 28 },
        { "March", 31 },
        { "April", 30 },
        { "May", 31 },
        { "June", 30 },
        { "July", 31 },
        { "August", 31 },
        { "September", 30 },
        { "October", 31 },
        { "November", 30 },
        { "December", 31 }
    };

    if (year < 1918)
    {
        if (year % 4 == 0)
        {
            MonthAndDates["February"] = 29;
        }

    }
    if (year < 2700)
    {
        if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
        {
            MonthAndDates["February"] = 29;
        }
        if (year == 1918) MonthAndDates["February"] = MonthAndDates["February"] - 13;
    }


    int count = 0;
    int month = 0;

    foreach (var item in MonthAndDates)
    {
        if ((count + item.Value) <= 256)
        {
            count += item.Value;
            month += 1;
        }
    }

    if (count < 256)
    {
        string mon = (month + 1) <= 9 ? "0" + (month + 1).ToString() : (month + 1).ToString();
        date = $"{256 - count}.{mon}.{year}";
    }

    return date;
}


static int reverseIntWihtoutStringOrArray(int num)
{
    int reverse = 0;

    while (num > 0)
    {
        reverse = reverse * 10 + num % 10;
        num /= 10;
    }
    return reverse;
}

static int sumGivenIntWithoutArray(int num)
{
    int sum = 0;

    while (num > 0)
    {
        sum += num % 10;
        num /= 10;
    }
    return sum;
}

static void bonAppetit(List<int> bill, int k, int b)
{
    int total = 0;

    for (int i = 0; i < bill.Count; i++)
    {
        if (i != k) total += bill[i];
    }


    if (total % 2 == 0 && total / 2 == b)
    {
        Console.WriteLine("Bon Appetit");
    }
    else if (total / 2 != b) Console.WriteLine(b - (total / 2));
}

static int sockMerchant(int n, List<int> ar)
{
    Dictionary<int, int> sockCount = new Dictionary<int, int>();

    for (int i = 0; i < ar.Count - 1; i++)
    {
        if (sockCount.Count == 0 || !sockCount.Any(x => x.Key == i))
        {
            for (int f = i + 1; f < ar.Count; f++)
            {
                if (sockCount.Count == 0 || !sockCount.Any(x => x.Key == f))
                {
                    if (ar[i] == ar[f])
                    {
                        sockCount.Add(i, ar[i]);
                        sockCount.Add(f, ar[f]);
                        break;
                    }
                }
            }
        }
    }
    return sockCount.Count / 2;
}

static int pageCount(int n, int p)
{
    int fromFront = p / 2;
    int fromBack = n / 2 - p / 2;
    return Math.Min(fromFront, fromBack);
}

static int countingValleys(int steps, string path)
{
    int seaLevel = 0;
    int valleys = 0;

    foreach (char step in path)
    {
        if (step == 'U')
        {
            seaLevel++;
            if (seaLevel == 0)
            {
                valleys++;
            }
        }
        else if (step == 'D')
        {
            seaLevel--;
        }
    }

    return valleys;
}

static int getMoneySpent(int[] keyboards, int[] drives, int b)
{
    //3,5,8
    //1,7,3
    //11
    int flag = 0;

    for (int i = 0; i < keyboards.Count(); i++)
    {
        for (int f = 0; f < drives.Count(); f++)
        {
            var sum = keyboards[i] + drives[f];
            if (sum > flag && b > sum)
            {
                flag = keyboards[i] + drives[f];
            }
        }
    }
    return flag;
}

static string catAndMouse(int x, int y, int z)
{
    int distA = Math.Abs(x - z);
    int distB = Math.Abs(y - z);

    if (distA < distB)
        return "Cat A";
    else if (distB < distA)
        return "Cat B";
    else
        return "Mouse C";
}

static int pickingNumbers(List<int> a)
{
    List<List<int>> e = new List<List<int>>();
    int temp = 0;
    for (int i = 0; i < a.Count(); i++)
    {

        for (int z = i; z < a.Count(); z++)
        {

            if (a[i] < a[z])
            {
                temp = a[i];
                a[i] = a[z];
                a[z] = temp;

            }

        }
    }

    for (int i = 0; i < a.Count; i++)
    {
        for (int z = i + 1; z < a.Count; z++)
        {
            int n = a[i];
            int m = a[z];
            if (n - m <= 1)
            {
                if (e.FirstOrDefault(ei => ei[0] == n) != null && a[i] != (i > 0 ? a[i - 1] : 0))
                {
                    e.FirstOrDefault(ei => ei[0] == n).Add(m);

                }
                else
                {
                    e.Add(new List<int>() { n, m });
                }
            }
        }
    }
    return e.Max(e => e.Count());
}

//persomansi cox yeyen hell
static string superReducedString(string s)
{
    foreach (var item in s)
    {
        var pair = item.ToString() + item.ToString();
        if (s.Contains(pair))
        {
            s = s.Replace(pair, "");
        }
    }


    for (int i = 0; i < s.Length; i++)
    {
        for (int f = i + 1; f < s.Length; f++)
        {
            if (s[i] == s[f])
            {
                s = s.Remove(i, 1);
                s = s.Remove(f - 1, 1);
                break;
            }
        }
    }

    return s == "" ? "Empty String" : s;
}

static string superReducedString2(string s)
{
    var stack = new Stack<char>();
    //aerabccddda
    foreach (var item in s)
    {
        if (stack.Count > 0 && stack.Peek() == item)
        {
            stack.Pop();
        }
        else
        {
            stack.Push(item);
        }
    }
    if (stack.Count == 0)
        return "Empty String";

    return new string(stack.Reverse().ToArray());
}


static void WaterMalon()
{

    int n = Convert.ToInt32(Console.ReadLine().Trim());

    if (n % 2 == 0 && n > 2)
    {
        Console.WriteLine("YES");
    }
    else
    {
        Console.WriteLine("NO");
    }

}

static int formingMagicSquare(List<List<int>> s)
{

    return 0;

}

static int designerPdfViewer(List<int> h, string word)
{
    List<int> charHeights = word.Select(c => h[c - 'a']).ToList();

    return charHeights.Max() * word.Length;
}

int UtopianTree(int n)
{
    if (n == 0) return 1;

    if (n % 2 == 1)
        return 2 * UtopianTree(n - 1);
    else            // cüt dövr → yay
        return UtopianTree(n - 1) + 1;
}

static int utopianTree(int n)
{

    int result = 1;
    for (int i = 0; i <= n; i++)
    {

        if (i % 2 != 0 && i != 0)
        {
            result = result * 2;
        }
        if ((i % 2) == 0 && i != 0)
        {
            result++;
        }
    }
    return result;
}


static string angryProfessor(int k, List<int> a)
{
    return (a.Count(a => a <= 0) >= k) ? "NO" : "TES";
}

static int hourglassSum(List<List<int>> arr)
{
    int firstStep = 0;
    int firstStep2 = 1;
    List<int> sums = new List<int>();
    List<int> temp = new List<int>();
    List<int> temp2 = new List<int>();
    List<int> temp3 = new List<int>();
    for (int i = 0; i < arr.Count - 2; i++)
    {
        while (firstStep <= 3)
        {
            temp.AddRange(arr[i].Skip(firstStep).Take(3).ToList());
            temp2.AddRange(arr[i + 1].Skip(firstStep2).Take(1).ToList());
            temp3.AddRange(arr[i + 2].Skip(firstStep).Take(3).ToList());
            firstStep++;
            firstStep2++;

            sums.Add(temp.Sum() + temp2.Sum() + temp3.Sum());
            temp.Clear();
            temp2.Clear();
            temp3.Clear();
            if (firstStep == 3) break;
        }
        firstStep = 0;
        firstStep2 = 1;
    }

    return sums.Max();
}


static int hourglassSum2(List<List<int>> arr)
{

    int maxSum = int.MinValue;


    for (int i = 0; i <= arr.Count - 3; i++)
    {
        for (int j = 0; j <= arr[i].Count - 3; j++)
        {
            int sum = arr[i][j] + arr[i][j + 1] + arr[i][j + 2]
                + arr[i + 1][j + 1]
                + arr[i + 2][j] + arr[i + 2][j + 1] + arr[i + 2][j + 2];
            if (sum > maxSum)
            {
                maxSum = sum;
            }
        }
    }

    return maxSum;
}


static List<int> minimalOperations(List<string> words)
{
    var result = new List<int>();
    var count = 0;
    foreach (var word in words)
    {
        for (int i = 0; i < word.Length - 1; i++)
        {

            if (word[i] == word[i + 1])
            {
                count++;
            }

        }
        result.Add(count);
        count = 0;
    }

    var resulte = words
           .Select(word => word.Zip(word.Skip(1), (a, b) => a == b ? 1 : 0).Sum())
           .ToList();

    return result;

}


static void extraLongFactorials(int n)
{
    CustomBigInteger result = new CustomBigInteger(1);

    for (int i = 2; i <= n; i++)
    {
        result = CustomBigInteger.Multiply(result, new CustomBigInteger(i));
    }

    Console.WriteLine(result.ToString());
}
//void Counter()
//{
//    static int Count = 0;

//    Counter () {
//        Count++;
//    }
//}

//var c1 = new Counter();
//var c2 = new Counter();

//Console.WriteLine(Counter.Count); 


static int ReverseInt(int x)
{
    var rev = 0;
    var n = x;

    while (n > 0)
    {
        var digit = n % 10;
        rev = rev * 10 + digit;
        n = n / 10;
    }

    return rev;
}
static int beautifulDays(int i, int j, int k)
{
    int count = 0;

    for (int r = i; r <= j; r++)
    {
        if ((r - ReverseInt(r)) % k == 0)
        {
            count++;
        }
    }
    return count;
}


static int saveThePrisoner(int n, int m, int s)
{
    var se = (s - 1 + m - 1);
    var ser2 = se % n;
    int result = ser2 + 1;
    return result;
}

static List<int> circularArrayRotation(List<int> a, int k, List<int> queries)
{
    List<int> result = new List<int>();

    int n = a.Count;
    k = k % n;

    foreach (int q in queries)
    {
        var ne = (q - k + n);
        int oldIndex = ne % n;
        result.Add(a[oldIndex]);
    }

    return result;
}


string GenerateSiganture(string api)
{
    var defaultPlain = "POST\n*/*\napplication/json";
    var key = $"x-ca-key:21762595";
    var plain = defaultPlain + "\n" + key + "\n" + api;
    using (HMACSHA256 hmacSha256 = new HMACSHA256(Encoding.UTF8.GetBytes("6yzt42KNUZTaMp0kh2Z8")))
    {
        byte[] hash = hmacSha256.ComputeHash(Encoding.UTF8.GetBytes(plain));

        return Convert.ToBase64String(hash);
    }
}
static IEnumerable<int> GetNumbers()
{
    yield return 1;
    yield return 2;
    yield return 3;
}
static IEnumerable<int> GetNumbers2()
{
    yield return 1;
    yield return 2;
    yield return 3;
}
void TestYield()
{
    foreach (var num in GetNumbers())
    {
        Console.WriteLine(num);
    }
}


static List<int> permutationEquation(List<int> p)
{
    var result = new List<int>();
    for (int i = 1; i <= p.Count; i++)
    {
        for (int j = 0; j < p.Count; j++)
        {
            var s = p[j];
            var d = p[s - 1];
            if (i == d)
            {
                result.Add(j + 1);
            }

        }
    }

    return result;
}

static List<int> getPowerOfTwo(List<int> p)
{
    var result = new List<int>();
    foreach (var item in p)
    {
        if (item > 0 && (item & (item - 1)) == 0)
        {
            result.Add(1);
        }
        else
        {
            result.Add(0);
        }
    }
    return result;
}

static int jumpingOnClouds(int[] c, int k)
{
    int n = c.Length;
    int energy = 100;
    int index = 0;

    do
    {
        index = (index + k) % n;

        energy--;

        if (c[index] == 1)
        {
            energy -= 2;
        }

    } while (index != 0);

    return energy;

}

static int findDigits(int n)
{
    var baseN = n;
    var count = 0;

    while (n > 0)
    {
        var nn = n % 10;

        if (nn != 0 && baseN % nn == 0)
        {
            count++;
        }

        n /= 10;
    }

    return count;
}

static string appendAndDelete(string s, string t, int k)
{

    int commonLength = 0;

    for (int i = 0; i < Math.Min(s.Length, t.Length); i++)
    {
        if (s[i] == t[i])
            commonLength++;
        else
            break;
    }

    int minOperations = (s.Length - commonLength) + (t.Length - commonLength);

    if (k >= s.Length + t.Length || (k >= minOperations && (k - minOperations) % 2 == 0))
        return "Yes";
    else
        return "No";
}

static int squares(int a, int b)
{
    int counter = 0;

    for (int i = a; i <= b; i++)
    {
        if (IsPerfectSquare(i))
        {
            counter++;
        }
    }

    return counter;
}

static bool IsPerfectSquare(int n)
{
    if (n < 0)
        return false;
    if (n == 0 || n == 1)
        return true;

    int left = 1, right = n / 2;

    while (left <= right)
    {
        long mid = left + (right - left) / 2;
        long square = mid * mid;

        if (square == n)
            return true;
        else if (square < n)
            left = (int)(mid + 1);
        else
            right = (int)(mid - 1);
    }

    return false;
}

static bool WordPattern(string pattern, string s)
{
    if(pattern.Length == 1 && s.Length == 1)
    {
        return true;
    }
  
    if (pattern.Equals(s) || (!s.Contains(" ") && pattern.Length>1))
    {
        return false;
    }

    var a = new Dictionary<char, string>();

    int start = 0;

    var count = 0;

    for (int i = 0; i < pattern.Length; i++)
    {
        var c = pattern[i];
        for (int f = start; f < s.Length; f++)
        {
            char e = s[f];

            if (e == ' ' || (s[s.Length - 1] != ' ' && f == s.Length - 1))
            {
                if ((s[s.Length - 1] != ' ' && f == s.Length - 1))
                {
                    f = f + 1;
                }
                var target = s.Substring(start, (f - start));
                if (!a.ContainsKey(c) && !a.ContainsValue(target))
                {
                    a.Add(c, target);
                }
                else if (a.ContainsKey(c) && a[c] != target)
                {
                    return false;
                }
                else if (!a.ContainsKey(c) && a.ContainsValue(target))
                {
                    return false;
                }
                else
                {
                    var value = a[c];
                    if (value != target)
                    {
                        return false;
                    }

                }
                start = f + 1;
                count++;


                break;

            }
        }


        if (count > pattern.Length)
        {
            return false;
        }
    }

    if ((s.Length - (start - 1)) != 0)
    {
        return false;
    }
    return true;
}

using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;

public class Solution
{
    public bool IsIsomorphic(string s, string t)
    {
        return true;

    }

    static void Main(string[] arg)
    {
        Solution s = new Solution();

        string s1 = "egg";
        string t1 = "add";
        Console.WriteLine("True -> " + s.IsIsomorphic(s1, t1));

        string s2 = "foo";
        string t2 = "bar";
        Console.WriteLine("False -> " + s.IsIsomorphic(s2, t2));

        string s3 = "paper";
        string t3 = "title";
        Console.WriteLine("True -> " + s.IsIsomorphic(s3, t3));
    }
}
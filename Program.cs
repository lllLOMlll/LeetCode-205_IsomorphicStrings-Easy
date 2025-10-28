using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;

public class Solution
{
    public bool IsIsomorphic(string s, string t)
    {
        Dictionary<char, char> isomorphic = new Dictionary<char, char>();

        for (int i = 0; i < s.Length; i++)
        {
            if (!isomorphic.ContainsKey(s[i]))
            {
                if (isomorphic.ContainsValue(t[i])) return false;
                isomorphic.Add(s[i], t[i]);
            }
            else
            {
                if (isomorphic[s[i]] != t[i]) return false;
            }

        }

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

        string s4 = "badc";
        string t4 = "baba";
        Console.WriteLine("False -> " + s.IsIsomorphic(s4, t4));


    }
}
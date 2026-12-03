public class Solution
{
    public List<List<string>> GroupAnagrams(string[] strs)
    {
        var groups = new Dictionary<string, List<string>>();

        foreach (string word in strs)
        {
            var count = new int[26];

            foreach (char c in word)
            {
                count[c - 'a']++;
            }

            // Turn the letter counts into a usable dictionary key.
            string key = string.Join(",", count);

            if (!groups.ContainsKey(key))
            {
                groups[key] = new List<string>();
            }

            groups[key].Add(word);
        }

        return groups.Values.ToList();
    }
}
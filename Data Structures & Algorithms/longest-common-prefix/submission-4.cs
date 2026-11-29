public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string first = strs[0];
        int length = first.Length;

        for (int i = 1; i < strs.Length; i++) {
            string current = strs[i];
            length = Math.Min(length, current.Length);

            int j = 0;

            while (j < length && first[j] == current[j]) {
                j++;
            }

            length = j;

            if (length == 0) {
                return "";
            }
        }

        return first.Substring(0, length);
    }
}
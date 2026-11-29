public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        ReadOnlySpan<char> prefix = strs[0].AsSpan();

        for (int i = 1; i < strs.Length; i++) {
            int length = prefix.CommonPrefixLength(
                strs[i].AsSpan()
            );

            prefix = prefix.Slice(0, length);

            if (prefix.IsEmpty) {
                return "";
            }
        }

        return prefix.ToString();
    }
}
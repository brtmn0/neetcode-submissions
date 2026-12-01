public class Solution {
    public int MajorityElement(int[] nums) {
        Dictionary<int, int> counter = new(nums.Length);

        foreach (int num in nums) {
            counter.TryGetValue(num, out int value);
            counter[num] = value + 1;

            if (value + 1 > nums.Length / 2) {
                return num;
            }
        }

        throw new InvalidOperationException();
    }
}
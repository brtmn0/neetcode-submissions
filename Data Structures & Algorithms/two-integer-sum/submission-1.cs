public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> reverse = new(nums.Length);
        for(int i = 0; i < nums.Length; i++) {
            int current = nums[i];
            if (reverse.TryGetValue(target - current, out int index)) {
                return  new[] {index, i};
            }
            reverse[current] = i;
        }
        throw new InvalidOperationException();
    }
}

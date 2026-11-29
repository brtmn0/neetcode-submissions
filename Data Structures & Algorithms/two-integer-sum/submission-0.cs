public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> sol = new Dictionary<int, int>(nums.Length);
        int[] ans = new int[2];
        for(int i = 0; i < nums.Length; i++) {
            if (sol.ContainsKey(nums[i])) {
                ans[0] = sol[nums[i]];
                ans[1] = i;
                return ans;
            }
            sol.Add(target-nums[i], i);
        }
        return ans;
    } 
}

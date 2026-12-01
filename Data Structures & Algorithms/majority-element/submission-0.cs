public class Solution {
    public int MajorityElement(int[] nums) {
        int result = 0;
        int temp = 0;
        Dictionary<int,int> counter = new(nums.Length);
        for (int i = 0; i < nums.Length; i++) {
            if (counter.TryGetValue((nums[i]), out int value)) {
                counter[nums[i]] += 1;
            } else {
                counter[nums[i]] = 1;
            }
            
        }
        foreach (KeyValuePair<int,int> pair in counter) {
            if (pair.Value > temp) {
                result = pair.Key;
                temp = pair.Value;
            }
        }
        return result;
    }
}
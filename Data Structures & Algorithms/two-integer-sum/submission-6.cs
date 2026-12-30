public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        // Value, index
        var dict = new Dictionary<int, int>();
        for (var i = 0; i < nums.Length; i++){
            if (dict.TryGetValue(target - nums[i], out int index))
                return [index, i];
            else
                dict[nums[i]] = i;
        }

        return [0, 0];
    }
}

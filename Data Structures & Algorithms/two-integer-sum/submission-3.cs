public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var viewed = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++){
            var diff = target - nums[i];
            if (viewed.ContainsKey(diff)){
                return new int[] { viewed[diff], i};
            }
            else{
                viewed[nums[i]] = i;
            }
        }
            return null;
    }
}

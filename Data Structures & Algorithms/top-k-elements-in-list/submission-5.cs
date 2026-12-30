public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        // Count first
        var dict = new Dictionary<int, int>();
        foreach(var num in nums){
            dict[num] = dict.GetValueOrDefault(num) + 1;
        }

        // Bucket sort
        List<int>[] buckets = new List<int>[nums.Length + 1];
        for (var i = 0; i < buckets.Length; i++) {
            buckets[i] = new List<int>();
        }
        foreach (var item in dict) {
            buckets[item.Value].Add(item.Key);
        }

        // Collect result
        var result = new int[k];
        var count = 0;
        for (var i = buckets.Length - 1; i > 0 && count < k; i--) {
            foreach (int n in buckets[i]){
                result[count++] = n;
                if (count == k){
                    return result;
                }
            }
        }

        return result;
    }
}

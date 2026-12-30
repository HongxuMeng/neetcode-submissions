public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var result = new Dictionary<string, List<string>>();
        foreach (var str in strs){
            int[] count = new int[26];
            foreach (char c in str){
                count[c - 'a']++;
            }
            var key = string.Join(",", count);
            if (!result.ContainsKey(key)) {
                result[key] = new List<string>();
            }
            result[key].Add(str);
        }
        
        return result.Values.ToList();
    }
}

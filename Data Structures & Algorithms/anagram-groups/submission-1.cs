public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var result = new Dictionary<string, List<string>>();
        foreach (var str in strs){
            int[] count = new int[26];
            foreach (char c in str){
                count[c - 'a']++;
            }
            var key = string.Join(",", count);
            if (result.ContainsKey(key)){
                result[key].Add(str);
            }else{
                result[key] = new List<string>(){str};
            }
        }
        
        return result.Values.ToList();
    }
}

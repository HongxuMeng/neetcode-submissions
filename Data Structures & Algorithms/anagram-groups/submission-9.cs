public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var result = new Dictionary<string, List<string>>();
        foreach (var str in strs){
            int[] keyInt = new int[26];
            foreach (var chr in str){
                keyInt[chr - 'a'] ++;
            }

            string keyStr = string.Join(",", keyInt);
            if (!result.ContainsKey(keyStr)) {
                result[keyStr] = new List<string>();
            }
            result[keyStr].Add(str);
        }

        return result.Values.ToList<List<string>>();
    }
}

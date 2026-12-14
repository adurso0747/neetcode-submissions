public class Solution {
    public int LongestConsecutive(int[] nums) {
        var numHashSet = new HashSet<int>(nums);
        var maxLength = 0;
        foreach(var num in numHashSet) {
            if(numHashSet.Contains(num - 1)) {
                continue;
            }
            var tempLength = 0;
            var tempNum = num;
            while(numHashSet.Contains(tempNum)) {
                tempNum +=1;
                tempLength +=1;
            }
            maxLength = Math.Max(maxLength, tempLength);
        }
        return maxLength;
    }
}

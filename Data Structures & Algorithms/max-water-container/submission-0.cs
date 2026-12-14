public class Solution {
    public int MaxArea(int[] heights) {
        var lPointer = 0;
        var rPointer = heights.Length - 1;
        var maxArea = 0;
        while(lPointer < rPointer) {
            var height = Math.Min(heights[rPointer], heights[lPointer]);
            var width = rPointer - lPointer;
            var area = height * width;
            maxArea = Math.Max(maxArea, area);
            if(heights[rPointer] < heights[lPointer]) {
                rPointer--;
            }
            else {
                lPointer++;
            }
        }
        return maxArea;
    }
}

public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int[] arr = nums.Where(n => n != val).ToArray();

        for(int i = 0 ; i < arr.Length ; i++){
            nums[i] = arr[i];
        }

        return arr.Length;
    }
}
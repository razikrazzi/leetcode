public class Solution {
    public string ReverseVowels(string s) {

        char[] arr = s.ToCharArray();

        int left = 0;
        int right = arr.Length - 1;

        string vowels = "aeiouAEIOU";

        while(left < right) {

            if(!vowels.Contains(arr[left])) {
                left++;
            }
            else if(!vowels.Contains(arr[right])) {
                right--;
            }
            else {
                char temp = arr[left];
                arr[left] = arr[right];
                arr[right] = temp;

                left++;
                right--;
            }
        }

        return new string(arr);
    }
}
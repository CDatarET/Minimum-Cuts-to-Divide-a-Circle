public class Solution {
    public int NumberOfCuts(int n) {
        if(n % 2 == 0 || n < 2) return(n / 2);
        else return(n);
    }
}

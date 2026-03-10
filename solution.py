class Solution:
    def numberOfCuts(self, n):
        if n % 2 == 0 or n < 2: return n // 2
        else: return n

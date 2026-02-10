namespace knightmoves;
using System;
public class Store
{
    public string PriceCheck(double price)
    {
        if (Math.Abs(price - 1.50) < 0.000001)
        {
            return "match";
        }

        return "";
    }

    public string GuessNumber(int guess)
    {
        return guess == 25 ? "" : "not it";
    }

}

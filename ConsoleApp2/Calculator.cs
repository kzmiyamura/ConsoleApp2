class Calculator
{
    // 足し算
    public int Add(int x, int y) => x + y;

    // 引き算
    public int Subtract(int x, int y) => x - y;

    // 掛け算
    public int Multiply(int x, int y) => x * y;

    // 割り算（0除算チェック）
    public double Divide(int x, int y)
    {
        if (y == 0)
            throw new DivideByZeroException("0では割れません。");
        return (double)x / y;
    }
}

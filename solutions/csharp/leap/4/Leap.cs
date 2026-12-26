public static class Leap
{
    public static bool IsLeapYear(int year)
    {
                return (bool)(year % 400 == 0 || year % 4 == 0 && year % 100 != 0);
        }
}

public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        string[] parts = phoneNumber.Split('-');
        (bool, bool, string) retrunTuple = (false, false , " ");
        if(parts[0] == "212"){
            retrunTuple.Item1 = true;
        }
        if (parts[1]  == "555"){
            retrunTuple.Item2 = true;
        }
        retrunTuple.Item3 = parts[2];
        return retrunTuple;
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
            return phoneNumberInfo.IsFake;
    }
}

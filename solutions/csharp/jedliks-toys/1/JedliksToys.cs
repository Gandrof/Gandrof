class RemoteControlCar

{
    private int _distanceDriven = 0;
    private int _batteryPercentage = 100;
    public static RemoteControlCar Buy()
    {
       return new RemoteControlCar();
    }

    public string DistanceDisplay()
    {
        return $"Driven {_distanceDriven} meters";
    }

    public string BatteryDisplay()
    {
        if(this._batteryPercentage>0){
                return $"Battery at {_batteryPercentage}%";
            }
        else{
            return "Battery empty";
        }
    }

    public void Drive()
    {
        if(this._batteryPercentage != 0){
        this._batteryPercentage -=1;
        this._distanceDriven += 20;
            }
        else{
            this.BatteryDisplay();
        }
    }
}

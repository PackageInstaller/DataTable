public class PlatformToolIOS : PlatformTool
{
	public override string GetOSName()
	{
		return "IOS";
	}

	public override string GetDeviceId()
	{
		return _deviceId;
	}

	public override string GetIdfa()
	{
		return _idfa;
	}
}

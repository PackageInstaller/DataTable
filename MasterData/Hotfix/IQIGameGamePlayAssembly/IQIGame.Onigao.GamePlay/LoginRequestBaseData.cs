namespace IQIGame.Onigao.GamePlay;

public abstract class LoginRequestBaseData
{
	public string sdkName;

	public string channelNo;

	public string version;

	public string packageName;

	public string mtype;

	public string system;

	public string systype;

	public string nettype;

	public string mac;

	public string idfa;

	public int assetVersion;

	public abstract string methodName { get; }
}

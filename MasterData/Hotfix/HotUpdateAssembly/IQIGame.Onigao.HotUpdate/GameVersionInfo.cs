using System;
using Newtonsoft.Json;

namespace IQIGame.Onigao.HotUpdate;

[Serializable]
public class GameVersionInfo
{
	public string appVersion;

	public string resVersion;

	[NonSerialized]
	[JsonIgnore]
	public Version appVersionObject;

	[NonSerialized]
	[JsonIgnore]
	public Version resVersionObject;

	public void InitRead()
	{
		appVersionObject = new Version(appVersion);
		resVersionObject = new Version(resVersion);
	}

	public void InitWrite()
	{
		appVersion = appVersionObject.ToString();
		resVersion = resVersionObject.ToString();
	}
}

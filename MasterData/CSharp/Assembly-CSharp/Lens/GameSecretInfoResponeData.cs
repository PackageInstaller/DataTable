using System;

namespace Lens;

[Serializable]
public class GameSecretInfoResponeData
{
	public string tmpSecretID;

	public string tmpSecretKey;

	public string sessionToken;

	public long expiredTime;

	public string url;

	public int type;

	public string appid;

	public string region;

	public string bucket;
}

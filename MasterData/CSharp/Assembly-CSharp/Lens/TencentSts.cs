using System;

namespace Lens;

[Serializable]
public class TencentSts
{
	public string tmpSecretID;

	public string tmpSecretKey;

	public string sessionToken;

	public long expiredTime;

	public string url;

	public int type = 6;

	public string appid;

	public string region;

	public string bucket;
}

using System;

namespace Lens;

[Serializable]
public class AwsPresign
{
	public string upload_url;

	public string object_key;

	public long expired_time;

	public string url;

	public int type = 6;

	public string appid;

	public string region;

	public string bucket;
}

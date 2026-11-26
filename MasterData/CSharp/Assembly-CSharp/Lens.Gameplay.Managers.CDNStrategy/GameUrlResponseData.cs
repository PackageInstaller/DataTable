using System;

namespace Lens.Gameplay.Managers.CDNStrategy;

[Serializable]
public class GameUrlResponseData
{
	public string upload_url;

	public string object_key;

	public long expired_time;

	public string type;

	public string bucket;

	public string region;
}

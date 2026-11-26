using System;

namespace Lens.Gameplay.Managers.CDNStrategy;

[Serializable]
public class GameTmpUrlResponse
{
	public int code;

	public string message;

	public long timestamp;

	public string extra;

	public string api;

	public GameTmpUrlData data;
}

using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class BotHostingComponent : BaseComponent
{
	public HashSet<uint> hosted = new HashSet<uint>();

	public Dictionary<uint, float> disconnectedTime = new Dictionary<uint, float>();

	public Dictionary<uint, uint> lastFrame = new Dictionary<uint, uint>();

	public Dictionary<uint, float> totalHostTime = new Dictionary<uint, float>();

	public bool GetTotalHostTime(Entity playerEntity, out float time)
	{
		time = 0f;
		PlayerIdComponent playerIdComponent = playerEntity?.GetComponent<PlayerIdComponent, Game>();
		if (playerIdComponent != null)
		{
			return totalHostTime.TryGetValue(playerIdComponent.PlayerId, out time);
		}
		return false;
	}

	public override void OnReset()
	{
		hosted.Clear();
		disconnectedTime.Clear();
		lastFrame.Clear();
		totalHostTime.Clear();
	}
}

using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class AFKComponent : BaseComponent
{
	[DontSerialize]
	public Dictionary<uint, float3> lastAimRotation = new Dictionary<uint, float3>();

	[DontSerialize]
	public Dictionary<uint, float> timeDic = new Dictionary<uint, float>();

	[DontSerialize]
	public HashSet<uint> warned = new HashSet<uint>();

	[DontSerialize]
	public HashSet<uint> kickedSet = new HashSet<uint>();

	[DontSerialize]
	public Dictionary<uint, float> totalAfkTime = new Dictionary<uint, float>();

	[DontSerialize]
	public Dictionary<uint, List<int>> inactiveTimes = new Dictionary<uint, List<int>>();

	[DontSerialize]
	public HashSet<uint> everWarned = new HashSet<uint>();

	[DontSerialize]
	public HashSet<uint> everKicked = new HashSet<uint>();

	[DontSerialize]
	public HashSet<uint> kickHost = new HashSet<uint>();

	[DontSerialize]
	public HashSet<uint> kickReconnect = new HashSet<uint>();

	[DontSerialize]
	public bool receiveWarn;

	[DontSerialize]
	public bool receiveKick;

	[DontSerialize]
	public bool deadIgnoreWarn;

	public void OnReceiveInput(uint playerEntityId)
	{
		if (timeDic.ContainsKey(playerEntityId))
		{
			timeDic[playerEntityId] = 0f;
		}
		warned.Remove(playerEntityId);
		if (kickedSet.Contains(playerEntityId))
		{
			kickReconnect.Add(playerEntityId);
		}
		kickedSet.Remove(playerEntityId);
	}

	public bool IsKicked(uint playerEntityId)
	{
		return kickedSet.Contains(playerEntityId);
	}

	public string GetInactiveTimesLog(uint playerEntityId)
	{
		if (inactiveTimes.TryGetValue(playerEntityId, out List<int> value))
		{
			return string.Join(",", value);
		}
		return string.Empty;
	}

	public override void OnReset()
	{
		lastAimRotation.Clear();
		timeDic.Clear();
		warned.Clear();
		kickedSet.Clear();
		totalAfkTime.Clear();
		inactiveTimes.Clear();
		everWarned.Clear();
		everKicked.Clear();
		kickHost.Clear();
		kickReconnect.Clear();
		receiveWarn = false;
		receiveKick = false;
		deadIgnoreWarn = false;
	}
}

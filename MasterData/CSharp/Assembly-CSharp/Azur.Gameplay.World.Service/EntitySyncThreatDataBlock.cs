using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.World.Service;

public class EntitySyncThreatDataBlock : IClass
{
	public ulong uuid { get; set; }

	public Dictionary<ulong, EntityThreatInfo> threatInfos { get; set; } = new Dictionary<ulong, EntityThreatInfo>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		uuid = 0uL;
		foreach (EntityThreatInfo value in threatInfos.Values)
		{
			ClassManager.Free(value);
		}
		threatInfos.Clear();
	}
}

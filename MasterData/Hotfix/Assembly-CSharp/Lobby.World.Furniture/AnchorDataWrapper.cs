using System;
using System.Collections.Generic;
using System.Linq;

namespace Lobby.World.Furniture;

[Serializable]
public class AnchorDataWrapper
{
	public List<AnchorDataEntry> entries = new List<AnchorDataEntry>();

	public AnchorDataWrapper(Dictionary<uint, AnchorInfo> DMLAAAJAFLL)
	{
		foreach (KeyValuePair<uint, AnchorInfo> item in DMLAAAJAFLL)
		{
			entries.Add(new AnchorDataEntry
			{
				key = item.Key,
				value = item.Value
			});
		}
	}

	public Dictionary<uint, AnchorInfo> KBFLBPNCODD()
	{
		return entries.ToDictionary((AnchorDataEntry e) => e.key, (AnchorDataEntry e) => e.value);
	}
}

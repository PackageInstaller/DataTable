using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueDungeonStorageDataSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "dungeon_summary")]
	public List<RogueDungeonStorageSingleDataSync> dungeonSummaries { get; } = new List<RogueDungeonStorageSingleDataSync>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RogueDungeonStorageSingleDataSync dungeonSummary in dungeonSummaries)
		{
			if (dungeonSummary != null)
			{
				ProtoFactory.Recycle(dungeonSummary);
			}
		}
		dungeonSummaries.Clear();
	}
}

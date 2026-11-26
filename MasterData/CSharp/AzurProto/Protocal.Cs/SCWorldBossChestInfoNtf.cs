using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldBossChestInfoNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "chest_infos")]
	public List<WorldBossChestInfo> chestInfos { get; } = new List<WorldBossChestInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (WorldBossChestInfo chestInfo in chestInfos)
		{
			if (chestInfo != null)
			{
				ProtoFactory.Recycle(chestInfo);
			}
		}
		chestInfos.Clear();
	}
}

using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DynamicQueryExtra : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "boss_refresh_infos")]
	public List<BossRefreshInfo> bossRefreshInfos { get; } = new List<BossRefreshInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BossRefreshInfo bossRefreshInfo in bossRefreshInfos)
		{
			if (bossRefreshInfo != null)
			{
				ProtoFactory.Recycle(bossRefreshInfo);
			}
		}
		bossRefreshInfos.Clear();
	}
}

using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMatchRankSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "rank_data")]
	public List<CommonMatchRank> rankDatas { get; } = new List<CommonMatchRank>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CommonMatchRank rankData in rankDatas)
		{
			if (rankData != null)
			{
				ProtoFactory.Recycle(rankData);
			}
		}
		rankDatas.Clear();
	}
}

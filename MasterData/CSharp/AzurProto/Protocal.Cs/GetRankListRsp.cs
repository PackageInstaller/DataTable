using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GetRankListRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "rank_key")]
	public RankKey rankKey { get; set; }

	[ProtoMember(2, Name = "member_list")]
	public List<RankMember> memberLists { get; } = new List<RankMember>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (rankKey != null)
		{
			ProtoFactory.Recycle(rankKey);
			rankKey = null;
		}
		foreach (RankMember memberList in memberLists)
		{
			if (memberList != null)
			{
				ProtoFactory.Recycle(memberList);
			}
		}
		memberLists.Clear();
	}
}

using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GetRankDetailReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "rank_key")]
	public RankKey rankKey { get; set; }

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
	}
}

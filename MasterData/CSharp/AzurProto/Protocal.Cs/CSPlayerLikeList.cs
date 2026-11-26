using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayerLikeList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "like_player_ids")]
	public uint[] likePlayerIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		likePlayerIds = null;
	}
}

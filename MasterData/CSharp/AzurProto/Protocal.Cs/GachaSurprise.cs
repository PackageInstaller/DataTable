using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GachaSurprise : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum SurpriseType
	{
		[ProtoEnum(Name = "SURPRISE_TYPE_UNSPECIFIED")]
		SurpriseTypeUnspecified,
		[ProtoEnum(Name = "BLUE_TO_GOLD")]
		BlueToGold,
		[ProtoEnum(Name = "PURPLE_TO_GOLD")]
		PurpleToGold
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, IsRequired = true)]
	public SurpriseType surprise_type { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		surprise_type = SurpriseType.SurpriseTypeUnspecified;
	}
}

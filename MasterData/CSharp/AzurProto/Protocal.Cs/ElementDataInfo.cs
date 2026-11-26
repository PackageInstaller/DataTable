using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ElementDataInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "shield_data")]
	public ShieldElementData shieldData { get; set; }

	[ProtoMember(2, Name = "change_property_data")]
	public ChangePropertyElementData changePropertyData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (shieldData != null)
		{
			ProtoFactory.Recycle(shieldData);
			shieldData = null;
		}
		if (changePropertyData != null)
		{
			ProtoFactory.Recycle(changePropertyData);
			changePropertyData = null;
		}
	}
}

using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleInfoData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "element_info")]
	public BufChgInfo elementInfo { get; set; }

	[ProtoMember(2, Name = "hurt_info")]
	public HurtInfo hurtInfo { get; set; }

	[ProtoMember(3, Name = "attr_change")]
	public CSBattleAttrbuteChange attrChange { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (elementInfo != null)
		{
			ProtoFactory.Recycle(elementInfo);
			elementInfo = null;
		}
		if (hurtInfo != null)
		{
			ProtoFactory.Recycle(hurtInfo);
			hurtInfo = null;
		}
		if (attrChange != null)
		{
			ProtoFactory.Recycle(attrChange);
			attrChange = null;
		}
	}
}

using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGachaAimTargetRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "gacha_pool")]
	public GachaPool gachaPool { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (gachaPool != null)
		{
			ProtoFactory.Recycle(gachaPool);
			gachaPool = null;
		}
	}
}

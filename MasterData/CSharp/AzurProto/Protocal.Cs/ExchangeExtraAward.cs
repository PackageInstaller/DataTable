using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExchangeExtraAward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "award")]
	public Rewards award { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (award != null)
		{
			ProtoFactory.Recycle(award);
			award = null;
		}
	}
}

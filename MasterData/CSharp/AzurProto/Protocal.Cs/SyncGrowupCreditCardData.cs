using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncGrowupCreditCardData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "data")]
	public ActivityCreditCard data { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (data != null)
		{
			ProtoFactory.Recycle(data);
			data = null;
		}
	}
}

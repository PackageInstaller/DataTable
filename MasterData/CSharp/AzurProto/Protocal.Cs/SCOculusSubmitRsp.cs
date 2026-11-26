using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCOculusSubmitRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "area")]
	public OculusAreaInfo area { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (area != null)
		{
			ProtoFactory.Recycle(area);
			area = null;
		}
	}
}

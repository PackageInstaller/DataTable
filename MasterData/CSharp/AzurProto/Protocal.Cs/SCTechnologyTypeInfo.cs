using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCTechnologyTypeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "info")]
	public TechnologyTypeInfo info { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
	}
}

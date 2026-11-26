using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGetComplexRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "complex_info")]
	public ComplexShowInfo complexInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (complexInfo != null)
		{
			ProtoFactory.Recycle(complexInfo);
			complexInfo = null;
		}
	}
}

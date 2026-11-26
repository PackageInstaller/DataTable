using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGetAllBuildRewardReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "build_guid")]
	public uint[] buildGuids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		buildGuids = null;
	}
}

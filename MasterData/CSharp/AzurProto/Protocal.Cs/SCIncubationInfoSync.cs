using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCIncubationInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "incubation_infos")]
	public IncubationInfo incubationInfos { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (incubationInfos != null)
		{
			ProtoFactory.Recycle(incubationInfos);
			incubationInfos = null;
		}
	}
}

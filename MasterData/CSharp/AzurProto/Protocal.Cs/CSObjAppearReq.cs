using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSObjAppearReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "agent_uids")]
	public ulong[] agentUids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		agentUids = null;
	}
}

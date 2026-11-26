using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SvrStartMatchReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "team")]
	public MatchTeamData team { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (team != null)
		{
			ProtoFactory.Recycle(team);
			team = null;
		}
	}
}

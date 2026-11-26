using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2InviteJoinTeamNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "invite")]
	public TeamV2InviteJoinTeam invite { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (invite != null)
		{
			ProtoFactory.Recycle(invite);
			invite = null;
		}
	}
}

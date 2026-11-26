using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2InviteReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__targetPlayer;

	private int? __pbn__teamTyp;

	[ProtoMember(1, Name = "target_player")]
	public uint targetPlayer
	{
		get
		{
			return __pbn__targetPlayer.GetValueOrDefault();
		}
		set
		{
			__pbn__targetPlayer = value;
		}
	}

	[ProtoMember(3, Name = "team_typ")]
	public int teamTyp
	{
		get
		{
			return __pbn__teamTyp.GetValueOrDefault();
		}
		set
		{
			__pbn__teamTyp = value;
		}
	}

	[ProtoMember(4, Name = "target")]
	public TeamV2Target target { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetPlayer(uint targetPlayer)
	{
		if (!ProtoPoolBase.CheckDefault(targetPlayer))
		{
			this.targetPlayer = targetPlayer;
		}
	}

	public bool ShouldSerializeTargetPlayer()
	{
		return __pbn__targetPlayer.HasValue;
	}

	public void ResetTargetPlayer()
	{
		__pbn__targetPlayer = null;
	}

	public void SetTeamTyp(int teamTyp)
	{
		if (!ProtoPoolBase.CheckDefault(teamTyp))
		{
			this.teamTyp = teamTyp;
		}
	}

	public bool ShouldSerializeTeamTyp()
	{
		return __pbn__teamTyp.HasValue;
	}

	public void ResetTeamTyp()
	{
		__pbn__teamTyp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetPlayer();
		ResetTeamTyp();
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
	}
}

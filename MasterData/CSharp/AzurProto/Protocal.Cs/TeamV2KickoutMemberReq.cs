using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2KickoutMemberReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

	private uint? __pbn__playerId;

	private uint? __pbn__targetPlayer;

	[ProtoMember(1, Name = "team_id")]
	public long teamId
	{
		get
		{
			return __pbn__teamId.GetValueOrDefault();
		}
		set
		{
			__pbn__teamId = value;
		}
	}

	[ProtoMember(2, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(3, Name = "target_player")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTeamId(long teamId)
	{
		if (!ProtoPoolBase.CheckDefault(teamId))
		{
			this.teamId = teamId;
		}
	}

	public bool ShouldSerializeTeamId()
	{
		return __pbn__teamId.HasValue;
	}

	public void ResetTeamId()
	{
		__pbn__teamId = null;
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		ResetPlayerId();
		ResetTargetPlayer();
	}
}

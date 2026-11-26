using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2ReplyInviteJoinReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private long? __pbn__teamId;

	private bool? __pbn__isAccept;

	[ProtoMember(1, Name = "player_id")]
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

	[ProtoMember(3, Name = "team_id")]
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

	[ProtoMember(2, Name = "is_accept")]
	public bool isAccept
	{
		get
		{
			return __pbn__isAccept == true;
		}
		set
		{
			__pbn__isAccept = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetIsAccept(bool isAccept)
	{
		if (!ProtoPoolBase.CheckDefault(isAccept))
		{
			this.isAccept = isAccept;
		}
	}

	public bool ShouldSerializeIsAccept()
	{
		return __pbn__isAccept.HasValue;
	}

	public void ResetIsAccept()
	{
		__pbn__isAccept = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetTeamId();
		ResetIsAccept();
	}
}

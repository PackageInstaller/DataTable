using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2InviteHistory : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private long? __pbn__inviteTime;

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

	[ProtoMember(2, Name = "invite_time")]
	public long inviteTime
	{
		get
		{
			return __pbn__inviteTime.GetValueOrDefault();
		}
		set
		{
			__pbn__inviteTime = value;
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

	public void SetInviteTime(long inviteTime)
	{
		if (!ProtoPoolBase.CheckDefault(inviteTime))
		{
			this.inviteTime = inviteTime;
		}
	}

	public bool ShouldSerializeInviteTime()
	{
		return __pbn__inviteTime.HasValue;
	}

	public void ResetInviteTime()
	{
		__pbn__inviteTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetInviteTime();
	}
}

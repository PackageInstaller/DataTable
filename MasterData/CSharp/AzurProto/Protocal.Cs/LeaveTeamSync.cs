using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class LeaveTeamSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__newCaptain;

	private uint? __pbn__reason;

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

	[ProtoMember(2, Name = "new_captain")]
	public uint newCaptain
	{
		get
		{
			return __pbn__newCaptain.GetValueOrDefault();
		}
		set
		{
			__pbn__newCaptain = value;
		}
	}

	[ProtoMember(3, Name = "reason")]
	public uint reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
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

	public void SetNewCaptain(uint newCaptain)
	{
		if (!ProtoPoolBase.CheckDefault(newCaptain))
		{
			this.newCaptain = newCaptain;
		}
	}

	public bool ShouldSerializeNewCaptain()
	{
		return __pbn__newCaptain.HasValue;
	}

	public void ResetNewCaptain()
	{
		__pbn__newCaptain = null;
	}

	public void SetReason(uint reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetNewCaptain();
		ResetReason();
	}
}

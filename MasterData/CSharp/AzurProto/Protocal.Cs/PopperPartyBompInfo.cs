using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyBompInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private long? __pbn__cooldown;

	private long? __pbn__endTime;

	private long? __pbn__pauseTime;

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

	[ProtoMember(2, Name = "cooldown")]
	public long cooldown
	{
		get
		{
			return __pbn__cooldown.GetValueOrDefault();
		}
		set
		{
			__pbn__cooldown = value;
		}
	}

	[ProtoMember(3, Name = "end_time")]
	public long endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(4, Name = "pause_time")]
	public long pauseTime
	{
		get
		{
			return __pbn__pauseTime.GetValueOrDefault();
		}
		set
		{
			__pbn__pauseTime = value;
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

	public void SetCooldown(long cooldown)
	{
		if (!ProtoPoolBase.CheckDefault(cooldown))
		{
			this.cooldown = cooldown;
		}
	}

	public bool ShouldSerializeCooldown()
	{
		return __pbn__cooldown.HasValue;
	}

	public void ResetCooldown()
	{
		__pbn__cooldown = null;
	}

	public void SetEndTime(long endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public void SetPauseTime(long pauseTime)
	{
		if (!ProtoPoolBase.CheckDefault(pauseTime))
		{
			this.pauseTime = pauseTime;
		}
	}

	public bool ShouldSerializePauseTime()
	{
		return __pbn__pauseTime.HasValue;
	}

	public void ResetPauseTime()
	{
		__pbn__pauseTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetCooldown();
		ResetEndTime();
		ResetPauseTime();
	}
}

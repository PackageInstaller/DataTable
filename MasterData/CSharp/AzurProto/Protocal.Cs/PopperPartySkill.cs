using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartySkill : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__skillId;

	private ulong? __pbn__coolDown;

	private uint? __pbn__times;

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

	[ProtoMember(2, Name = "skill_id")]
	public uint skillId
	{
		get
		{
			return __pbn__skillId.GetValueOrDefault();
		}
		set
		{
			__pbn__skillId = value;
		}
	}

	[ProtoMember(4, Name = "cool_down")]
	public ulong coolDown
	{
		get
		{
			return __pbn__coolDown.GetValueOrDefault();
		}
		set
		{
			__pbn__coolDown = value;
		}
	}

	[ProtoMember(5, Name = "times")]
	public uint times
	{
		get
		{
			return __pbn__times.GetValueOrDefault();
		}
		set
		{
			__pbn__times = value;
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

	public void SetSkillId(uint skillId)
	{
		if (!ProtoPoolBase.CheckDefault(skillId))
		{
			this.skillId = skillId;
		}
	}

	public bool ShouldSerializeSkillId()
	{
		return __pbn__skillId.HasValue;
	}

	public void ResetSkillId()
	{
		__pbn__skillId = null;
	}

	public void SetCoolDown(ulong coolDown)
	{
		if (!ProtoPoolBase.CheckDefault(coolDown))
		{
			this.coolDown = coolDown;
		}
	}

	public bool ShouldSerializeCoolDown()
	{
		return __pbn__coolDown.HasValue;
	}

	public void ResetCoolDown()
	{
		__pbn__coolDown = null;
	}

	public void SetTimes(uint times)
	{
		if (!ProtoPoolBase.CheckDefault(times))
		{
			this.times = times;
		}
	}

	public bool ShouldSerializeTimes()
	{
		return __pbn__times.HasValue;
	}

	public void ResetTimes()
	{
		__pbn__times = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetSkillId();
		ResetCoolDown();
		ResetTimes();
	}
}

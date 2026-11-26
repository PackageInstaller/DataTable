using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RspBreakCombineSkillAttackStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetUuid;

	private uint? __pbn__lastAttackPlayerId;

	private ulong? __pbn__sumDamage;

	private uint? __pbn__playerNum;

	[ProtoMember(1, Name = "target_uuid")]
	public ulong targetUuid
	{
		get
		{
			return __pbn__targetUuid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetUuid = value;
		}
	}

	[ProtoMember(2, Name = "last_attack_player_id")]
	public uint lastAttackPlayerId
	{
		get
		{
			return __pbn__lastAttackPlayerId.GetValueOrDefault();
		}
		set
		{
			__pbn__lastAttackPlayerId = value;
		}
	}

	[ProtoMember(3, Name = "sum_damage")]
	public ulong sumDamage
	{
		get
		{
			return __pbn__sumDamage.GetValueOrDefault();
		}
		set
		{
			__pbn__sumDamage = value;
		}
	}

	[ProtoMember(4, Name = "player_num")]
	public uint playerNum
	{
		get
		{
			return __pbn__playerNum.GetValueOrDefault();
		}
		set
		{
			__pbn__playerNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetUuid(ulong targetUuid)
	{
		if (!ProtoPoolBase.CheckDefault(targetUuid))
		{
			this.targetUuid = targetUuid;
		}
	}

	public bool ShouldSerializeTargetUuid()
	{
		return __pbn__targetUuid.HasValue;
	}

	public void ResetTargetUuid()
	{
		__pbn__targetUuid = null;
	}

	public void SetLastAttackPlayerId(uint lastAttackPlayerId)
	{
		if (!ProtoPoolBase.CheckDefault(lastAttackPlayerId))
		{
			this.lastAttackPlayerId = lastAttackPlayerId;
		}
	}

	public bool ShouldSerializeLastAttackPlayerId()
	{
		return __pbn__lastAttackPlayerId.HasValue;
	}

	public void ResetLastAttackPlayerId()
	{
		__pbn__lastAttackPlayerId = null;
	}

	public void SetSumDamage(ulong sumDamage)
	{
		if (!ProtoPoolBase.CheckDefault(sumDamage))
		{
			this.sumDamage = sumDamage;
		}
	}

	public bool ShouldSerializeSumDamage()
	{
		return __pbn__sumDamage.HasValue;
	}

	public void ResetSumDamage()
	{
		__pbn__sumDamage = null;
	}

	public void SetPlayerNum(uint playerNum)
	{
		if (!ProtoPoolBase.CheckDefault(playerNum))
		{
			this.playerNum = playerNum;
		}
	}

	public bool ShouldSerializePlayerNum()
	{
		return __pbn__playerNum.HasValue;
	}

	public void ResetPlayerNum()
	{
		__pbn__playerNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetUuid();
		ResetLastAttackPlayerId();
		ResetSumDamage();
		ResetPlayerNum();
	}
}

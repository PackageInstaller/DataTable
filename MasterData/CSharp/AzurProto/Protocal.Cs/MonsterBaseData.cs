using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonsterBaseData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__breakTime;

	private uint? __pbn__breakVal;

	private uint? __pbn__enemyPack;

	private uint? __pbn__mobCfgId;

	[ProtoMember(1, Name = "info")]
	public ObjBattlePhaseInfo info { get; set; }

	[ProtoMember(2, Name = "break_time")]
	public ulong breakTime
	{
		get
		{
			return __pbn__breakTime.GetValueOrDefault();
		}
		set
		{
			__pbn__breakTime = value;
		}
	}

	[ProtoMember(3, Name = "break_val")]
	public uint breakVal
	{
		get
		{
			return __pbn__breakVal.GetValueOrDefault();
		}
		set
		{
			__pbn__breakVal = value;
		}
	}

	[ProtoMember(4, Name = "enemy_pack")]
	public uint enemyPack
	{
		get
		{
			return __pbn__enemyPack.GetValueOrDefault();
		}
		set
		{
			__pbn__enemyPack = value;
		}
	}

	[ProtoMember(5, Name = "mob_cfg_id")]
	public uint mobCfgId
	{
		get
		{
			return __pbn__mobCfgId.GetValueOrDefault();
		}
		set
		{
			__pbn__mobCfgId = value;
		}
	}

	[ProtoMember(6, Name = "dungeon_attr_info")]
	public MonsterDungeonAttrInfo dungeonAttrInfo { get; set; }

	[ProtoMember(7)]
	public uint[] randPropSkills { get; set; }

	[ProtoMember(8, Name = "combine_attack_state")]
	public MonsterCombineAttackState combineAttackState { get; set; }

	[ProtoMember(9, Name = "syn_client_elements")]
	public uint[] synClientElements { get; set; }

	[ProtoMember(10, Name = "break_combine_attack_state")]
	public MonsterBreakCombineAttackState breakCombineAttackState { get; set; }

	[ProtoMember(11, Name = "break_info")]
	public BreakVal breakInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBreakTime(ulong breakTime)
	{
		if (!ProtoPoolBase.CheckDefault(breakTime))
		{
			this.breakTime = breakTime;
		}
	}

	public bool ShouldSerializeBreakTime()
	{
		return __pbn__breakTime.HasValue;
	}

	public void ResetBreakTime()
	{
		__pbn__breakTime = null;
	}

	public void SetBreakVal(uint breakVal)
	{
		if (!ProtoPoolBase.CheckDefault(breakVal))
		{
			this.breakVal = breakVal;
		}
	}

	public bool ShouldSerializeBreakVal()
	{
		return __pbn__breakVal.HasValue;
	}

	public void ResetBreakVal()
	{
		__pbn__breakVal = null;
	}

	public void SetEnemyPack(uint enemyPack)
	{
		if (!ProtoPoolBase.CheckDefault(enemyPack))
		{
			this.enemyPack = enemyPack;
		}
	}

	public bool ShouldSerializeEnemyPack()
	{
		return __pbn__enemyPack.HasValue;
	}

	public void ResetEnemyPack()
	{
		__pbn__enemyPack = null;
	}

	public void SetMobCfgId(uint mobCfgId)
	{
		if (!ProtoPoolBase.CheckDefault(mobCfgId))
		{
			this.mobCfgId = mobCfgId;
		}
	}

	public bool ShouldSerializeMobCfgId()
	{
		return __pbn__mobCfgId.HasValue;
	}

	public void ResetMobCfgId()
	{
		__pbn__mobCfgId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
		ResetBreakTime();
		ResetBreakVal();
		ResetEnemyPack();
		ResetMobCfgId();
		if (dungeonAttrInfo != null)
		{
			ProtoFactory.Recycle(dungeonAttrInfo);
			dungeonAttrInfo = null;
		}
		randPropSkills = null;
		if (combineAttackState != null)
		{
			ProtoFactory.Recycle(combineAttackState);
			combineAttackState = null;
		}
		synClientElements = null;
		if (breakCombineAttackState != null)
		{
			ProtoFactory.Recycle(breakCombineAttackState);
			breakCombineAttackState = null;
		}
		if (breakInfo != null)
		{
			ProtoFactory.Recycle(breakInfo);
			breakInfo = null;
		}
	}
}

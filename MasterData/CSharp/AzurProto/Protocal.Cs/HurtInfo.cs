using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HurtInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__fromId;

	private ulong? __pbn__tarId;

	private uint? __pbn__skillId;

	private int? __pbn__hpChange;

	private uint? __pbn__curHp;

	private bool? __pbn__hpLocked;

	private uint? __pbn__elementtempId;

	private uint? __pbn__curPhase;

	private int? __pbn__fromSp;

	private int? __pbn__tarSp;

	private ulong? __pbn__elementuniqueId;

	private int? __pbn__fromHp;

	private int? __pbn__deltaSp;

	private uint? __pbn__dmgIncId;

	private int? __pbn__changeBreakVal;

	private string __pbn__dpsDebugInfo;

	private int? __pbn__realDamage;

	private bool? __pbn__isBreak;

	[ProtoMember(1, Name = "from_id")]
	public ulong fromId
	{
		get
		{
			return __pbn__fromId.GetValueOrDefault();
		}
		set
		{
			__pbn__fromId = value;
		}
	}

	[ProtoMember(2, Name = "tar_id")]
	public ulong tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
		}
	}

	[ProtoMember(3, Name = "skill_id")]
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

	[ProtoMember(4, Name = "hp_change", DataFormat = DataFormat.ZigZag)]
	public int hpChange
	{
		get
		{
			return __pbn__hpChange.GetValueOrDefault();
		}
		set
		{
			__pbn__hpChange = value;
		}
	}

	[ProtoMember(5, Name = "cur_hp")]
	public uint curHp
	{
		get
		{
			return __pbn__curHp.GetValueOrDefault();
		}
		set
		{
			__pbn__curHp = value;
		}
	}

	[ProtoMember(7)]
	public bool hpLocked
	{
		get
		{
			return __pbn__hpLocked == true;
		}
		set
		{
			__pbn__hpLocked = value;
		}
	}

	[ProtoMember(8, Name = "shield_chg")]
	public List<ShieldInfo> shieldChgs { get; } = new List<ShieldInfo>();

	[ProtoMember(9, Name = "shield_cur")]
	public List<ShieldInfo> shieldCurs { get; } = new List<ShieldInfo>();

	[ProtoMember(10, Name = "element_tempId")]
	public uint elementtempId
	{
		get
		{
			return __pbn__elementtempId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementtempId = value;
		}
	}

	[ProtoMember(11, Name = "cur_phase")]
	public uint curPhase
	{
		get
		{
			return __pbn__curPhase.GetValueOrDefault();
		}
		set
		{
			__pbn__curPhase = value;
		}
	}

	[ProtoMember(12, Name = "from_sp")]
	public int fromSp
	{
		get
		{
			return __pbn__fromSp.GetValueOrDefault();
		}
		set
		{
			__pbn__fromSp = value;
		}
	}

	[ProtoMember(13, Name = "tar_sp")]
	public int tarSp
	{
		get
		{
			return __pbn__tarSp.GetValueOrDefault();
		}
		set
		{
			__pbn__tarSp = value;
		}
	}

	[ProtoMember(14, Name = "element_uniqueId")]
	public ulong elementuniqueId
	{
		get
		{
			return __pbn__elementuniqueId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementuniqueId = value;
		}
	}

	[ProtoMember(15, Name = "from_hp")]
	public int fromHp
	{
		get
		{
			return __pbn__fromHp.GetValueOrDefault();
		}
		set
		{
			__pbn__fromHp = value;
		}
	}

	[ProtoMember(16, Name = "verify_info")]
	public BattleVerifyInfo verifyInfo { get; set; }

	[ProtoMember(17, Name = "delta_sp")]
	public int deltaSp
	{
		get
		{
			return __pbn__deltaSp.GetValueOrDefault();
		}
		set
		{
			__pbn__deltaSp = value;
		}
	}

	[ProtoMember(18, Name = "dmg_inc_id")]
	public uint dmgIncId
	{
		get
		{
			return __pbn__dmgIncId.GetValueOrDefault();
		}
		set
		{
			__pbn__dmgIncId = value;
		}
	}

	[ProtoMember(19, Name = "change_break_val")]
	public int changeBreakVal
	{
		get
		{
			return __pbn__changeBreakVal.GetValueOrDefault();
		}
		set
		{
			__pbn__changeBreakVal = value;
		}
	}

	[ProtoMember(20, Name = "dps_debug_info")]
	[DefaultValue("")]
	public string dpsDebugInfo
	{
		get
		{
			return __pbn__dpsDebugInfo ?? "";
		}
		set
		{
			__pbn__dpsDebugInfo = value;
		}
	}

	[ProtoMember(21, Name = "real_damage", DataFormat = DataFormat.ZigZag)]
	public int realDamage
	{
		get
		{
			return __pbn__realDamage.GetValueOrDefault();
		}
		set
		{
			__pbn__realDamage = value;
		}
	}

	[ProtoMember(22, Name = "is_break")]
	public bool isBreak
	{
		get
		{
			return __pbn__isBreak == true;
		}
		set
		{
			__pbn__isBreak = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFromId(ulong fromId)
	{
		if (!ProtoPoolBase.CheckDefault(fromId))
		{
			this.fromId = fromId;
		}
	}

	public bool ShouldSerializeFromId()
	{
		return __pbn__fromId.HasValue;
	}

	public void ResetFromId()
	{
		__pbn__fromId = null;
	}

	public void SetTarId(ulong tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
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

	public void SetHpChange(int hpChange)
	{
		if (!ProtoPoolBase.CheckDefault(hpChange))
		{
			this.hpChange = hpChange;
		}
	}

	public bool ShouldSerializeHpChange()
	{
		return __pbn__hpChange.HasValue;
	}

	public void ResetHpChange()
	{
		__pbn__hpChange = null;
	}

	public void SetCurHp(uint curHp)
	{
		if (!ProtoPoolBase.CheckDefault(curHp))
		{
			this.curHp = curHp;
		}
	}

	public bool ShouldSerializeCurHp()
	{
		return __pbn__curHp.HasValue;
	}

	public void ResetCurHp()
	{
		__pbn__curHp = null;
	}

	public void SetHpLocked(bool hpLocked)
	{
		if (!ProtoPoolBase.CheckDefault(hpLocked))
		{
			this.hpLocked = hpLocked;
		}
	}

	public bool ShouldSerializeHpLocked()
	{
		return __pbn__hpLocked.HasValue;
	}

	public void ResetHpLocked()
	{
		__pbn__hpLocked = null;
	}

	public void SetElementtempId(uint elementtempId)
	{
		if (!ProtoPoolBase.CheckDefault(elementtempId))
		{
			this.elementtempId = elementtempId;
		}
	}

	public bool ShouldSerializeElementtempId()
	{
		return __pbn__elementtempId.HasValue;
	}

	public void ResetElementtempId()
	{
		__pbn__elementtempId = null;
	}

	public void SetCurPhase(uint curPhase)
	{
		if (!ProtoPoolBase.CheckDefault(curPhase))
		{
			this.curPhase = curPhase;
		}
	}

	public bool ShouldSerializeCurPhase()
	{
		return __pbn__curPhase.HasValue;
	}

	public void ResetCurPhase()
	{
		__pbn__curPhase = null;
	}

	public void SetFromSp(int fromSp)
	{
		if (!ProtoPoolBase.CheckDefault(fromSp))
		{
			this.fromSp = fromSp;
		}
	}

	public bool ShouldSerializeFromSp()
	{
		return __pbn__fromSp.HasValue;
	}

	public void ResetFromSp()
	{
		__pbn__fromSp = null;
	}

	public void SetTarSp(int tarSp)
	{
		if (!ProtoPoolBase.CheckDefault(tarSp))
		{
			this.tarSp = tarSp;
		}
	}

	public bool ShouldSerializeTarSp()
	{
		return __pbn__tarSp.HasValue;
	}

	public void ResetTarSp()
	{
		__pbn__tarSp = null;
	}

	public void SetElementuniqueId(ulong elementuniqueId)
	{
		if (!ProtoPoolBase.CheckDefault(elementuniqueId))
		{
			this.elementuniqueId = elementuniqueId;
		}
	}

	public bool ShouldSerializeElementuniqueId()
	{
		return __pbn__elementuniqueId.HasValue;
	}

	public void ResetElementuniqueId()
	{
		__pbn__elementuniqueId = null;
	}

	public void SetFromHp(int fromHp)
	{
		if (!ProtoPoolBase.CheckDefault(fromHp))
		{
			this.fromHp = fromHp;
		}
	}

	public bool ShouldSerializeFromHp()
	{
		return __pbn__fromHp.HasValue;
	}

	public void ResetFromHp()
	{
		__pbn__fromHp = null;
	}

	public void SetDeltaSp(int deltaSp)
	{
		if (!ProtoPoolBase.CheckDefault(deltaSp))
		{
			this.deltaSp = deltaSp;
		}
	}

	public bool ShouldSerializeDeltaSp()
	{
		return __pbn__deltaSp.HasValue;
	}

	public void ResetDeltaSp()
	{
		__pbn__deltaSp = null;
	}

	public void SetDmgIncId(uint dmgIncId)
	{
		if (!ProtoPoolBase.CheckDefault(dmgIncId))
		{
			this.dmgIncId = dmgIncId;
		}
	}

	public bool ShouldSerializeDmgIncId()
	{
		return __pbn__dmgIncId.HasValue;
	}

	public void ResetDmgIncId()
	{
		__pbn__dmgIncId = null;
	}

	public void SetChangeBreakVal(int changeBreakVal)
	{
		if (!ProtoPoolBase.CheckDefault(changeBreakVal))
		{
			this.changeBreakVal = changeBreakVal;
		}
	}

	public bool ShouldSerializeChangeBreakVal()
	{
		return __pbn__changeBreakVal.HasValue;
	}

	public void ResetChangeBreakVal()
	{
		__pbn__changeBreakVal = null;
	}

	public void SetDpsDebugInfo(string dpsDebugInfo)
	{
		if (!ProtoPoolBase.CheckDefault(dpsDebugInfo))
		{
			this.dpsDebugInfo = dpsDebugInfo;
		}
	}

	public bool ShouldSerializeDpsDebugInfo()
	{
		return __pbn__dpsDebugInfo != null;
	}

	public void ResetDpsDebugInfo()
	{
		__pbn__dpsDebugInfo = null;
	}

	public void SetRealDamage(int realDamage)
	{
		if (!ProtoPoolBase.CheckDefault(realDamage))
		{
			this.realDamage = realDamage;
		}
	}

	public bool ShouldSerializeRealDamage()
	{
		return __pbn__realDamage.HasValue;
	}

	public void ResetRealDamage()
	{
		__pbn__realDamage = null;
	}

	public void SetIsBreak(bool isBreak)
	{
		if (!ProtoPoolBase.CheckDefault(isBreak))
		{
			this.isBreak = isBreak;
		}
	}

	public bool ShouldSerializeIsBreak()
	{
		return __pbn__isBreak.HasValue;
	}

	public void ResetIsBreak()
	{
		__pbn__isBreak = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFromId();
		ResetTarId();
		ResetSkillId();
		ResetHpChange();
		ResetCurHp();
		ResetHpLocked();
		foreach (ShieldInfo shieldChg in shieldChgs)
		{
			if (shieldChg != null)
			{
				ProtoFactory.Recycle(shieldChg);
			}
		}
		shieldChgs.Clear();
		foreach (ShieldInfo shieldCur in shieldCurs)
		{
			if (shieldCur != null)
			{
				ProtoFactory.Recycle(shieldCur);
			}
		}
		shieldCurs.Clear();
		ResetElementtempId();
		ResetCurPhase();
		ResetFromSp();
		ResetTarSp();
		ResetElementuniqueId();
		ResetFromHp();
		if (verifyInfo != null)
		{
			ProtoFactory.Recycle(verifyInfo);
			verifyInfo = null;
		}
		ResetDeltaSp();
		ResetDmgIncId();
		ResetChangeBreakVal();
		ResetDpsDebugInfo();
		ResetRealDamage();
		ResetIsBreak();
	}
}

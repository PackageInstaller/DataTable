using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Common;

public class DamageInfo
{
	public enum DamageType
	{
		Physic,
		Magic,
		Absolute
	}

	public BattleActorBase m_srcActor;

	public BattleActorBase m_directSrcActor;

	public bool m_isFromCooperate;

	public BattleActorBase m_destActor;

	public DamageType m_damgeType;

	private SkillDamageType _0024Rv;

	public ActorSign m_damageSign;

	public int m_damageFlag;

	public int m_showDamage;

	public int m_damage;

	public int m_shieldDamage;

	public bool m_isFromActiveSkill;

	public bool m_isFromGuardAttack;

	public int m_signRestraint;

	public bool m_isIgnoreShield;

	public DamageSourceInfo m_sourceInfo;

	public readonly List<HealInfo> m_reverseDamageInfo = new List<HealInfo>();

	public int m_extraHpBarCurIndex;

	public FormulaTrace TraceInfo;

	public SkillDamageType SkillDamageType
	{
		get
		{
			if (_0024Rv == SkillDamageType.SkillDamageType_None)
			{
				if (m_damgeType == DamageType.Physic)
				{
					_0024Rv = SkillDamageType.SkillDamageType_Physic;
				}
				else if (m_damgeType == DamageType.Magic)
				{
					_0024Rv = SkillDamageType.SkillDamageType_Magic;
				}
				else
				{
					_0024Rv = SkillDamageType.SkillDamageType_Absolute;
				}
			}
			return _0024Rv;
		}
		set
		{
			_0024Rv = value;
		}
	}

	public int AllDamage
	{
		get
		{
			return m_damage + m_shieldDamage;
		}
		private set
		{
		}
	}

	public int AllDamageOverFlow => m_showDamage;

	public DamageInfo()
	{
	}

	public DamageInfo(BattleActorBase _1, BattleActorBase _1, DamageType _1, ActorSign _1, int _1, int _1, int _1, int _1, bool _1, bool _1, bool _1, BattleActorBase _1, int _1, DamageSourceInfo _1, bool _1 = false, SkillDamageType _1 = SkillDamageType.SkillDamageType_None, int _1 = 0)
	{
		m_srcActor = _1;
		m_directSrcActor = _1;
		m_destActor = _1;
		m_damgeType = _1;
		m_damageSign = _1;
		m_damageFlag = _1;
		m_showDamage = _1;
		m_damage = _1;
		m_shieldDamage = _1;
		m_isFromCooperate = _1;
		m_isFromActiveSkill = _1;
		m_isFromGuardAttack = _1;
		m_signRestraint = _1;
		m_isIgnoreShield = _1;
		m_sourceInfo = _1;
		_0024Rv = _1;
		m_extraHpBarCurIndex = _1;
	}

	public DamageInfo _0024JyA()
	{
		return new DamageInfo(m_srcActor, m_destActor, m_damgeType, m_damageSign, m_damageFlag, m_showDamage, m_damage, m_shieldDamage, m_isFromCooperate, m_isFromActiveSkill, m_isFromGuardAttack, m_directSrcActor, m_signRestraint, (m_sourceInfo != null) ? m_sourceInfo._0024xEb() : null, m_isIgnoreShield, _0024Rv, m_extraHpBarCurIndex);
	}

	public bool _0024kyA()
	{
		return m_reverseDamageInfo.Count > 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = StrExt.GetStringBuilder();
		if (m_srcActor != null)
		{
			stringBuilder.AppendFormat(" src actor:{0}", m_srcActor._0024AFC());
		}
		if (m_destActor != null)
		{
			stringBuilder.AppendFormat(" dest actor:{0}", m_destActor._0024AFC());
		}
		stringBuilder.AppendFormat(" dmg:{0} dmgType:{1} dmgFlag:{2} showDmg:{3}", AllDamage, m_damgeType, m_damageFlag, m_showDamage);
		return stringBuilder.ToString();
	}
}

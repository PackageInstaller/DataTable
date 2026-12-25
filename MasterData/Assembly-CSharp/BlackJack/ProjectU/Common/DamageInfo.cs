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

	private SkillDamageType _0024dV;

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
			if (_0024dV == SkillDamageType.SkillDamageType_None)
			{
				if (m_damgeType == DamageType.Physic)
				{
					_0024dV = SkillDamageType.SkillDamageType_Physic;
				}
				else if (m_damgeType == DamageType.Magic)
				{
					_0024dV = SkillDamageType.SkillDamageType_Magic;
				}
				else
				{
					_0024dV = SkillDamageType.SkillDamageType_Absolute;
				}
			}
			return _0024dV;
		}
		set
		{
			_0024dV = value;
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

	public DamageInfo(BattleActorBase p1, BattleActorBase p2, DamageType p3, ActorSign p4, int p5, int p6, int p7, int p8, bool p9, bool p10, bool p11, BattleActorBase p12, int p13, DamageSourceInfo p14, bool p15 = false, SkillDamageType p16 = SkillDamageType.SkillDamageType_None, int p17 = 0)
	{
		m_srcActor = p1;
		m_directSrcActor = p12;
		m_destActor = p2;
		m_damgeType = p3;
		m_damageSign = p4;
		m_damageFlag = p5;
		m_showDamage = p6;
		m_damage = p7;
		m_shieldDamage = p8;
		m_isFromCooperate = p9;
		m_isFromActiveSkill = p10;
		m_isFromGuardAttack = p11;
		m_signRestraint = p13;
		m_isIgnoreShield = p15;
		m_sourceInfo = p14;
		_0024dV = p16;
		m_extraHpBarCurIndex = p17;
	}

	public DamageInfo _0024DYA()
	{
		return new DamageInfo(m_srcActor, m_destActor, m_damgeType, m_damageSign, m_damageFlag, m_showDamage, m_damage, m_shieldDamage, m_isFromCooperate, m_isFromActiveSkill, m_isFromGuardAttack, m_directSrcActor, m_signRestraint, (m_sourceInfo != null) ? m_sourceInfo._0024dFb() : null, m_isIgnoreShield, _0024dV, m_extraHpBarCurIndex);
	}

	public bool _0024eYA()
	{
		return m_reverseDamageInfo.Count > 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = StrExt.GetStringBuilder();
		if (m_srcActor != null)
		{
			stringBuilder.AppendFormat(" src actor:{0}", m_srcActor._0024wgC());
		}
		if (m_destActor != null)
		{
			stringBuilder.AppendFormat(" dest actor:{0}", m_destActor._0024wgC());
		}
		stringBuilder.AppendFormat(" dmg:{0} dmgType:{1} dmgFlag:{2} showDmg:{3}", AllDamage, m_damgeType, m_damageFlag, m_showDamage);
		return stringBuilder.ToString();
	}
}

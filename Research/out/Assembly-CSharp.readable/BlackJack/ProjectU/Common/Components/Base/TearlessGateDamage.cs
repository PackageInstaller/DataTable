using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateDamage
{
	protected const int PercentDenominator = 10000;

	protected Fix64 PercentDenominatorFix64 = new Fix64(10000);

	protected static Dictionary<int, TearlessGateDamagePropertiesProvider> s_damageConfigPropertiesProviderDict = new Dictionary<int, TearlessGateDamagePropertiesProvider>();

	protected Random m_random;

	protected ConfigDataTearlessGateDamageInfo m_damageConf;

	protected ITearlessGateDamageEnv m_env;

	protected PropertiesCalculater m_propertiesCalculater;

	public TearlessGateDamage()
	{
	}

	public TearlessGateDamage(int p1, ITearlessGateDamageEnv p2)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p1);
		if (configDataTearlessGateDamageInfo != null)
		{
			m_random = p2._0024Tpe();
			m_env = p2;
			m_damageConf = configDataTearlessGateDamageInfo;
			m_propertiesCalculater = p2._0024XPe()._0024NqC() as PropertiesCalculater;
			TearlessGateDamagePropertiesProvider tearlessGateDamagePropertiesProvider = new TearlessGateDamagePropertiesProvider();
			tearlessGateDamagePropertiesProvider._0024Bcb(configDataTearlessGateDamageInfo);
			m_propertiesCalculater._0024nw(tearlessGateDamagePropertiesProvider);
			m_propertiesCalculater._0024nw(m_env._0024OPe());
		}
	}

	public bool _0024xMc(Grid2D p1)
	{
		int iD = m_damageConf.ID;
		ConfigDataTearlessGateDamageInfo damageConf = m_damageConf;
		int num = (int)(long)_0024fnc();
		switch (damageConf.SelectType)
		{
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_NoSelect:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid:
		{
			for (int j = 0; j < num; j++)
			{
				_0024yMc(iD, p1);
			}
			break;
		}
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Random:
		{
			p1 = _0024XMc();
			for (int k = 0; k < num; k++)
			{
				_0024yMc(iD, p1);
			}
			break;
		}
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_EveryTimeRandom:
		{
			for (int i = 0; i < num; i++)
			{
				p1 = _0024XMc();
				_0024yMc(iD, p1);
			}
			break;
		}
		default:
			return false;
		}
		return true;
	}

	protected Grid2D _0024XMc()
	{
		List<Grid2D> list = m_env._0024SPe();
		if (list.Count == 0)
		{
			return Grid2D.Null;
		}
		int index = m_random.Next(0, list.Count);
		return list.get_Item(index);
	}

	protected void _0024yMc(int p1, Grid2D p2)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return;
		}
		List<TearlessGateBattleGridInfo> list = m_env._0024tPe(configDataTearlessGateDamageInfo.DamageFormType, p2);
		if (list.Count == 0)
		{
			return;
		}
		m_env._0024qpe(p1, list);
		m_env._0024JPe(TearlessGateStageType.TearlessGateStageType_DamageBefore);
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		tearlessGateDamageUnitResultInfo.DamageId = p1;
		tearlessGateDamageUnitResultInfo.Pos = p2;
		foreach (TearlessGateBattleGridInfo item in list)
		{
			if (!item._0024Hnb())
			{
				TearlessGateDamageInfo p3 = _0024YMc(p1, item);
				tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(TearlessGateHelper._0024Rnb(p3, item));
			}
		}
		m_env._0024Ope(tearlessGateDamageUnitResultInfo);
		_0024Jnc(tearlessGateDamageUnitResultInfo);
		_0024knc(tearlessGateDamageUnitResultInfo);
		m_env._0024JPe(TearlessGateStageType.TearlessGateStageType_DamageAfter);
		m_env._0024uPe(list);
		m_env._0024Qpe(0, Grid2D.Null);
	}

	protected TearlessGateDamageInfo _0024YMc(int p1, TearlessGateBattleGridInfo p2)
	{
		m_env._0024Qpe(p1, p2.Pos);
		TearlessGateDamageInfo tearlessGateDamageInfo = _0024ZMc(p1, p2);
		_0024zMc(tearlessGateDamageInfo, p2.Pos);
		return tearlessGateDamageInfo;
	}

	protected void _0024zMc(TearlessGateDamageInfo p1, Grid2D p2)
	{
		TearlessGateMonster tearlessGateMonster = m_env._0024sPe(p2);
		if (p1 != null)
		{
			tearlessGateMonster?._0024ONc(p1);
		}
	}

	protected TearlessGateDamageInfo _0024ZMc(int p1, TearlessGateBattleGridInfo p2)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return null;
		}
		TearlessGateDamageInfo tearlessGateDamageInfo = null;
		if (_0024Hnc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_Absolute))
		{
			return _0024Anc(p1, p2);
		}
		if (_0024Hnc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_MaxHpPercent))
		{
			return _0024bnc(p1, p2);
		}
		return _0024anc(p1, p2);
	}

	protected TearlessGateDamageInfo _0024anc(int p1, TearlessGateBattleGridInfo p2)
	{
		TearlessGateDamageInfo tearlessGateDamageInfo = new TearlessGateDamageInfo();
		tearlessGateDamageInfo.Target = p2.Pos;
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p1);
		if (_0024inc(configDataTearlessGateDamageInfo))
		{
			tearlessGateDamageInfo._0024enb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Miss);
			return tearlessGateDamageInfo;
		}
		Fix64 p3 = ((!_0024Hnc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_ChasingStrike)) ? _0024dnc(configDataTearlessGateDamageInfo) : _0024Dnc(configDataTearlessGateDamageInfo));
		bool flag = _0024Inc(configDataTearlessGateDamageInfo);
		if (flag)
		{
			tearlessGateDamageInfo._0024enb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Critical);
		}
		Fix64 p4 = _0024hnc(configDataTearlessGateDamageInfo, p2._0024Jnb().ActSign);
		Fix64 p5 = _0024jnc(PropertiesId.PropertiesId_TearlessGateDamageMulti_NC);
		Fix64 p6 = m_env._0024sPe(p2.Pos)._0024qNc(PropertiesId.PropertiesId_TearlessGateTotalDamageSub);
		Fix64 p7 = Formula._0024Ig(p3, flag, _0024Gnc(), p4, p5, p6);
		tearlessGateDamageInfo.Damage = _0024Knc(p7);
		return tearlessGateDamageInfo;
	}

	protected TearlessGateDamageInfo _0024Anc(int p1, TearlessGateBattleGridInfo p2)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p1);
		return new TearlessGateDamageInfo
		{
			Target = p2.Pos,
			Damage = _0024Knc(_0024enc(configDataTearlessGateDamageInfo))
		};
	}

	protected TearlessGateDamageInfo _0024bnc(int p1, TearlessGateBattleGridInfo p2)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p1);
		return new TearlessGateDamageInfo
		{
			Target = p2.Pos,
			Damage = _0024Knc(_0024Enc(configDataTearlessGateDamageInfo, p2))
		};
	}

	protected Fix64 _0024Bnc(ConfigDataTearlessGateDamageInfo p1)
	{
		return new Fix64(p1.Damage);
	}

	protected Fix64 _0024cnc(ConfigDataTearlessGateDamageInfo p1)
	{
		return new Fix64(m_random.Next(p1.RandomDamageMin, p1.RandomDamageMax + 1));
	}

	protected Fix64 _0024Cnc(ConfigDataTearlessGateDamageInfo p1)
	{
		if (_0024Hnc(p1, TearlessGateDamageFlag.TearlessGateDamageFlag_Random))
		{
			return _0024cnc(p1);
		}
		return _0024Bnc(p1);
	}

	protected Fix64 _0024dnc(ConfigDataTearlessGateDamageInfo p1)
	{
		return _0024Cnc(p1) + _0024jnc(PropertiesId.PropertiesId_TearlessGateDamageAdd_NC);
	}

	protected Fix64 _0024Dnc(ConfigDataTearlessGateDamageInfo p1)
	{
		return _0024Cnc(p1) + _0024jnc(PropertiesId.PropertiesId_TearlessGateChasingStrikeDamageAdd_NC);
	}

	protected Fix64 _0024enc(ConfigDataTearlessGateDamageInfo p1)
	{
		return _0024Cnc(p1) + _0024jnc(PropertiesId.PropertiesId_TearlessGateAbsoluteDamageAdd_NC);
	}

	protected Fix64 _0024Enc(ConfigDataTearlessGateDamageInfo p1, TearlessGateBattleGridInfo p2)
	{
		return new Fix64(p2.MaxHp) * new Fix64(p1.Damage) / PercentDenominatorFix64;
	}

	protected Fix64 _0024fnc()
	{
		return _0024jnc(PropertiesId.PropertiesId_TearlessGateDamageCount_F);
	}

	protected Fix64 _0024Fnc()
	{
		return _0024jnc(PropertiesId.PropertiesId_TearlessGateDamageProbability_F);
	}

	protected Fix64 _0024gnc()
	{
		return _0024jnc(PropertiesId.PropertiesId_TearlessGateDamageCritical_F);
	}

	protected Fix64 _0024Gnc()
	{
		return _0024jnc(PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplier_F);
	}

	protected Fix64 _0024hnc(ConfigDataTearlessGateDamageInfo p1, ActorSign p2)
	{
		int actorSignRestraint = ActorSignMultHelper.GetActorSignRestraint(p1.Sign, p2);
		Fix64 result = Fix64.Zero;
		switch (actorSignRestraint)
		{
		case 1:
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateRestrainedMult);
			result = new Fix64(configDataConfigableConstInt2);
			result += _0024jnc(PropertiesId.PropertiesId_TearlessGateTotalSignEnhance_NC);
			break;
		}
		case -1:
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateBeRestrainedMult);
			result = new Fix64(configDataConfigableConstInt);
			break;
		}
		}
		return result;
	}

	protected static bool _0024Hnc(ConfigDataTearlessGateDamageInfo p1, TearlessGateDamageFlag p2)
	{
		return p1.HasDamageFlag(p2);
	}

	protected bool _0024inc(ConfigDataTearlessGateDamageInfo p1)
	{
		int num = (int)(long)_0024Fnc();
		if (num == 0)
		{
			return false;
		}
		return m_random.Next(10000) >= num;
	}

	protected bool _0024Inc(ConfigDataTearlessGateDamageInfo p1)
	{
		int num = (int)(long)_0024gnc();
		if (num == 0)
		{
			return false;
		}
		return m_random.Next(10000) < num;
	}

	protected Fix64 _0024jnc(PropertiesId p1)
	{
		return m_propertiesCalculater._0024LGC(p1);
	}

	private void _0024Jnc(TearlessGateDamageUnitResultInfo p1)
	{
		foreach (TearlessGateDamageViewInfo damageViewInfo in p1.DamageViewInfos)
		{
			if (damageViewInfo.Damage.Damage != 0)
			{
				m_env._0024sPe(damageViewInfo.Damage.Target)._0024UNc(TearlessGateStageType.TearlessGateStageType_MonsterOnDamageAfter, p2: false);
			}
		}
	}

	private void _0024knc(TearlessGateDamageUnitResultInfo p1)
	{
		int useFaBaoId = m_env._0024spe().UseFaBaoId;
		if (useFaBaoId == 0)
		{
			return;
		}
		int num = 0;
		foreach (ConfigDataTearlessGateFacultyEffectInfo item in m_env._0024PPe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_KillMonsterAfterDamageByHpPercent))
		{
			if (useFaBaoId == item.P1 && num < item.P2)
			{
				num = item.P2;
			}
		}
		if (num == 0)
		{
			return;
		}
		List<Grid2D> list = null;
		foreach (TearlessGateDamageViewInfo damageViewInfo in p1.DamageViewInfos)
		{
			TearlessGateMonster tearlessGateMonster = m_env._0024sPe(damageViewInfo.Damage.Target);
			if (!tearlessGateMonster._0024QNc() && tearlessGateMonster.Config.MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Boss && tearlessGateMonster.Config.MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Elite && tearlessGateMonster._0024PNc()._0024inb() < num)
			{
				if (list == null)
				{
					list = new List<Grid2D>();
				}
				list.Add(tearlessGateMonster._0024LPe());
			}
		}
		m_env._0024vPe(list);
	}

	protected int _0024Knc(Fix64 p1)
	{
		return (int)(long)(p1 + (Fix64)0.5f);
	}

	public int _0024lnc(int p1 = 0)
	{
		ConfigDataTearlessGateDamageInfo damageConf = m_damageConf;
		Fix64 p2;
		if (_0024Hnc(damageConf, TearlessGateDamageFlag.TearlessGateDamageFlag_Absolute))
		{
			p2 = _0024enc(damageConf);
		}
		else
		{
			p2 = ((!_0024Hnc(damageConf, TearlessGateDamageFlag.TearlessGateDamageFlag_MaxHpPercent)) ? _0024Lnc(damageConf.ID) : new Fix64(damageConf.Damage));
		}
		return _0024Knc(p2);
	}

	private Fix64 _0024Lnc(int p1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p1);
		Fix64 p2 = ((!_0024Hnc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_ChasingStrike)) ? _0024dnc(configDataTearlessGateDamageInfo) : _0024Dnc(configDataTearlessGateDamageInfo));
		Fix64 p3 = _0024jnc(PropertiesId.PropertiesId_TearlessGateDamageMulti_NC);
		return Formula._0024Ig(p2, p2: false, Fix64.Zero, Fix64.Zero, p3, Fix64.Zero);
	}

	public int _0024mnc()
	{
		return _0024Knc(_0024fnc());
	}
}

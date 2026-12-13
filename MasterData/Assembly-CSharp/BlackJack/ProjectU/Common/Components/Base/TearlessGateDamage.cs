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

	public TearlessGateDamage(int _1, ITearlessGateDamageEnv _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (configDataTearlessGateDamageInfo != null)
		{
			m_random = _1._0024Eoe();
			m_env = _1;
			m_damageConf = configDataTearlessGateDamageInfo;
			m_propertiesCalculater = _1._0024IOe()._0024ppC() as PropertiesCalculater;
			TearlessGateDamagePropertiesProvider tearlessGateDamagePropertiesProvider = new TearlessGateDamagePropertiesProvider();
			tearlessGateDamagePropertiesProvider._0024Wbb(configDataTearlessGateDamageInfo);
			m_propertiesCalculater._0024Lw(tearlessGateDamagePropertiesProvider);
			m_propertiesCalculater._0024Lw(m_env._0024Zoe());
		}
	}

	public bool _0024jmc(Grid2D _1)
	{
		int iD = m_damageConf.ID;
		ConfigDataTearlessGateDamageInfo damageConf = m_damageConf;
		int num = (int)(long)_0024rmc();
		switch (damageConf.SelectType)
		{
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_NoSelect:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid:
		{
			for (int j = 0; j < num; j++)
			{
				_0024kmc(iD, _1);
			}
			break;
		}
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Random:
		{
			_1 = _0024Jmc();
			for (int k = 0; k < num; k++)
			{
				_0024kmc(iD, _1);
			}
			break;
		}
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_EveryTimeRandom:
		{
			for (int i = 0; i < num; i++)
			{
				_1 = _0024Jmc();
				_0024kmc(iD, _1);
			}
			break;
		}
		default:
			return false;
		}
		return true;
	}

	protected Grid2D _0024Jmc()
	{
		List<Grid2D> list = m_env._0024DOe();
		if (list.Count == 0)
		{
			return Grid2D.Null;
		}
		int index = m_random.Next(0, list.Count);
		return list.get_Item(index);
	}

	protected void _0024kmc(int _1, Grid2D _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return;
		}
		List<TearlessGateBattleGridInfo> list = m_env._0024eOe(configDataTearlessGateDamageInfo.DamageFormType, _1);
		if (list.Count == 0)
		{
			return;
		}
		m_env._0024boe(_1, list);
		m_env._0024Uoe(TearlessGateStageType.TearlessGateStageType_DamageBefore);
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		tearlessGateDamageUnitResultInfo.DamageId = _1;
		tearlessGateDamageUnitResultInfo.Pos = _1;
		foreach (TearlessGateBattleGridInfo item in list)
		{
			if (!item._0024BMb())
			{
				TearlessGateDamageInfo tearlessGateDamageInfo = _0024Kmc(_1, item);
				tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(TearlessGateHelper._0024LMb(tearlessGateDamageInfo, item));
			}
		}
		m_env._0024ZNe(tearlessGateDamageUnitResultInfo);
		_0024Vmc(tearlessGateDamageUnitResultInfo);
		_0024wmc(tearlessGateDamageUnitResultInfo);
		m_env._0024Uoe(TearlessGateStageType.TearlessGateStageType_DamageAfter);
		m_env._0024fOe(list);
		m_env._0024Boe(0, Grid2D.Null);
	}

	protected TearlessGateDamageInfo _0024Kmc(int _1, TearlessGateBattleGridInfo _1)
	{
		m_env._0024Boe(_1, _1.Pos);
		TearlessGateDamageInfo tearlessGateDamageInfo = _0024Lmc(_1, _1);
		_0024lmc(tearlessGateDamageInfo, _1.Pos);
		return tearlessGateDamageInfo;
	}

	protected void _0024lmc(TearlessGateDamageInfo _1, Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = m_env._0024dOe(_1);
		if (_1 != null)
		{
			tearlessGateMonster?._0024Anc(_1);
		}
	}

	protected TearlessGateDamageInfo _0024Lmc(int _1, TearlessGateBattleGridInfo _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return null;
		}
		TearlessGateDamageInfo tearlessGateDamageInfo = null;
		if (_0024Tmc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_Absolute))
		{
			return _0024Mmc(_1, _1);
		}
		if (_0024Tmc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_MaxHpPercent))
		{
			return _0024nmc(_1, _1);
		}
		return _0024mmc(_1, _1);
	}

	protected TearlessGateDamageInfo _0024mmc(int _1, TearlessGateBattleGridInfo _1)
	{
		TearlessGateDamageInfo tearlessGateDamageInfo = new TearlessGateDamageInfo();
		tearlessGateDamageInfo.Target = _1.Pos;
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (_0024umc(configDataTearlessGateDamageInfo))
		{
			tearlessGateDamageInfo._0024ymb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Miss);
			return tearlessGateDamageInfo;
		}
		Fix64 fix = ((!_0024Tmc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_ChasingStrike)) ? _0024pmc(configDataTearlessGateDamageInfo) : _0024Pmc(configDataTearlessGateDamageInfo));
		bool flag = _0024Umc(configDataTearlessGateDamageInfo);
		if (flag)
		{
			tearlessGateDamageInfo._0024ymb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Critical);
		}
		Fix64 fix2 = _0024tmc(configDataTearlessGateDamageInfo, _1._0024DMb().ActSign);
		Fix64 fix3 = _0024vmc(PropertiesId.PropertiesId_TearlessGateDamageMulti_NC);
		Fix64 fix4 = m_env._0024dOe(_1.Pos)._0024cnc(PropertiesId.PropertiesId_TearlessGateTotalDamageSub);
		Fix64 fix5 = Formula._0024Ig(fix, flag, _0024Smc(), fix2, fix3, fix4);
		tearlessGateDamageInfo.Damage = _0024Wmc(fix5);
		return tearlessGateDamageInfo;
	}

	protected TearlessGateDamageInfo _0024Mmc(int _1, TearlessGateBattleGridInfo _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		return new TearlessGateDamageInfo
		{
			Target = _1.Pos,
			Damage = _0024Wmc(_0024qmc(configDataTearlessGateDamageInfo))
		};
	}

	protected TearlessGateDamageInfo _0024nmc(int _1, TearlessGateBattleGridInfo _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		return new TearlessGateDamageInfo
		{
			Target = _1.Pos,
			Damage = _0024Wmc(_0024Qmc(configDataTearlessGateDamageInfo, _1))
		};
	}

	protected Fix64 _0024Nmc(ConfigDataTearlessGateDamageInfo _1)
	{
		return new Fix64(_1.Damage);
	}

	protected Fix64 _0024omc(ConfigDataTearlessGateDamageInfo _1)
	{
		return new Fix64(m_random.Next(_1.RandomDamageMin, _1.RandomDamageMax + 1));
	}

	protected Fix64 _0024Omc(ConfigDataTearlessGateDamageInfo _1)
	{
		if (_0024Tmc(_1, TearlessGateDamageFlag.TearlessGateDamageFlag_Random))
		{
			return _0024omc(_1);
		}
		return _0024Nmc(_1);
	}

	protected Fix64 _0024pmc(ConfigDataTearlessGateDamageInfo _1)
	{
		return _0024Omc(_1) + _0024vmc(PropertiesId.PropertiesId_TearlessGateDamageAdd_NC);
	}

	protected Fix64 _0024Pmc(ConfigDataTearlessGateDamageInfo _1)
	{
		return _0024Omc(_1) + _0024vmc(PropertiesId.PropertiesId_TearlessGateChasingStrikeDamageAdd_NC);
	}

	protected Fix64 _0024qmc(ConfigDataTearlessGateDamageInfo _1)
	{
		return _0024Omc(_1) + _0024vmc(PropertiesId.PropertiesId_TearlessGateAbsoluteDamageAdd_NC);
	}

	protected Fix64 _0024Qmc(ConfigDataTearlessGateDamageInfo _1, TearlessGateBattleGridInfo _1)
	{
		return new Fix64(_1.MaxHp) * new Fix64(_1.Damage) / PercentDenominatorFix64;
	}

	protected Fix64 _0024rmc()
	{
		return _0024vmc(PropertiesId.PropertiesId_TearlessGateDamageCount_F);
	}

	protected Fix64 _0024Rmc()
	{
		return _0024vmc(PropertiesId.PropertiesId_TearlessGateDamageProbability_F);
	}

	protected Fix64 _0024smc()
	{
		return _0024vmc(PropertiesId.PropertiesId_TearlessGateDamageCritical_F);
	}

	protected Fix64 _0024Smc()
	{
		return _0024vmc(PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplier_F);
	}

	protected Fix64 _0024tmc(ConfigDataTearlessGateDamageInfo _1, ActorSign _1)
	{
		int actorSignRestraint = ActorSignMultHelper.GetActorSignRestraint(_1.Sign, _1);
		Fix64 result = Fix64.Zero;
		switch (actorSignRestraint)
		{
		case 1:
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateRestrainedMult);
			result = new Fix64(configDataConfigableConstInt2);
			result += _0024vmc(PropertiesId.PropertiesId_TearlessGateTotalSignEnhance_NC);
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

	protected static bool _0024Tmc(ConfigDataTearlessGateDamageInfo _1, TearlessGateDamageFlag _1)
	{
		return _1.HasDamageFlag(_1);
	}

	protected bool _0024umc(ConfigDataTearlessGateDamageInfo _1)
	{
		int num = (int)(long)_0024Rmc();
		if (num == 0)
		{
			return false;
		}
		return m_random.Next(10000) >= num;
	}

	protected bool _0024Umc(ConfigDataTearlessGateDamageInfo _1)
	{
		int num = (int)(long)_0024smc();
		if (num == 0)
		{
			return false;
		}
		return m_random.Next(10000) < num;
	}

	protected Fix64 _0024vmc(PropertiesId _1)
	{
		return m_propertiesCalculater._0024qFC(_1);
	}

	private void _0024Vmc(TearlessGateDamageUnitResultInfo _1)
	{
		foreach (TearlessGateDamageViewInfo damageViewInfo in _1.DamageViewInfos)
		{
			if (damageViewInfo.Damage.Damage != 0)
			{
				m_env._0024dOe(damageViewInfo.Damage.Target)._0024Gnc(TearlessGateStageType.TearlessGateStageType_MonsterOnDamageAfter, _1: false);
			}
		}
	}

	private void _0024wmc(TearlessGateDamageUnitResultInfo _1)
	{
		int useFaBaoId = m_env._0024doe().UseFaBaoId;
		if (useFaBaoId == 0)
		{
			return;
		}
		int num = 0;
		foreach (ConfigDataTearlessGateFacultyEffectInfo item in m_env._0024AOe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_KillMonsterAfterDamageByHpPercent))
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
		foreach (TearlessGateDamageViewInfo damageViewInfo in _1.DamageViewInfos)
		{
			TearlessGateMonster tearlessGateMonster = m_env._0024dOe(damageViewInfo.Damage.Target);
			if (!tearlessGateMonster._0024Cnc() && tearlessGateMonster.Config.MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Boss && tearlessGateMonster.Config.MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Elite && tearlessGateMonster._0024Bnc()._0024cMb() < num)
			{
				if (list == null)
				{
					list = new List<Grid2D>();
				}
				list.Add(tearlessGateMonster._0024Woe());
			}
		}
		m_env._0024gOe(list);
	}

	protected int _0024Wmc(Fix64 _1)
	{
		return (int)(long)(_1 + (Fix64)0.5f);
	}

	public int _0024xmc(int _1 = 0)
	{
		ConfigDataTearlessGateDamageInfo damageConf = m_damageConf;
		Fix64 fix;
		if (_0024Tmc(damageConf, TearlessGateDamageFlag.TearlessGateDamageFlag_Absolute))
		{
			fix = _0024qmc(damageConf);
		}
		else
		{
			fix = ((!_0024Tmc(damageConf, TearlessGateDamageFlag.TearlessGateDamageFlag_MaxHpPercent)) ? _0024Xmc(damageConf.ID) : new Fix64(damageConf.Damage));
		}
		return _0024Wmc(fix);
	}

	private Fix64 _0024Xmc(int _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		Fix64 fix = ((!_0024Tmc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_ChasingStrike)) ? _0024pmc(configDataTearlessGateDamageInfo) : _0024Pmc(configDataTearlessGateDamageInfo));
		Fix64 fix2 = _0024vmc(PropertiesId.PropertiesId_TearlessGateDamageMulti_NC);
		return Formula._0024Ig(fix, _1: false, Fix64.Zero, Fix64.Zero, fix2, Fix64.Zero);
	}

	public int _0024ymc()
	{
		return _0024Wmc(_0024rmc());
	}
}

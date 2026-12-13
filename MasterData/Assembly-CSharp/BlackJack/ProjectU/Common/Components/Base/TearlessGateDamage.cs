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
			m_random = _1._0024SHe();
			m_env = _1;
			m_damageConf = configDataTearlessGateDamageInfo;
			m_propertiesCalculater = _1._0024Wie()._0024SKC() as PropertiesCalculater;
			TearlessGateDamagePropertiesProvider tearlessGateDamagePropertiesProvider = new TearlessGateDamagePropertiesProvider();
			tearlessGateDamagePropertiesProvider._0024vbb(configDataTearlessGateDamageInfo);
			m_propertiesCalculater._0024mw(tearlessGateDamagePropertiesProvider);
			m_propertiesCalculater._0024mw(m_env._0024Nie());
		}
	}

	public bool _0024JJc(Grid2D _1)
	{
		int iD = m_damageConf.ID;
		ConfigDataTearlessGateDamageInfo damageConf = m_damageConf;
		int num = (int)(long)_0024RJc();
		switch (damageConf.SelectType)
		{
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_NoSelect:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid:
		{
			for (int j = 0; j < num; j++)
			{
				_0024KJc(iD, _1);
			}
			break;
		}
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Random:
		{
			_1 = _0024kJc();
			for (int k = 0; k < num; k++)
			{
				_0024KJc(iD, _1);
			}
			break;
		}
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_EveryTimeRandom:
		{
			for (int i = 0; i < num; i++)
			{
				_1 = _0024kJc();
				_0024KJc(iD, _1);
			}
			break;
		}
		default:
			return false;
		}
		return true;
	}

	protected Grid2D _0024kJc()
	{
		List<Grid2D> list = m_env._0024Rie();
		if (list.Count == 0)
		{
			return Grid2D.Null;
		}
		int index = m_random.Next(0, list.Count);
		return list.get_Item(index);
	}

	protected void _0024KJc(int _1, Grid2D _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return;
		}
		List<TearlessGateBattleGridInfo> list = m_env._0024sie(configDataTearlessGateDamageInfo.DamageFormType, _1);
		if (list.Count == 0)
		{
			return;
		}
		m_env._0024pHe(_1, list);
		m_env._0024Iie(TearlessGateStageType.TearlessGateStageType_DamageBefore);
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		tearlessGateDamageUnitResultInfo.DamageId = _1;
		tearlessGateDamageUnitResultInfo.Pos = _1;
		foreach (TearlessGateBattleGridInfo item in list)
		{
			if (!item._0024ymb())
			{
				TearlessGateDamageInfo tearlessGateDamageInfo = _0024lJc(_1, item);
				tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(TearlessGateHelper._0024iMb(tearlessGateDamageInfo, item));
			}
		}
		m_env._0024NHe(tearlessGateDamageUnitResultInfo);
		_0024wJc(tearlessGateDamageUnitResultInfo);
		_0024WJc(tearlessGateDamageUnitResultInfo);
		m_env._0024Iie(TearlessGateStageType.TearlessGateStageType_DamageAfter);
		m_env._0024tie(list);
		m_env._0024PHe(0, Grid2D.Null);
	}

	protected TearlessGateDamageInfo _0024lJc(int _1, TearlessGateBattleGridInfo _1)
	{
		m_env._0024PHe(_1, _1.Pos);
		TearlessGateDamageInfo tearlessGateDamageInfo = _0024mJc(_1, _1);
		_0024LJc(tearlessGateDamageInfo, _1.Pos);
		return tearlessGateDamageInfo;
	}

	protected void _0024LJc(TearlessGateDamageInfo _1, Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = m_env._0024rie(_1);
		if (_1 != null)
		{
			tearlessGateMonster?._0024bKc(_1);
		}
	}

	protected TearlessGateDamageInfo _0024mJc(int _1, TearlessGateBattleGridInfo _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return null;
		}
		TearlessGateDamageInfo tearlessGateDamageInfo = null;
		if (_0024uJc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_Absolute))
		{
			return _0024nJc(_1, _1);
		}
		if (_0024uJc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_MaxHpPercent))
		{
			return _0024NJc(_1, _1);
		}
		return _0024MJc(_1, _1);
	}

	protected TearlessGateDamageInfo _0024MJc(int _1, TearlessGateBattleGridInfo _1)
	{
		TearlessGateDamageInfo tearlessGateDamageInfo = new TearlessGateDamageInfo();
		tearlessGateDamageInfo.Target = _1.Pos;
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (_0024UJc(configDataTearlessGateDamageInfo))
		{
			tearlessGateDamageInfo._0024Umb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Miss);
			return tearlessGateDamageInfo;
		}
		Fix64 fix = ((!_0024uJc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_ChasingStrike)) ? _0024PJc(configDataTearlessGateDamageInfo) : _0024qJc(configDataTearlessGateDamageInfo));
		bool flag = _0024vJc(configDataTearlessGateDamageInfo);
		if (flag)
		{
			tearlessGateDamageInfo._0024Umb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Critical);
		}
		Fix64 fix2 = _0024TJc(configDataTearlessGateDamageInfo, _1._0024aMb().ActSign);
		Fix64 fix3 = _0024VJc(PropertiesId.PropertiesId_TearlessGateDamageMulti_NC);
		Fix64 fix4 = m_env._0024rie(_1.Pos)._0024CKc(PropertiesId.PropertiesId_TearlessGateTotalDamageSub);
		Fix64 fix5 = Formula._0024ig(fix, flag, _0024tJc(), fix2, fix3, fix4);
		tearlessGateDamageInfo.Damage = _0024xJc(fix5);
		return tearlessGateDamageInfo;
	}

	protected TearlessGateDamageInfo _0024nJc(int _1, TearlessGateBattleGridInfo _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		return new TearlessGateDamageInfo
		{
			Target = _1.Pos,
			Damage = _0024xJc(_0024QJc(configDataTearlessGateDamageInfo))
		};
	}

	protected TearlessGateDamageInfo _0024NJc(int _1, TearlessGateBattleGridInfo _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		return new TearlessGateDamageInfo
		{
			Target = _1.Pos,
			Damage = _0024xJc(_0024rJc(configDataTearlessGateDamageInfo, _1))
		};
	}

	protected Fix64 _0024oJc(ConfigDataTearlessGateDamageInfo _1)
	{
		return new Fix64(_1.Damage);
	}

	protected Fix64 _0024OJc(ConfigDataTearlessGateDamageInfo _1)
	{
		return new Fix64(m_random.Next(_1.RandomDamageMin, _1.RandomDamageMax + 1));
	}

	protected Fix64 _0024pJc(ConfigDataTearlessGateDamageInfo _1)
	{
		if (_0024uJc(_1, TearlessGateDamageFlag.TearlessGateDamageFlag_Random))
		{
			return _0024OJc(_1);
		}
		return _0024oJc(_1);
	}

	protected Fix64 _0024PJc(ConfigDataTearlessGateDamageInfo _1)
	{
		return _0024pJc(_1) + _0024VJc(PropertiesId.PropertiesId_TearlessGateDamageAdd_NC);
	}

	protected Fix64 _0024qJc(ConfigDataTearlessGateDamageInfo _1)
	{
		return _0024pJc(_1) + _0024VJc(PropertiesId.PropertiesId_TearlessGateChasingStrikeDamageAdd_NC);
	}

	protected Fix64 _0024QJc(ConfigDataTearlessGateDamageInfo _1)
	{
		return _0024pJc(_1) + _0024VJc(PropertiesId.PropertiesId_TearlessGateAbsoluteDamageAdd_NC);
	}

	protected Fix64 _0024rJc(ConfigDataTearlessGateDamageInfo _1, TearlessGateBattleGridInfo _1)
	{
		return new Fix64(_1.MaxHp) * new Fix64(_1.Damage) / PercentDenominatorFix64;
	}

	protected Fix64 _0024RJc()
	{
		return _0024VJc(PropertiesId.PropertiesId_TearlessGateDamageCount_F);
	}

	protected Fix64 _0024sJc()
	{
		return _0024VJc(PropertiesId.PropertiesId_TearlessGateDamageProbability_F);
	}

	protected Fix64 _0024SJc()
	{
		return _0024VJc(PropertiesId.PropertiesId_TearlessGateDamageCritical_F);
	}

	protected Fix64 _0024tJc()
	{
		return _0024VJc(PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplier_F);
	}

	protected Fix64 _0024TJc(ConfigDataTearlessGateDamageInfo _1, ActorSign _1)
	{
		int actorSignRestraint = ActorSignMultHelper.GetActorSignRestraint(_1.Sign, _1);
		Fix64 result = Fix64.Zero;
		switch (actorSignRestraint)
		{
		case 1:
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateRestrainedMult);
			result = new Fix64(configDataConfigableConstInt2);
			result += _0024VJc(PropertiesId.PropertiesId_TearlessGateTotalSignEnhance_NC);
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

	protected static bool _0024uJc(ConfigDataTearlessGateDamageInfo _1, TearlessGateDamageFlag _1)
	{
		return _1.HasDamageFlag(_1);
	}

	protected bool _0024UJc(ConfigDataTearlessGateDamageInfo _1)
	{
		int num = (int)(long)_0024sJc();
		if (num == 0)
		{
			return false;
		}
		return m_random.Next(10000) >= num;
	}

	protected bool _0024vJc(ConfigDataTearlessGateDamageInfo _1)
	{
		int num = (int)(long)_0024SJc();
		if (num == 0)
		{
			return false;
		}
		return m_random.Next(10000) < num;
	}

	protected Fix64 _0024VJc(PropertiesId _1)
	{
		return m_propertiesCalculater._0024ubC(_1);
	}

	private void _0024wJc(TearlessGateDamageUnitResultInfo _1)
	{
		foreach (TearlessGateDamageViewInfo damageViewInfo in _1.DamageViewInfos)
		{
			if (damageViewInfo.Damage.Damage != 0)
			{
				m_env._0024rie(damageViewInfo.Damage.Target)._0024hKc(TearlessGateStageType.TearlessGateStageType_MonsterOnDamageAfter, _1: false);
			}
		}
	}

	private void _0024WJc(TearlessGateDamageUnitResultInfo _1)
	{
		int useFaBaoId = m_env._0024rHe().UseFaBaoId;
		if (useFaBaoId == 0)
		{
			return;
		}
		int num = 0;
		foreach (ConfigDataTearlessGateFacultyEffectInfo item in m_env._0024Oie(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_KillMonsterAfterDamageByHpPercent))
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
			TearlessGateMonster tearlessGateMonster = m_env._0024rie(damageViewInfo.Damage.Target);
			if (!tearlessGateMonster._0024dKc() && tearlessGateMonster.Config.MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Boss && tearlessGateMonster.Config.MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Elite && tearlessGateMonster._0024cKc()._0024Ymb() < num)
			{
				if (list == null)
				{
					list = new List<Grid2D>();
				}
				list.Add(tearlessGateMonster._0024Kie());
			}
		}
		m_env._0024uie(list);
	}

	protected int _0024xJc(Fix64 _1)
	{
		return (int)(long)(_1 + (Fix64)0.5f);
	}

	public int _0024XJc(int _1 = 0)
	{
		ConfigDataTearlessGateDamageInfo damageConf = m_damageConf;
		Fix64 fix;
		if (_0024uJc(damageConf, TearlessGateDamageFlag.TearlessGateDamageFlag_Absolute))
		{
			fix = _0024QJc(damageConf);
		}
		else
		{
			fix = ((!_0024uJc(damageConf, TearlessGateDamageFlag.TearlessGateDamageFlag_MaxHpPercent)) ? _0024yJc(damageConf.ID) : new Fix64(damageConf.Damage));
		}
		return _0024xJc(fix);
	}

	private Fix64 _0024yJc(int _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		Fix64 fix = ((!_0024uJc(configDataTearlessGateDamageInfo, TearlessGateDamageFlag.TearlessGateDamageFlag_ChasingStrike)) ? _0024PJc(configDataTearlessGateDamageInfo) : _0024qJc(configDataTearlessGateDamageInfo));
		Fix64 fix2 = _0024VJc(PropertiesId.PropertiesId_TearlessGateDamageMulti_NC);
		return Formula._0024ig(fix, _1: false, Fix64.Zero, Fix64.Zero, fix2, Fix64.Zero);
	}

	public int _0024YJc()
	{
		return _0024xJc(_0024RJc());
	}
}

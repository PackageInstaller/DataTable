using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleCompExploreLevel : BattleCompBase, IBattleCompExploreLevel, IBattleExploreLevel, IBattleCompBase, IBattleEventProcessor
{
	private int _0024Ex;

	private int _0024fx;

	private int _0024Fx;

	private int _0024gx;

	protected BattleCompSelectBuf m_compSceneSelectBuf;

	protected IBattleCompReferee m_compReferee;

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected ConfigDataCTriditionalStyleEntryInfo m_entryConfig;

	protected Fix64 m_expCharCountCoef;

	public BattleCompExploreLevel(IBattleCompOwner _1, ConfigDataCTriditionalStyleEntryInfo _1)
		: base(_1)
	{
		m_entryConfig = _1;
	}

	public int _0024eEd()
	{
		return _0024Ex;
	}

	public int _0024EEd()
	{
		return _0024fx;
	}

	public int _0024fEd()
	{
		return _0024Fx;
	}

	public int _0024FEd()
	{
		return _0024gx;
	}

	public void _0024gEd(bool _1)
	{
		_0024gx++;
		m_owner._0024qCd()._0024IAb(_0024gx, _1);
		DebugUtility._0024qdb("StartCTriditionalStyleNextWave, wave:{0} isBoss:{1}", _0024gx, _1);
	}

	public void _0024KUC(BattleEvent _1)
	{
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			_0024Acb(battleEventOnActorDie);
			break;
		}
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024bcb();
			break;
		}
	}

	public void _0024oGd(int _1, int _1, BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 > 0)
		{
			_0024fx += _1;
			if (_1 != null)
			{
				ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024Ex + 1);
				bool flag = _0024fx >= configDataCTriditionalStyleExploerLevelUpInfo.Exp;
				bool flag2 = true;
				if (_1 != null)
				{
					flag2 = !_1._0024HFC() || _1._0024MFC();
				}
				m_owner._0024qCd()._0024iAb(_1, _1, flag, _1._0024lFC(), flag2);
				m_compProcessQueue._0024WDC();
			}
			_0024Ccb();
		}
		else
		{
			_0024fx += _1;
			if (_0024fx < 0)
			{
				_0024fx = 0;
			}
		}
	}

	private void _0024Acb(BattleEventOnActorDie _1)
	{
		if (_1 == null)
		{
			return;
		}
		BattleActorChar deadActor = _1.DeadActor;
		if (deadActor == null)
		{
			return;
		}
		ConfigDataCTriditionalStyleCharacterExpInfo configDataCTriditionalStyleCharacterExpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleCharacterExpInfo(deadActor._0024MIC());
		if (configDataCTriditionalStyleCharacterExpInfo == null)
		{
			DebugUtility._0024Qdb("Char:{0} dead, no config in CTriditionalStyleCharacterExpInfo", deadActor._0024MIC());
			return;
		}
		if (configDataCTriditionalStyleCharacterExpInfo.KillBufGroupList.Count > 0)
		{
			m_compSceneSelectBuf._0024pGd(_0024Ex, _1: false, configDataCTriditionalStyleCharacterExpInfo.KillBufGroupList);
		}
		int num = _0024Bcb(configDataCTriditionalStyleCharacterExpInfo.KillScore);
		_0024Fx += num;
		_0024oGd(_0024ccb(configDataCTriditionalStyleCharacterExpInfo.KillExp), num, deadActor, _1.AttackActor);
	}

	private void _0024bcb()
	{
		int num = m_owner._0024RCd()._0024uxC(ControllerId.ControllerId_AttackPlayer0) - 1;
		if (num >= 0 && num < m_entryConfig.ExpCharCountCoef.Count)
		{
			m_expCharCountCoef = new Fix64(m_entryConfig.ExpCharCountCoef.get_Item(num));
		}
		else
		{
			m_expCharCountCoef = Formula.Fix64_100;
		}
	}

	private int _0024Bcb(int _1)
	{
		ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024Ex + 1);
		if (configDataCTriditionalStyleExploerLevelUpInfo != null && configDataCTriditionalStyleExploerLevelUpInfo.ExtraKillScorePercent > 0)
		{
			Fix64 fix = new Fix64(_1) * new Fix64(configDataCTriditionalStyleExploerLevelUpInfo.ExtraKillScorePercent) / Formula.Fix64_100;
			_1 += (int)(long)fix;
		}
		ConfigDataCTriditionalStyleWaveInfo configDataCTriditionalStyleWaveInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleWaveInfo(_0024gx);
		if (configDataCTriditionalStyleWaveInfo != null && configDataCTriditionalStyleWaveInfo.ExtraKillScorePercent > 0)
		{
			Fix64 fix2 = new Fix64(_1) * new Fix64(configDataCTriditionalStyleWaveInfo.ExtraKillScorePercent) / Formula.Fix64_100;
			_1 += (int)(long)fix2;
		}
		return _1;
	}

	private int _0024ccb(int _1)
	{
		ConfigDataCTriditionalStyleWaveInfo configDataCTriditionalStyleWaveInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleWaveInfo(_0024gx);
		if (configDataCTriditionalStyleWaveInfo != null && configDataCTriditionalStyleWaveInfo.ExtraExpPercent > 0)
		{
			Fix64 fix = new Fix64(_1) * new Fix64(configDataCTriditionalStyleWaveInfo.ExtraExpPercent) / Formula.Fix64_100;
			_1 += (int)(long)fix;
		}
		if (m_expCharCountCoef != Formula.Fix64_100)
		{
			_1 = (int)(long)(new Fix64(_1) * m_expCharCountCoef / Formula.Fix64_100);
		}
		return _1;
	}

	private bool _0024Ccb()
	{
		bool result = false;
		while (true)
		{
			ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024Ex + 1);
			if (_0024fx < configDataCTriditionalStyleExploerLevelUpInfo.Exp)
			{
				break;
			}
			_0024fx -= configDataCTriditionalStyleExploerLevelUpInfo.Exp;
			_0024Ex++;
			m_compSceneSelectBuf._0024pGd(_0024Ex, true);
			result = true;
		}
		return result;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_compReferee = m_owner._0024UCd();
		m_compProcessQueue = m_owner._0024qCd();
		m_compSceneSelectBuf = m_owner._0024Fdd() as BattleCompSelectBuf;
		if (m_compSceneSelectBuf == null)
		{
			return false;
		}
		return true;
	}
}

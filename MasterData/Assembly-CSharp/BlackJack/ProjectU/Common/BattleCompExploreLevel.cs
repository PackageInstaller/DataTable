using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleCompExploreLevel : BattleCompBase, IBattleCompExploreLevel, IBattleExploreLevel, IBattleCompBase, IBattleEventProcessor
{
	private int _0024Bx;

	private int _0024cx;

	private int _0024Cx;

	private int _0024dx;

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

	public int _0024cad()
	{
		return _0024Bx;
	}

	public int _0024Cad()
	{
		return _0024cx;
	}

	public int _0024dad()
	{
		return _0024Cx;
	}

	public int _0024Dad()
	{
		return _0024dx;
	}

	public void _0024ead(bool _1)
	{
		_0024dx++;
		m_owner._0024oyC()._0024hAb(_0024dx, _1);
		DebugUtility._0024Odb("StartCTriditionalStyleNextWave, wave:{0} isBoss:{1}", _0024dx, _1);
	}

	public void _0024iqC(BattleEvent _1)
	{
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			_0024zBb(battleEventOnActorDie);
			break;
		}
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024ZBb();
			break;
		}
	}

	public void _0024mcd(int _1, int _1, BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 > 0)
		{
			_0024cx += _1;
			if (_1 != null)
			{
				ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024Bx + 1);
				bool flag = _0024cx >= configDataCTriditionalStyleExploerLevelUpInfo.Exp;
				bool flag2 = true;
				if (_1 != null)
				{
					flag2 = !_1._0024LbC() || _1._0024QbC();
				}
				m_owner._0024oyC()._0024GAb(_1, _1, flag, _1._0024pbC(), flag2);
				m_compProcessQueue._0024AZc();
			}
			_0024bcb();
		}
		else
		{
			_0024cx += _1;
			if (_0024cx < 0)
			{
				_0024cx = 0;
			}
		}
	}

	private void _0024zBb(BattleEventOnActorDie _1)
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
		ConfigDataCTriditionalStyleCharacterExpInfo configDataCTriditionalStyleCharacterExpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleCharacterExpInfo(deadActor._0024QeC());
		if (configDataCTriditionalStyleCharacterExpInfo == null)
		{
			DebugUtility._0024pdb("Char:{0} dead, no config in CTriditionalStyleCharacterExpInfo", deadActor._0024QeC());
			return;
		}
		if (configDataCTriditionalStyleCharacterExpInfo.KillBufGroupList.Count > 0)
		{
			m_compSceneSelectBuf._0024ncd(_0024Bx, _1: false, configDataCTriditionalStyleCharacterExpInfo.KillBufGroupList);
		}
		int num = _0024acb(configDataCTriditionalStyleCharacterExpInfo.KillScore);
		_0024Cx += num;
		_0024mcd(_0024Acb(configDataCTriditionalStyleCharacterExpInfo.KillExp), num, deadActor, _1.AttackActor);
	}

	private void _0024ZBb()
	{
		int num = m_owner._0024PyC()._0024RSC(ControllerId.ControllerId_AttackPlayer0) - 1;
		if (num >= 0 && num < m_entryConfig.ExpCharCountCoef.Count)
		{
			m_expCharCountCoef = new Fix64(m_entryConfig.ExpCharCountCoef.get_Item(num));
		}
		else
		{
			m_expCharCountCoef = Formula.Fix64_100;
		}
	}

	private int _0024acb(int _1)
	{
		ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024Bx + 1);
		if (configDataCTriditionalStyleExploerLevelUpInfo != null && configDataCTriditionalStyleExploerLevelUpInfo.ExtraKillScorePercent > 0)
		{
			Fix64 fix = new Fix64(_1) * new Fix64(configDataCTriditionalStyleExploerLevelUpInfo.ExtraKillScorePercent) / Formula.Fix64_100;
			_1 += (int)(long)fix;
		}
		ConfigDataCTriditionalStyleWaveInfo configDataCTriditionalStyleWaveInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleWaveInfo(_0024dx);
		if (configDataCTriditionalStyleWaveInfo != null && configDataCTriditionalStyleWaveInfo.ExtraKillScorePercent > 0)
		{
			Fix64 fix2 = new Fix64(_1) * new Fix64(configDataCTriditionalStyleWaveInfo.ExtraKillScorePercent) / Formula.Fix64_100;
			_1 += (int)(long)fix2;
		}
		return _1;
	}

	private int _0024Acb(int _1)
	{
		ConfigDataCTriditionalStyleWaveInfo configDataCTriditionalStyleWaveInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleWaveInfo(_0024dx);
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

	private bool _0024bcb()
	{
		bool result = false;
		while (true)
		{
			ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024Bx + 1);
			if (_0024cx < configDataCTriditionalStyleExploerLevelUpInfo.Exp)
			{
				break;
			}
			_0024cx -= configDataCTriditionalStyleExploerLevelUpInfo.Exp;
			_0024Bx++;
			m_compSceneSelectBuf._0024ncd(_0024Bx, true);
			result = true;
		}
		return result;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_compReferee = m_owner._0024SyC();
		m_compProcessQueue = m_owner._0024oyC();
		m_compSceneSelectBuf = m_owner._0024DYC() as BattleCompSelectBuf;
		if (m_compSceneSelectBuf == null)
		{
			return false;
		}
		return true;
	}
}

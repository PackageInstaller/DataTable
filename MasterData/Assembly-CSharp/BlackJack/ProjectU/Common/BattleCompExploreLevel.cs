using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleCompExploreLevel : BattleCompBase, IBattleCompExploreLevel, IBattleExploreLevel, IBattleCompBase, IBattleEventProcessor
{
	private int _0024vx;

	private int _0024Vx;

	private int _0024wx;

	private int _0024Wx;

	protected BattleCompSelectBuf m_compSceneSelectBuf;

	protected IBattleCompReferee m_compReferee;

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected ConfigDataCTriditionalStyleEntryInfo m_entryConfig;

	protected Fix64 m_expCharCountCoef;

	public BattleCompExploreLevel(IBattleCompOwner p1, ConfigDataCTriditionalStyleEntryInfo p2)
		: base(p1)
	{
		m_entryConfig = p2;
	}

	public int _0024gFd()
	{
		return _0024vx;
	}

	public int _0024GFd()
	{
		return _0024Vx;
	}

	public int _0024hFd()
	{
		return _0024wx;
	}

	public int _0024HFd()
	{
		return _0024Wx;
	}

	public void _0024iFd(bool p1)
	{
		_0024Wx++;
		m_owner._0024sDd()._0024Nbb(_0024Wx, p1);
		DebugUtility._0024VDb("StartCTriditionalStyleNextWave, wave:{0} isBoss:{1}", _0024Wx, p1);
	}

	public void _0024lVC(BattleEvent p1)
	{
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie p2 = p1 as BattleEventOnActorDie;
			_0024FCb(p2);
			break;
		}
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024gCb();
			break;
		}
	}

	public void _0024qHd(int p1, int p2, BattleActorBase p3, BattleActorBase p4)
	{
		if (p1 > 0)
		{
			_0024Vx += p1;
			if (p3 != null)
			{
				ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024vx + 1);
				bool p5 = _0024Vx >= configDataCTriditionalStyleExploerLevelUpInfo.Exp;
				bool p6 = true;
				if (p4 != null)
				{
					p6 = !p4._0024dGC() || p4._0024iGC();
				}
				m_owner._0024sDd()._0024nbb(p1, p2, p5, p3._0024GGC(), p6);
				m_compProcessQueue._0024REC();
			}
			_0024HCb();
		}
		else
		{
			_0024Vx += p1;
			if (_0024Vx < 0)
			{
				_0024Vx = 0;
			}
		}
	}

	private void _0024FCb(BattleEventOnActorDie p1)
	{
		if (p1 == null)
		{
			return;
		}
		BattleActorChar deadActor = p1.DeadActor;
		if (deadActor == null)
		{
			return;
		}
		ConfigDataCTriditionalStyleCharacterExpInfo configDataCTriditionalStyleCharacterExpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleCharacterExpInfo(deadActor._0024IJC());
		if (configDataCTriditionalStyleCharacterExpInfo == null)
		{
			DebugUtility._0024wDb("Char:{0} dead, no config in CTriditionalStyleCharacterExpInfo", deadActor._0024IJC());
			return;
		}
		if (configDataCTriditionalStyleCharacterExpInfo.KillBufGroupList.Count > 0)
		{
			m_compSceneSelectBuf._0024rHd(_0024vx, p2: false, configDataCTriditionalStyleCharacterExpInfo.KillBufGroupList);
		}
		int num = _0024GCb(configDataCTriditionalStyleCharacterExpInfo.KillScore);
		_0024wx += num;
		_0024qHd(_0024hCb(configDataCTriditionalStyleCharacterExpInfo.KillExp), num, deadActor, p1.AttackActor);
	}

	private void _0024gCb()
	{
		int num = m_owner._0024TDd()._0024UyC(ControllerId.ControllerId_AttackPlayer0) - 1;
		if (num >= 0 && num < m_entryConfig.ExpCharCountCoef.Count)
		{
			m_expCharCountCoef = new Fix64(m_entryConfig.ExpCharCountCoef.get_Item(num));
		}
		else
		{
			m_expCharCountCoef = Formula.Fix64_100;
		}
	}

	private int _0024GCb(int p1)
	{
		ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024vx + 1);
		if (configDataCTriditionalStyleExploerLevelUpInfo != null && configDataCTriditionalStyleExploerLevelUpInfo.ExtraKillScorePercent > 0)
		{
			Fix64 fix = new Fix64(p1) * new Fix64(configDataCTriditionalStyleExploerLevelUpInfo.ExtraKillScorePercent) / Formula.Fix64_100;
			p1 += (int)(long)fix;
		}
		ConfigDataCTriditionalStyleWaveInfo configDataCTriditionalStyleWaveInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleWaveInfo(_0024Wx);
		if (configDataCTriditionalStyleWaveInfo != null && configDataCTriditionalStyleWaveInfo.ExtraKillScorePercent > 0)
		{
			Fix64 fix2 = new Fix64(p1) * new Fix64(configDataCTriditionalStyleWaveInfo.ExtraKillScorePercent) / Formula.Fix64_100;
			p1 += (int)(long)fix2;
		}
		return p1;
	}

	private int _0024hCb(int p1)
	{
		ConfigDataCTriditionalStyleWaveInfo configDataCTriditionalStyleWaveInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleWaveInfo(_0024Wx);
		if (configDataCTriditionalStyleWaveInfo != null && configDataCTriditionalStyleWaveInfo.ExtraExpPercent > 0)
		{
			Fix64 fix = new Fix64(p1) * new Fix64(configDataCTriditionalStyleWaveInfo.ExtraExpPercent) / Formula.Fix64_100;
			p1 += (int)(long)fix;
		}
		if (m_expCharCountCoef != Formula.Fix64_100)
		{
			p1 = (int)(long)(new Fix64(p1) * m_expCharCountCoef / Formula.Fix64_100);
		}
		return p1;
	}

	private bool _0024HCb()
	{
		bool result = false;
		while (true)
		{
			ConfigDataCTriditionalStyleExploerLevelUpInfo configDataCTriditionalStyleExploerLevelUpInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExploerLevelUpInfo(_0024vx + 1);
			if (_0024Vx < configDataCTriditionalStyleExploerLevelUpInfo.Exp)
			{
				break;
			}
			_0024Vx -= configDataCTriditionalStyleExploerLevelUpInfo.Exp;
			_0024vx++;
			m_compSceneSelectBuf._0024rHd(_0024vx, p2: true);
			result = true;
		}
		return result;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_compReferee = m_owner._0024WDd();
		m_compProcessQueue = m_owner._0024sDd();
		m_compSceneSelectBuf = m_owner._0024Hed() as BattleCompSelectBuf;
		if (m_compSceneSelectBuf == null)
		{
			return false;
		}
		return true;
	}
}

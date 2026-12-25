using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4CTriditionalStyle : Battle4SinglePlayer
{
	protected IBattleCompExploreLevel m_compExploreLevel;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private ConfigDataCTriditionalStyleEntryInfo _0024QV;

	private ConfigDataCTriditionalStyleLevelInfo _0024rV;

	private int _0024RV;

	public Battle4CTriditionalStyle(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	public Battle4CTriditionalStyle(BattleRecordExtraInfo p1, IPropertiesCalculaterPool p2 = null)
		: base(p2)
	{
		if (p1 != null && p1 is BattleRecordCTriditionalStyleExtraInfo battleRecordCTriditionalStyleExtraInfo)
		{
			_0024QV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(battleRecordCTriditionalStyleExtraInfo.m_entryId);
			_0024rV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(battleRecordCTriditionalStyleExtraInfo.m_levelId);
			_0024RV = battleRecordCTriditionalStyleExtraInfo.m_initSecretId;
		}
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (p1.m_battleParams.Count > 1)
		{
			int p2 = p1.m_battleParams.get_Item(0);
			_0024QV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(p2);
			int p3 = p1.m_battleParams.get_Item(1);
			_0024rV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(p3);
		}
		if (p1.m_battleParams.Count > 2)
		{
			_0024RV = p1.m_battleParams.get_Item(2);
		}
		if (_0024QV == null)
		{
			DebugUtility._0024WDb("Battle4CTriditionalStyle OnInit failed, m_entryConfig == null");
			return false;
		}
		if (_0024rV == null)
		{
			DebugUtility._0024WDb("Battle4CTriditionalStyle OnInit failed, m_levelConfig == null");
			return false;
		}
		if (!base._0024dDd(p1))
		{
			return false;
		}
		_0024pzA();
		return true;
	}

	protected override void _0024DDd()
	{
		m_compExploreLevel = new BattleCompExploreLevel(this, _0024QV);
		m_compList.Add(m_compExploreLevel);
		m_compSelectBuf = new BattleCompSelectBuf(this, _0024rV.BufGroupList, _0024QV.LevelUpBufCount, _0024RV);
		m_compList.Add(m_compSelectBuf);
	}

	public override BattleResultStatInfo _0024iDd()
	{
		BattleResultStatInfo battleResultStatInfo = base._0024iDd();
		battleResultStatInfo.m_cTriditionalStyleStatisticsInfo = new CTriditionalStyleStatisticsInfo
		{
			TotalWave = _0024HFd(),
			ExploreLevel = _0024gFd(),
			TotalScore = _0024hFd(),
			WeaponBufNum = _0024IFd(CTriditionalStyleBufType.CTriditionalStyleBufType_Weapon),
			SecretItemBufNum = _0024IFd(CTriditionalStyleBufType.CTriditionalStyleBufType_SecretItem),
			HighLevelBufNum = _0024IFd(CTriditionalStyleBufType.CTriditionalStyleBufType_HighLevel)
		};
		return battleResultStatInfo;
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetup4TriditionalStyle(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024QV.ID);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4CTriditionalStyle(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompSceneActionHandler _0024NDd()
	{
		return new BattleCompSceneActionHandler4CTriditionalStyle(this);
	}

	protected override BattleCompEventDispatcher _0024oDd()
	{
		return new BattleCompEventDispatcher4CTriditionalStyle(this);
	}

	protected override BattleCompChoose _0024ODd()
	{
		return new BattleCompChoose4CTriditionalStyle(this);
	}

	public override IBattleCompExploreLevel _0024hed()
	{
		return m_compExploreLevel;
	}

	public override IBattleCompSelectBuf _0024Hed()
	{
		return m_compSelectBuf;
	}

	public override int _0024gFd()
	{
		return m_compExploreLevel._0024gFd();
	}

	public override int _0024GFd()
	{
		return m_compExploreLevel._0024GFd();
	}

	public override int _0024hFd()
	{
		return m_compExploreLevel._0024hFd();
	}

	public override int _0024HFd()
	{
		return m_compExploreLevel._0024HFd();
	}

	public override void _0024iFd(bool p1)
	{
		m_compExploreLevel._0024iFd(p1);
	}

	public override int _0024IFd(CTriditionalStyleBufType p1)
	{
		return m_compSelectBuf._0024IFd(p1);
	}

	public override int _0024jFd()
	{
		return m_compSelectBuf._0024jFd();
	}

	public override List<ConfigDataCTriditionalStyleBufInfo> _0024JFd()
	{
		return m_compSelectBuf._0024JFd();
	}

	public override void _0024cEd(int p1)
	{
		m_compExploreLevel._0024qHd(p1);
	}

	private void _0024pzA()
	{
		if (m_compRecord._0024YBd().m_extraInfo == null)
		{
			BattleRecordCTriditionalStyleExtraInfo extraInfo = new BattleRecordCTriditionalStyleExtraInfo
			{
				m_entryId = _0024QV.ID,
				m_levelId = _0024rV.ID,
				m_initSecretId = _0024RV
			};
			m_compRecord._0024YBd().m_extraInfo = extraInfo;
		}
	}
}

using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4CTriditionalStyle : Battle4SinglePlayer
{
	protected IBattleCompExploreLevel m_compExploreLevel;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private ConfigDataCTriditionalStyleEntryInfo _0024eV;

	private ConfigDataCTriditionalStyleLevelInfo _0024EV;

	private int _0024fV;

	public Battle4CTriditionalStyle(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4CTriditionalStyle(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordCTriditionalStyleExtraInfo battleRecordCTriditionalStyleExtraInfo)
		{
			_0024eV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(battleRecordCTriditionalStyleExtraInfo.m_entryId);
			_0024EV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(battleRecordCTriditionalStyleExtraInfo.m_levelId);
			_0024fV = battleRecordCTriditionalStyleExtraInfo.m_initSecretId;
		}
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 1)
		{
			int num = _1.m_battleParams.get_Item(0);
			_0024eV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(num);
			int num2 = _1.m_battleParams.get_Item(1);
			_0024EV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(num2);
		}
		if (_1.m_battleParams.Count > 2)
		{
			_0024fV = _1.m_battleParams.get_Item(2);
		}
		if (_0024eV == null)
		{
			DebugUtility._0024rdb("Battle4CTriditionalStyle OnInit failed, m_entryConfig == null");
			return false;
		}
		if (_0024EV == null)
		{
			DebugUtility._0024rdb("Battle4CTriditionalStyle OnInit failed, m_levelConfig == null");
			return false;
		}
		if (!base._0024bCd(_1))
		{
			return false;
		}
		_0024uYA();
		return true;
	}

	protected override void _0024BCd()
	{
		m_compExploreLevel = new BattleCompExploreLevel(this, _0024eV);
		m_compList.Add(m_compExploreLevel);
		m_compSelectBuf = new BattleCompSelectBuf(this, _0024EV.BufGroupList, _0024eV.LevelUpBufCount, _0024fV);
		m_compList.Add(m_compSelectBuf);
	}

	public override BattleResultStatInfo _0024gCd()
	{
		BattleResultStatInfo battleResultStatInfo = base._0024gCd();
		battleResultStatInfo.m_cTriditionalStyleStatisticsInfo = new CTriditionalStyleStatisticsInfo
		{
			TotalWave = _0024FEd(),
			ExploreLevel = _0024eEd(),
			TotalScore = _0024fEd(),
			WeaponBufNum = _0024GEd(CTriditionalStyleBufType.CTriditionalStyleBufType_Weapon),
			SecretItemBufNum = _0024GEd(CTriditionalStyleBufType.CTriditionalStyleBufType_SecretItem),
			HighLevelBufNum = _0024GEd(CTriditionalStyleBufType.CTriditionalStyleBufType_HighLevel)
		};
		return battleResultStatInfo;
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetup4TriditionalStyle(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024eV.ID);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4CTriditionalStyle(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompSceneActionHandler _0024LCd()
	{
		return new BattleCompSceneActionHandler4CTriditionalStyle(this);
	}

	protected override BattleCompEventDispatcher _0024mCd()
	{
		return new BattleCompEventDispatcher4CTriditionalStyle(this);
	}

	protected override BattleCompChoose _0024MCd()
	{
		return new BattleCompChoose4CTriditionalStyle(this);
	}

	public override IBattleCompExploreLevel _0024fdd()
	{
		return m_compExploreLevel;
	}

	public override IBattleCompSelectBuf _0024Fdd()
	{
		return m_compSelectBuf;
	}

	public override int _0024eEd()
	{
		return m_compExploreLevel._0024eEd();
	}

	public override int _0024EEd()
	{
		return m_compExploreLevel._0024EEd();
	}

	public override int _0024fEd()
	{
		return m_compExploreLevel._0024fEd();
	}

	public override int _0024FEd()
	{
		return m_compExploreLevel._0024FEd();
	}

	public override void _0024gEd(bool _1)
	{
		m_compExploreLevel._0024gEd(_1);
	}

	public override int _0024GEd(CTriditionalStyleBufType _1)
	{
		return m_compSelectBuf._0024GEd(_1);
	}

	public override int _0024hEd()
	{
		return m_compSelectBuf._0024hEd();
	}

	public override List<ConfigDataCTriditionalStyleBufInfo> _0024HEd()
	{
		return m_compSelectBuf._0024HEd();
	}

	public override void _0024aDd(int _1)
	{
		m_compExploreLevel._0024oGd(_1);
	}

	private void _0024uYA()
	{
		if (m_compRecord._0024XAd().m_extraInfo == null)
		{
			BattleRecordCTriditionalStyleExtraInfo extraInfo = new BattleRecordCTriditionalStyleExtraInfo
			{
				m_entryId = _0024eV.ID,
				m_levelId = _0024EV.ID,
				m_initSecretId = _0024fV
			};
			m_compRecord._0024XAd().m_extraInfo = extraInfo;
		}
	}
}

using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4CTriditionalStyle : Battle4SinglePlayer
{
	protected IBattleCompExploreLevel m_compExploreLevel;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private ConfigDataCTriditionalStyleEntryInfo _0024BV;

	private ConfigDataCTriditionalStyleLevelInfo _0024cV;

	private int _0024CV;

	public Battle4CTriditionalStyle(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4CTriditionalStyle(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordCTriditionalStyleExtraInfo battleRecordCTriditionalStyleExtraInfo)
		{
			_0024BV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(battleRecordCTriditionalStyleExtraInfo.m_entryId);
			_0024cV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(battleRecordCTriditionalStyleExtraInfo.m_levelId);
			_0024CV = battleRecordCTriditionalStyleExtraInfo.m_initSecretId;
		}
	}

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 1)
		{
			int num = _1.m_battleParams.get_Item(0);
			_0024BV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(num);
			int num2 = _1.m_battleParams.get_Item(1);
			_0024cV = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(num2);
		}
		if (_1.m_battleParams.Count > 2)
		{
			_0024CV = _1.m_battleParams.get_Item(2);
		}
		if (_0024BV == null)
		{
			DebugUtility._0024Pdb("Battle4CTriditionalStyle OnInit failed, m_entryConfig == null");
			return false;
		}
		if (_0024cV == null)
		{
			DebugUtility._0024Pdb("Battle4CTriditionalStyle OnInit failed, m_levelConfig == null");
			return false;
		}
		if (!base._0024zXC(_1))
		{
			return false;
		}
		_0024tYA();
		return true;
	}

	protected override void _0024ZXC()
	{
		m_compExploreLevel = new BattleCompExploreLevel(this, _0024BV);
		m_compList.Add(m_compExploreLevel);
		m_compSelectBuf = new BattleCompSelectBuf(this, _0024cV.BufGroupList, _0024BV.LevelUpBufCount, _0024CV);
		m_compList.Add(m_compSelectBuf);
	}

	public override BattleResultStatInfo _0024eyC()
	{
		BattleResultStatInfo battleResultStatInfo = base._0024eyC();
		battleResultStatInfo.m_cTriditionalStyleStatisticsInfo = new CTriditionalStyleStatisticsInfo
		{
			TotalWave = _0024Dad(),
			ExploreLevel = _0024cad(),
			TotalScore = _0024dad(),
			WeaponBufNum = _0024Ead(CTriditionalStyleBufType.CTriditionalStyleBufType_Weapon),
			SecretItemBufNum = _0024Ead(CTriditionalStyleBufType.CTriditionalStyleBufType_SecretItem),
			HighLevelBufNum = _0024Ead(CTriditionalStyleBufType.CTriditionalStyleBufType_HighLevel)
		};
		return battleResultStatInfo;
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetup4TriditionalStyle(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024BV.ID);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4CTriditionalStyle(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompSceneActionHandler _0024JyC()
	{
		return new BattleCompSceneActionHandler4CTriditionalStyle(this);
	}

	protected override BattleCompEventDispatcher _0024kyC()
	{
		return new BattleCompEventDispatcher4CTriditionalStyle(this);
	}

	protected override BattleCompChoose _0024KyC()
	{
		return new BattleCompChoose4CTriditionalStyle(this);
	}

	public override IBattleCompExploreLevel _0024dYC()
	{
		return m_compExploreLevel;
	}

	public override IBattleCompSelectBuf _0024DYC()
	{
		return m_compSelectBuf;
	}

	public override int _0024cad()
	{
		return m_compExploreLevel._0024cad();
	}

	public override int _0024Cad()
	{
		return m_compExploreLevel._0024Cad();
	}

	public override int _0024dad()
	{
		return m_compExploreLevel._0024dad();
	}

	public override int _0024Dad()
	{
		return m_compExploreLevel._0024Dad();
	}

	public override void _0024ead(bool _1)
	{
		m_compExploreLevel._0024ead(_1);
	}

	public override int _0024Ead(CTriditionalStyleBufType _1)
	{
		return m_compSelectBuf._0024Ead(_1);
	}

	public override int _0024fad()
	{
		return m_compSelectBuf._0024fad();
	}

	public override List<ConfigDataCTriditionalStyleBufInfo> _0024Fad()
	{
		return m_compSelectBuf._0024Fad();
	}

	public override void _0024yYC(int _1)
	{
		m_compExploreLevel._0024mcd(_1);
	}

	private void _0024tYA()
	{
		if (m_compRecord._0024VwC().m_extraInfo == null)
		{
			BattleRecordCTriditionalStyleExtraInfo extraInfo = new BattleRecordCTriditionalStyleExtraInfo
			{
				m_entryId = _0024BV.ID,
				m_levelId = _0024cV.ID,
				m_initSecretId = _0024CV
			};
			m_compRecord._0024VwC().m_extraInfo = extraInfo;
		}
	}
}

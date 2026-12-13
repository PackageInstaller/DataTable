using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4SouShenCard : Battle4MultiPlayer
{
	protected IBattleCompSouShenCardGroup m_compCardGroup;

	protected BattleCompSouShenBattleEventPipe m_compBattleEventPipe;

	protected int m_battleMode;

	public Battle4SouShenCard(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 0)
		{
			m_battleMode = _1.m_battleParams.get_Item(0);
		}
		return base._0024zXC(_1);
	}

	protected override void _0024ZXC()
	{
		m_compCardGroup = new BattleCompSouShenCardGroup(this);
		m_compBattleEventPipe = new BattleCompSouShenBattleEventPipe(this);
		m_compList.Add(m_compCardGroup);
		m_compList.Add(m_compBattleEventPipe);
	}

	protected override BattleCompRebuild _0024hyC(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuild4SouShenCard(this, _1, _1, _1, _1, _1);
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupSouShenCard(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompEventPipe _0024IyC()
	{
		return new BattleCompEventPipe4SouShenCard(this);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4SouShenCard(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompRuleBase _0024xXC()
	{
		return new BattleCompRuleTeamRotation(this);
	}

	protected override BattleCompReferee _0024jyC()
	{
		return new BattleCompReferee4SouShenCard(this);
	}

	protected override BattleCompPlayerEnv _0024myC()
	{
		return new BattleCompPlayerEnv4SouShenCard(this, m_playerEnvironmentInfos);
	}

	public override IBattleCompSouShenCardGroup _0024ZyC()
	{
		return m_compCardGroup;
	}

	public override IBattleCompSouShenBattleEventPipe _0024aYC()
	{
		return m_compBattleEventPipe;
	}

	public override void _0024ZYC(ControllerId _1, IEnumerable<int> _1)
	{
		m_compCardGroup._0024orC(_1, _1);
	}

	public override void _0024AzC(ControllerId _1)
	{
		m_compCardGroup._0024vrC(_1);
	}

	public override int _0024frC(ControllerId _1, BattleSouShenCard _1)
	{
		return m_compCardGroup._0024frC(_1, _1);
	}

	public override IEnumerable<SouShenCardDebugInfo> _0024FrC(ControllerId _1)
	{
		return m_compCardGroup._0024FrC(_1);
	}

	public override IEnumerable<SouShenCardDebugInfo> _0024grC(ControllerId _1)
	{
		return m_compCardGroup._0024grC(_1);
	}

	public override IEnumerable<int> _0024GrC(ControllerId _1)
	{
		return m_compCardGroup._0024GrC(_1);
	}

	public override List<int> _0024hrC(ControllerId _1, BattleSouShenCard _1)
	{
		return m_compCardGroup._0024hrC(_1, _1);
	}

	public override IEnumerable<XiyouRelicInfo> _0024HrC()
	{
		return m_compCardGroup._0024HrC();
	}

	public override void _0024uzC(bool _1)
	{
		m_compReferee._0024KVC(_1);
	}

	public override int _0024QZC()
	{
		return m_battleMode;
	}

	public override bool _0024XXC()
	{
		return true;
	}

	public override IEnumerable<CardRecord> _0024BrC()
	{
		return m_compCardGroup._0024BrC();
	}

	public override IEnumerable<CardRecord> _0024crC(int _1)
	{
		return m_compCardGroup._0024crC(_1);
	}

	public override IEnumerable<SouShenCardStat> _0024CrC()
	{
		return m_compCardGroup._0024CrC();
	}

	public override bool _0024drC(ControllerId _1, int _1, out int _1)
	{
		return m_compCardGroup._0024drC(_1, _1, out _1);
	}

	public override void _0024DrC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024DrC(_1, _1);
	}

	public override void _0024erC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024erC(_1, _1);
	}

	public override void _0024ErC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024ErC(_1, _1);
	}

	public override void _0024VZC(ControllerId _1, int _1)
	{
		(m_compPlayerEnv as BattleCompPlayerEnv4SouShenCard)._0024xzA(_1, _1);
	}

	public override List<BattleSouShenCard> _0024XQC(ControllerId _1)
	{
		return m_compCardGroup._0024XQC(_1);
	}

	public override BattleSouShenCard _0024yQC(ControllerId _1, int _1)
	{
		return m_compCardGroup._0024yQC(_1, _1);
	}

	public override BattleSouShenCard _0024YQC(ControllerId _1, int _1)
	{
		return m_compCardGroup._0024YQC(_1, _1);
	}

	public override BattleActorBase _0024zQC(ControllerId _1, int _1)
	{
		return m_compCardGroup._0024zQC(_1, _1);
	}

	public override int _0024ZQC(ControllerId _1)
	{
		return m_compCardGroup._0024ZQC(_1);
	}

	public override int _0024arC(ControllerId _1)
	{
		return m_compCardGroup._0024arC(_1);
	}

	public override int _0024ArC(ControllerId _1)
	{
		return m_compCardGroup._0024ArC(_1);
	}

	public override void _0024brC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024brC(_1, _1);
	}

	public override List<int> _0024BzC(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1)
	{
		return m_compCardGroup._0024OrC(_1, _1, _1);
	}
}

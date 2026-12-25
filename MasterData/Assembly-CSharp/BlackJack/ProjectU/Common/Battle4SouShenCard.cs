using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4SouShenCard : Battle4MultiPlayer
{
	protected IBattleCompSouShenCardGroup m_compCardGroup;

	protected BattleCompSouShenBattleEventPipe m_compBattleEventPipe;

	protected int m_battleMode;

	public Battle4SouShenCard(BattleType p1, IPropertiesCalculaterPool p2 = null)
		: base(p1, p2)
	{
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (p1.m_battleParams.Count > 0)
		{
			m_battleMode = p1.m_battleParams.get_Item(0);
		}
		return base._0024dDd(p1);
	}

	protected override void _0024DDd()
	{
		m_compCardGroup = new BattleCompSouShenCardGroup(this);
		m_compBattleEventPipe = new BattleCompSouShenBattleEventPipe(this);
		m_compList.Add(m_compCardGroup);
		m_compList.Add(m_compBattleEventPipe);
	}

	protected override BattleCompRebuild _0024lDd(BattleRecord p1, bool p2, bool p3, bool p4, bool p5 = false)
	{
		return new BattleCompRebuild4SouShenCard(this, p1, p2, p3, p4, p5);
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupSouShenCard(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompEventPipe _0024MDd()
	{
		return new BattleCompEventPipe4SouShenCard(this);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4SouShenCard(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompRuleBase _0024bDd()
	{
		return new BattleCompRuleTeamRotation(this);
	}

	protected override BattleCompReferee _0024nDd()
	{
		return new BattleCompReferee4SouShenCard(this);
	}

	protected override BattleCompPlayerEnv _0024qDd()
	{
		return new BattleCompPlayerEnv4SouShenCard(this, m_playerEnvironmentInfos);
	}

	public override IBattleCompSouShenCardGroup _0024Ded()
	{
		return m_compCardGroup;
	}

	public override IBattleCompSouShenBattleEventPipe _0024eed()
	{
		return m_compBattleEventPipe;
	}

	public override void _0024DEd(ControllerId p1, IEnumerable<int> p2)
	{
		m_compCardGroup._0024rWC(p1, p2);
	}

	public override void _0024EEd(ControllerId p1)
	{
		m_compCardGroup._0024yWC(p1);
	}

	public override int _0024iWC(ControllerId p1, BattleSouShenCard p2)
	{
		return m_compCardGroup._0024iWC(p1, p2);
	}

	public override IEnumerable<SouShenCardDebugInfo> _0024IWC(ControllerId p1)
	{
		return m_compCardGroup._0024IWC(p1);
	}

	public override IEnumerable<SouShenCardDebugInfo> _0024jWC(ControllerId p1)
	{
		return m_compCardGroup._0024jWC(p1);
	}

	public override IEnumerable<int> _0024JWC(ControllerId p1)
	{
		return m_compCardGroup._0024JWC(p1);
	}

	public override List<int> _0024kWC(ControllerId p1, BattleSouShenCard p2)
	{
		return m_compCardGroup._0024kWC(p1, p2);
	}

	public override IEnumerable<XiyouRelicInfo> _0024KWC()
	{
		return m_compCardGroup._0024KWC();
	}

	public override void _0024yEd(bool p1)
	{
		m_compReferee._0024Nbd(p1);
	}

	public override int _0024Ufd()
	{
		return m_battleMode;
	}

	public override bool _0024BDd()
	{
		return true;
	}

	public override IEnumerable<CardRecord> _0024EWC()
	{
		return m_compCardGroup._0024EWC();
	}

	public override IEnumerable<CardRecord> _0024fWC(int p1)
	{
		return m_compCardGroup._0024fWC(p1);
	}

	public override IEnumerable<SouShenCardStat> _0024FWC()
	{
		return m_compCardGroup._0024FWC();
	}

	public override bool _0024gWC(ControllerId p1, int p2, out int p3)
	{
		return m_compCardGroup._0024gWC(p1, p2, out p3);
	}

	public override void _0024GWC(ControllerId p1, int p2)
	{
		m_compCardGroup._0024GWC(p1, p2);
	}

	public override void _0024hWC(ControllerId p1, int p2)
	{
		m_compCardGroup._0024hWC(p1, p2);
	}

	public override void _0024HWC(ControllerId p1, int p2)
	{
		m_compCardGroup._0024HWC(p1, p2);
	}

	public override void _0024Zfd(ControllerId p1, int p2)
	{
		(m_compPlayerEnv as BattleCompPlayerEnv4SouShenCard)._0024dab(p1, p2);
	}

	public override List<BattleSouShenCard> _0024AWC(ControllerId p1)
	{
		return m_compCardGroup._0024AWC(p1);
	}

	public override BattleSouShenCard _0024bWC(ControllerId p1, int p2)
	{
		return m_compCardGroup._0024bWC(p1, p2);
	}

	public override BattleSouShenCard _0024BWC(ControllerId p1, int p2)
	{
		return m_compCardGroup._0024BWC(p1, p2);
	}

	public override BattleActorBase _0024cWC(ControllerId p1, int p2)
	{
		return m_compCardGroup._0024cWC(p1, p2);
	}

	public override int _0024CWC(ControllerId p1)
	{
		return m_compCardGroup._0024CWC(p1);
	}

	public override int _0024dWC(ControllerId p1)
	{
		return m_compCardGroup._0024dWC(p1);
	}

	public override int _0024DWC(ControllerId p1)
	{
		return m_compCardGroup._0024DWC(p1);
	}

	public override void _0024eWC(ControllerId p1, int p2)
	{
		m_compCardGroup._0024eWC(p1, p2);
	}

	public override List<int> _0024FEd(ControllerId p1, int p2, ConfigDataSouShenEffectInfo p3)
	{
		return m_compCardGroup._0024RWC(p1, p2, p3);
	}
}

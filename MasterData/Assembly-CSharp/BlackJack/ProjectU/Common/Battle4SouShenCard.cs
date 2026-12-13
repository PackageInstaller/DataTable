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

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 0)
		{
			m_battleMode = _1.m_battleParams.get_Item(0);
		}
		return base._0024bCd(_1);
	}

	protected override void _0024BCd()
	{
		m_compCardGroup = new BattleCompSouShenCardGroup(this);
		m_compBattleEventPipe = new BattleCompSouShenBattleEventPipe(this);
		m_compList.Add(m_compCardGroup);
		m_compList.Add(m_compBattleEventPipe);
	}

	protected override BattleCompRebuild _0024jCd(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuild4SouShenCard(this, _1, _1, _1, _1, _1);
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupSouShenCard(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompEventPipe _0024KCd()
	{
		return new BattleCompEventPipe4SouShenCard(this);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4SouShenCard(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompRuleBase _0024zcd()
	{
		return new BattleCompRuleTeamRotation(this);
	}

	protected override BattleCompReferee _0024lCd()
	{
		return new BattleCompReferee4SouShenCard(this);
	}

	protected override BattleCompPlayerEnv _0024oCd()
	{
		return new BattleCompPlayerEnv4SouShenCard(this, m_playerEnvironmentInfos);
	}

	public override IBattleCompSouShenCardGroup _0024Bdd()
	{
		return m_compCardGroup;
	}

	public override IBattleCompSouShenBattleEventPipe _0024cdd()
	{
		return m_compBattleEventPipe;
	}

	public override void _0024BDd(ControllerId _1, IEnumerable<int> _1)
	{
		m_compCardGroup._0024QVC(_1, _1);
	}

	public override void _0024CDd(ControllerId _1)
	{
		m_compCardGroup._0024XVC(_1);
	}

	public override int _0024HVC(ControllerId _1, BattleSouShenCard _1)
	{
		return m_compCardGroup._0024HVC(_1, _1);
	}

	public override IEnumerable<SouShenCardDebugInfo> _0024iVC(ControllerId _1)
	{
		return m_compCardGroup._0024iVC(_1);
	}

	public override IEnumerable<SouShenCardDebugInfo> _0024IVC(ControllerId _1)
	{
		return m_compCardGroup._0024IVC(_1);
	}

	public override IEnumerable<int> _0024jVC(ControllerId _1)
	{
		return m_compCardGroup._0024jVC(_1);
	}

	public override List<int> _0024JVC(ControllerId _1, BattleSouShenCard _1)
	{
		return m_compCardGroup._0024JVC(_1, _1);
	}

	public override IEnumerable<XiyouRelicInfo> _0024kVC()
	{
		return m_compCardGroup._0024kVC();
	}

	public override void _0024wDd(bool _1)
	{
		m_compReferee._0024Mad(_1);
	}

	public override int _0024Sed()
	{
		return m_battleMode;
	}

	public override bool _0024Zcd()
	{
		return true;
	}

	public override IEnumerable<CardRecord> _0024eVC()
	{
		return m_compCardGroup._0024eVC();
	}

	public override IEnumerable<CardRecord> _0024EVC(int _1)
	{
		return m_compCardGroup._0024EVC(_1);
	}

	public override IEnumerable<SouShenCardStat> _0024fVC()
	{
		return m_compCardGroup._0024fVC();
	}

	public override bool _0024FVC(ControllerId _1, int _1, out int _1)
	{
		return m_compCardGroup._0024FVC(_1, _1, out _1);
	}

	public override void _0024gVC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024gVC(_1, _1);
	}

	public override void _0024GVC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024GVC(_1, _1);
	}

	public override void _0024hVC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024hVC(_1, _1);
	}

	public override void _0024Xed(ControllerId _1, int _1)
	{
		(m_compPlayerEnv as BattleCompPlayerEnv4SouShenCard)._0024YzA(_1, _1);
	}

	public override List<BattleSouShenCard> _0024aVC(ControllerId _1)
	{
		return m_compCardGroup._0024aVC(_1);
	}

	public override BattleSouShenCard _0024AVC(ControllerId _1, int _1)
	{
		return m_compCardGroup._0024AVC(_1, _1);
	}

	public override BattleSouShenCard _0024bVC(ControllerId _1, int _1)
	{
		return m_compCardGroup._0024bVC(_1, _1);
	}

	public override BattleActorBase _0024BVC(ControllerId _1, int _1)
	{
		return m_compCardGroup._0024BVC(_1, _1);
	}

	public override int _0024cVC(ControllerId _1)
	{
		return m_compCardGroup._0024cVC(_1);
	}

	public override int _0024CVC(ControllerId _1)
	{
		return m_compCardGroup._0024CVC(_1);
	}

	public override int _0024dVC(ControllerId _1)
	{
		return m_compCardGroup._0024dVC(_1);
	}

	public override void _0024DVC(ControllerId _1, int _1)
	{
		m_compCardGroup._0024DVC(_1, _1);
	}

	public override List<int> _0024DDd(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1)
	{
		return m_compCardGroup._0024rVC(_1, _1, _1);
	}
}

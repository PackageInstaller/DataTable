using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4CutScene : BattleBase, IBattle4CutScene
{
	private bool _0024rv;

	private readonly IBattleParamCtx _0024Rv;

	public Battle4CutScene(IBattleParamCtx p1)
	{
		_0024Rv = p1;
	}

	public bool _0024GWA(ConfigDataBattleSceneInfo p1, List<int> p2)
	{
		m_battleSceneInfo = p1;
		m_completedAchievementIds = p2;
		if (!_0024dDd(null))
		{
			return false;
		}
		return _0024eDd();
	}

	protected override BattleCompBasicCtx _0024zdd(BattleInitInfo p1)
	{
		return new BattleCompBasicCtx4CutScene(this, m_battleSceneInfo, _0024Rv, null, 0u, (p1 == null) ? new Dictionary<GameInitParamType, int>() : p1.m_battleParamExts);
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupCutScene(this, null);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4CutScene(this);
	}

	protected override IBattleCompFaBao _0024ADd()
	{
		return new BattleCompFaBaoFake(this);
	}

	public bool _0024Xdd()
	{
		if (m_compFight._0024Had())
		{
			return !m_compProcessQueue._0024SEC();
		}
		return false;
	}

	public bool _0024ydd()
	{
		return _0024rv;
	}

	public void _0024Ydd()
	{
		_0024rv = true;
		((IBattleCompOwner)this)._0024XDd()._0024yBd();
	}

	protected override BattleCompRuleBase _0024bDd()
	{
		return new BattleCompRuleFake(this);
	}

	public override bool _0024BDd()
	{
		return false;
	}
}

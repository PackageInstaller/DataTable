using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4CutScene : BattleBase, IBattle4CutScene
{
	private bool _0024cv;

	private readonly IBattleParamCtx _0024Cv;

	public Battle4CutScene(IBattleParamCtx _1)
	{
		_0024Cv = _1;
	}

	public bool _0024lwA(ConfigDataBattleSceneInfo _1, List<int> _1)
	{
		m_battleSceneInfo = _1;
		m_completedAchievementIds = _1;
		if (!_0024zXC(null))
		{
			return false;
		}
		return _0024ayC();
	}

	protected override BattleCompBasicCtx _0024vXC(BattleInitInfo _1)
	{
		return new BattleCompBasicCtx4CutScene(this, m_battleSceneInfo, _0024Cv, null, 0u, (_1 == null) ? new Dictionary<GameInitParamType, int>() : _1.m_battleParamExts);
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupCutScene(this, null);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4CutScene(this);
	}

	protected override IBattleCompFaBao _0024WXC()
	{
		return new BattleCompFaBaoFake(this);
	}

	public bool _0024TXC()
	{
		if (m_compFight._0024EUC())
		{
			return !m_compProcessQueue._0024BZc();
		}
		return false;
	}

	public bool _0024uXC()
	{
		return _0024cv;
	}

	public void _0024UXC()
	{
		_0024cv = true;
		((IBattleCompOwner)this)._0024TyC()._0024vwC();
	}

	protected override BattleCompRuleBase _0024xXC()
	{
		return new BattleCompRuleFake(this);
	}

	public override bool _0024XXC()
	{
		return false;
	}
}

using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4CutScene : BattleBase, IBattle4CutScene
{
	private bool _0024Fv;

	private readonly IBattleParamCtx _0024gv;

	public Battle4CutScene(IBattleParamCtx _1)
	{
		_0024gv = _1;
	}

	public bool _0024MwA(ConfigDataBattleSceneInfo _1, List<int> _1)
	{
		m_battleSceneInfo = _1;
		m_completedAchievementIds = _1;
		if (!_0024bCd(null))
		{
			return false;
		}
		return _0024cCd();
	}

	protected override BattleCompBasicCtx _0024xcd(BattleInitInfo _1)
	{
		return new BattleCompBasicCtx4CutScene(this, m_battleSceneInfo, _0024gv, null, 0u, (_1 == null) ? new Dictionary<GameInitParamType, int>() : _1.m_battleParamExts);
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupCutScene(this, null);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4CutScene(this);
	}

	protected override IBattleCompFaBao _0024Ycd()
	{
		return new BattleCompFaBaoFake(this);
	}

	public bool _0024Vcd()
	{
		if (m_compFight._0024GzC())
		{
			return !m_compProcessQueue._0024XDC();
		}
		return false;
	}

	public bool _0024wcd()
	{
		return _0024Fv;
	}

	public void _0024Wcd()
	{
		_0024Fv = true;
		((IBattleCompOwner)this)._0024VCd()._0024xAd();
	}

	protected override BattleCompRuleBase _0024zcd()
	{
		return new BattleCompRuleFake(this);
	}

	public override bool _0024Zcd()
	{
		return false;
	}
}

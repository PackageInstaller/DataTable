using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompBasicCtx4CutScene : BattleCompBasicCtx
{
	private readonly IBattleParamCtx _0024kF;

	public BattleCompBasicCtx4CutScene(IBattleCompOwner p1, ConfigDataBattleSceneInfo p2, IBattleParamCtx p3, BattleBeginInfo p4, uint p5, Dictionary<GameInitParamType, int> p6)
		: base(p1, p2, p4, p5, null, p6, p7: true)
	{
		_0024kF = p3;
	}

	public override void _0024XeC(uint p1)
	{
	}

	public override void _0024jEC(int p1, int p2)
	{
		_0024kF._0024jEC(p1, p2);
	}

	public override int _0024JEC(int p1)
	{
		return _0024kF._0024JEC(p1);
	}

	public override void _0024kEC(int p1, int p2)
	{
		_0024kF._0024kEC(p1, p2);
	}

	public override int _0024KEC(int p1)
	{
		return _0024kF._0024KEC(p1);
	}

	public override void _0024lEC(int p1, int p2)
	{
		_0024kF._0024lEC(p1, p2);
	}
}

using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompBasicCtx4CutScene : BattleCompBasicCtx
{
	private readonly IBattleParamCtx _0024kF;

	public BattleCompBasicCtx4CutScene(IBattleCompOwner _1, ConfigDataBattleSceneInfo _1, IBattleParamCtx _1, BattleBeginInfo _1, uint _1, Dictionary<GameInitParamType, int> _1)
		: base(_1, _1, _1, _1, null, _1, true)
	{
		_0024kF = _1;
	}

	public override void _0024Gzc(uint _1)
	{
	}

	public override void _0024szc(int _1, int _1)
	{
		_0024kF._0024szc(_1, _1);
	}

	public override int _0024Szc(int _1)
	{
		return _0024kF._0024Szc(_1);
	}

	public override void _0024tzc(int _1, int _1)
	{
		_0024kF._0024tzc(_1, _1);
	}

	public override int _0024Tzc(int _1)
	{
		return _0024kF._0024Tzc(_1);
	}

	public override void _0024uzc(int _1, int _1)
	{
		_0024kF._0024uzc(_1, _1);
	}
}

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

	public override void _0024CDC(uint _1)
	{
	}

	public override void _0024oDC(int _1, int _1)
	{
		_0024kF._0024oDC(_1, _1);
	}

	public override int _0024ODC(int _1)
	{
		return _0024kF._0024ODC(_1);
	}

	public override void _0024pDC(int _1, int _1)
	{
		_0024kF._0024pDC(_1, _1);
	}

	public override int _0024PDC(int _1)
	{
		return _0024kF._0024PDC(_1);
	}

	public override void _0024qDC(int _1, int _1)
	{
		_0024kF._0024qDC(_1, _1);
	}
}

using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCTriditionalStyle : GamePlayerCompCTriditionalStyleBase, IGamePlayerCompCTriditionalStyle, IGamePlayerCompCTriditionalStyleBase, IGamePlayerComp, IGamePlayerCTriditionalStyleBase, IGamePlayerCTriditionalStyle
{
	private ICTriditionalStyleDataContainer _0024WAb;

	private IGamePlayerCompBag _0024xAb;

	public GamePlayerCompCTriditionalStyle(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024WAb = _0024kPB()._0024Nmd() as ICTriditionalStyleDataContainer;
		_0024xAb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024bPd(int _1, int _1, int _1)
	{
		_0024sMB(_1, _1, _1);
	}

	public void _0024BPd(int _1, int _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024xAb._0024LOd(_1, GameFunctionType.GameFunctionType_CTriditionalStyle);
		}
		int num = 0;
		if (_1.m_cTriditionalStyleStatisticsInfo != null)
		{
			num = _1.m_cTriditionalStyleStatisticsInfo.TotalScore;
		}
		_0024tMB(_1, _1, _1.m_battleSceneId, num, _1, _1);
	}
}

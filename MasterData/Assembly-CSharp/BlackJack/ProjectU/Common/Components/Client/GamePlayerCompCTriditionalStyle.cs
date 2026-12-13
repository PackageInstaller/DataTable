using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCTriditionalStyle : GamePlayerCompCTriditionalStyleBase, IGamePlayerCompCTriditionalStyle, IGamePlayerCompCTriditionalStyleBase, IGamePlayerComp, IGamePlayerCTriditionalStyleBase, IGamePlayerCTriditionalStyle
{
	private ICTriditionalStyleDataContainer _0024sCb;

	private IGamePlayerCompBag _0024SCb;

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
		_0024sCb = _0024fQB()._0024QQd() as ICTriditionalStyleDataContainer;
		_0024SCb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024fud(int _1, int _1, int _1)
	{
		_0024rNB(_1, _1, _1);
	}

	public void _0024Fud(int _1, int _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024SCb._0024Ptd(_1, GameFunctionType.GameFunctionType_CTriditionalStyle);
		}
		int num = 0;
		if (_1.m_cTriditionalStyleStatisticsInfo != null)
		{
			num = _1.m_cTriditionalStyleStatisticsInfo.TotalScore;
		}
		_0024sNB(_1, _1, _1.m_battleSceneId, num, _1, _1);
	}
}

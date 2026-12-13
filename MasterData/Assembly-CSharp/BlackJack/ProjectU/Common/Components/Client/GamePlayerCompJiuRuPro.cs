using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompJiuRuPro : GamePlayerCompJiuRuProBase, IGamePlayerCompJiuRuPro, IGamePlayerCompJiuRuProBase, IGamePlayerComp, IGamePlayerJiuRuProBase, IGamePlayerJiuRuPro
{
	private IJiuRuProDataContainer _0024ODb;

	public GamePlayerCompJiuRuPro(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ODb = _0024fQB()._0024sQd() as IJiuRuProDataContainer;
		return true;
	}

	public void _0024lXd(int _1, int _1, List<int> _1, int _1)
	{
		_0024LYB(_1, _1, _1, _1);
	}

	public void _0024LXd(int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024lYB();
		if (jiuRuProEntryInfo != null)
		{
			_0024mYB(jiuRuProEntryInfo.EntryId, _1, _1, _1, _1.m_battleSceneId, _1, _1);
		}
	}
}

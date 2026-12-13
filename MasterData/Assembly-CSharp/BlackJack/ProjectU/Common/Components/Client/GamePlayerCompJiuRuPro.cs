using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompJiuRuPro : GamePlayerCompJiuRuProBase, IGamePlayerCompJiuRuPro, IGamePlayerCompJiuRuProBase, IGamePlayerComp, IGamePlayerJiuRuProBase, IGamePlayerJiuRuPro
{
	private IJiuRuProDataContainer _0024SBb;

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
		_0024SBb = _0024kPB()._0024pmd() as IJiuRuProDataContainer;
		return true;
	}

	public void _0024Gtd(int _1, int _1, List<int> _1, int _1)
	{
		_0024LXB(_1, _1, _1, _1);
	}

	public void _0024htd(int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024lXB();
		if (jiuRuProEntryInfo != null)
		{
			_0024mXB(jiuRuProEntryInfo.EntryId, _1, _1, _1, _1.m_battleSceneId, _1, _1);
		}
	}
}

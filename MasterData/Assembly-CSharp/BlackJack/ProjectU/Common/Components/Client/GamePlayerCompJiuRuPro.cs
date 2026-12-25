using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompJiuRuPro : GamePlayerCompJiuRuProBase, IGamePlayerCompJiuRuPro, IGamePlayerCompJiuRuProBase, IGamePlayerComp, IGamePlayerJiuRuProBase, IGamePlayerJiuRuPro
{
	private IJiuRuProDataContainer _0024meb;

	public GamePlayerCompJiuRuPro(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024meb = _0024NrB()._0024uRd() as IJiuRuProDataContainer;
		return true;
	}

	public void _0024nYd(int p1, int p2, List<int> p3, int p4)
	{
		_0024xzB(p1, p2, p3, p4);
	}

	public void _0024NYd(int p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024WzB();
		if (jiuRuProEntryInfo != null)
		{
			_0024XzB(jiuRuProEntryInfo.EntryId, p2, p3, p4, p5.m_battleSceneId, p5, p6);
		}
	}
}

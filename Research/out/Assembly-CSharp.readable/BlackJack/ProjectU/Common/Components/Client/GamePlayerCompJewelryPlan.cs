using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompJewelryPlan : GamePlayerCompJewelryPlanBase, IGamePlayerCompJewelryPlan, IGamePlayerCompJewelryPlanBase, IGamePlayerJewelryPlanBase, IGamePlayerComp, IGamePlayerJewelryPlan
{
	public GamePlayerCompJewelryPlan(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024LYd(JewelryPlanInfo p1)
	{
		_0024VzB(p1);
		return true;
	}

	public bool _0024mYd(int p1, int p2)
	{
		throw new NotImplementedException();
	}

	public bool _0024MYd(int p1, int p2)
	{
		int p3;
		return _0024vzB(p1, p2, out p3);
	}
}

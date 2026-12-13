using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompJewelryPlan : GamePlayerCompJewelryPlanBase, IGamePlayerCompJewelryPlan, IGamePlayerCompJewelryPlanBase, IGamePlayerJewelryPlanBase, IGamePlayerComp, IGamePlayerJewelryPlan
{
	public GamePlayerCompJewelryPlan(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024JXd(JewelryPlanInfo _1)
	{
		_0024kYB(_1);
		return true;
	}

	public bool _0024kXd(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024KXd(int _1, int _1)
	{
		int _2;
		return _0024JYB(_1, _1, out _2);
	}
}

using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using ProjectU.LogicComp.Comp.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRaffle : GamePlayerCompRaffleBase, IGamePlayerCompRaffle, IGamePlayerRaffle
{
	[CompilerGenerated]
	private IGamePlayerCompBag _0024keb;

	private IGamePlayerCompBag _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024keb;
		}
		[CompilerGenerated]
		set
		{
			_0024keb = value;
		}
	}

	public GamePlayerCompRaffle(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024a = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024izd(int _1, IDictionary<int, int> _1, IEnumerable<PrizeRecord> _1, int _1)
	{
		IEnumerable<ItemInfo> drawWithCountNeedMaterials = ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineById(_1).GetDrawWithCountNeedMaterials(_1.Values.Sum());
		_0024a._0024PhD(drawWithCountNeedMaterials, GameFunctionType.GameFunctionType_PinBallMachine);
		RaffleObj.OnDrawPinBallSlotMachineWithCountCompleted(_1, _1, _1, _1);
		FireEventOnDrawPinBallMachineCompleted(_1, _1.Count());
	}
}

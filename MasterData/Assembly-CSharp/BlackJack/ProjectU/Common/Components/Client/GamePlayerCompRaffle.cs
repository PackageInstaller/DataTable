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
	private IGamePlayerCompBag _0024HEb;

	private IGamePlayerCompBag _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024HEb;
		}
		[CompilerGenerated]
		set
		{
			_0024HEb = value;
		}
	}

	public GamePlayerCompRaffle(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024a = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024kaD(int p1, IDictionary<int, int> p2, IEnumerable<PrizeRecord> p3, int p4)
	{
		IEnumerable<ItemInfo> drawWithCountNeedMaterials = ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineById(p1).GetDrawWithCountNeedMaterials(p2.Values.Sum());
		_0024a._0024RiD(drawWithCountNeedMaterials, GameFunctionType.GameFunctionType_PinBallMachine);
		RaffleObj.OnDrawPinBallSlotMachineWithCountCompleted(p1, p2, p3, p4);
		FireEventOnDrawPinBallMachineCompleted(p1, p3.Count());
	}
}

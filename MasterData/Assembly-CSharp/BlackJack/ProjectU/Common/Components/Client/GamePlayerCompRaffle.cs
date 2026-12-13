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
	private IGamePlayerCompBag _0024Ncb;

	private IGamePlayerCompBag _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024Ncb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ncb = value;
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
		_0024a = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024yud(int _1, IDictionary<int, int> _1, IEnumerable<PrizeRecord> _1, int _1)
	{
		IEnumerable<ItemInfo> drawWithCountNeedMaterials = ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineById(_1).GetDrawWithCountNeedMaterials(_1.Values.Sum());
		_0024a._0024rcD(drawWithCountNeedMaterials, GameFunctionType.GameFunctionType_PinBallMachine);
		RaffleObj.OnDrawPinBallSlotMachineWithCountCompleted(_1, _1, _1, _1);
		FireEventOnDrawPinBallMachineCompleted(_1, _1.Count());
	}
}

using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class RaffleDataSection : RaffleDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		if (!(_1 is RaffleDataSectionNtf raffleDataSectionNtf))
		{
			DebugUtility._0024rdb("Raffle DataSection InitFromPB failed");
			return;
		}
		_0024Kcb((ushort)raffleDataSectionNtf.Version, (ushort)raffleDataSectionNtf.Version);
		List<PinBallSlotMachine> machines = new List<PinBallSlotMachine>();
		raffleDataSectionNtf.Raffle.PinBallMachines.ForEach((ProPinBallMachine proPinBallMachine) =>
		{
			machines.Add(PBTransformer._0024sdB(proPinBallMachine));
		});
		RaffleData = new Raffle(machines);
	}
}

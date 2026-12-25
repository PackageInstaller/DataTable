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
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		if (!(p1 is RaffleDataSectionNtf raffleDataSectionNtf))
		{
			DebugUtility._0024WDb("Raffle DataSection InitFromPB failed");
			return;
		}
		_0024PCb((ushort)raffleDataSectionNtf.Version, (ushort)raffleDataSectionNtf.Version);
		List<PinBallSlotMachine> machines = new List<PinBallSlotMachine>();
		raffleDataSectionNtf.Raffle.PinBallMachines.ForEach((ProPinBallMachine p2) =>
		{
			machines.Add(PBTransformer._0024ZDB(p2));
		});
		RaffleData = new Raffle(machines);
	}
}

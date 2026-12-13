using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DC.Base;
using ProjectU.LogicComp.DS.Client;

namespace ProjectU.LogicComp.DC.Client;

public class RaffleDataContainer : RaffleDataContainerBase, IRaffleDataContainer, IRaffleDataContainerBase
{
	public void Init(RaffleDataSection _1)
	{
		Init((RaffleDataSectionBase)_1);
	}
}

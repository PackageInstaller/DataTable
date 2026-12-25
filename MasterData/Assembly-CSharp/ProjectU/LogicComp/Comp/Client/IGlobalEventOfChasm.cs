using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.Comp.Client;

public interface IGlobalEventOfChasm : IGlobalEventOfChasmBase
{
	void UpdateGlobalEventOfChasm(ProChasmInfo p1);

	IEnumerable<ChasmSubmitInfo> GetChasmSubmitItemInfos();

	void AddChasmSubmitItemInfo(ChasmSubmitInfo p1);

	void ClearChasmSubmitItemInfos();

	bool IsShowDoubleSubmitPoint();
}

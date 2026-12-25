using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class EveryDaySignDataSection : EveryDaySignDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		EveryDaySignDataSectionNtf everyDaySignDataSectionNtf = p1 as EveryDaySignDataSectionNtf;
		_0024PCb((ushort)everyDaySignDataSectionNtf.Version, (ushort)everyDaySignDataSectionNtf.Version);
		EveryDaySignInfo p2 = new EveryDaySignInfo
		{
			m_signedDays = everyDaySignDataSectionNtf.SignedDays,
			m_signedDateTime = new DateTime(everyDaySignDataSectionNtf.SignedYear, everyDaySignDataSectionNtf.SignedMonth, everyDaySignDataSectionNtf.SignedDay)
		};
		_0024uVc(p2);
	}
}

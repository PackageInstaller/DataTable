using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class EveryDaySignDataSection : EveryDaySignDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		EveryDaySignDataSectionNtf everyDaySignDataSectionNtf = _1 as EveryDaySignDataSectionNtf;
		_0024jcb((ushort)everyDaySignDataSectionNtf.Version, (ushort)everyDaySignDataSectionNtf.Version);
		EveryDaySignInfo everyDaySignInfo = new EveryDaySignInfo
		{
			m_signedDays = everyDaySignDataSectionNtf.SignedDays,
			m_signedDateTime = new DateTime(everyDaySignDataSectionNtf.SignedYear, everyDaySignDataSectionNtf.SignedMonth, everyDaySignDataSectionNtf.SignedDay)
		};
		_0024eQc(everyDaySignInfo);
	}
}

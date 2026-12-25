using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FengShenDataSection : FengShenDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		FengShenDataSectionNtf fengShenDataSectionNtf = p1 as FengShenDataSectionNtf;
		_0024PCb((ushort)fengShenDataSectionNtf.Version, (ushort)fengShenDataSectionNtf.Version);
		if (fengShenDataSectionNtf.RoundInfo != null)
		{
			RoundInfo = PBTransformer._0024HaB(fengShenDataSectionNtf.RoundInfo);
		}
		foreach (KeyValuePair<int, int> item in fengShenDataSectionNtf.ChiefFinishedRound)
		{
			m_chiefFinishedRound.Add(item.Key, item.Value);
		}
	}
}

using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FengShenDataSection : FengShenDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		FengShenDataSectionNtf fengShenDataSectionNtf = _1 as FengShenDataSectionNtf;
		_0024Kcb((ushort)fengShenDataSectionNtf.Version, (ushort)fengShenDataSectionNtf.Version);
		if (fengShenDataSectionNtf.RoundInfo != null)
		{
			RoundInfo = PBTransformer._0024aZb(fengShenDataSectionNtf.RoundInfo);
		}
		foreach (KeyValuePair<int, int> item in fengShenDataSectionNtf.ChiefFinishedRound)
		{
			m_chiefFinishedRound.Add(item.Key, item.Value);
		}
	}
}

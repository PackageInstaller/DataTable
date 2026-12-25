using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class ChasmDataSection : ChasmDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ChasmDataSectionNtf chasmDataSectionNtf = p1 as ChasmDataSectionNtf;
		ClearInitedData();
		foreach (KeyValuePair<int, ProSelfChasmInfo> chasmInfo in chasmDataSectionNtf.ChasmInfos)
		{
			SelfChasmInfo value = PBTransformer._0024OYb(chasmInfo.Value);
			m_chasm.Add(chasmInfo.Key, value);
		}
		_0024PCb((ushort)chasmDataSectionNtf.Version, (ushort)chasmDataSectionNtf.Version);
	}
}

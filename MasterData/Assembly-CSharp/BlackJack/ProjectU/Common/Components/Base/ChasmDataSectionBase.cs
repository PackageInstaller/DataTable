using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChasmDataSectionBase : DataSection
{
	public Dictionary<int, SelfChasmInfo> m_chasm = new Dictionary<int, SelfChasmInfo>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Chasm;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_chasm.Clear();
	}
}

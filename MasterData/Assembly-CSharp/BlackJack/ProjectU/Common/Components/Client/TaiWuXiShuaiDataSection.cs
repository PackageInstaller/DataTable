using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TaiWuXiShuaiDataSection : TaiWuXiShuaiDataSectionBase, IClientDataSection, IDataSection
{
	public double m_serverUtcOffsetHours;

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_serverUtcOffsetHours = 0.0;
	}

	public void InitFromPB(object p1)
	{
		ClearInitedData();
		TaiWuXiShuaiDataSectionNtf taiWuXiShuaiDataSectionNtf = p1 as TaiWuXiShuaiDataSectionNtf;
		_0024PCb((ushort)taiWuXiShuaiDataSectionNtf.Version, (ushort)taiWuXiShuaiDataSectionNtf.Version);
		m_serverUtcOffsetHours = taiWuXiShuaiDataSectionNtf.ServerUtcOffsetHours;
		foreach (ProTaiWuXiShuaiEntryInfo entry in taiWuXiShuaiDataSectionNtf.Entries)
		{
			TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = PBTransformer._0024tFB(entry);
			if (taiWuXiShuaiEntryInfo != null)
			{
				m_entryInfos.set_Item(taiWuXiShuaiEntryInfo.EntryId, taiWuXiShuaiEntryInfo);
			}
		}
	}
}

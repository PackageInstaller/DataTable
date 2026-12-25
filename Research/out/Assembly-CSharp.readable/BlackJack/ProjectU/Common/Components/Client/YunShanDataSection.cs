using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class YunShanDataSection : YunShanDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		YunShanDataSectionNtf yunShanDataSectionNtf = p1 as YunShanDataSectionNtf;
		_0024PCb((ushort)yunShanDataSectionNtf.Version, (ushort)yunShanDataSectionNtf.Version);
		foreach (ProYunShanEntryInfo entry in yunShanDataSectionNtf.Entries)
		{
			YunShanEntryInfo yunShanEntryInfo = PBTransformer._0024KHB(entry);
			m_entries.Add(yunShanEntryInfo.Id, yunShanEntryInfo);
		}
	}
}

using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class YunShanDataSection : YunShanDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		YunShanDataSectionNtf yunShanDataSectionNtf = _1 as YunShanDataSectionNtf;
		_0024jcb((ushort)yunShanDataSectionNtf.Version, (ushort)yunShanDataSectionNtf.Version);
		foreach (ProYunShanEntryInfo entry in yunShanDataSectionNtf.Entries)
		{
			YunShanEntryInfo yunShanEntryInfo = PBTransformer._0024ZgB(entry);
			m_entries.Add(yunShanEntryInfo.Id, yunShanEntryInfo);
		}
	}
}

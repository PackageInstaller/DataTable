using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RedPointDataSection : RedPointDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		if (p1 is RedPointDataSectionNtf redPointDataSectionNtf)
		{
			ClearInitedData();
			_0024PCb((ushort)redPointDataSectionNtf.Version, (ushort)redPointDataSectionNtf.Version);
			if (redPointDataSectionNtf.RedPointInfo != null)
			{
				m_redPointData = PBTransformer._0024ieB(redPointDataSectionNtf.RedPointInfo);
			}
		}
	}
}

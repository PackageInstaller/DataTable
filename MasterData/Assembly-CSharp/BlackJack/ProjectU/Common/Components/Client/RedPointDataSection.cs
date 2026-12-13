using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RedPointDataSection : RedPointDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		if (_1 is RedPointDataSectionNtf redPointDataSectionNtf)
		{
			ClearInitedData();
			_0024jcb((ushort)redPointDataSectionNtf.Version, (ushort)redPointDataSectionNtf.Version);
			if (redPointDataSectionNtf.RedPointInfo != null)
			{
				m_redPointData = PBTransformer._0024ndB(redPointDataSectionNtf.RedPointInfo);
			}
		}
	}
}

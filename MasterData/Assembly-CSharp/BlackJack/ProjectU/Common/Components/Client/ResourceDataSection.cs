using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ResourceDataSection : ResourceDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ResourceDataSectionNtf resourceDataSectionNtf = p1 as ResourceDataSectionNtf;
		_0024PCb((ushort)resourceDataSectionNtf.Version, (ushort)resourceDataSectionNtf.Version);
		foreach (ProMonthCard monthCard in resourceDataSectionNtf.MonthCards)
		{
			m_monthCards.Add(PBTransformer._0024peB(monthCard));
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}

using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ResourceDataSection : ResourceDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ResourceDataSectionNtf resourceDataSectionNtf = _1 as ResourceDataSectionNtf;
		_0024Kcb((ushort)resourceDataSectionNtf.Version, (ushort)resourceDataSectionNtf.Version);
		foreach (ProMonthCard monthCard in resourceDataSectionNtf.MonthCards)
		{
			m_monthCards.Add(PBTransformer._0024HDB(monthCard));
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}

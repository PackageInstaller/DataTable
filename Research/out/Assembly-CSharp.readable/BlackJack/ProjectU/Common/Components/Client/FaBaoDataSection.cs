using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FaBaoDataSection : FaBaoDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		FaBaoDataSectionNtf faBaoDataSectionNtf = p1 as FaBaoDataSectionNtf;
		_0024PCb((ushort)faBaoDataSectionNtf.Version, (ushort)faBaoDataSectionNtf.Version);
		if (faBaoDataSectionNtf.FaBaoInfos != null)
		{
			foreach (ProFaBaoInfo faBaoInfo in faBaoDataSectionNtf.FaBaoInfos)
			{
				FaBaoInfo p2 = PBTransformer._0024yZb(faBaoInfo);
				_0024awc(p2);
			}
		}
		if (faBaoDataSectionNtf.LinbaoHandBooks != null)
		{
			foreach (ProFaBaoLinbaoHandbookInfo linbaoHandBook in faBaoDataSectionNtf.LinbaoHandBooks)
			{
				FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = PBTransformer._0024DaB(linbaoHandBook);
				m_fabaoLinbaoHandBooks.Add(faBaoLinbaoHandBookInfo.LinbaoHandBookId, faBaoLinbaoHandBookInfo);
			}
		}
		if (faBaoDataSectionNtf.CarryInfo != null)
		{
			CurCarryInfo = PBTransformer._0024EaB(faBaoDataSectionNtf.CarryInfo);
		}
		foreach (ProFaBaoModeLimitOpenInfo limitOpenInfo in faBaoDataSectionNtf.LimitOpenInfos)
		{
			FaBaoModeLimitOpenInfo faBaoModeLimitOpenInfo = PBTransformer._0024GaB(limitOpenInfo);
			if (faBaoModeLimitOpenInfo != null)
			{
				m_limitOpenInfos.set_Item(faBaoModeLimitOpenInfo.ModeType, faBaoModeLimitOpenInfo);
			}
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}

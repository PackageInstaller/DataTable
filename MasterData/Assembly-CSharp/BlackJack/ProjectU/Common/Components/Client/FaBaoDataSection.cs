using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FaBaoDataSection : FaBaoDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		FaBaoDataSectionNtf faBaoDataSectionNtf = _1 as FaBaoDataSectionNtf;
		_0024jcb((ushort)faBaoDataSectionNtf.Version, (ushort)faBaoDataSectionNtf.Version);
		if (faBaoDataSectionNtf.FaBaoInfos != null)
		{
			foreach (ProFaBaoInfo faBaoInfo2 in faBaoDataSectionNtf.FaBaoInfos)
			{
				FaBaoInfo faBaoInfo = PBTransformer._0024lzb(faBaoInfo2);
				_0024kQc(faBaoInfo);
			}
		}
		if (faBaoDataSectionNtf.LinbaoHandBooks != null)
		{
			foreach (ProFaBaoLinbaoHandbookInfo linbaoHandBook in faBaoDataSectionNtf.LinbaoHandBooks)
			{
				FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = PBTransformer._0024Qzb(linbaoHandBook);
				m_fabaoLinbaoHandBooks.Add(faBaoLinbaoHandBookInfo.LinbaoHandBookId, faBaoLinbaoHandBookInfo);
			}
		}
		if (faBaoDataSectionNtf.CarryInfo != null)
		{
			CurCarryInfo = PBTransformer._0024Rzb(faBaoDataSectionNtf.CarryInfo);
		}
		foreach (ProFaBaoModeLimitOpenInfo limitOpenInfo in faBaoDataSectionNtf.LimitOpenInfos)
		{
			FaBaoModeLimitOpenInfo faBaoModeLimitOpenInfo = PBTransformer._0024Tzb(limitOpenInfo);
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

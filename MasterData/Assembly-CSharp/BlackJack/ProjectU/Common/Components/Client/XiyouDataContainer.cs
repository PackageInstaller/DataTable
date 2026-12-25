using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class XiyouDataContainer : XiyouDataContainerBase, IXiyouDataContainer, IXiyouDataContainerBase
{
	private XiyouDataSection _0024OGb;

	public override void _0024UgD(XiyouDataSectionBase p1)
	{
		base._0024UgD(p1);
		_0024OGb = p1 as XiyouDataSection;
	}

	public void _0024ugD(XiyouGameRecordInfo p1)
	{
		_0024OGb.GameRecordInfos.set_Item(p1.RecordId, p1);
	}
}

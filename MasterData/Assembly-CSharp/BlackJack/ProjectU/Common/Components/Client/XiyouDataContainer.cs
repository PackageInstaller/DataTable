using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class XiyouDataContainer : XiyouDataContainerBase, IXiyouDataContainer, IXiyouDataContainerBase
{
	private XiyouDataSection _0024Seb;

	public override void _0024uaD(XiyouDataSectionBase _1)
	{
		base._0024uaD(_1);
		_0024Seb = _1 as XiyouDataSection;
	}

	public void _0024TaD(XiyouGameRecordInfo _1)
	{
		_0024Seb.GameRecordInfos.set_Item(_1.RecordId, _1);
	}
}

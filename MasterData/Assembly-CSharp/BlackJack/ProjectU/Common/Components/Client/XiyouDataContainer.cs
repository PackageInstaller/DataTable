using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class XiyouDataContainer : XiyouDataContainerBase, IXiyouDataContainer, IXiyouDataContainerBase
{
	private XiyouDataSection _0024rgb;

	public override void _0024SfD(XiyouDataSectionBase _1)
	{
		base._0024SfD(_1);
		_0024rgb = _1 as XiyouDataSection;
	}

	public void _0024sfD(XiyouGameRecordInfo _1)
	{
		_0024rgb.GameRecordInfos.set_Item(_1.RecordId, _1);
	}
}

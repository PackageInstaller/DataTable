using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiZhanJiDataContainer : TianDiZhanJiDataContainerBase, ITianDiZhanJiDataContainer, ITianDiZhanJiDataContainerBase
{
	private TianDiZhanJiDataSection _0024Ogb;

	public override void _0024OfD(TianDiZhanJiDataSectionBase _1)
	{
		base._0024OfD(_1);
		_0024Ogb = _1 as TianDiZhanJiDataSection;
	}
}

using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiZhanJiDataContainer : TianDiZhanJiDataContainerBase, ITianDiZhanJiDataContainer, ITianDiZhanJiDataContainerBase
{
	private TianDiZhanJiDataSection _0024Qeb;

	public override void _0024raD(TianDiZhanJiDataSectionBase _1)
	{
		base._0024raD(_1);
		_0024Qeb = _1 as TianDiZhanJiDataSection;
	}
}

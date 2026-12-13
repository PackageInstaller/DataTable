using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CTriditionalStyleDataContainer : CTriditionalStyleDataContainerBase, ICTriditionalStyleDataContainer, ICTriditionalStyleDataContainerBase
{
	private CTriditionalStyleDataSection _0024tDb;

	public override void _0024CZd(CTriditionalStyleDataSectionBase _1)
	{
		base._0024CZd(_1);
		_0024tDb = _1 as CTriditionalStyleDataSection;
	}
}

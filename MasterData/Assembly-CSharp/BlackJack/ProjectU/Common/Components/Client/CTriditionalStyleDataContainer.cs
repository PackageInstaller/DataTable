using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CTriditionalStyleDataContainer : CTriditionalStyleDataContainerBase, ICTriditionalStyleDataContainer, ICTriditionalStyleDataContainerBase
{
	private CTriditionalStyleDataSection _0024rFb;

	public override void _0024aED(CTriditionalStyleDataSectionBase _1)
	{
		base._0024aED(_1);
		_0024rFb = _1 as CTriditionalStyleDataSection;
	}
}

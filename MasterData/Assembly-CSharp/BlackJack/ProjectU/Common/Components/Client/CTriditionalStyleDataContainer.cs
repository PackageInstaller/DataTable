using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CTriditionalStyleDataContainer : CTriditionalStyleDataContainerBase, ICTriditionalStyleDataContainer, ICTriditionalStyleDataContainerBase
{
	private CTriditionalStyleDataSection _0024Ogb;

	public override void _0024cFD(CTriditionalStyleDataSectionBase p1)
	{
		base._0024cFD(p1);
		_0024Ogb = p1 as CTriditionalStyleDataSection;
	}
}

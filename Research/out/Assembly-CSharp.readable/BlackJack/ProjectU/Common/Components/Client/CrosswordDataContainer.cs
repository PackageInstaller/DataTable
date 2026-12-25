using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CrosswordDataContainer : CrosswordDataContainerBase, ICrosswordDataContainer, ICrosswordDataContainerBase
{
	private CrosswordDataSection _0024Qgb;

	public override void _0024FFD(CrosswordDataSectionBase p1)
	{
		base._0024FFD(p1);
		_0024Qgb = p1 as CrosswordDataSection;
	}
}

using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CrosswordDataContainer : CrosswordDataContainerBase, ICrosswordDataContainer, ICrosswordDataContainerBase
{
	private CrosswordDataSection _0024tFb;

	public override void _0024DED(CrosswordDataSectionBase _1)
	{
		base._0024DED(_1);
		_0024tFb = _1 as CrosswordDataSection;
	}
}

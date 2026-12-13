using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CrosswordDataContainer : CrosswordDataContainerBase, ICrosswordDataContainer, ICrosswordDataContainerBase
{
	private CrosswordDataSection _0024vDb;

	public override void _0024gZd(CrosswordDataSectionBase _1)
	{
		base._0024gZd(_1);
		_0024vDb = _1 as CrosswordDataSection;
	}
}

using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ShilipoGameDataContainer : ShilipoGameDataContainerBase, IShilipoGameDataContainer, IShilipoGameDataContainerBase
{
	private ShilipoGameDataSection _0024jgb;

	public override void _0024cfD(ShilipoGameDataSectionBase _1)
	{
		base._0024cfD(_1);
		_0024jgb = _1 as ShilipoGameDataSection;
	}
}

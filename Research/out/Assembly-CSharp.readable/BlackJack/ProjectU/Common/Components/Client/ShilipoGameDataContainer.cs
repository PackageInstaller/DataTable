using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ShilipoGameDataContainer : ShilipoGameDataContainerBase, IShilipoGameDataContainer, IShilipoGameDataContainerBase
{
	private ShilipoGameDataSection _0024GGb;

	public override void _0024egD(ShilipoGameDataSectionBase p1)
	{
		base._0024egD(p1);
		_0024GGb = p1 as ShilipoGameDataSection;
	}
}

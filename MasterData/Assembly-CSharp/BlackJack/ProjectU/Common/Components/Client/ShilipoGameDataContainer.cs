using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ShilipoGameDataContainer : ShilipoGameDataContainerBase, IShilipoGameDataContainer, IShilipoGameDataContainerBase
{
	private ShilipoGameDataSection _0024leb;

	public override void _0024EaD(ShilipoGameDataSectionBase _1)
	{
		base._0024EaD(_1);
		_0024leb = _1 as ShilipoGameDataSection;
	}
}

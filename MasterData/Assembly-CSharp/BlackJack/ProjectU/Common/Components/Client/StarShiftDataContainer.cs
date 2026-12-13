using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StarShiftDataContainer : StarShiftDataContainerBase, IStarShiftDataContainer, IStarShiftDataContainerBase
{
	private StarShiftDataSection _0024Neb;

	public override void _0024kaD(StarShiftDataSectionBase _1)
	{
		base._0024kaD(_1);
		_0024Neb = _1 as StarShiftDataSection;
	}
}

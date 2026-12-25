using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StarShiftDataContainer : StarShiftDataContainerBase, IStarShiftDataContainer, IStarShiftDataContainerBase
{
	private StarShiftDataSection _0024jGb;

	public override void _0024JgD(StarShiftDataSectionBase p1)
	{
		base._0024JgD(p1);
		_0024jGb = p1 as StarShiftDataSection;
	}
}

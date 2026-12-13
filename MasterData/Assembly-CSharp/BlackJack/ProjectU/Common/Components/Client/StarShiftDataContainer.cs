using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StarShiftDataContainer : StarShiftDataContainerBase, IStarShiftDataContainer, IStarShiftDataContainerBase
{
	private StarShiftDataSection _0024Lgb;

	public override void _0024HfD(StarShiftDataSectionBase _1)
	{
		base._0024HfD(_1);
		_0024Lgb = _1 as StarShiftDataSection;
	}
}

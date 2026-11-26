using Azur.Gameplay.Units.World;

namespace Azur.Gameplay.WorldPlayable;

public class GuideNavigatorInstanceComponent : WorldUnitInstanceComponent
{
	protected override void OnCreate()
	{
		if (worldUnit is GuideNavigatorUnit guideNavigatorUnit)
		{
			guideNavigatorUnit.OnInstanceCreateStart = OnInstanceCreateStart;
			guideNavigatorUnit.OnInstanceCreateFinish = OnWorldInstanceCreated;
			guideNavigatorUnit.OnInstanceDestory = OnWorldInstanceDestroy;
		}
	}

	protected override void RefreshIgnoreAoiInternal()
	{
	}
}

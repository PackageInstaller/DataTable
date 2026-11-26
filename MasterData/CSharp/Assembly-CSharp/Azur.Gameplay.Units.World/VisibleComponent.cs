using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class VisibleComponent : AzurUnitComponent
{
	public WorldUnit TargetUnit { get; private set; }

	public void SetEntityVisible(bool isShow, EEntityHideSource sources)
	{
		int num = TargetUnit.TryGetEntityId();
		if (num != 0)
		{
			AzurWorld.visbleMgr.SetEntityVisible(isShow, num, sources);
		}
	}

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
	}

	protected override void OnDispose()
	{
		TargetUnit = null;
	}
}

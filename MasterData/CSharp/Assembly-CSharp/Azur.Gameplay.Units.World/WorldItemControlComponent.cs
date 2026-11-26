using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class WorldItemControlComponent : AzurUnitComponent
{
	private WorldItemController m_WorldItemCtrl;

	public WorldUnit TargetUnit { get; private set; }

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
	}

	protected override void OnDispose()
	{
		TargetUnit = null;
	}

	public void SetWorldItemCtrl(IWorldInstance worldInstance)
	{
		m_WorldItemCtrl = worldInstance as WorldItemController;
	}
}

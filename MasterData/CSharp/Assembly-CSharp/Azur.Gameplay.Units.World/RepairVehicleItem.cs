using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class RepairVehicleItem : WorldUnit
{
	public override string ClassName => "RepairVehicleItem";

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		WorldInstance worldInstance2 = worldInstance as WorldInstance;
		if (worldInstance2 != null)
		{
			AzurWorld.Instance.SetGameObjectAttachToNode(worldInstance2.gameObject, "[Node-RepairItem]");
		}
		AddComponent<AzurUnitStateDriverComponent>();
	}
}

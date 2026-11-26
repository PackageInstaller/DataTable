using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("WorldUnit设置WorldNpc退场状态", 0)]
[Description("设置WorldNpc退场状态")]
public class SetWorldNpcUnitDisappear : ActionTask
{
	public bool isDisappearOver;

	public float exitDuration = 1f;

	protected override void OnExecute()
	{
		WorldNpc worldNpc = AzurWorld.worldUnitMgr.GetWorldUnit(unitId) as WorldNpc;
		ulong num = 0uL;
		if (worldNpc == null)
		{
			num = (entity?.GetEntity<WorldEntity>()?.worldData?.worldUnitId).GetValueOrDefault();
			worldNpc = AzurWorld.worldUnitMgr.GetWorldUnit(num) as WorldNpc;
		}
		if (worldNpc != null)
		{
			NpcInOutComponent component = worldNpc.GetComponent<NpcInOutComponent>();
			if (component == null || component.IsDisappearOver())
			{
				EndAction();
				return;
			}
			if (component.IsNeedDisappear())
			{
				component.SetUnitExitState(isDisappearOver, exitDuration);
				EndAction();
				return;
			}
		}
		(entity?.GetEntity<WorldEntity>()?.worldData?.spawnerId).GetValueOrDefault();
		EndAction();
	}
}

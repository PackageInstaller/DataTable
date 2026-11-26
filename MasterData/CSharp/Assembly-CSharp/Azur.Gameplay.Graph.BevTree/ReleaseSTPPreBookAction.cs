using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("WorldUnit 释放STP预约", 0)]
[Description("放弃当前准备前往的STP点，不移除已触发的STP占用")]
public class ReleaseSTPPreBookAction : CommonOneBaseAction
{
	public STPPreBookReleaseReason reason = STPPreBookReleaseReason.StateExited;

	protected override bool OnPlay()
	{
		ulong worldUnitId = unitId;
		if (worldUnitId == 0L && entity != null && entity.IsValid())
		{
			WorldEntity worldEntity = entity.GetEntity<WorldEntity>();
			if (worldEntity != null)
			{
				worldUnitId = worldEntity.worldData.worldUnitId;
			}
		}
		AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId)?.GetComponent<STPPreBookComponent>()?.ReleaseCurrent(reason);
		return true;
	}
}

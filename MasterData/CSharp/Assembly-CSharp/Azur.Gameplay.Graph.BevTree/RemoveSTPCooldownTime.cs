using Azur.Gameplay.STP;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("清除对应STP的冷却时间", 0)]
[Description("清除对应STP的冷却时间")]
public class RemoveSTPCooldownTime : ActionTask
{
	public BBParameter<int> usingSTPId;

	protected override void OnExecute()
	{
		if (usingSTPId == null)
		{
			return;
		}
		int value = usingSTPId.value;
		STPUnit sTPUnit = AzurWorld.STPMgr.GetSTPUnit(value);
		if (sTPUnit == null)
		{
			return;
		}
		if (entity != null)
		{
			NpcEntity npcEntity = entity?.GetEntity<NpcEntity>();
			if (npcEntity != null)
			{
				sTPUnit.ClearLastTriggerTimeForEntity(npcEntity.data.entityId);
			}
		}
		else if (unitId != 0L)
		{
			sTPUnit.ClearLastTriggerTimeForWorldUnit(unitId);
		}
	}
}

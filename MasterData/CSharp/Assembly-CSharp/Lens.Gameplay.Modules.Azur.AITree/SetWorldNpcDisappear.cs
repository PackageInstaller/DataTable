using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.Azur.AITree;

[Category("World")]
[Name("设置WorldNpc退场状态", 0)]
[Description("设置WorldNpc退场状态")]
public class SetWorldNpcDisappear : ActionTask
{
	public bool isDisappearOver;

	protected override void OnExecute()
	{
		if (entity.entity is NpcEntity npcEntity)
		{
			int worldMapId = npcEntity.worldData.worldMapId;
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
			if (worldMapUnit == null)
			{
				EndAction();
				return;
			}
			NpcInOutComponent component = worldMapUnit.GetComponent<NpcInOutComponent>();
			if (component == null || component.IsDisappearOver())
			{
				EndAction();
				return;
			}
			if (component.IsNeedDisappear())
			{
				component.SetDisappearOver(isDisappearOver);
				EndAction();
				return;
			}
		}
		MJLog.LogError("test寄！通知WorldNpc退场结束出了问题，Entity:{0}", entity);
		EndAction();
	}
}

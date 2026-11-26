using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/单位选择")]
[Description("根据WorldmapId将目标Entity保存至指定的黑板变量中")]
[Name("根据WorldmapId选择Entity", 0)]
public class SelectEntityByWorldmapId : ActionTask
{
	[Name("WorldmapId", 0)]
	public BBParameter<int> worldmapId;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<EntityWrap> result;

	protected override void OnExecute()
	{
		EntityWrap value = new EntityWrap
		{
			entity = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldmapId.value)?.GetInstance<WorldEntity>()?.BindHandle
		};
		result.value = value;
		EndAction();
	}
}

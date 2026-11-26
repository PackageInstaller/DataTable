using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("打开地图界面", 0)]
[Description("根据指定打开方式打开地图界面")]
public class OpenPageBigMapAction : UIOneBaseAction
{
	[Name("地图打开方式", 0)]
	public BBParameter<WorldConst.EPagBigMapOpenMode> openMode = WorldConst.EPagBigMapOpenMode.Default;

	protected override bool OnPlay()
	{
		if (entity.entity is WorldEntity worldEntity)
		{
			WorldAdapter.OpenPageBigMap(worldEntity.worldData.worldMapId, openMode.value);
		}
		return true;
	}
}

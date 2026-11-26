using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("Entity消融表现", 0)]
[Description("Entity渐隐渐显")]
public class EntityDissolveAction : EntityOneBaseAction
{
	[Name("是否显示", 0)]
	public BBParameter<bool> isShow;

	[Name("消融时间", 0)]
	public BBParameter<float> dissolveTime;

	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return true;
		}
		float time = 0f;
		bool flag = false;
		if (dissolveTime != null)
		{
			time = dissolveTime.value;
		}
		if (isShow != null)
		{
			flag = isShow.value;
		}
		PresentationUtility.SyncDissolveEntity(entity, time, flag);
		return true;
	}
}

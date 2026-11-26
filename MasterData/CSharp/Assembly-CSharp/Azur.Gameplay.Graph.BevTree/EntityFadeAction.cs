using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("EntityFade表现", 0)]
[Description("Entity渐隐渐显")]
public class EntityFadeAction : EntityOneBaseAction
{
	[Name("是否显示", 0)]
	public BBParameter<bool> isShow;

	[Name("Fade时间", 0)]
	public BBParameter<float> duration;

	[Name("隐藏原因", 0)]
	public BBParameter<EEntityHideSource> hideReason;

	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return true;
		}
		float num = 0f;
		bool flag = false;
		if (duration != null)
		{
			num = duration.value;
		}
		if (isShow != null)
		{
			flag = isShow.value;
		}
		if (flag)
		{
			WorldHelper.FadeInEntity(entity, num);
		}
		else
		{
			WorldHelper.FadeOutEntity(entity, destroy: false, num, hideReason?.value ?? EEntityHideSource.Common);
		}
		return true;
	}
}

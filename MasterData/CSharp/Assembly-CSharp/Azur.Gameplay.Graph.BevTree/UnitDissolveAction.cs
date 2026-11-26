using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("Unit消融表现", 0)]
[Description("Unit渐隐渐显")]
public class UnitDissolveAction : OneBaseActionTask
{
	[Name("是否显示", 0)]
	public BBParameter<bool> isShow;

	[Name("消融时间", 0)]
	public BBParameter<float> dissolveTime;

	protected override bool OnPlay()
	{
		if (null == null)
		{
			return true;
		}
		if (dissolveTime != null)
		{
			_ = dissolveTime.value;
		}
		if (isShow != null)
		{
			_ = isShow.value;
		}
		return true;
	}
}

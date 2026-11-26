using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("显示黑屏")]
[Name("显示黑屏", 0)]
public class ShowUIDialog : UIOneBaseAction
{
	[Name("黑屏持续时间", 0)]
	public BBParameter<float> duration;

	protected override bool OnPlay()
	{
		if (duration == null)
		{
			return false;
		}
		WorldAdapter.ShowBlackMaskPro(0f, duration.value, 0.1f);
		return true;
	}
}

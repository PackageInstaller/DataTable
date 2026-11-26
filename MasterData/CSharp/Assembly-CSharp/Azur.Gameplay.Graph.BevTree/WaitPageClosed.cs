using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("等待页面关闭", 0)]
[Description("等待页面关闭")]
public class WaitPageClosed : ActionTask
{
	[Name("页面名称", 0)]
	public string pageName;

	protected override void OnExecute()
	{
		if (UIManager.IsPageOpeningOrOpened(pageName))
		{
			UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		}
		else
		{
			EndAction(success: true);
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		if (!(args.GetString(0) != pageName))
		{
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			EndAction(success: true);
		}
	}
}

using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("关闭引导界面", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_CloseGuideUI : Flow_Guide_Action_UIBase
{
	public override string name => "关闭引导界面";

	public override void Invoke()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("GuideTutorialPanelController");
	}
}

using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导打开功能介绍", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_FunctionIntroduce : Flow_Guide_Action_UIBase
{
	[Header("触发的功能解锁id")]
	public int functionId;

	public override string name => $"打开功能介绍:{functionId}";

	public override void Invoke()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("GuidePanelController");
		Signals.Get<InfoHintGuideSignal>().Dispatch(functionId);
	}
}

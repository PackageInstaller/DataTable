using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导设置全屏遮罩Mask", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_Mask : Flow_Guide_Condition_Base
{
	[Header("是否显示全屏遮罩Mask")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_1, "是否显示全屏遮罩Mask")]
	public bool showMask = true;

	public override string name
	{
		get
		{
			string text = ((!showMask) ? "关闭全屏遮罩Mask" : "打开全屏遮罩Mask");
			return text + GetJumpPoint();
		}
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		if (showMask)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideTutorialPanelController");
			}
			Signals.Get<FlowGuideMaskStatusSignal>().Dispatch(arg1: true);
		}
		else
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("GuideTutorialPanelController");
			}
			Signals.Get<FlowGuideMaskStatusSignal>().Dispatch(arg1: false);
		}
		OnSuccess();
	}
}

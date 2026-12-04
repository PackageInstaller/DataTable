using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导静默监听UI路径点击", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_UISilentClick : Flow_Guide_Condition_UIBase
{
	[Header("点击UI的路径，这控件前身一般得跟着检查UI界面或者开启UI界面")]
	[GuideNodeField(E_GuideNodeFieldType.STRING_PARAM_1, "点击UI的路径，这控件前身一般得跟着检查UI界面或者开启UI界面")]
	public string UIPath;

	public override string name
	{
		get
		{
			string text = "";
			return "静默监听界面点击\n <color=#95ff00>界面:" + UIName + "\n 指定路径:" + UIPath + "</color>,\n" + text + GetJumpPoint();
		}
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowUIClickSignal>().AddListener(CallBack);
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideTutorialPanelController");
		}
		Log("监听路径点击，看看传的路径 " + UIPath + " uiname " + UIName);
		Signals.Get<FlowUISilentClickStartListenSignal>().Dispatch(new GuideClickData
		{
			guideGroupId = GuideGroupId,
			guideStepId = GuideStepId,
			isSilent = true,
			uiName = UIName,
			uiPath = UIPath
		});
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
	}

	private void CallBack(bool clickTarget)
	{
		if (clickTarget)
		{
			Log("[GuideFlow]点击成功，请点击路径 " + UIPath + " uiname " + UIName);
			base.OnSuccess();
			Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
		}
		else
		{
			Log("[GuideFlow]强制引导，请点击路径 " + UIPath + " uiname " + UIName);
		}
	}
}

using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听UI关闭", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_UIClose : Flow_Guide_Condition_UIBase
{
	[Header("同时检测UI是否处在隐藏状态")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_1, "同时检测UI是否处在隐藏状态")]
	public bool checkIsHide;

	private bool registerEvent;

	public override string name => "监听界面关闭事件 UI:" + UIName + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		registerEvent = false;
		Log("[引导][GuideFlowLog][界面Log]【注册关闭监听】uiName ： " + UIName);
		Signals.Get<CloseWindowOrPanelSignal>().AddListener(OnUIClose);
		if (checkIsHide)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenHide(UIName))
			{
				CallBack();
				return;
			}
			registerEvent = true;
			Signals.Get<CloseWindowOrPanelSignal>().AddListener(OnUIClose);
		}
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Log("[引导][GuideFlowLog][界面Log]【取消关闭监听】uiName ： " + UIName);
		Signals.Get<CloseWindowOrPanelSignal>().RemoveListener(OnUIClose);
		if (checkIsHide && registerEvent)
		{
			Signals.Get<HideWindowOrPanelSignal>().RemoveListener(OnUIHide);
		}
	}

	private void OnUIClose(string uiName)
	{
		if (!(UIName != uiName))
		{
			CallBack();
		}
	}

	private void OnUIHide(string uiName)
	{
		if (!(UIName != uiName) && MonoSingleton<UIViewManager>.Instance.IsUIScreenHide(UIName))
		{
			CallBack();
		}
	}

	private void CallBack()
	{
		OnSuccess();
		Log("[引导][GuideFlowLog][界面Log]界面已关闭 uiName ： " + UIName);
	}
}

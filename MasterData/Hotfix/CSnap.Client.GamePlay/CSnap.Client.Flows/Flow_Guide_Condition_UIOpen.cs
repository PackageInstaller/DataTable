using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听UI打开", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_UIOpen : Flow_Guide_Condition_UIBase
{
	[Header("同时检测UI是否处在显示状态")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_1, "同时检测UI是否处在显示状态")]
	public bool checkIsShow;

	private bool alreadyListen;

	public override string name => "监听界面打开事件 UI:" + UIName + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		if (checkIsShow ? MonoSingleton<UIViewManager>.Instance.IsUIScreenShow(UIName) : MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(UIName))
		{
			Log("[引导][GuideFlowLog][界面Log]【界面在监听前已经打开了】uiName ： " + UIName);
			CallBack();
			return;
		}
		alreadyListen = true;
		Log("[引导][GuideFlowLog][界面Log]【注册打开监听】uiName ： " + UIName);
		Signals.Get<OpenWindowOrPanelSignal>().AddListener(OnUIOpen);
		if (checkIsShow)
		{
			Signals.Get<ShowWindowOrPanelSignal>().AddListener(OnUIShow);
		}
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		if (alreadyListen)
		{
			alreadyListen = false;
			Signals.Get<OpenWindowOrPanelSignal>().RemoveListener(OnUIOpen);
			if (checkIsShow)
			{
				Signals.Get<ShowWindowOrPanelSignal>().RemoveListener(OnUIShow);
			}
		}
	}

	private void OnUIOpen(string uiName)
	{
		Log("[引导][GuideFlowLog][界面Log]【打开界面】uiName ： " + UIName + " 传参：" + uiName);
		if (!(UIName != uiName))
		{
			if (checkIsShow && !MonoSingleton<UIViewManager>.Instance.IsUIScreenShow(UIName))
			{
				Log("[引导][GuideFlowLog][界面Log]【打开界面】uiName ： " + UIName + " 传参：" + uiName + " ,界面未显示！");
			}
			else
			{
				CallBack();
			}
		}
	}

	private void OnUIShow(string uiName)
	{
		if (!(uiName != UIName) && MonoSingleton<UIViewManager>.Instance.IsUIScreenShow(UIName))
		{
			CallBack();
		}
	}

	private void CallBack()
	{
		OnSuccess();
		Log("[引导][GuideFlowLog][界面Log]界面已开启 uiName ： " + UIName);
	}
}

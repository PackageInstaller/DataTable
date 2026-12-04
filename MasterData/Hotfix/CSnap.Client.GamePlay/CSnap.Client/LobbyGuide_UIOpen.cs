using CSnap.Client.Flows;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_UIOpen))]
public class LobbyGuide_UIOpen : LobbyGuideStepNodeBase
{
	public bool checkIsShow;

	private bool alreadyListen;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		checkIsShow = tbData.BoolParam1;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (checkIsShow ? MonoSingleton<UIViewManager>.Instance.IsUIScreenShow(UIName) : MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(UIName))
		{
			OnSuccess();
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

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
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
				OnSuccess();
			}
		}
	}

	private void OnUIShow(string uiName)
	{
		if (!(uiName != UIName) && MonoSingleton<UIViewManager>.Instance.IsUIScreenShow(UIName))
		{
			OnSuccess();
		}
	}

	private void OnSuccess()
	{
		Log("[引导][GuideFlowLog][界面Log]界面已开启 uiName ： " + UIName);
		DoOutput("Out");
	}
}

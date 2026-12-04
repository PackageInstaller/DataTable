using CSnap.Client.Flows;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_UIClose))]
public class LobbyGuide_UIClose : LobbyGuideStepNodeBase
{
	public bool checkIsHide;

	private bool registerEvent;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		checkIsHide = tbData.BoolParam1;
	}

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		registerEvent = false;
		Log("[引导][GuideFlowLog][界面Log]【注册关闭监听】uiName ： " + UIName);
		Signals.Get<CloseWindowOrPanelSignal>().AddListener(OnUIClose);
		if (checkIsHide)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenHide(UIName))
			{
				OnSuccess();
				return;
			}
			registerEvent = true;
			Signals.Get<HideWindowOrPanelSignal>().AddListener(OnUIHide);
		}
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		Log("[引导][GuideFlowLog][界面Log]【取消关闭监听】uiName ： " + UIName);
		Signals.Get<CloseWindowOrPanelSignal>().RemoveListener(OnUIClose);
		if (checkIsHide)
		{
			Signals.Get<HideWindowOrPanelSignal>().RemoveListener(OnUIHide);
		}
	}

	private void OnUIClose(string uiName)
	{
		if (!(UIName != uiName))
		{
			OnSuccess();
		}
	}

	private void OnUIHide(string uiName)
	{
		if (!(UIName != uiName) && MonoSingleton<UIViewManager>.Instance.IsUIScreenHide(UIName))
		{
			OnSuccess();
		}
	}

	private void OnSuccess()
	{
		DoOutput("Out");
		Log("[引导][GuideFlowLog][界面Log]界面已关闭 uiName ： " + UIName);
	}
}

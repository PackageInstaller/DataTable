using CSnap.Client.Flows;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_UISilentClick))]
public class LobbyGuide_UISilentClick : LobbyGuideStepNodeBase
{
	protected string UIPath;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		UIPath = tbData.StringParam1;
	}

	protected override void OnStart()
	{
		base.OnStart();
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

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		Signals.Get<FlowUIClickSignal>().AddListener(CallBack);
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
	}

	private void CallBack(bool clickTarget)
	{
		if (clickTarget)
		{
			Log("[GuideFlow]点击成功，请点击路径 " + UIPath + " uiname " + UIName);
			DoOutput("Out");
		}
		else
		{
			Log("[GuideFlow]强制引导，请点击路径 " + UIPath + " uiname " + UIName);
		}
	}
}

using CSnap.Client.Flows;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_Mask))]
public class LobbyGuide_Mask : LobbyGuideStepNodeBase
{
	public bool showMask = true;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		showMask = tbData.BoolParam1;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (showMask)
		{
			Log("[引导][Flow] 开启全局遮罩 ");
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideTutorialPanelController");
			}
			Signals.Get<FlowGuideMaskStatusSignal>().Dispatch(arg1: true);
		}
		else
		{
			Log("[引导][Flow] 关闭全局遮罩 ");
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("GuideTutorialPanelController");
			}
			Signals.Get<FlowGuideMaskStatusSignal>().Dispatch(arg1: false);
		}
		DoOutput("Out");
	}
}

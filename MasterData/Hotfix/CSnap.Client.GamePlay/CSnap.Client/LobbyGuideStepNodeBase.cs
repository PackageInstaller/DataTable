using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

public abstract class LobbyGuideStepNodeBase : LobbyGuideNodeBase
{
	public int GuideGroupId { get; protected set; }

	public int GuideStepId { get; protected set; }

	public string UIName { get; protected set; }

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		GuideGroupId = tbData.GuideGroupId;
		GuideStepId = tbData.GuideStepId;
		UIName = tbData.UIName;
	}

	protected override void OnStart()
	{
		if (GuideGroupId > 0)
		{
			MonoSingleton<GuideManager>.Instance.SetCurrentGuideStep(GuideGroupId, GuideStepId);
		}
		base.OnStart();
	}

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		Signals.Get<FlowGuideJumpCurrentGuideStep>().AddListener(SkipCurrentStep);
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		Signals.Get<FlowGuideJumpCurrentGuideStep>().RemoveListener(SkipCurrentStep);
	}

	protected override void OnOutput(string portName)
	{
		base.OnOutput(portName);
		if (GuideGroupId > 0)
		{
			MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide(0, GuideGroupId, GuideStepId);
		}
	}

	private void SkipCurrentStep()
	{
		MonoSingleton<GuideManager>.Instance.Guiding = false;
		Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: false);
		Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(GuideGroupId, 0);
		OnReset();
	}
}

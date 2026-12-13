using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_GuideStepFinished)]
public class GuideTriggerGuideStepFinished : GuideTrigger
{
	private int m_guideStepId;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.GuideStepFinished, OnGuideStepFinished);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepFinished, OnGuideStepFinished);
	}

	private void OnGuideStepFinished(int _1)
	{
		m_guideStepId = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_guideStepId == GetParam<int>(0);
	}
}

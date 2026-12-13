using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_GuideGroupFinished)]
public class GuideTriggerGuideStepGroupFinished : GuideTrigger
{
	private int m_guideStepGroupId;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
	}

	private void OnGuideStepGroupFinished(int _1)
	{
		m_guideStepGroupId = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_guideStepGroupId == GetParam<int>(0);
	}
}

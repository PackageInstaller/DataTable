using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_ObjectActiveChanged)]
public class GuideTriggerObjectActiveChanged : GuideTrigger
{
	private string m_name;

	private bool m_isActive;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024rNb<string, bool>(EventID.GuideObjectActiveChanged, OnGuideObjectActiveChanged);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024TNb<string, bool>(EventID.GuideObjectActiveChanged, OnGuideObjectActiveChanged);
	}

	private void OnGuideObjectActiveChanged(string _1, bool _1)
	{
		m_name = _1;
		m_isActive = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		if (m_name == GetParam<string>(0))
		{
			return m_isActive == GetParam<bool>(1);
		}
		return false;
	}
}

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
		Singleton<EventManager>.Instance._0024xob<string, bool>(EventID.GuideObjectActiveChanged, OnGuideObjectActiveChanged);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024Zob<string, bool>(EventID.GuideObjectActiveChanged, OnGuideObjectActiveChanged);
	}

	private void OnGuideObjectActiveChanged(string p1, bool p2)
	{
		m_name = p1;
		m_isActive = p2;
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

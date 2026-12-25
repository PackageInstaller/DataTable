using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_UITaskPreStarted)]
public class GuideTriggerUITaskPreStarted : GuideTrigger
{
	private string m_taskName;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPreStart, OnUITaskPreStart);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPreStart, OnUITaskPreStart);
	}

	private void OnUITaskPreStart(string p1)
	{
		m_taskName = p1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_taskName == GetParam<string>(0);
	}
}

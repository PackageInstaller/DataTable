using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_UITaskStarted)]
public class GuideTriggerUITaskStarted : GuideTrigger
{
	private string m_taskName;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnStart, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnResume, OnUITaskStartOrResume);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnStart, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnResume, OnUITaskStartOrResume);
	}

	private void OnUITaskStartOrResume(string _1)
	{
		m_taskName = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_taskName == GetParam<string>(0);
	}
}

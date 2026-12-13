using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_UITaskStoped)]
public class GuideTriggerUITaskStoped : GuideTrigger
{
	private string m_taskName;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	private void OnUITaskStopOrPause(string _1)
	{
		m_taskName = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_taskName == GetParam<string>(0);
	}
}

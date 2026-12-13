namespace BlackJack.BJFramework.Runtime.UI;

public class TaskNotifyUIProcess : UIProcess
{
	protected string m_taskName;

	protected string m_notifyType;

	protected string m_notifyDesc;

	public TaskNotifyUIProcess(string _1, string _1, string _1, ProcessExecMode _1)
		: base(_1)
	{
		m_taskName = _1;
		m_notifyType = _1;
		m_notifyDesc = _1;
	}

	protected override void OnStart()
	{
		UIManager.Instance.EventOnUITaskNotify += OnUITaskNotify;
		base.OnStart();
	}

	protected void OnUITaskNotify(UITaskBase _1, string _1, string _1)
	{
		if (!(_1.Name != m_taskName) && !(_1 != m_notifyType) && !(_1 != m_notifyDesc))
		{
			UIManager.Instance.EventOnUITaskNotify -= OnUITaskNotify;
			OnStop(StopOption.Complete);
		}
	}
}

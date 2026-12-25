namespace BlackJack.BJFramework.Runtime.UI;

public class TaskNotifyUIProcess : UIProcess
{
	protected string m_taskName;

	protected string m_notifyType;

	protected string m_notifyDesc;

	public TaskNotifyUIProcess(string p1, string p2, string p3, ProcessExecMode p4)
		: base(p4)
	{
		m_taskName = p1;
		m_notifyType = p2;
		m_notifyDesc = p3;
	}

	protected override void OnStart()
	{
		UIManager.Instance.EventOnUITaskNotify += OnUITaskNotify;
		base.OnStart();
	}

	protected void OnUITaskNotify(UITaskBase p1, string p2, string p3)
	{
		if (!(p1.Name != m_taskName) && !(p2 != m_notifyType) && !(p3 != m_notifyDesc))
		{
			UIManager.Instance.EventOnUITaskNotify -= OnUITaskNotify;
			OnStop(StopOption.Complete);
		}
	}
}

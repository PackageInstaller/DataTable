using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class WaitCommonVisibleGateUIProcess : UIProcess
{
	private readonly UITaskBase m_owner;

	public WaitCommonVisibleGateUIProcess(UITaskBase _1, ProcessExecMode _1)
		: base(_1)
	{
		m_owner = _1;
	}

	protected override void OnStart()
	{
		if (!IsOwnerRunning())
		{
			OnStop(StopOption.Cancel);
			base.OnStart();
		}
		else if (CommonUITask.Instance == null || !CommonUITask.Instance.IsCommonVisibleGateBlocked())
		{
			OnStop(StopOption.Complete);
			base.OnStart();
		}
		else
		{
			CommonUITask.Instance.WaitCommonVisibleGate(OnCommonVisibleGateReady);
			base.OnStart();
		}
	}

	private void OnCommonVisibleGateReady()
	{
		if (m_state == UIProcessState.Started)
		{
			OnStop((!IsOwnerRunning()) ? StopOption.Cancel : StopOption.Complete);
		}
	}

	private bool IsOwnerRunning()
	{
		if (m_owner != null)
		{
			return m_owner.State == Task.TaskState.Running;
		}
		return true;
	}
}

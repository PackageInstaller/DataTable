using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class ProxyPrepareTask : FlowTask
{
	private IProxyPrepare m_PrepareHandle;

	protected override void OnStart()
	{
		m_PrepareHandle = AzurWorld.proxyCenter.curProxy as IProxyPrepare;
		m_PrepareHandle?.PrepareProxy();
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		if (m_PrepareHandle == null)
		{
			return 1f;
		}
		float prepareProgress = m_PrepareHandle.GetPrepareProgress();
		if (!m_PrepareHandle.ProxyPrepared())
		{
			return Mathf.Min(prepareProgress, 0.99f);
		}
		return 1f;
	}

	public override string OvertimeLog()
	{
		return "Proxy:" + (m_PrepareHandle?.GetType().Name ?? "null");
	}

	public override bool IsTaskComplete()
	{
		if (m_PrepareHandle == null)
		{
			return true;
		}
		return m_PrepareHandle.ProxyPrepared();
	}

	protected override void ResetTask()
	{
		m_PrepareHandle = null;
	}

	protected override void OnEnd()
	{
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.ProxyFlowComplete);
	}
}

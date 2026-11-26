using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class WaitProcess : BaseProcess
{
	private float m_WaitTime;

	public static WaitProcess GetProcess(float waitTime, Action endCallBack = null)
	{
		WaitProcess waitProcess = ClassManager.Get<WaitProcess>();
		waitProcess.m_WaitTime = waitTime;
		waitProcess.Init(endCallBack);
		return waitProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_WaitTime = 0f;
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		m_WaitTime -= deltaTime;
		if (m_WaitTime <= 0f)
		{
			End();
		}
	}
}

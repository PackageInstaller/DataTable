using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class OutMountProcess : BaseProcess
{
	private bool m_IsImmediate = true;

	public static OutMountProcess GetProcess(bool immediate, Action endCallBack = null)
	{
		OutMountProcess outMountProcess = ClassManager.Get<OutMountProcess>();
		outMountProcess.m_IsImmediate = immediate;
		outMountProcess.Init(endCallBack);
		return outMountProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_IsImmediate = true;
	}

	protected override void OnStart()
	{
		base.OnStart();
		AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl(OnOutMountEnd, m_IsImmediate);
	}

	private void OnOutMountEnd()
	{
		End();
	}
}

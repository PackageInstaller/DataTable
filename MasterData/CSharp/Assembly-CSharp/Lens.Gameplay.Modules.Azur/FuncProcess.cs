using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class FuncProcess : BaseProcess
{
	private Action m_function;

	public static FuncProcess GetProcess(Action func, Action endCallBack = null)
	{
		FuncProcess funcProcess = ClassManager.Get<FuncProcess>();
		funcProcess.m_function = func;
		funcProcess.Init(endCallBack);
		return funcProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_function = null;
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_function?.Invoke();
		End();
	}
}

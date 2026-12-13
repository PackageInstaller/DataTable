using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public static class ProjectUUIProcessFactory
{
	public static UIProcess CreateEmptyProcess()
	{
		return new CustomUIProcess(null, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess CreateActionProcess(Action _1)
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			_1?.Invoke();
			action?.Invoke(obj: true);
		});
	}

	public static UIProcess CreateFailedProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			action?.Invoke(obj: false);
		});
	}

	public static UIProcess CreateAsyncActionProcess(Action<Action<bool>> _1)
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			if (_1 == null)
			{
				action?.Invoke(obj: true);
			}
			else
			{
				_1((bool obj) =>
				{
					action?.Invoke(obj);
				});
			}
		});
	}

	public static UIProcess CreateWaitUITaskLoadAllResCompletedProcess(Type _1, Action _1)
	{
		return new WaitUITaskLoadAllResCompletedUIProcess(_1, _1, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess CreateOpenUITaskProcess(Type _1, Action _1)
	{
		return new OpenUITaskUIProcess(_1, _1, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess CreateWaitUITaskPipelineEndProcess(Type _1, Action _1)
	{
		return new WaitUITaskPipelineEndUIProcess(_1, _1, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess Serial(params UIProcess[] _1)
	{
		return CreateCompositeProcess(UIProcess.ProcessExecMode.Serial, _1);
	}

	public static UIProcess Parallel(params UIProcess[] _1)
	{
		return CreateCompositeProcess(UIProcess.ProcessExecMode.Parallel, _1);
	}

	public static UIProcess CreateWaitCommonVisibleGateProcess(UITaskBase _1)
	{
		return new WaitCommonVisibleGateUIProcess(_1, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess CreateDialogProcess(UITaskBase _1, int _1, DialogCallType _1 = DialogCallType.Normal, Action<int> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		return new DialogUITaskUIProcess(_1, _1, _1, _1, _1, _1, UIProcess.ProcessExecMode.Serial);
	}

	private static UIProcess CreateCompositeProcess(UIProcess.ProcessExecMode _1, params UIProcess[] _1)
	{
		CustomUIProcess customUIProcess = new CustomUIProcess(null, _1);
		if (_1 == null)
		{
			return customUIProcess;
		}
		foreach (UIProcess uIProcess in _1)
		{
			customUIProcess.AddChild(uIProcess);
		}
		return customUIProcess;
	}
}

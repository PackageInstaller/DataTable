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

	public static UIProcess CreateActionProcess(Action p1)
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			p1?.Invoke();
			action?.Invoke(obj: true);
		});
	}

	public static UIProcess CreateFailedProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			p1?.Invoke(obj: false);
		});
	}

	public static UIProcess CreateAsyncActionProcess(Action<Action<bool>> p1)
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			if (p1 == null)
			{
				action?.Invoke(obj: true);
			}
			else
			{
				p1((bool obj) =>
				{
					action?.Invoke(obj);
				});
			}
		});
	}

	public static UIProcess CreateWaitUITaskLoadAllResCompletedProcess(Type p1, Action p2)
	{
		return new WaitUITaskLoadAllResCompletedUIProcess(p1, p2, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess CreateOpenUITaskProcess(Type p1, Action p2)
	{
		return new OpenUITaskUIProcess(p1, p2, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess CreateWaitUITaskPipelineEndProcess(Type p1, Action p2)
	{
		return new WaitUITaskPipelineEndUIProcess(p1, p2, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess Serial(params UIProcess[] p1)
	{
		return CreateCompositeProcess(UIProcess.ProcessExecMode.Serial, p1);
	}

	public static UIProcess Parallel(params UIProcess[] p1)
	{
		return CreateCompositeProcess(UIProcess.ProcessExecMode.Parallel, p1);
	}

	public static UIProcess CreateWaitCommonVisibleGateProcess(UITaskBase p1)
	{
		return new WaitCommonVisibleGateUIProcess(p1, UIProcess.ProcessExecMode.Serial);
	}

	public static UIProcess CreateDialogProcess(UITaskBase p1, int p2, DialogCallType p3 = DialogCallType.Normal, Action<int> p4 = null, bool p5 = false, List<int> p6 = null)
	{
		return new DialogUITaskUIProcess(p1, p2, p3, p4, p5, p6, UIProcess.ProcessExecMode.Serial);
	}

	private static UIProcess CreateCompositeProcess(UIProcess.ProcessExecMode p1, params UIProcess[] p2)
	{
		CustomUIProcess customUIProcess = new CustomUIProcess(null, p1);
		if (p2 == null)
		{
			return customUIProcess;
		}
		foreach (UIProcess p3 in p2)
		{
			customUIProcess.AddChild(p3);
		}
		return customUIProcess;
	}
}

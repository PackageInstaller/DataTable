namespace BlackJack.BJFramework.Runtime.UI;

public static class UIProcessFactory
{
	public static CommonUIStateEffectProcess CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode p1, params UIPlayingEffectInfo[] p2)
	{
		if (p2 == null || p2.Length == 0)
		{
			return new CommonUIStateEffectProcess(null, p1);
		}
		CommonUIStateEffectProcess commonUIStateEffectProcess = new CommonUIStateEffectProcess(p2[0], p1);
		for (int i = 1; i < p2.Length; i++)
		{
			commonUIStateEffectProcess.AddChild(new CommonUIStateEffectProcess(p2[i], UIProcess.ProcessExecMode.Parallel));
		}
		return commonUIStateEffectProcess;
	}

	public static CustomUIProcess CreateExecutorProcess(UIProcess.ProcessExecMode p1, params CustomUIProcess.UIProcessExecutor[] p2)
	{
		if (p2 == null || p2.Length == 0)
		{
			return new CustomUIProcess(null, p1);
		}
		CustomUIProcess customUIProcess = new CustomUIProcess(p2[0], p1);
		for (int i = 1; i < p2.Length; i++)
		{
			customUIProcess.AddChild(new CustomUIProcess(p2[i], UIProcess.ProcessExecMode.Parallel));
		}
		return customUIProcess;
	}

	public static TaskNotifyUIProcess CreateTaskNofityProcess(UIProcess.ProcessExecMode p1, string p2, string p3, string p4)
	{
		return new TaskNotifyUIProcess(p2, p3, p4, p1);
	}
}

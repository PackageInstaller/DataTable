namespace BlackJack.BJFramework.Runtime.UI;

public static class UIProcessFactory
{
	public static CommonUIStateEffectProcess CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode _1, params UIPlayingEffectInfo[] _1)
	{
		if (_1 == null || _1.Length == 0)
		{
			return new CommonUIStateEffectProcess(null, _1);
		}
		CommonUIStateEffectProcess commonUIStateEffectProcess = new CommonUIStateEffectProcess(_1[0], _1);
		for (int i = 1; i < _1.Length; i++)
		{
			commonUIStateEffectProcess.AddChild(new CommonUIStateEffectProcess(_1[i], UIProcess.ProcessExecMode.Parallel));
		}
		return commonUIStateEffectProcess;
	}

	public static CustomUIProcess CreateExecutorProcess(UIProcess.ProcessExecMode _1, params CustomUIProcess.UIProcessExecutor[] _1)
	{
		if (_1 == null || _1.Length == 0)
		{
			return new CustomUIProcess(null, _1);
		}
		CustomUIProcess customUIProcess = new CustomUIProcess(_1[0], _1);
		for (int i = 1; i < _1.Length; i++)
		{
			customUIProcess.AddChild(new CustomUIProcess(_1[i], UIProcess.ProcessExecMode.Parallel));
		}
		return customUIProcess;
	}

	public static TaskNotifyUIProcess CreateTaskNofityProcess(UIProcess.ProcessExecMode _1, string _1, string _1, string _1)
	{
		return new TaskNotifyUIProcess(_1, _1, _1, _1);
	}
}

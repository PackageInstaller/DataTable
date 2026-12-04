using System;
using System.Threading.Tasks;

namespace LogicTimeLineTools;

public static class TaskAsyncHelper
{
	public static async void RunAsync(Action function, Action callback)
	{
		await ((Func<Task>)(() => Task.Run(() =>
		{
			function();
		})))();
		callback?.Invoke();
	}

	public static async void RunAsync<TResult>(Func<TResult> function, Action<TResult> callback)
	{
		TResult obj = await ((Func<Task<TResult>>)(() => Task.Run(() => function())))();
		callback?.Invoke(obj);
	}
}

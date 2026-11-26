using System;
using Cysharp.Threading.Tasks;

namespace Azur.Gameplay.Core.Extension;

public static class UniTaskExtenstion
{
	public static void ToSyncAction<T>(this UniTask<T> task, Action<T> callback)
	{
		if (callback == null)
		{
			task.Forget();
		}
		else
		{
			task.ContinueWith(callback).Forget();
		}
	}

	public static void ToSyncAction(this UniTask task, Action callback)
	{
		if (callback == null)
		{
			task.Forget();
		}
		else
		{
			task.ContinueWith(callback).Forget();
		}
	}
}

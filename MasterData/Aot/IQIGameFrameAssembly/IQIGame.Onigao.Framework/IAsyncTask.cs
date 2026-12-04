using System;

namespace IQIGame.Onigao.Framework;

public interface IAsyncTask
{
	void DoAsyncTask();

	void RegisterAsyncTaskCallback(Action<bool, IAsyncTask> listener);

	void RemoveAsyncTaskCallback(Action<bool, IAsyncTask> listener);
}

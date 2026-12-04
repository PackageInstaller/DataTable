using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

internal abstract class Counter : IReusableClass
{
	protected float _Counter;

	public uint id { get; private set; }

	public float Interval { get; private set; }

	public Action Handler { get; private set; }

	public int Loop { get; protected set; }

	public bool Expired { get; protected set; }

	public AutoResetUniTaskCompletionSource autoResetUniTask { get; set; }

	public uint MaxStore => 50u;

	public Counter()
	{
	}

	public virtual void Init(uint id, float interval, Action handler, int loop)
	{
		if (interval < 0f)
		{
			throw new Exception($"定时器间隔不能小于0. 目前 interval = {interval}");
		}
		this.id = id;
		Interval = interval;
		Handler = handler;
		Loop = loop;
	}

	public UniTask AwaitCount()
	{
		if (autoResetUniTask != null)
		{
			return autoResetUniTask.Task;
		}
		autoResetUniTask = AutoResetUniTaskCompletionSource.Create();
		return autoResetUniTask.Task;
	}

	private void InvokeTaskResult()
	{
		if (autoResetUniTask != null)
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = autoResetUniTask;
			autoResetUniTask = null;
			autoResetUniTaskCompletionSource.TrySetResult();
		}
	}

	private void InvokeTaskCancel()
	{
		if (autoResetUniTask != null)
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = autoResetUniTask;
			autoResetUniTask = null;
			autoResetUniTaskCompletionSource.TrySetCanceled();
		}
	}

	public virtual void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (Expired)
		{
			return;
		}
		AddCount(deltaTime, unscaledDeltaTime);
		if (!(_Counter >= Interval))
		{
			return;
		}
		if (Loop < 0)
		{
			_Counter -= Interval;
			CallComplete();
			return;
		}
		Loop--;
		if (Loop <= 0)
		{
			Expired = true;
			CallComplete();
		}
		else
		{
			_Counter -= Interval;
			CallComplete();
		}
	}

	public void Stop(bool invokeComplete)
	{
		if (!Expired)
		{
			Expired = true;
			if (invokeComplete)
			{
				CallComplete();
			}
			else
			{
				InvokeTaskCancel();
			}
		}
	}

	protected virtual void CallComplete()
	{
		try
		{
			Handler?.Invoke();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		InvokeTaskResult();
	}

	protected abstract void AddCount(float deltaTime, float unscaledDeltaTime);

	public void OnReset()
	{
		id = 0u;
		Interval = 0f;
		Loop = 0;
		Handler = null;
		Expired = false;
		_Counter = 0f;
		InvokeTaskCancel();
	}
}

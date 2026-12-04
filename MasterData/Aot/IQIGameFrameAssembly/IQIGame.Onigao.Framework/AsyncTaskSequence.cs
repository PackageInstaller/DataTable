using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class AsyncTaskSequence : IReusableClass
{
	private static readonly ListPoolImpl<IAsyncTask> _listPool = new ListPoolImpl<IAsyncTask>();

	private int _curSequenceIndex;

	private int _sequenceCount;

	private int _curSequenceTaskCount;

	private int _finishTaskCount;

	protected Dictionary<IAsyncTask, bool> _allTask = new Dictionary<IAsyncTask, bool>();

	protected List<List<IAsyncTask>> _taskSequence = new List<List<IAsyncTask>>();

	private bool _isRunning;

	private Action<bool, IAsyncTask> _onAsyncTaskCallback;

	private AutoResetUniTaskCompletionSource _taskCompletionSource;

	public bool IsFailTermination { get; protected set; }

	public int CurSequenceIndex
	{
		get
		{
			return _curSequenceIndex;
		}
		protected set
		{
			_curSequenceIndex = value;
		}
	}

	public int SequenceCount
	{
		get
		{
			return _sequenceCount;
		}
		protected set
		{
			_sequenceCount = value;
		}
	}

	public int CurSequenceTaskCount
	{
		get
		{
			return _curSequenceTaskCount;
		}
		protected set
		{
			_curSequenceTaskCount = value;
		}
	}

	public int TaskCount => _allTask.Count;

	public int FinishTaskCount
	{
		get
		{
			return _finishTaskCount;
		}
		protected set
		{
			_finishTaskCount = value;
		}
	}

	public bool IsRunning
	{
		get
		{
			return _isRunning;
		}
		protected set
		{
			_isRunning = value;
		}
	}

	public virtual uint MaxStore => 30u;

	public event Action<AsyncTaskSequence, bool, IAsyncTask> OnOneTaskFinish;

	public event Action<AsyncTaskSequence> OnAllTaskFinish;

	public AsyncTaskSequence()
	{
		_onAsyncTaskCallback = OnAsyncTaskCallback;
	}

	public List<IAsyncTask> GetLastSequence()
	{
		if (_taskSequence.Count == 0)
		{
			return null;
		}
		return _taskSequence[_taskSequence.Count - 1];
	}

	public AsyncTaskSequence Append(IAsyncTask task)
	{
		if (IsRunning)
		{
			Debug.LogError("Task is Runing,can't to add task");
			return this;
		}
		if (task == null)
		{
			return this;
		}
		if (_allTask.ContainsKey(task))
		{
			return this;
		}
		_allTask.Add(task, value: false);
		int sequenceCount = SequenceCount;
		_taskSequence.Add(_listPool.Get());
		_taskSequence[sequenceCount].Add(task);
		SequenceCount++;
		return this;
	}

	public AsyncTaskSequence Join(IAsyncTask task)
	{
		if (IsRunning)
		{
			Debug.LogError("Task is Runing,can't to add task");
			return this;
		}
		if (task == null)
		{
			return this;
		}
		if (_allTask.ContainsKey(task))
		{
			return this;
		}
		_allTask.Add(task, value: false);
		int num = SequenceCount - 1;
		if (num < 0)
		{
			num = 0;
			_taskSequence.Add(_listPool.Get());
			SequenceCount++;
		}
		_taskSequence[num].Add(task);
		return this;
	}

	public AsyncTaskSequence Start()
	{
		if (IsRunning)
		{
			Debug.LogError("Task is Already Runing");
			return this;
		}
		if (SequenceCount == 0)
		{
			Debug.LogWarning("no async task to do!");
			AutoResetUniTaskCompletionSource taskCompletionSource = _taskCompletionSource;
			_taskCompletionSource = null;
			if (OnAllTaskFinish != null)
			{
				OnAllTaskFinish(this);
			}
			taskCompletionSource?.TrySetResult();
		}
		else
		{
			IsRunning = true;
			CurSequenceIndex = 0;
			FinishTaskCount = 0;
			DoNextSequence();
		}
		return this;
	}

	private void DoNextSequence()
	{
		if (CurSequenceIndex < SequenceCount)
		{
			List<IAsyncTask> list = _taskSequence[CurSequenceIndex];
			CurSequenceTaskCount = list.Count;
			CurSequenceIndex++;
			for (int i = 0; i < list.Count; i++)
			{
				IAsyncTask asyncTask = list[i];
				asyncTask.RegisterAsyncTaskCallback(_onAsyncTaskCallback);
				asyncTask.DoAsyncTask();
			}
		}
	}

	public void Stop()
	{
		OnReset();
	}

	private void OnAsyncTaskCallback(bool result, IAsyncTask task)
	{
		if (!_allTask.TryGetValue(task, out var value) | value)
		{
			return;
		}
		_allTask[task] = true;
		FinishTaskCount++;
		task.RemoveAsyncTaskCallback(_onAsyncTaskCallback);
		if (OnOneTaskFinish != null)
		{
			OnOneTaskFinish(this, result, task);
		}
		if (!result && IsFailTermination)
		{
			Stop();
			return;
		}
		if (FinishTaskCount >= TaskCount)
		{
			IsRunning = false;
			AutoResetUniTaskCompletionSource taskCompletionSource = _taskCompletionSource;
			_taskCompletionSource = null;
			Action<AsyncTaskSequence> action = OnAllTaskFinish;
			OnAllTaskFinish = null;
			try
			{
				action?.Invoke(this);
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
			}
			try
			{
				taskCompletionSource?.TrySetResult();
				return;
			}
			catch (Exception e2)
			{
				LogGame.LogException(e2);
				return;
			}
		}
		if (--CurSequenceTaskCount <= 0)
		{
			DoNextSequence();
		}
	}

	public void OnReset()
	{
		IsRunning = false;
		IsFailTermination = false;
		CurSequenceIndex = 0;
		SequenceCount = 0;
		CurSequenceTaskCount = 0;
		FinishTaskCount = 0;
		foreach (KeyValuePair<IAsyncTask, bool> item in _allTask)
		{
			if (!item.Value)
			{
				item.Key?.RemoveAsyncTaskCallback(_onAsyncTaskCallback);
			}
		}
		_allTask.Clear();
		for (int i = 0; i < _taskSequence.Count; i++)
		{
			_listPool.Put(_taskSequence[i]);
		}
		_taskSequence.Clear();
		OnOneTaskFinish = null;
		OnAllTaskFinish = null;
		CancelAwait();
	}

	public static AsyncTaskSequence Create(bool isFailTermination = false)
	{
		AsyncTaskSequence asyncTaskSequence = ClassPool.Get<AsyncTaskSequence>();
		asyncTaskSequence.IsFailTermination = isFailTermination;
		return asyncTaskSequence;
	}

	public void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public UniTask StartAwait()
	{
		if (_taskCompletionSource != null)
		{
			Debug.LogError("Start Await Error:already has AutoResetUniTaskCompletionSource");
			return UniTask.CompletedTask;
		}
		_taskCompletionSource = AutoResetUniTaskCompletionSource.Create();
		return _taskCompletionSource.Task;
	}

	public void CancelAwait()
	{
		if (_taskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource taskCompletionSource = _taskCompletionSource;
			_taskCompletionSource = null;
			taskCompletionSource.TrySetCanceled();
		}
	}

	public void CompleteAwait()
	{
		if (_taskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource taskCompletionSource = _taskCompletionSource;
			_taskCompletionSource = null;
			taskCompletionSource.TrySetResult();
		}
	}
}

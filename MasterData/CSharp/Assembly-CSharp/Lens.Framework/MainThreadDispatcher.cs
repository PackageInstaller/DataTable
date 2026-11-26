using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Framework;

public class MainThreadDispatcher : SingletonMono<MainThreadDispatcher>
{
	public struct FrameTask(string name, Task task, int execFrameNo = -1, int taskId = -1)
	{
		public string name = name;

		public Task task = task;

		public int taskId = taskId;

		public int execFrameNo = execFrameNo;
	}

	public struct SimpleTask(ISimpleTaskCompleteSource completeSource)
	{
		public readonly ISimpleTaskCompleteSource completeSource = completeSource;

		public SimpleTaskAwaiter GetAwaiter()
		{
			return new SimpleTaskAwaiter(this, completeSource);
		}

		public static SimpleTask DelayFrame(int frame)
		{
			return new SimpleTask(DelayFrameSource.Create(frame));
		}
	}

	public struct SimpleTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
	{
		private SimpleTask task;

		private ISimpleTaskCompleteSource completeSource;

		public bool IsCompleted => completeSource.IsCompleted;

		public SimpleTaskAwaiter(SimpleTask task, ISimpleTaskCompleteSource completeSource)
		{
			this.task = task;
			this.completeSource = completeSource;
		}

		public void GetResult()
		{
		}

		public void OnCompleted(Action continuation)
		{
			UnsafeOnCompleted(continuation);
		}

		public void UnsafeOnCompleted(Action continuation)
		{
			task.completeSource.OnCompleted(continuation);
		}
	}

	public interface ISimpleTaskCompleteSource
	{
		bool IsCompleted { get; }

		bool MoveNext();

		void OnCompleted(Action action);
	}

	public class DelayFrameSource : ISimpleTaskCompleteSource
	{
		private static Queue<DelayFrameSource> pool = new Queue<DelayFrameSource>();

		private int frame;

		private Action action;

		public bool IsCompleted => frame <= 0;

		public static DelayFrameSource Create(int frame)
		{
			DelayFrameSource delayFrameSource = default;
			if (!pool.TryDequeue(ref delayFrameSource))
			{
				delayFrameSource = new DelayFrameSource();
			}
			delayFrameSource.frame = frame;
			SingletonMono<MainThreadDispatcher>.p_instance.AddSimpleTaskSource(delayFrameSource);
			return delayFrameSource;
		}

		public bool MoveNext()
		{
			if (frame <= 0)
			{
				action?.Invoke();
				Return();
				return false;
			}
			frame--;
			return true;
		}

		public void OnCompleted(Action action)
		{
			this.action = action;
		}

		private void Return()
		{
			frame = 0;
			action = null;
			pool.Enqueue(this);
		}
	}

	private readonly List<FrameTask> _taskList = new List<FrameTask>();

	private readonly object _lockObj = new object();

	private int _currentFrameCount = -1;

	private const double DEFAULT_BUDGET_MS = 5.0;

	private double _timeBudgetMs = 5.0;

	private int _mainThreadId = -1;

	public Queue<ISimpleTaskCompleteSource> taskQueue = new Queue<ISimpleTaskCompleteSource>(10);

	public List<ISimpleTaskCompleteSource> taskList = new List<ISimpleTaskCompleteSource>(10);

	private object lockList = new object();

	private object lockQueue = new object();

	private bool running;

	private int CurrentFrameCount
	{
		get
		{
			if (IsInMainThread)
			{
				_currentFrameCount = Time.frameCount;
			}
			return _currentFrameCount;
		}
	}

	private static int CurrentThreadId => Thread.CurrentThread.ManagedThreadId;

	public bool IsInMainThread => CurrentThreadId == _mainThreadId;

	protected override void Awake()
	{
		_currentFrameCount = Time.frameCount;
		_mainThreadId = CurrentThreadId;
		base.Awake();
	}

	public void SetTimeBudgetMilliseconds(double ms)
	{
		_timeBudgetMs = ((ms <= 0.0) ? 0.0 : ms);
	}

	public void AddFrameTask(string name, Task task, int execFrameNo = -1, int id = -1)
	{
		FrameTask item = new FrameTask(name, task, execFrameNo, id);
		if (IsInMainThread)
		{
			_taskList.Add(item);
			return;
		}
		lock (_lockObj)
		{
			_taskList.Add(item);
		}
	}

	public void Invoke(Action action, int id = -1)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (SingletonMono<MainThreadDispatcher>.p_instance.IsInMainThread)
		{
			action();
		}
		else
		{
			SingletonMono<MainThreadDispatcher>.p_instance.AddFrameTask("action", new Task(action), -1, id);
		}
	}

	public void InvokeAtFrame(Action action, int nextFrameIndex, int id = -1)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (IsInMainThread && nextFrameIndex <= 0)
		{
			action();
		}
		else
		{
			AddFrameTask(string.Format("{0}:{1}", "action", id), new Task(action), nextFrameIndex + CurrentFrameCount, id);
		}
	}

	public void InvokeAtFrame<T1>(Action<T1> action, T1 p1, int nextFrameIndex = -1, int id = -1)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (IsInMainThread && nextFrameIndex <= 0)
		{
			action(p1);
			return;
		}
		AddFrameTask(string.Format("{0}:{1}", "action", id), new Task(() =>
		{
			action(p1);
		}), nextFrameIndex + CurrentFrameCount, id);
	}

	public void InvokeAtFrame<T1, T2>(Action<T1, T2> action, T1 p1, T2 p2, int nextFrameIndex = -1, int id = -1)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (IsInMainThread && nextFrameIndex <= 0)
		{
			action(p1, p2);
			return;
		}
		AddFrameTask(string.Format("{0}:{1}", "action", id), new Task(() =>
		{
			action(p1, p2);
		}), nextFrameIndex + CurrentFrameCount, id);
	}

	public void InvokeAtFrame<T1, T2, T3>(Action<T1, T2, T3> action, T1 p1, T2 p2, T3 p3, int nextFrameIndex = -1, int id = -1)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (IsInMainThread && nextFrameIndex <= 0)
		{
			action(p1, p2, p3);
			return;
		}
		AddFrameTask(string.Format("{0}:{1}", "action", id), new Task(() =>
		{
			action(p1, p2, p3);
		}), nextFrameIndex + CurrentFrameCount, id);
	}

	public Task InvokeAsync(Action action, int id = -1)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (IsInMainThread)
		{
			action();
			return Task.CompletedTask;
		}
		Task task = new Task(action);
		lock (_lockObj)
		{
			_taskList.Add(new FrameTask(string.Format("{0}:{1}", "action", id), task, -1, id));
			return task;
		}
	}

	public Task<T> InvokeAsync<T>(Func<T> func, int id = -1)
	{
		if (func == null)
		{
			throw new ArgumentNullException("func");
		}
		if (IsInMainThread)
		{
			return Task.FromResult(func());
		}
		Task<T> task = new Task<T>(func);
		lock (_lockObj)
		{
			_taskList.Add(new FrameTask(string.Format("{0}:{1}", "func", id), task, -1, id));
			return task;
		}
	}

	public void ClearActionsById(int id)
	{
		lock (_lockObj)
		{
			for (int num = _taskList.Count - 1; num >= 0; num--)
			{
				if (_taskList.get_Item(num).taskId == id)
				{
					_taskList.RemoveAt(num);
				}
			}
		}
	}

	private void Update()
	{
		lock (_lockObj)
		{
			_currentFrameCount = Time.frameCount;
		}
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		double num = ((_timeBudgetMs > 0.0) ? (realtimeSinceStartupAsDouble + _timeBudgetMs / 1000.0) : double.MaxValue);
		lock (_lockObj)
		{
			int num2 = 0;
			while (num2 < _taskList.Count)
			{
				FrameTask frameTask = _taskList.get_Item(num2);
				if (frameTask.execFrameNo <= _currentFrameCount)
				{
					try
					{
						frameTask.task.RunSynchronously();
					}
					catch (Exception ex)
					{
						MJLog.LogError(ex.ToString());
					}
					_taskList.RemoveAt(num2);
					if (Time.realtimeSinceStartupAsDouble > num)
					{
						break;
					}
				}
				else
				{
					num2++;
				}
			}
		}
		UpdateSimpleTask();
	}

	private void AddSimpleTaskSource(ISimpleTaskCompleteSource task)
	{
		lock (lockQueue)
		{
			if (running)
			{
				taskQueue.Enqueue(task);
				return;
			}
		}
		lock (lockList)
		{
			taskList.Add(task);
		}
	}

	private void UpdateSimpleTask()
	{
		lock (lockQueue)
		{
			running = true;
		}
		lock (lockList)
		{
			int num = 0;
			while (num < taskList.Count)
			{
				if (!taskList.get_Item(num).MoveNext())
				{
					taskList.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
		}
		lock (lockQueue)
		{
			running = false;
			while (taskQueue.Count > 0)
			{
				taskList.Add(taskQueue.Dequeue());
			}
		}
	}
}

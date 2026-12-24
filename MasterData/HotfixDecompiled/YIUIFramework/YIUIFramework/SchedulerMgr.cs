namespace YIUIFramework
{
	[DisallowMultipleComponent]
	public sealed class SchedulerMgr : MonoSingleton<SchedulerMgr>
	{
		private class DelayTime
		{
			public float Time;

			public Action Task;
		}

		private struct IntervalTime
		{
			public int Id;

			public float LeftTime;

			public float Interval;

			public Action Task;
		}

		private static LinkedList<Action> frameTasks = new LinkedList<Action>();

		private static List<Action> executing = new List<Action>();

		private static List<Action> postTasks = new List<Action>();

		private static List<Action> nextFrameTasks = new List<Action>();

		private static List<DelayTime> delayTasks = new List<DelayTime>();

		private static List<DelayTime> delayTasksWithScale = new List<DelayTime>();

		private static ObjectPool<DelayTime> DelayTimePool = new ObjectPool<DelayTime>(null, null);

		private static List<IntervalTime> intervalTasks = new List<IntervalTime>();

		private static float now = 0f;

		private SchedulerMgr()
		{
			ClearAll();
		}

		protected override void OnDispose()
		{
			if (WrappersManagerImpl.IsPatched(2516))
			{
				WrappersManagerImpl.GetPatch(2516).__Gen_Wrap_11(this);
			}
			else
			{
				ClearAll();
			}
		}

		private void ClearAll()
		{
			if (WrappersManagerImpl.IsPatched(2517))
			{
				WrappersManagerImpl.GetPatch(2517).__Gen_Wrap_11(this);
				return;
			}
			frameTasks.Clear();
			executing.Clear();
			postTasks.Clear();
			nextFrameTasks.Clear();
			intervalTasks.Clear();
			foreach (DelayTime delayTask in delayTasks)
			{
				DelayTimePool.Release(delayTask);
			}
			delayTasks.Clear();
			foreach (DelayTime item in delayTasksWithScale)
			{
				DelayTimePool.Release(item);
			}
			delayTasksWithScale.Clear();
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(2518))
			{
				WrappersManagerImpl.GetPatch(2518).__Gen_Wrap_11(this);
				return;
			}
			now = Time.realtimeSinceStartup;
			LinkedListNode<Action> linkedListNode = frameTasks.First;
			while (linkedListNode != null)
			{
				LinkedListNode<Action> next = linkedListNode.Next;
				Action value = linkedListNode.Value;
				try
				{
					value();
				}
				catch (Exception ex)
				{
					Logger.LogError(ex.ToString());
					frameTasks.Remove(linkedListNode);
					break;
				}
				linkedListNode = next;
			}
			lock (postTasks)
			{
				if (postTasks.Count > 0)
				{
					for (int i = 0; i < postTasks.Count; i++)
					{
						executing.Add(postTasks[i]);
					}
					postTasks.Clear();
				}
			}
			if (nextFrameTasks.Count > 0)
			{
				for (int j = 0; j < nextFrameTasks.Count; j++)
				{
					executing.Add(nextFrameTasks[j]);
				}
				nextFrameTasks.Clear();
			}
			for (int num = delayTasks.Count - 1; num >= 0; num--)
			{
				if (TestDelayTasks(delayTasks[num]))
				{
					DelayTimePool.Release(delayTasks[num]);
					delayTasks.RemoveAt(num);
				}
			}
			for (int num2 = delayTasksWithScale.Count - 1; num2 >= 0; num2--)
			{
				if (TestDelayTasksWithScale(delayTasksWithScale[num2]))
				{
					DelayTimePool.Release(delayTasksWithScale[num2]);
					delayTasksWithScale.RemoveAt(num2);
				}
			}
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			for (int k = 0; k < intervalTasks.Count; k++)
			{
				IntervalTime value2 = intervalTasks[k];
				value2.LeftTime -= unscaledDeltaTime;
				if (value2.LeftTime <= 0f)
				{
					value2.LeftTime = value2.Interval;
					executing.Add(value2.Task);
				}
				intervalTasks[k] = value2;
			}
			Executing();
		}

		private bool TestDelayTasks(DelayTime task)
		{
			if (WrappersManagerImpl.IsPatched(2519))
			{
				return WrappersManagerImpl.GetPatch(2519).__Gen_Wrap_226(this, task);
			}
			if (now >= task.Time)
			{
				executing.Add(task.Task);
				return true;
			}
			return false;
		}

		private bool TestDelayTasksWithScale(DelayTime task)
		{
			if (WrappersManagerImpl.IsPatched(2520))
			{
				return WrappersManagerImpl.GetPatch(2520).__Gen_Wrap_226(this, task);
			}
			task.Time -= Time.deltaTime;
			if (task.Time < 0f)
			{
				executing.Add(task.Task);
				return true;
			}
			return false;
		}

		private void Executing()
		{
			if (WrappersManagerImpl.IsPatched(2521))
			{
				WrappersManagerImpl.GetPatch(2521).__Gen_Wrap_11(this);
				return;
			}
			for (int i = 0; i < executing.Count; i++)
			{
				Action action = executing[i];
				try
				{
					action();
				}
				catch (Exception ex)
				{
					Logger.LogError(ex.ToString());
				}
			}
			executing.Clear();
		}

		public static LinkedListNode<Action> AddFrameListener(Action action)
		{
			if (WrappersManagerImpl.IsPatched(1591))
			{
				return WrappersManagerImpl.GetPatch(1591).__Gen_Wrap_287(action);
			}
			return frameTasks.AddLast(action);
		}

		public static void RemoveFrameListener(LinkedListNode<Action> handle)
		{
			if (WrappersManagerImpl.IsPatched(1587))
			{
				WrappersManagerImpl.GetPatch(1587).__Gen_Wrap_11(handle);
			}
			else
			{
				frameTasks.Remove(handle);
			}
		}

		public static Coroutine RunCoroutine(IEnumerator coroutine)
		{
			if (WrappersManagerImpl.IsPatched(2522))
			{
				return WrappersManagerImpl.GetPatch(2522).__Gen_Wrap_492(coroutine);
			}
			return MonoSingleton<SchedulerMgr>.Inst.StartCoroutine(coroutine);
		}

		public static void KillCoroutine(Coroutine coroutine)
		{
			if (WrappersManagerImpl.IsPatched(2523))
			{
				WrappersManagerImpl.GetPatch(2523).__Gen_Wrap_11(coroutine);
			}
			else
			{
				MonoSingleton<SchedulerMgr>.Inst.StopCoroutine(coroutine);
			}
		}

		public static void PostTask(Action task)
		{
			if (WrappersManagerImpl.IsPatched(2524))
			{
				WrappersManagerImpl.GetPatch(2524).__Gen_Wrap_11(task);
				return;
			}
			lock (postTasks)
			{
				postTasks.Add(task);
			}
		}

		[IDTag(0)]
		public static void Delay(Action task)
		{
			if (WrappersManagerImpl.IsPatched(2525))
			{
				WrappersManagerImpl.GetPatch(2525).__Gen_Wrap_11(task);
			}
			else
			{
				nextFrameTasks.Add(task);
			}
		}

		[IDTag(1)]
		public static void Delay(Action task, float time)
		{
			if (WrappersManagerImpl.IsPatched(2526))
			{
				WrappersManagerImpl.GetPatch(2526).__Gen_Wrap_16(task, time);
				return;
			}
			DelayTime delayTime = DelayTimePool.Get();
			delayTime.Task = task;
			delayTime.Time = Time.realtimeSinceStartup + time;
			delayTasks.Add(delayTime);
		}

		public static void DelayWithScale(Action task, float time)
		{
			if (WrappersManagerImpl.IsPatched(2527))
			{
				WrappersManagerImpl.GetPatch(2527).__Gen_Wrap_16(task, time);
				return;
			}
			DelayTime delayTime = DelayTimePool.Get();
			delayTime.Task = task;
			delayTime.Time = time;
			delayTasksWithScale.Add(delayTime);
		}

		public static int Loop(Action task, float interval)
		{
			if (WrappersManagerImpl.IsPatched(2528))
			{
				return WrappersManagerImpl.GetPatch(2528).__Gen_Wrap_493(task, interval);
			}
			IntervalTime item = default;
			item.Interval = (item.LeftTime = interval);
			item.Id = task.GetHashCode();
			item.Task = task;
			intervalTasks.Add(item);
			return item.Id;
		}

		public static void StopLoop(int id)
		{
			if (WrappersManagerImpl.IsPatched(2529))
			{
				WrappersManagerImpl.GetPatch(2529).__Gen_Wrap_363(id);
				return;
			}
			for (int i = 0; i < intervalTasks.Count; i++)
			{
				if (intervalTasks[i].Id == id)
				{
					intervalTasks.RemoveAt(i);
					break;
				}
			}
		}

		public void <>iFixBaseProxy_OnDispose()
		{
			base.OnDispose();
		}
	}
}

namespace ET
{
	public class TimerComponent : Singleton<TimerComponent>, ISingletonUpdate
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public TimerComponent <>4__this;

			public long timerId;

			public ETTask tcs;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitFramesAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int frameCount;

			public ETCancellationToken cancellationToken;

			public TimerComponent <>4__this;

			private int <i>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				TimerComponent timerComponent = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0095;
					}
					if (frameCount > 0)
					{
						<i>5__2 = 0;
						goto IL_00ab;
					}
					goto end_IL_000e;
					IL_00ab:
					if (<i>5__2 < frameCount)
					{
						ETCancellationToken eTCancellationToken = cancellationToken;
						if (eTCancellationToken == null || !eTCancellationToken.IsCancel())
						{
							awaiter = timerComponent.WaitFrameAsync(cancellationToken).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0095;
						}
					}
					goto end_IL_000e;
					IL_0095:
					awaiter.GetResult();
					<i>5__2++;
					goto IL_00ab;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitTimerAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TimerComponent <>4__this;

			public long timeNow;

			public long time;

			public int? requestFrame;

			public ETCancellationToken cancellationToken;

			private <>c__DisplayClass22_0 <>8__1;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				TimerComponent timerComponent = <>4__this;
				try
				{
					if (num != 0)
					{
						<>8__1 = new <>c__DisplayClass22_0();
						<>8__1.<>4__this = <>4__this;
						<>8__1.tcs = ETTask.Create(fromPool: true);
						TimerAction timerAction = TimerAction.Create(timerComponent.GetId(), TimerClass.OnceWaitTimer, timeNow, time, 0, <>8__1.tcs);
						<>8__1.timerId = timerAction.Id;
						if (requestFrame.HasValue)
						{
							timerComponent.frameWaitTimers.Enqueue((<>8__1.timerId, requestFrame.Value));
							timerComponent.timerActions.Add(<>8__1.timerId, timerAction);
						}
						else
						{
							timerComponent.AddTimer(timerAction);
						}
					}
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							cancellationToken?.Add(CancelAction);
							awaiter = <>8__1.tcs.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						awaiter.GetResult();
					}
					finally
					{
						if (num < 0)
						{
							cancellationToken?.Remove(CancelAction);
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>8__1 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>8__1 = null;
				<>t__builder.SetResult();
				void CancelAction()
				{
					if (((<>c__DisplayClass22_0)(object)this).<>4__this.Remove(((<>c__DisplayClass22_0)(object)this).timerId))
					{
						((<>c__DisplayClass22_0)(object)this).tcs.SetResult();
					}
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly MultiMap<long, long> TimeId = new MultiMap<long, long>();

		private readonly Queue<long> timeOutTime = new Queue<long>();

		private readonly Queue<long> timeOutTimerIds = new Queue<long>();

		private readonly Queue<(long TimerId, int RequestFrame)> frameWaitTimers = new Queue<(long, int)>();

		private readonly Dictionary<long, TimerAction> timerActions = new Dictionary<long, TimerAction>();

		private long idGenerator;

		private long minTime = long.MaxValue;

		private float m_deltaTime;

		public float DeltaTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(273))
				{
					return WrappersManagerImpl.GetPatch(273).__Gen_Wrap_113(this);
				}
				return m_deltaTime;
			}
		}

		private long GetId()
		{
			if (WrappersManagerImpl.IsPatched(159))
			{
				return WrappersManagerImpl.GetPatch(159).__Gen_Wrap_72(this);
			}
			return ++idGenerator;
		}

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(274))
			{
				WrappersManagerImpl.GetPatch(274).__Gen_Wrap_4(this);
				return;
			}
			CollectDueTimers();
			CollectDueFrameTimers();
			while (timeOutTimerIds.Count > 0)
			{
				long key = timeOutTimerIds.Dequeue();
				if (timerActions.Remove(key, out var value))
				{
					Run(value);
				}
			}
		}

		private void CollectDueTimers()
		{
			if (WrappersManagerImpl.IsPatched(275))
			{
				WrappersManagerImpl.GetPatch(275).__Gen_Wrap_4(this);
			}
			else
			{
				if (TimeId.Count == 0)
				{
					return;
				}
				long frameTime = Singleton<TimeInfo>.Instance.FrameTime;
				if (frameTime < minTime)
				{
					return;
				}
				foreach (KeyValuePair<long, List<long>> item2 in TimeId)
				{
					long key = item2.Key;
					if (key > frameTime)
					{
						minTime = key;
						break;
					}
					timeOutTime.Enqueue(key);
				}
				while (timeOutTime.Count > 0)
				{
					long t = timeOutTime.Dequeue();
					List<long> list = TimeId[t];
					for (int i = 0; i < list.Count; i++)
					{
						long item = list[i];
						timeOutTimerIds.Enqueue(item);
					}
					TimeId.Remove(t);
				}
			}
		}

		private void CollectDueFrameTimers()
		{
			if (WrappersManagerImpl.IsPatched(276))
			{
				WrappersManagerImpl.GetPatch(276).__Gen_Wrap_4(this);
			}
			else if (frameWaitTimers.Count != 0)
			{
				int? renderFrame = Singleton<TimeInfo>.Instance.RenderFrame;
				(long, int) result;
				while (frameWaitTimers.TryPeek(out result) && result.Item2 != renderFrame)
				{
					timeOutTimerIds.Enqueue(frameWaitTimers.Dequeue().TimerId);
				}
			}
		}

		private void Run(TimerAction timerAction)
		{
			if (WrappersManagerImpl.IsPatched(277))
			{
				WrappersManagerImpl.GetPatch(277).__Gen_Wrap_23(this, timerAction);
				return;
			}
			switch (timerAction.TimerClass)
			{
			case TimerClass.OnceTimer:
				Singleton<EventSystem>.Instance.Invoke(timerAction.Type, new TimerCallback
				{
					Args = timerAction.Object
				});
				timerAction.Recycle();
				break;
			case TimerClass.OnceWaitTimer:
				(timerAction.Object as ETTask).SetResult();
				timerAction.Recycle();
				break;
			case TimerClass.RepeatedTimer:
			{
				long frameTime = Singleton<TimeInfo>.Instance.FrameTime;
				timerAction.StartTime = frameTime;
				AddTimer(timerAction);
				Singleton<EventSystem>.Instance.Invoke(timerAction.Type, new TimerCallback
				{
					Args = timerAction.Object
				});
				break;
			}
			}
		}

		private void AddTimer(TimerAction timer)
		{
			if (WrappersManagerImpl.IsPatched(162))
			{
				WrappersManagerImpl.GetPatch(162).__Gen_Wrap_23(this, timer);
				return;
			}
			long num = timer.StartTime + timer.Time;
			TimeId.Add(num, timer.Id);
			timerActions.Add(timer.Id, timer);
			if (num < minTime)
			{
				minTime = num;
			}
		}

		[IDTag(1)]
		public bool Remove(ref long id)
		{
			if (WrappersManagerImpl.IsPatched(163))
			{
				return WrappersManagerImpl.GetPatch(163).__Gen_Wrap_84(this, ref id);
			}
			long id2 = id;
			id = 0L;
			return Remove(id2);
		}

		[IDTag(0)]
		private bool Remove(long id)
		{
			if (WrappersManagerImpl.IsPatched(164))
			{
				return WrappersManagerImpl.GetPatch(164).__Gen_Wrap_83(this, id);
			}
			if (id == 0L)
			{
				return false;
			}
			if (!timerActions.Remove(id, out var value))
			{
				return false;
			}
			value.Recycle();
			return true;
		}

		public ETTask WaitTillAsync(long tillTime, ETCancellationToken cancellationToken = null)
		{
			if (WrappersManagerImpl.IsPatched(279))
			{
				return WrappersManagerImpl.GetPatch(279).__Gen_Wrap_122(this, tillTime, cancellationToken);
			}
			long frameTime = Singleton<TimeInfo>.Instance.FrameTime;
			if (frameTime >= tillTime)
			{
				return ETTask.CompletedTask;
			}
			return WaitTimerAsync(frameTime, tillTime - frameTime, cancellationToken);
		}

		public ETTask WaitFrameAsync(ETCancellationToken cancellationToken = null)
		{
			if (WrappersManagerImpl.IsPatched(301))
			{
				return WrappersManagerImpl.GetPatch(301).__Gen_Wrap_124(this, cancellationToken);
			}
			return WaitAsync(0L, cancellationToken, bWaitFrame: true);
		}

		[AsyncStateMachine(typeof(<WaitFramesAsync>d__20))]
		public ETTask WaitFramesAsync(int frameCount, ETCancellationToken cancellationToken = null)
		{
			if (WrappersManagerImpl.IsPatched(303))
			{
				return WrappersManagerImpl.GetPatch(303).__Gen_Wrap_125(this, frameCount, cancellationToken);
			}
			<WaitFramesAsync>d__20 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.frameCount = frameCount;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public ETTask WaitAsync(long time, ETCancellationToken cancellationToken = null, bool bWaitFrame = false)
		{
			if (WrappersManagerImpl.IsPatched(302))
			{
				return WrappersManagerImpl.GetPatch(302).__Gen_Wrap_123(this, time, cancellationToken, bWaitFrame);
			}
			if (time == 0L && !bWaitFrame)
			{
				return ETTask.CompletedTask;
			}
			int? requestFrame = ((bWaitFrame && time == 0L) ? Singleton<TimeInfo>.Instance.RenderFrame : ((int?)null));
			return WaitTimerAsync(Singleton<TimeInfo>.Instance.FrameTime, time, cancellationToken, requestFrame);
		}

		[AsyncStateMachine(typeof(<WaitTimerAsync>d__22))]
		private ETTask WaitTimerAsync(long timeNow, long time, ETCancellationToken cancellationToken, int? requestFrame = null)
		{
			if (WrappersManagerImpl.IsPatched(281))
			{
				return WrappersManagerImpl.GetPatch(281).__Gen_Wrap_121(this, timeNow, time, cancellationToken, requestFrame);
			}
			<WaitTimerAsync>d__22 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.timeNow = timeNow;
			stateMachine.time = time;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.requestFrame = requestFrame;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public long NewOnceTimer(long tillTime, int type, object args)
		{
			if (WrappersManagerImpl.IsPatched(158))
			{
				return WrappersManagerImpl.GetPatch(158).__Gen_Wrap_82(this, tillTime, type, args);
			}
			long frameTime = Singleton<TimeInfo>.Instance.FrameTime;
			if (tillTime < frameTime)
			{
				Log.Error($"new once time too small: {tillTime}");
			}
			TimerAction timerAction = TimerAction.Create(GetId(), TimerClass.OnceTimer, frameTime, tillTime - frameTime, type, args);
			AddTimer(timerAction);
			return timerAction.Id;
		}

		public long NewFrameTimer(int type, object args)
		{
			if (WrappersManagerImpl.IsPatched(308))
			{
				return WrappersManagerImpl.GetPatch(308).__Gen_Wrap_126(this, type, args);
			}
			return NewRepeatedTimerInner(0L, type, args);
		}

		private long NewRepeatedTimerInner(long time, int type, object args)
		{
			if (WrappersManagerImpl.IsPatched(309))
			{
				return WrappersManagerImpl.GetPatch(309).__Gen_Wrap_82(this, time, type, args);
			}
			long frameTime = Singleton<TimeInfo>.Instance.FrameTime;
			TimerAction timerAction = TimerAction.Create(GetId(), TimerClass.RepeatedTimer, frameTime, time, type, args);
			AddTimer(timerAction);
			return timerAction.Id;
		}

		public long NewRepeatedTimer(long time, int type, object args)
		{
			if (WrappersManagerImpl.IsPatched(310))
			{
				return WrappersManagerImpl.GetPatch(310).__Gen_Wrap_82(this, time, type, args);
			}
			if (time < 100)
			{
				Log.Error($"time too small: {time}");
				return 0L;
			}
			return NewRepeatedTimerInner(time, type, args);
		}
	}
}

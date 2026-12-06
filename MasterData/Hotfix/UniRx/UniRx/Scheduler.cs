using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UniRx.InternalUtil;
using UnityEngine;

namespace UniRx;

public static class Scheduler
{
	private class CurrentThreadScheduler : IScheduler
	{
		private static class Trampoline
		{
			public static void Run(SchedulerQueue queue)
			{
				while (queue.Count > 0)
				{
					ScheduledItem scheduledItem = queue.Dequeue();
					if (!scheduledItem.IsCanceled)
					{
						TimeSpan timeout = scheduledItem.DueTime - Time;
						if (timeout.Ticks > 0)
						{
							Thread.Sleep(timeout);
						}
						if (!scheduledItem.IsCanceled)
						{
							scheduledItem.Invoke();
						}
					}
				}
			}
		}

		[ThreadStatic]
		private static SchedulerQueue s_threadLocalQueue;

		[ThreadStatic]
		private static Stopwatch s_clock;

		private static TimeSpan Time
		{
			get
			{
				if (s_clock == null)
				{
					s_clock = Stopwatch.StartNew();
				}
				return s_clock.Elapsed;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static bool IsScheduleRequired => GetQueue() == null;

		public DateTimeOffset Now => Scheduler.Now;

		private static SchedulerQueue GetQueue()
		{
			return s_threadLocalQueue;
		}

		private static void SetQueue(SchedulerQueue newQueue)
		{
			s_threadLocalQueue = newQueue;
		}

		public IDisposable Schedule(Action action)
		{
			return Schedule(TimeSpan.Zero, action);
		}

		public IDisposable Schedule(TimeSpan dueTime, Action action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			TimeSpan dueTime2 = Time + Normalize(dueTime);
			ScheduledItem scheduledItem = new ScheduledItem(action, dueTime2);
			SchedulerQueue queue = GetQueue();
			if (queue == null)
			{
				queue = new SchedulerQueue(4);
				queue.Enqueue(scheduledItem);
				SetQueue(queue);
				try
				{
					Trampoline.Run(queue);
				}
				finally
				{
					SetQueue(null);
				}
			}
			else
			{
				queue.Enqueue(scheduledItem);
			}
			return scheduledItem.Cancellation;
		}
	}

	private class ImmediateScheduler : IScheduler
	{
		public DateTimeOffset Now => Scheduler.Now;

		public IDisposable Schedule(Action action)
		{
			action();
			return Disposable.Empty;
		}

		public IDisposable Schedule(TimeSpan dueTime, Action action)
		{
			TimeSpan timeout = Normalize(dueTime);
			if (timeout.Ticks > 0)
			{
				Thread.Sleep(timeout);
			}
			action();
			return Disposable.Empty;
		}
	}

	public static class DefaultSchedulers
	{
		private static IScheduler constantTime;

		private static IScheduler tailRecursion;

		private static IScheduler iteration;

		private static IScheduler timeBasedOperations;

		private static IScheduler asyncConversions;

		public static IScheduler ConstantTimeOperations
		{
			get
			{
				return constantTime ?? (constantTime = Immediate);
			}
			set
			{
				constantTime = value;
			}
		}

		public static IScheduler TailRecursion
		{
			get
			{
				return tailRecursion ?? (tailRecursion = Immediate);
			}
			set
			{
				tailRecursion = value;
			}
		}

		public static IScheduler Iteration
		{
			get
			{
				return iteration ?? (iteration = CurrentThread);
			}
			set
			{
				iteration = value;
			}
		}

		public static IScheduler TimeBasedOperations
		{
			get
			{
				return timeBasedOperations ?? (timeBasedOperations = MainThread);
			}
			set
			{
				timeBasedOperations = value;
			}
		}

		public static IScheduler AsyncConversions
		{
			get
			{
				return asyncConversions ?? (asyncConversions = ThreadPool);
			}
			set
			{
				asyncConversions = value;
			}
		}

		public static void SetDotNetCompatible()
		{
			ConstantTimeOperations = Immediate;
			TailRecursion = Immediate;
			Iteration = CurrentThread;
			TimeBasedOperations = ThreadPool;
			AsyncConversions = ThreadPool;
		}
	}

	private class ThreadPoolScheduler : IScheduler, ISchedulerPeriodic
	{
		private sealed class Timer : IDisposable
		{
			private static readonly HashSet<System.Threading.Timer> s_timers = new HashSet<System.Threading.Timer>();

			private readonly SingleAssignmentDisposable _disposable;

			private Action _action;

			private System.Threading.Timer _timer;

			private bool _hasAdded;

			private bool _hasRemoved;

			public Timer(TimeSpan dueTime, Action action)
			{
				_disposable = new SingleAssignmentDisposable();
				_disposable.Disposable = Disposable.Create(Unroot);
				_action = action;
				_timer = new System.Threading.Timer(Tick, null, dueTime, TimeSpan.FromMilliseconds(-1.0));
				lock (s_timers)
				{
					if (!_hasRemoved)
					{
						s_timers.Add(_timer);
						_hasAdded = true;
					}
				}
			}

			private void Tick(object state)
			{
				try
				{
					if (!_disposable.IsDisposed)
					{
						_action();
					}
				}
				finally
				{
					Unroot();
				}
			}

			private void Unroot()
			{
				_action = Stubs.Nop;
				System.Threading.Timer timer = null;
				lock (s_timers)
				{
					if (!_hasRemoved)
					{
						timer = _timer;
						_timer = null;
						if (_hasAdded && timer != null)
						{
							s_timers.Remove(timer);
						}
						_hasRemoved = true;
					}
				}
				timer?.Dispose();
			}

			public void Dispose()
			{
				_disposable.Dispose();
			}
		}

		private sealed class PeriodicTimer : IDisposable
		{
			private static readonly HashSet<System.Threading.Timer> s_timers = new HashSet<System.Threading.Timer>();

			private Action _action;

			private System.Threading.Timer _timer;

			private readonly AsyncLock _gate;

			public PeriodicTimer(TimeSpan period, Action action)
			{
				_action = action;
				_timer = new System.Threading.Timer(Tick, null, period, period);
				_gate = new AsyncLock();
				lock (s_timers)
				{
					s_timers.Add(_timer);
				}
			}

			private void Tick(object state)
			{
				_gate.Wait(() =>
				{
					_action();
				});
			}

			public void Dispose()
			{
				System.Threading.Timer timer = null;
				lock (s_timers)
				{
					timer = _timer;
					_timer = null;
					if (timer != null)
					{
						s_timers.Remove(timer);
					}
				}
				if (timer != null)
				{
					timer.Dispose();
					_action = Stubs.Nop;
				}
			}
		}

		public DateTimeOffset Now => Scheduler.Now;

		public IDisposable Schedule(Action action)
		{
			BooleanDisposable d = new BooleanDisposable();
			System.Threading.ThreadPool.QueueUserWorkItem((object _) =>
			{
				if (!d.IsDisposed)
				{
					action();
				}
			});
			return d;
		}

		public IDisposable Schedule(DateTimeOffset dueTime, Action action)
		{
			return Schedule(dueTime - Now, action);
		}

		public IDisposable Schedule(TimeSpan dueTime, Action action)
		{
			return new Timer(dueTime, action);
		}

		public IDisposable SchedulePeriodic(TimeSpan period, Action action)
		{
			return new PeriodicTimer(period, action);
		}

		public void ScheduleQueueing<T>(ICancelable cancel, T state, Action<T> action)
		{
			System.Threading.ThreadPool.QueueUserWorkItem((object callBackState) =>
			{
				if (!cancel.IsDisposed)
				{
					action((T)callBackState);
				}
			}, state);
		}
	}

	private class MainThreadScheduler : IScheduler, ISchedulerPeriodic, ISchedulerQueueing
	{
		private static class QueuedAction<T>
		{
			public static readonly Action<object> Instance = Invoke;

			public unsafe static void Invoke(object state)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ > checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)/*Error near IL_000a: Stack underflow*/, /*Error near IL_000a: Stack underflow*/);
				if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001a: Stack underflow*/ != 827480626)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001c: Stack underflow*/ > /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_001d: Stack underflow*/ = /*Error near IL_001d: Stack underflow*/;
				if (/*Error near IL_001f: Stack underflow*/ >= /*Error near IL_001f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ == /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0025: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayAction_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan dueTime;

			public ICancelable cancellation;

			public Action action;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and I8
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((long)/*Error near IL_0005: Stack underflow*/ != (long)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and I8
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((long)/*Error near IL_0005: Stack underflow*/ != (long)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public _003CDelayAction_003Ed__2(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (dueTime == TimeSpan.Zero)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003E2__current = new WaitForSeconds((float)dueTime.TotalSeconds);
					_003C_003E1__state = 2;
					return true;
				case 1:
					_003C_003E1__state = -1;
					break;
				case 2:
					_003C_003E1__state = -1;
					break;
				}
				if (cancellation.IsDisposed)
				{
					return false;
				}
				MainThreadDispatcher.UnsafeSend(action);
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPeriodicAction_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan period;

			public ICancelable cancellation;

			public Action action;

			private WaitForSeconds _003CyieldInstruction_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
			}

			[DebuggerHidden]
			public _003CPeriodicAction_003Ed__3(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					if (period == TimeSpan.Zero)
					{
						goto IL_0034;
					}
					float seconds = (float)(period.TotalMilliseconds / 1000.0);
					_003CyieldInstruction_003E5__2 = new WaitForSeconds(seconds);
					goto IL_008a;
				}
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action);
					goto IL_0034;
				case 2:
					{
						_003C_003E1__state = -1;
						if (cancellation.IsDisposed)
						{
							return false;
						}
						MainThreadDispatcher.UnsafeSend(action);
						goto IL_008a;
					}
					IL_0034:
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
					IL_008a:
					_003C_003E2__current = _003CyieldInstruction_003E5__2;
					_003C_003E1__state = 2;
					return true;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		private readonly Action<object> scheduleAction;

		public DateTimeOffset Now => Scheduler.Now;

		public MainThreadScheduler()
		{
			MainThreadDispatcher.Initialize();
			scheduleAction = Schedule;
		}

		[IteratorStateMachine(typeof(_003CDelayAction_003Ed__2))]
		private IEnumerator DelayAction(TimeSpan dueTime, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CDelayAction_003Ed__2(0)
			{
				dueTime = dueTime,
				action = action,
				cancellation = cancellation
			};
		}

		[IteratorStateMachine(typeof(_003CPeriodicAction_003Ed__3))]
		private IEnumerator PeriodicAction(TimeSpan period, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CPeriodicAction_003Ed__3(0)
			{
				period = period,
				action = action,
				cancellation = cancellation
			};
		}

		private void Schedule(object state)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}

		public IDisposable Schedule(Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			MainThreadDispatcher.Post(scheduleAction, Tuple.Create(booleanDisposable, action));
			return booleanDisposable;
		}

		public IDisposable Schedule(DateTimeOffset dueTime, Action action)
		{
			return Schedule(dueTime - Now, action);
		}

		public IDisposable Schedule(TimeSpan dueTime, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan dueTime2 = Normalize(dueTime);
			MainThreadDispatcher.SendStartCoroutine(DelayAction(dueTime2, action, booleanDisposable));
			return booleanDisposable;
		}

		public IDisposable SchedulePeriodic(TimeSpan period, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan period2 = Normalize(period);
			MainThreadDispatcher.SendStartCoroutine(PeriodicAction(period2, action, booleanDisposable));
			return booleanDisposable;
		}

		private void ScheduleQueueing<T>(object state)
		{
			Tuple<ICancelable, T, Action<T>> tuple = (Tuple<ICancelable, T, Action<T>>)state;
			if (!tuple.Item1.IsDisposed)
			{
				tuple.Item3(tuple.Item2);
			}
		}

		public void ScheduleQueueing<T>(ICancelable cancel, T state, Action<T> action)
		{
			MainThreadDispatcher.Post(QueuedAction<T>.Instance, Tuple.Create(cancel, state, action));
		}
	}

	private class IgnoreTimeScaleMainThreadScheduler : IScheduler, ISchedulerPeriodic, ISchedulerQueueing
	{
		private static class QueuedAction<T>
		{
			public static readonly Action<object> Instance = Invoke;

			public unsafe static void Invoke(object state)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ > checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)/*Error near IL_000a: Stack underflow*/, /*Error near IL_000a: Stack underflow*/);
				if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001a: Stack underflow*/ != 827480626)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001c: Stack underflow*/ > /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_001d: Stack underflow*/ = /*Error near IL_001d: Stack underflow*/;
				if (/*Error near IL_001f: Stack underflow*/ >= /*Error near IL_001f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ == /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0025: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayAction_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan dueTime;

			public ICancelable cancellation;

			public Action action;

			private float _003Celapsed_003E5__2;

			private float _003Cdt_003E5__3;

			unsafe object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
					if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			unsafe object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
					if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public _003CDelayAction_003Ed__2(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (dueTime == TimeSpan.Zero)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					_003Celapsed_003E5__2 = 0f;
					_003Cdt_003E5__3 = (float)dueTime.TotalSeconds;
					goto IL_0084;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action);
					break;
				case 2:
					{
						_003C_003E1__state = -1;
						if (cancellation.IsDisposed)
						{
							break;
						}
						_003Celapsed_003E5__2 += Time.unscaledDeltaTime;
						if (_003Celapsed_003E5__2 >= _003Cdt_003E5__3)
						{
							MainThreadDispatcher.UnsafeSend(action);
							break;
						}
						goto IL_0084;
					}
					IL_0084:
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPeriodicAction_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan period;

			public ICancelable cancellation;

			public Action action;

			private float _003Celapsed_003E5__2;

			private float _003Cdt_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public _003CPeriodicAction_003Ed__3(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (period == TimeSpan.Zero)
					{
						goto IL_0034;
					}
					_003Celapsed_003E5__2 = 0f;
					_003Cdt_003E5__3 = (float)period.TotalSeconds;
					goto IL_0084;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action);
					goto IL_0034;
				case 2:
					{
						_003C_003E1__state = -1;
						if (!cancellation.IsDisposed)
						{
							_003Celapsed_003E5__2 += Time.unscaledDeltaTime;
							if (_003Celapsed_003E5__2 >= _003Cdt_003E5__3)
							{
								MainThreadDispatcher.UnsafeSend(action);
								_003Celapsed_003E5__2 = 0f;
							}
							goto IL_0084;
						}
						return false;
					}
					IL_0084:
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
					IL_0034:
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		private readonly Action<object> scheduleAction;

		public DateTimeOffset Now => Scheduler.Now;

		public IgnoreTimeScaleMainThreadScheduler()
		{
			MainThreadDispatcher.Initialize();
			scheduleAction = Schedule;
		}

		[IteratorStateMachine(typeof(_003CDelayAction_003Ed__2))]
		private IEnumerator DelayAction(TimeSpan dueTime, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CDelayAction_003Ed__2(0)
			{
				dueTime = dueTime,
				action = action,
				cancellation = cancellation
			};
		}

		[IteratorStateMachine(typeof(_003CPeriodicAction_003Ed__3))]
		private IEnumerator PeriodicAction(TimeSpan period, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CPeriodicAction_003Ed__3(0)
			{
				period = period,
				action = action,
				cancellation = cancellation
			};
		}

		private void Schedule(object state)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}

		public IDisposable Schedule(Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			MainThreadDispatcher.Post(scheduleAction, Tuple.Create(booleanDisposable, action));
			return booleanDisposable;
		}

		public IDisposable Schedule(DateTimeOffset dueTime, Action action)
		{
			return Schedule(dueTime - Now, action);
		}

		public IDisposable Schedule(TimeSpan dueTime, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan dueTime2 = Normalize(dueTime);
			MainThreadDispatcher.SendStartCoroutine(DelayAction(dueTime2, action, booleanDisposable));
			return booleanDisposable;
		}

		public IDisposable SchedulePeriodic(TimeSpan period, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan period2 = Normalize(period);
			MainThreadDispatcher.SendStartCoroutine(PeriodicAction(period2, action, booleanDisposable));
			return booleanDisposable;
		}

		public void ScheduleQueueing<T>(ICancelable cancel, T state, Action<T> action)
		{
			MainThreadDispatcher.Post(QueuedAction<T>.Instance, Tuple.Create(cancel, state, action));
		}
	}

	private class FixedUpdateMainThreadScheduler : IScheduler, ISchedulerPeriodic, ISchedulerQueueing
	{
		[CompilerGenerated]
		private sealed class _003CImmediateAction_003Ed__1<T> : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ICancelable cancellation;

			public Action<T> action;

			public T state;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					switch ((int)/*Error near IL_0007: Stack underflow*/)
					{
					default:
						/*Error: End of method reached without returning.*/;
					}
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					switch ((int)/*Error near IL_0007: Stack underflow*/)
					{
					default:
						/*Error: End of method reached without returning.*/;
					}
				}
			}

			[DebuggerHidden]
			public _003CImmediateAction_003Ed__1(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action, state);
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayAction_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan dueTime;

			public ICancelable cancellation;

			public Action action;

			private float _003CstartTime_003E5__2;

			private float _003Cdt_003E5__3;

			unsafe object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0005: Stack underflow*/ != *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			unsafe object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0005: Stack underflow*/ != *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public _003CDelayAction_003Ed__2(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (dueTime == TimeSpan.Zero)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					_003CstartTime_003E5__2 = Time.fixedTime;
					_003Cdt_003E5__3 = (float)dueTime.TotalSeconds;
					goto IL_0084;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action);
					break;
				case 2:
					{
						_003C_003E1__state = -1;
						if (cancellation.IsDisposed)
						{
							break;
						}
						if (Time.fixedTime - _003CstartTime_003E5__2 >= _003Cdt_003E5__3)
						{
							MainThreadDispatcher.UnsafeSend(action);
							break;
						}
						goto IL_0084;
					}
					IL_0084:
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPeriodicAction_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan period;

			public ICancelable cancellation;

			public Action action;

			private float _003CstartTime_003E5__2;

			private float _003Cdt_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xB1*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xB1*/;
				}
			}

			[DebuggerHidden]
			public _003CPeriodicAction_003Ed__3(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (period == TimeSpan.Zero)
					{
						goto IL_0034;
					}
					_003CstartTime_003E5__2 = Time.fixedTime;
					_003Cdt_003E5__3 = (float)period.TotalSeconds;
					goto IL_0084;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action);
					goto IL_0034;
				case 2:
					{
						_003C_003E1__state = -1;
						if (!cancellation.IsDisposed)
						{
							float fixedTime = Time.fixedTime;
							if (fixedTime - _003CstartTime_003E5__2 >= _003Cdt_003E5__3)
							{
								MainThreadDispatcher.UnsafeSend(action);
								_003CstartTime_003E5__2 = fixedTime;
							}
							goto IL_0084;
						}
						return false;
					}
					IL_0084:
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
					IL_0034:
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		public DateTimeOffset Now => Scheduler.Now;

		public FixedUpdateMainThreadScheduler()
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ <= 0 - /*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		[IteratorStateMachine(typeof(_003CImmediateAction_003Ed__1<>))]
		private IEnumerator ImmediateAction<T>(T state, Action<T> action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CImmediateAction_003Ed__1<T>(0)
			{
				state = state,
				action = action,
				cancellation = cancellation
			};
		}

		[IteratorStateMachine(typeof(_003CDelayAction_003Ed__2))]
		private IEnumerator DelayAction(TimeSpan dueTime, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CDelayAction_003Ed__2(0)
			{
				dueTime = dueTime,
				action = action,
				cancellation = cancellation
			};
		}

		[IteratorStateMachine(typeof(_003CPeriodicAction_003Ed__3))]
		private IEnumerator PeriodicAction(TimeSpan period, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CPeriodicAction_003Ed__3(0)
			{
				period = period,
				action = action,
				cancellation = cancellation
			};
		}

		public IDisposable Schedule(Action action)
		{
			return Schedule(TimeSpan.Zero, action);
		}

		public IDisposable Schedule(DateTimeOffset dueTime, Action action)
		{
			return Schedule(dueTime - Now, action);
		}

		public IDisposable Schedule(TimeSpan dueTime, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan dueTime2 = Normalize(dueTime);
			MainThreadDispatcher.StartFixedUpdateMicroCoroutine(DelayAction(dueTime2, action, booleanDisposable));
			return booleanDisposable;
		}

		public IDisposable SchedulePeriodic(TimeSpan period, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan period2 = Normalize(period);
			MainThreadDispatcher.StartFixedUpdateMicroCoroutine(PeriodicAction(period2, action, booleanDisposable));
			return booleanDisposable;
		}

		public void ScheduleQueueing<T>(ICancelable cancel, T state, Action<T> action)
		{
			MainThreadDispatcher.StartFixedUpdateMicroCoroutine(ImmediateAction(state, action, cancel));
		}
	}

	private class EndOfFrameMainThreadScheduler : IScheduler, ISchedulerPeriodic, ISchedulerQueueing
	{
		[CompilerGenerated]
		private sealed class _003CImmediateAction_003Ed__1<T> : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ICancelable cancellation;

			public Action<T> action;

			public T state;

			unsafe object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and F8
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0005: Stack underflow*/ <= *(double*)(nint)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
			}

			unsafe object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and F8
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0005: Stack underflow*/ <= *(double*)(nint)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public _003CImmediateAction_003Ed__1(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action, state);
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayAction_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan dueTime;

			public ICancelable cancellation;

			public Action action;

			private float _003Celapsed_003E5__2;

			private float _003Cdt_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xBD*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xBD*/;
				}
			}

			[DebuggerHidden]
			public _003CDelayAction_003Ed__2(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (dueTime == TimeSpan.Zero)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					_003Celapsed_003E5__2 = 0f;
					_003Cdt_003E5__3 = (float)dueTime.TotalSeconds;
					goto IL_0084;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action);
					break;
				case 2:
					{
						_003C_003E1__state = -1;
						if (cancellation.IsDisposed)
						{
							break;
						}
						_003Celapsed_003E5__2 += Time.deltaTime;
						if (_003Celapsed_003E5__2 >= _003Cdt_003E5__3)
						{
							MainThreadDispatcher.UnsafeSend(action);
							break;
						}
						goto IL_0084;
					}
					IL_0084:
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPeriodicAction_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan period;

			public ICancelable cancellation;

			public Action action;

			private float _003Celapsed_003E5__2;

			private float _003Cdt_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				}
			}

			[DebuggerHidden]
			public _003CPeriodicAction_003Ed__3(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (period == TimeSpan.Zero)
					{
						goto IL_0034;
					}
					_003Celapsed_003E5__2 = 0f;
					_003Cdt_003E5__3 = (float)period.TotalSeconds;
					goto IL_0084;
				case 1:
					_003C_003E1__state = -1;
					if (cancellation.IsDisposed)
					{
						return false;
					}
					MainThreadDispatcher.UnsafeSend(action);
					goto IL_0034;
				case 2:
					{
						_003C_003E1__state = -1;
						if (!cancellation.IsDisposed)
						{
							_003Celapsed_003E5__2 += Time.deltaTime;
							if (_003Celapsed_003E5__2 >= _003Cdt_003E5__3)
							{
								MainThreadDispatcher.UnsafeSend(action);
								_003Celapsed_003E5__2 = 0f;
							}
							goto IL_0084;
						}
						return false;
					}
					IL_0084:
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
					IL_0034:
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		public DateTimeOffset Now => Scheduler.Now;

		public EndOfFrameMainThreadScheduler()
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ <= 0 - /*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		[IteratorStateMachine(typeof(_003CImmediateAction_003Ed__1<>))]
		private IEnumerator ImmediateAction<T>(T state, Action<T> action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CImmediateAction_003Ed__1<T>(0)
			{
				state = state,
				action = action,
				cancellation = cancellation
			};
		}

		[IteratorStateMachine(typeof(_003CDelayAction_003Ed__2))]
		private IEnumerator DelayAction(TimeSpan dueTime, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CDelayAction_003Ed__2(0)
			{
				dueTime = dueTime,
				action = action,
				cancellation = cancellation
			};
		}

		[IteratorStateMachine(typeof(_003CPeriodicAction_003Ed__3))]
		private IEnumerator PeriodicAction(TimeSpan period, Action action, ICancelable cancellation)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CPeriodicAction_003Ed__3(0)
			{
				period = period,
				action = action,
				cancellation = cancellation
			};
		}

		public IDisposable Schedule(Action action)
		{
			return Schedule(TimeSpan.Zero, action);
		}

		public IDisposable Schedule(DateTimeOffset dueTime, Action action)
		{
			return Schedule(dueTime - Now, action);
		}

		public IDisposable Schedule(TimeSpan dueTime, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan dueTime2 = Normalize(dueTime);
			MainThreadDispatcher.StartEndOfFrameMicroCoroutine(DelayAction(dueTime2, action, booleanDisposable));
			return booleanDisposable;
		}

		public IDisposable SchedulePeriodic(TimeSpan period, Action action)
		{
			BooleanDisposable booleanDisposable = new BooleanDisposable();
			TimeSpan period2 = Normalize(period);
			MainThreadDispatcher.StartEndOfFrameMicroCoroutine(PeriodicAction(period2, action, booleanDisposable));
			return booleanDisposable;
		}

		public void ScheduleQueueing<T>(ICancelable cancel, T state, Action<T> action)
		{
			MainThreadDispatcher.StartEndOfFrameMicroCoroutine(ImmediateAction(state, action, cancel));
		}
	}

	public static readonly IScheduler CurrentThread = new CurrentThreadScheduler();

	public static readonly IScheduler Immediate = new ImmediateScheduler();

	public static readonly IScheduler ThreadPool = new ThreadPoolScheduler();

	private static IScheduler mainThread;

	private static IScheduler mainThreadIgnoreTimeScale;

	private static IScheduler mainThreadFixedUpdate;

	private static IScheduler mainThreadEndOfFrame;

	public static bool IsCurrentThreadSchedulerScheduleRequired => CurrentThreadScheduler.IsScheduleRequired;

	public static DateTimeOffset Now => DateTimeOffset.UtcNow;

	public static IScheduler MainThread => mainThread ?? (mainThread = new MainThreadScheduler());

	public static IScheduler MainThreadIgnoreTimeScale => mainThreadIgnoreTimeScale ?? (mainThreadIgnoreTimeScale = new IgnoreTimeScaleMainThreadScheduler());

	public static IScheduler MainThreadFixedUpdate => mainThreadFixedUpdate ?? (mainThreadFixedUpdate = new FixedUpdateMainThreadScheduler());

	public static IScheduler MainThreadEndOfFrame => mainThreadEndOfFrame ?? (mainThreadEndOfFrame = new EndOfFrameMainThreadScheduler());

	public static TimeSpan Normalize(TimeSpan timeSpan)
	{
		if (!(timeSpan >= TimeSpan.Zero))
		{
			return TimeSpan.Zero;
		}
		return timeSpan;
	}

	public static IDisposable Schedule(this IScheduler scheduler, DateTimeOffset dueTime, Action action)
	{
		return scheduler.Schedule(dueTime - scheduler.Now, action);
	}

	public static IDisposable Schedule(this IScheduler scheduler, Action<Action> action)
	{
		CompositeDisposable group = new CompositeDisposable(1);
		object gate = new object();
		Action recursiveAction = null;
		recursiveAction = () =>
		{
			action(() =>
			{
				bool isAdded = false;
				bool isDone = false;
				IDisposable d = null;
				d = scheduler.Schedule(() =>
				{
					lock (gate)
					{
						if (isAdded)
						{
							group.Remove(d);
						}
						else
						{
							isDone = true;
						}
					}
					recursiveAction();
				});
				lock (gate)
				{
					if (!isDone)
					{
						group.Add(d);
						isAdded = true;
					}
				}
			});
		};
		group.Add(scheduler.Schedule(recursiveAction));
		return group;
	}

	public static IDisposable Schedule(this IScheduler scheduler, TimeSpan dueTime, Action<Action<TimeSpan>> action)
	{
		CompositeDisposable group = new CompositeDisposable(1);
		object gate = new object();
		Action recursiveAction = null;
		recursiveAction = () =>
		{
			action((TimeSpan dt) =>
			{
				bool isAdded = false;
				bool isDone = false;
				IDisposable d = null;
				d = scheduler.Schedule(dt, () =>
				{
					lock (gate)
					{
						if (isAdded)
						{
							group.Remove(d);
						}
						else
						{
							isDone = true;
						}
					}
					recursiveAction();
				});
				lock (gate)
				{
					if (!isDone)
					{
						group.Add(d);
						isAdded = true;
					}
				}
			});
		};
		group.Add(scheduler.Schedule(dueTime, recursiveAction));
		return group;
	}

	public static IDisposable Schedule(this IScheduler scheduler, DateTimeOffset dueTime, Action<Action<DateTimeOffset>> action)
	{
		CompositeDisposable group = new CompositeDisposable(1);
		object gate = new object();
		Action recursiveAction = null;
		recursiveAction = () =>
		{
			action((DateTimeOffset dt) =>
			{
				bool isAdded = false;
				bool isDone = false;
				IDisposable d = null;
				d = scheduler.Schedule(dt, () =>
				{
					lock (gate)
					{
						if (isAdded)
						{
							group.Remove(d);
						}
						else
						{
							isDone = true;
						}
					}
					recursiveAction();
				});
				lock (gate)
				{
					if (!isDone)
					{
						group.Add(d);
						isAdded = true;
					}
				}
			});
		};
		group.Add(scheduler.Schedule(dueTime, recursiveAction));
		return group;
	}

	public static void SetDefaultForUnity()
	{
		DefaultSchedulers.ConstantTimeOperations = Immediate;
		DefaultSchedulers.TailRecursion = Immediate;
		DefaultSchedulers.Iteration = CurrentThread;
		DefaultSchedulers.TimeBasedOperations = MainThread;
		DefaultSchedulers.AsyncConversions = ThreadPool;
	}
}

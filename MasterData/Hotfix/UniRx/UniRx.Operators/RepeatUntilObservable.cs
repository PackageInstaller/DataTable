using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UniRx.Operators;

internal class RepeatUntilObservable<T> : OperatorObservableBase<T>
{
	private class RepeatUntil : OperatorObserverBase<T, T>
	{
		[CompilerGenerated]
		private sealed class _003CSubscribeAfterEndOfFrame_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SingleAssignmentDisposable d;

			public GameObject lifeTimeChecker;

			public IObservable<T> source;

			public IObserver<T> observer;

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
			public _003CSubscribeAfterEndOfFrame_003Ed__13(int _003C_003E1__state)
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
					_003C_003E2__current = YieldInstructionCache.WaitForEndOfFrame;
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					if (!d.IsDisposed && lifeTimeChecker != null)
					{
						d.Disposable = source.Subscribe(observer);
					}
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

		private readonly RepeatUntilObservable<T> parent;

		private readonly object gate = new object();

		private IEnumerator<IObservable<T>> e;

		private SerialDisposable subscription;

		private SingleAssignmentDisposable schedule;

		private Action nextSelf;

		private bool isStopped;

		private bool isDisposed;

		private bool isFirstSubscribe;

		private IDisposable stopper;

		public RepeatUntil(RepeatUntilObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			isFirstSubscribe = true;
			isDisposed = false;
			isStopped = false;
			e = parent.sources.GetEnumerator();
			subscription = new SerialDisposable();
			schedule = new SingleAssignmentDisposable();
			stopper = parent.trigger.Subscribe((Unit _) =>
			{
				lock (gate)
				{
					isStopped = true;
					e.Dispose();
					subscription.Dispose();
					schedule.Dispose();
					observer.OnCompleted();
				}
			}, observer.OnError);
			schedule.Disposable = Scheduler.CurrentThread.Schedule(RecursiveRun);
			return new CompositeDisposable(schedule, subscription, stopper, Disposable.Create(() =>
			{
				lock (gate)
				{
					isDisposed = true;
					e.Dispose();
				}
			}));
		}

		private void RecursiveRun(Action self)
		{
			lock (gate)
			{
				nextSelf = self;
				if (isDisposed || isStopped)
				{
					return;
				}
				bool flag = false;
				Exception ex = null;
				try
				{
					flag = e.MoveNext();
					if (flag)
					{
						if (e.Current == null)
						{
							throw new InvalidOperationException("sequence is null.");
						}
					}
					else
					{
						e.Dispose();
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
					e.Dispose();
				}
				if (ex != null)
				{
					stopper.Dispose();
					observer.OnError(ex);
					return;
				}
				if (!flag)
				{
					stopper.Dispose();
					observer.OnCompleted();
					return;
				}
				IObservable<T> current = e.Current;
				SingleAssignmentDisposable singleAssignmentDisposable = new SingleAssignmentDisposable();
				subscription.Disposable = singleAssignmentDisposable;
				if (isFirstSubscribe)
				{
					isFirstSubscribe = false;
					singleAssignmentDisposable.Disposable = current.Subscribe(this);
				}
				else
				{
					MainThreadDispatcher.SendStartCoroutine(SubscribeAfterEndOfFrame(singleAssignmentDisposable, current, this, parent.lifeTimeChecker));
				}
			}
		}

		[IteratorStateMachine(typeof(RepeatUntilObservable<>.RepeatUntil._003CSubscribeAfterEndOfFrame_003Ed__13))]
		private static IEnumerator SubscribeAfterEndOfFrame(SingleAssignmentDisposable d, IObservable<T> source, IObserver<T> observer, GameObject lifeTimeChecker)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CSubscribeAfterEndOfFrame_003Ed__13(0)
			{
				d = d,
				source = source,
				observer = observer,
				lifeTimeChecker = lifeTimeChecker
			};
		}

		public override void OnNext(T value)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}

		public override void OnError(Exception error)
		{
			try
			{
				observer.OnError(error);
			}
			finally
			{
				Dispose();
			}
		}

		public override void OnCompleted()
		{
			if (!isDisposed)
			{
				nextSelf();
				return;
			}
			e.Dispose();
			if (isDisposed)
			{
				return;
			}
			try
			{
				observer.OnCompleted();
			}
			finally
			{
				Dispose();
			}
		}
	}

	private readonly IEnumerable<IObservable<T>> sources;

	private readonly IObservable<Unit> trigger;

	private readonly GameObject lifeTimeChecker;

	public RepeatUntilObservable(IEnumerable<IObservable<T>> sources, IObservable<Unit> trigger, GameObject lifeTimeChecker)
		: base(true)
	{
		this.sources = sources;
		this.trigger = trigger;
		this.lifeTimeChecker = lifeTimeChecker;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		return new RepeatUntil(this, observer, cancel).Run();
	}
}

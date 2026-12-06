using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UniRx.Operators;

internal class DelayFrameObservable<T> : OperatorObservableBase<T>
{
	private class DelayFrame : OperatorObserverBase<T, T>
	{
		[CompilerGenerated]
		private sealed class _003CDrainQueue_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DelayFrame _003C_003E4__this;

			public int frameCount;

			public Queue<T> q;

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
					if ((int)/*Error near IL_0004: Stack underflow*/ < (int)(*(ushort*)(nint)/*Error near IL_0003: Stack underflow*/))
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
					if ((int)/*Error near IL_0004: Stack underflow*/ < (int)(*(ushort*)(nint)/*Error near IL_0003: Stack underflow*/))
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
			public _003CDrainQueue_003Ed__14(int _003C_003E1__state)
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
				int num = _003C_003E1__state;
				DelayFrame delayFrame = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					lock (delayFrame.gate)
					{
						delayFrame.readyDrainEnumerator = false;
						delayFrame.running = false;
					}
					break;
				case 1:
					_003C_003E1__state = -1;
					break;
				}
				if (!delayFrame.cancelationToken.IsDisposed && frameCount-- != 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				try
				{
					if (q != null)
					{
						while (q.Count > 0 && !delayFrame.hasError && !delayFrame.cancelationToken.IsDisposed)
						{
							lock (delayFrame.gate)
							{
								delayFrame.running = true;
							}
							T value = q.Dequeue();
							delayFrame.observer.OnNext(value);
							lock (delayFrame.gate)
							{
								delayFrame.running = false;
							}
						}
						if (q.Count == 0)
						{
							delayFrame.pool.Return(q);
						}
					}
					if (delayFrame.hasError)
					{
						if (!delayFrame.cancelationToken.IsDisposed)
						{
							delayFrame.cancelationToken.Dispose();
							try
							{
								delayFrame.observer.OnError(delayFrame.error);
							}
							finally
							{
								delayFrame.Dispose();
							}
						}
					}
					else if (delayFrame.calledCompleted)
					{
						lock (delayFrame.gate)
						{
							if (delayFrame.runningEnumeratorCount != 1)
							{
								return false;
							}
						}
						if (!delayFrame.cancelationToken.IsDisposed)
						{
							delayFrame.cancelationToken.Dispose();
							try
							{
								delayFrame.observer.OnCompleted();
							}
							finally
							{
								delayFrame.Dispose();
							}
						}
					}
				}
				finally
				{
					lock (delayFrame.gate)
					{
						delayFrame.runningEnumeratorCount--;
					}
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

		private readonly DelayFrameObservable<T> parent;

		private readonly object gate = new object();

		private readonly QueuePool pool = new QueuePool();

		private int runningEnumeratorCount;

		private bool readyDrainEnumerator;

		private bool running;

		private IDisposable sourceSubscription;

		private Queue<T> currentQueueReference;

		private bool calledCompleted;

		private bool hasError;

		private Exception error;

		private BooleanDisposable cancelationToken;

		public DelayFrame(DelayFrameObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			cancelationToken = new BooleanDisposable();
			((SingleAssignmentDisposable)(sourceSubscription = new SingleAssignmentDisposable())).Disposable = parent.source.Subscribe(this);
			return StableCompositeDisposable.Create(cancelationToken, sourceSubscription);
		}

		[IteratorStateMachine(typeof(DelayFrameObservable<>.DelayFrame._003CDrainQueue_003Ed__14))]
		private IEnumerator DrainQueue(Queue<T> q, int frameCount)
		{
			//yield-return decompiler failed: Could not find currentField
			return new _003CDrainQueue_003Ed__14(0)
			{
				_003C_003E4__this = this,
				q = q,
				frameCount = frameCount
			};
		}

		public override void OnNext(T value)
		{
			if (cancelationToken.IsDisposed)
			{
				return;
			}
			Queue<T> queue = null;
			lock (gate)
			{
				if (readyDrainEnumerator)
				{
					if (currentQueueReference != null)
					{
						currentQueueReference.Enqueue(value);
					}
					return;
				}
				readyDrainEnumerator = true;
				runningEnumeratorCount++;
				queue = (currentQueueReference = pool.Get());
				queue.Enqueue(value);
			}
			switch (parent.frameCountType)
			{
			case FrameCountType.Update:
				MainThreadDispatcher.StartUpdateMicroCoroutine(DrainQueue(queue, parent.frameCount));
				break;
			case FrameCountType.FixedUpdate:
				MainThreadDispatcher.StartFixedUpdateMicroCoroutine(DrainQueue(queue, parent.frameCount));
				break;
			case FrameCountType.EndOfFrame:
				MainThreadDispatcher.StartEndOfFrameMicroCoroutine(DrainQueue(queue, parent.frameCount));
				break;
			default:
				throw new ArgumentException("Invalid FrameCountType:" + parent.frameCountType);
			}
		}

		public override void OnError(Exception error)
		{
			sourceSubscription.Dispose();
			if (cancelationToken.IsDisposed)
			{
				return;
			}
			lock (gate)
			{
				if (running)
				{
					hasError = true;
					this.error = error;
					return;
				}
			}
			cancelationToken.Dispose();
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
			sourceSubscription.Dispose();
			if (cancelationToken.IsDisposed)
			{
				return;
			}
			lock (gate)
			{
				calledCompleted = true;
				if (readyDrainEnumerator)
				{
					return;
				}
				readyDrainEnumerator = true;
				runningEnumeratorCount++;
			}
			switch (parent.frameCountType)
			{
			case FrameCountType.Update:
				MainThreadDispatcher.StartUpdateMicroCoroutine(DrainQueue(null, parent.frameCount));
				break;
			case FrameCountType.FixedUpdate:
				MainThreadDispatcher.StartFixedUpdateMicroCoroutine(DrainQueue(null, parent.frameCount));
				break;
			case FrameCountType.EndOfFrame:
				MainThreadDispatcher.StartEndOfFrameMicroCoroutine(DrainQueue(null, parent.frameCount));
				break;
			default:
				throw new ArgumentException("Invalid FrameCountType:" + parent.frameCountType);
			}
		}
	}

	private class QueuePool
	{
		private readonly object gate = new object();

		private readonly Queue<Queue<T>> pool = new Queue<Queue<T>>(2);

		public Queue<T> Get()
		{
			lock (gate)
			{
				if (pool.Count == 0)
				{
					return new Queue<T>(2);
				}
				return pool.Dequeue();
			}
		}

		public void Return(Queue<T> q)
		{
			lock (gate)
			{
				pool.Enqueue(q);
			}
		}
	}

	private readonly IObservable<T> source;

	private readonly int frameCount;

	private readonly FrameCountType frameCountType;

	public DelayFrameObservable(IObservable<T> source, int frameCount, FrameCountType frameCountType)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.frameCount = frameCount;
		this.frameCountType = frameCountType;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		return new DelayFrame(this, observer, cancel).Run();
	}
}

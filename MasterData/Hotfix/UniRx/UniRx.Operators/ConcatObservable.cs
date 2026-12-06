using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UniRx.Operators;

internal class ConcatObservable<T> : OperatorObservableBase<T>
{
	private class Concat : OperatorObserverBase<T, T>
	{
		private readonly ConcatObservable<T> parent;

		private readonly object gate = new object();

		private bool isDisposed;

		private IEnumerator<IObservable<T>> e;

		private SerialDisposable subscription;

		private Action nextSelf;

		public Concat(ConcatObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			isDisposed = false;
			e = parent.sources.GetEnumerator();
			subscription = new SerialDisposable();
			return StableCompositeDisposable.Create(Scheduler.DefaultSchedulers.TailRecursion.Schedule(RecursiveRun), subscription, Disposable.Create(() =>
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
				if (isDisposed)
				{
					return;
				}
				IObservable<T> observable = null;
				bool flag = false;
				Exception ex = null;
				try
				{
					flag = e.MoveNext();
					if (flag)
					{
						observable = e.Current;
						if (observable == null)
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
					try
					{
						observer.OnError(ex);
						return;
					}
					finally
					{
						Dispose();
					}
				}
				if (!flag)
				{
					try
					{
						observer.OnCompleted();
						return;
					}
					finally
					{
						Dispose();
					}
				}
				IObservable<T> observable2 = observable;
				SingleAssignmentDisposable singleAssignmentDisposable = new SingleAssignmentDisposable();
				subscription.Disposable = singleAssignmentDisposable;
				singleAssignmentDisposable.Disposable = observable2.Subscribe(this);
			}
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
			nextSelf();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCombineSources_003Ed__3 : IEnumerable<IObservable<T>>, IEnumerable, IEnumerator<IObservable<T>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IObservable<T> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<IObservable<T>> first;

		public IEnumerable<IObservable<T>> _003C_003E3__first;

		private IEnumerable<IObservable<T>> second;

		public IEnumerable<IObservable<T>> _003C_003E3__second;

		private IEnumerator<IObservable<T>> _003C_003E7__wrap1;

		IObservable<T> IEnumerator<IObservable<T>>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((uint)/*Error near IL_0003: Stack underflow*/) != 0)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((uint)/*Error near IL_0003: Stack underflow*/) != 0)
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
		public _003CCombineSources_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally2();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = first.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_006b;
				case 1:
					_003C_003E1__state = -3;
					goto IL_006b;
				case 2:
					{
						_003C_003E1__state = -4;
						break;
					}
					IL_006b:
					if (_003C_003E7__wrap1.MoveNext())
					{
						IObservable<T> current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap1 = second.GetEnumerator();
					_003C_003E1__state = -4;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					IObservable<T> current2 = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current2;
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003Em__Finally2();
				_003C_003E7__wrap1 = null;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private unsafe void _003C_003Em__Finally1()
		{
			//IL_0004: Invalid comparison between Unknown and I8
			//IL_000a: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0009: Stack underflow*/ > (long)checked((ulong)(*unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ < checked((int)/*Error near IL_000a: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ < /*Error near IL_0016: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001b: Stack underflow*/ > /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		private unsafe void _003C_003Em__Finally2()
		{
			//IL_0004: Invalid comparison between Unknown and I8
			//IL_000a: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0009: Stack underflow*/ > (long)checked((ulong)(*unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ < checked((int)/*Error near IL_000a: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ < /*Error near IL_0016: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001b: Stack underflow*/ > /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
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

		[DebuggerHidden]
		IEnumerator<IObservable<T>> IEnumerable<IObservable<T>>.GetEnumerator()
		{
			_003CCombineSources_003Ed__3 obj;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				obj = this;
			}
			else
			{
				obj = new _003CCombineSources_003Ed__3(0);
			}
			obj.first = _003C_003E3__first;
			obj.second = _003C_003E3__second;
			return obj;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<IObservable<T>>)this).GetEnumerator();
		}
	}

	private readonly IEnumerable<IObservable<T>> sources;

	public ConcatObservable(IEnumerable<IObservable<T>> sources)
		: base(true)
	{
		this.sources = sources;
	}

	public IObservable<T> Combine(IEnumerable<IObservable<T>> combineSources)
	{
		return new ConcatObservable<T>(CombineSources(sources, combineSources));
	}

	[IteratorStateMachine(typeof(ConcatObservable<>._003CCombineSources_003Ed__3))]
	private static IEnumerable<IObservable<T>> CombineSources(IEnumerable<IObservable<T>> first, IEnumerable<IObservable<T>> second)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCombineSources_003Ed__3(-2)
		{
			_003C_003E3__first = first,
			_003C_003E3__second = second
		};
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		return new Concat(this, observer, cancel).Run();
	}
}

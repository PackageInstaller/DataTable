using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UniRx.InternalUtil;
using UniRx.Triggers;
using UnityEngine;

namespace UniRx;

public static class ObserveExtensions
{
	[CompilerGenerated]
	private sealed class _003CEmptyEnumerator_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public _003CEmptyEnumerator_003Ed__3(int _003C_003E1__state)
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
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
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
	private sealed class _003CPublishPocoValueChanged_003Ed__4<TSource, TProperty> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TProperty firstValue;

		public WeakReference sourceReference;

		public Func<TSource, TProperty> propertySelector;

		public IObserver<TProperty> observer;

		public IEqualityComparer<TProperty> comparer;

		public CancellationToken cancellationToken;

		private TProperty _003CprevValue_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ <= checked((nint)/*Error near IL_0003: Stack underflow*/))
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

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ <= checked((nint)/*Error near IL_0003: Stack underflow*/))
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
		public _003CPublishPocoValueChanged_003Ed__4(int _003C_003E1__state)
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
			TProperty val;
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				val = default;
				_003CprevValue_003E5__2 = firstValue;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!cancellationToken.IsCancellationRequested)
			{
				object target = sourceReference.Target;
				if (target != null)
				{
					try
					{
						val = propertySelector((TSource)target);
					}
					catch (Exception error)
					{
						observer.OnError(error);
						return false;
					}
					finally
					{
						target = null;
					}
					if (!comparer.Equals(val, _003CprevValue_003E5__2))
					{
						observer.OnNext(val);
						_003CprevValue_003E5__2 = val;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				observer.OnCompleted();
				return false;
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
	private sealed class _003CPublishUnityObjectValueChanged_003Ed__5<TSource, TProperty> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TProperty firstValue;

		public UnityEngine.Object unityObject;

		public bool fastDestroyCheck;

		public Func<TSource, TProperty> propertySelector;

		public IObserver<TProperty> observer;

		public IEqualityComparer<TProperty> comparer;

		public CancellationToken cancellationToken;

		private TProperty _003CprevValue_003E5__2;

		private TSource _003Csource_003E5__3;

		private ObservableDestroyTrigger _003CdestroyTrigger_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC0*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC0*/;
			}
		}

		[DebuggerHidden]
		public _003CPublishUnityObjectValueChanged_003Ed__5(int _003C_003E1__state)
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
				TProperty val = default;
				_003CprevValue_003E5__2 = firstValue;
				_003Csource_003E5__3 = (TSource)(object)unityObject;
				if (!fastDestroyCheck)
				{
					break;
				}
				_003CdestroyTrigger_003E5__4 = null;
				GameObject gameObject = unityObject as GameObject;
				if (gameObject == null)
				{
					Component component = unityObject as Component;
					if (component != null)
					{
						gameObject = component.gameObject;
					}
				}
				if (gameObject == null)
				{
					break;
				}
				_003CdestroyTrigger_003E5__4 = GetOrAddDestroyTrigger(gameObject);
				goto IL_014a;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_014a;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_014a:
				if (!cancellationToken.IsCancellationRequested)
				{
					if (_003CdestroyTrigger_003E5__4.IsActivated ? (!_003CdestroyTrigger_003E5__4.IsCalledOnDestroy) : (unityObject != null))
					{
						TProperty val;
						try
						{
							val = propertySelector(_003Csource_003E5__3);
						}
						catch (Exception error)
						{
							observer.OnError(error);
							return false;
						}
						if (!comparer.Equals(val, _003CprevValue_003E5__2))
						{
							observer.OnNext(val);
							_003CprevValue_003E5__2 = val;
						}
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					observer.OnCompleted();
					return false;
				}
				return false;
			}
			if (!cancellationToken.IsCancellationRequested)
			{
				if (unityObject != null)
				{
					TProperty val;
					try
					{
						val = propertySelector(_003Csource_003E5__3);
					}
					catch (Exception error2)
					{
						observer.OnError(error2);
						return false;
					}
					if (!comparer.Equals(val, _003CprevValue_003E5__2))
					{
						observer.OnNext(val);
						_003CprevValue_003E5__2 = val;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				observer.OnCompleted();
				return false;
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

	public static IObservable<TProperty> ObserveEveryValueChanged<TSource, TProperty>(this TSource source, Func<TSource, TProperty> propertySelector, FrameCountType frameCountType = FrameCountType.Update, bool fastDestroyCheck = false) where TSource : class
	{
		return source.ObserveEveryValueChanged(propertySelector, frameCountType, UnityEqualityComparer.GetDefault<TProperty>(), fastDestroyCheck);
	}

	public static IObservable<TProperty> ObserveEveryValueChanged<TSource, TProperty>(this TSource source, Func<TSource, TProperty> propertySelector, FrameCountType frameCountType, IEqualityComparer<TProperty> comparer) where TSource : class
	{
		return source.ObserveEveryValueChanged(propertySelector, frameCountType, comparer, fastDestroyCheck: false);
	}

	public static IObservable<TProperty> ObserveEveryValueChanged<TSource, TProperty>(this TSource source, Func<TSource, TProperty> propertySelector, FrameCountType frameCountType, IEqualityComparer<TProperty> comparer, bool fastDestroyCheck) where TSource : class
	{
		if (source == null)
		{
			return Observable.Empty<TProperty>();
		}
		if (comparer == null)
		{
			comparer = UnityEqualityComparer.GetDefault<TProperty>();
		}
		UnityEngine.Object unityObject = source as UnityEngine.Object;
		bool flag = source is UnityEngine.Object;
		if (flag && unityObject == null)
		{
			return Observable.Empty<TProperty>();
		}
		if (flag)
		{
			return Observable.FromMicroCoroutine((IObserver<TProperty> observer, CancellationToken cancellationToken) =>
			{
				if (unityObject != null)
				{
					TProperty val = default;
					try
					{
						val = propertySelector((TSource)(object)unityObject);
					}
					catch (Exception error)
					{
						observer.OnError(error);
						return EmptyEnumerator();
					}
					observer.OnNext(val);
					return PublishUnityObjectValueChanged(unityObject, val, propertySelector, comparer, observer, cancellationToken, fastDestroyCheck);
				}
				observer.OnCompleted();
				return EmptyEnumerator();
			}, frameCountType);
		}
		WeakReference reference = new WeakReference(source);
		source = null;
		return Observable.FromMicroCoroutine((IObserver<TProperty> observer, CancellationToken cancellationToken) =>
		{
			object target = reference.Target;
			if (target != null)
			{
				TProperty val = default;
				try
				{
					val = propertySelector((TSource)target);
				}
				catch (Exception error)
				{
					observer.OnError(error);
					return EmptyEnumerator();
				}
				finally
				{
					target = null;
				}
				observer.OnNext(val);
				return PublishPocoValueChanged(reference, val, propertySelector, comparer, observer, cancellationToken);
			}
			observer.OnCompleted();
			return EmptyEnumerator();
		}, frameCountType);
	}

	[IteratorStateMachine(typeof(_003CEmptyEnumerator_003Ed__3))]
	private static IEnumerator EmptyEnumerator()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CEmptyEnumerator_003Ed__3(0);
	}

	[IteratorStateMachine(typeof(_003CPublishPocoValueChanged_003Ed__4<, >))]
	private static IEnumerator PublishPocoValueChanged<TSource, TProperty>(WeakReference sourceReference, TProperty firstValue, Func<TSource, TProperty> propertySelector, IEqualityComparer<TProperty> comparer, IObserver<TProperty> observer, CancellationToken cancellationToken)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CPublishPocoValueChanged_003Ed__4<TSource, TProperty>(0)
		{
			sourceReference = sourceReference,
			firstValue = firstValue,
			propertySelector = propertySelector,
			comparer = comparer,
			observer = observer,
			cancellationToken = cancellationToken
		};
	}

	[IteratorStateMachine(typeof(_003CPublishUnityObjectValueChanged_003Ed__5<, >))]
	private static IEnumerator PublishUnityObjectValueChanged<TSource, TProperty>(UnityEngine.Object unityObject, TProperty firstValue, Func<TSource, TProperty> propertySelector, IEqualityComparer<TProperty> comparer, IObserver<TProperty> observer, CancellationToken cancellationToken, bool fastDestroyCheck)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CPublishUnityObjectValueChanged_003Ed__5<TSource, TProperty>(0)
		{
			unityObject = unityObject,
			firstValue = firstValue,
			propertySelector = propertySelector,
			comparer = comparer,
			observer = observer,
			cancellationToken = cancellationToken,
			fastDestroyCheck = fastDestroyCheck
		};
	}

	private static ObservableDestroyTrigger GetOrAddDestroyTrigger(GameObject go)
	{
		ObservableDestroyTrigger observableDestroyTrigger = go.GetComponent<ObservableDestroyTrigger>();
		if (observableDestroyTrigger == null)
		{
			observableDestroyTrigger = go.AddComponent<ObservableDestroyTrigger>();
		}
		return observableDestroyTrigger;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UniRx.Triggers;
using UnityEngine;

namespace UniRx;

public static class DisposableExtensions
{
	[CompilerGenerated]
	private sealed class _003CMonitorTriggerHealth_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ObservableDestroyTrigger trigger;

		public GameObject targetGameObject;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid calli metadata token*/;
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
				/*Error near IL_0002: Invalid calli metadata token*/;
			}
		}

		[DebuggerHidden]
		public _003CMonitorTriggerHealth_003Ed__2(int _003C_003E1__state)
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
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				if (trigger.IsActivated)
				{
					return false;
				}
				if (targetGameObject == null)
				{
					trigger.ForceRaiseOnDestroy();
					return false;
				}
			}
			else
			{
				_003C_003E1__state = -1;
			}
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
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

	public static T AddTo<T>(this T disposable, ICollection<IDisposable> container) where T : IDisposable
	{
		if (disposable == null)
		{
			throw new ArgumentNullException("disposable");
		}
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		container.Add(disposable);
		return disposable;
	}

	public static T AddTo<T>(this T disposable, GameObject gameObject) where T : IDisposable
	{
		if (gameObject == null)
		{
			disposable.Dispose();
			return disposable;
		}
		ObservableDestroyTrigger observableDestroyTrigger = gameObject.GetComponent<ObservableDestroyTrigger>();
		if (observableDestroyTrigger == null)
		{
			observableDestroyTrigger = gameObject.AddComponent<ObservableDestroyTrigger>();
		}
		if (!observableDestroyTrigger.IsActivated && !observableDestroyTrigger.IsMonitoredActivate && !observableDestroyTrigger.gameObject.activeInHierarchy)
		{
			observableDestroyTrigger.IsMonitoredActivate = true;
			MainThreadDispatcher.StartEndOfFrameMicroCoroutine(MonitorTriggerHealth(observableDestroyTrigger, gameObject));
		}
		observableDestroyTrigger.AddDisposableOnDestroy(disposable);
		return disposable;
	}

	[IteratorStateMachine(typeof(_003CMonitorTriggerHealth_003Ed__2))]
	private static IEnumerator MonitorTriggerHealth(ObservableDestroyTrigger trigger, GameObject targetGameObject)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CMonitorTriggerHealth_003Ed__2(0)
		{
			trigger = trigger,
			targetGameObject = targetGameObject
		};
	}

	public static T AddTo<T>(this T disposable, Component gameObjectComponent) where T : IDisposable
	{
		if (gameObjectComponent == null)
		{
			disposable.Dispose();
			return disposable;
		}
		return disposable.AddTo(gameObjectComponent.gameObject);
	}

	public static T AddTo<T>(this T disposable, ICollection<IDisposable> container, GameObject gameObject) where T : IDisposable
	{
		return disposable.AddTo(container).AddTo(gameObject);
	}

	public static T AddTo<T>(this T disposable, ICollection<IDisposable> container, Component gameObjectComponent) where T : IDisposable
	{
		return disposable.AddTo(container).AddTo(gameObjectComponent);
	}
}

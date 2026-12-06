using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Sound/Timer")]
public class Timer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoTimer_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Timer _003C_003E4__this;

		public float duration;

		public float delay;

		public bool unscaled;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= 4)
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= 4)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoTimer_003Ed__65(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			Timer timer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				timer.Duration = duration;
				timer.Delay = delay;
				timer.Unscaled = unscaled;
				timer.IsPlaying = true;
				timer.IsDelayWaiting = timer.Delay > 0f;
				timer.timer = new WaitTimer(timer.Duration, timer.Delay, timer.Unscaled, timer.OnStart, timer.OnUpdate, timer.OnComplete);
				_003C_003E2__current = timer.timer;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private float duration;

	[SerializeField]
	private float delay;

	[SerializeField]
	private bool unscaled;

	[NotEditable]
	[SerializeField]
	private float time;

	[NotEditable]
	[SerializeField]
	private float time01;

	public TimerEvent onStart = new TimerEvent();

	public TimerEvent onUpdate = new TimerEvent();

	public TimerEvent onComplete = new TimerEvent();

	[SerializeField]
	private bool autoDestroy;

	[SerializeField]
	private bool autoStart;

	private Action<Timer> callbackStart;

	private Action<Timer> callbackUpdate;

	private Action<Timer> callbackComplete;

	private WaitTimer timer;

	public float Duration
	{
		get
		{
			return duration;
		}
		protected set
		{
			duration = value;
		}
	}

	public float Delay
	{
		get
		{
			return delay;
		}
		protected set
		{
			delay = value;
		}
	}

	public bool Unscaled
	{
		get
		{
			return unscaled;
		}
		set
		{
			unscaled = value;
		}
	}

	public float Time
	{
		get
		{
			return time;
		}
		protected set
		{
			time = value;
		}
	}

	public float Time01
	{
		get
		{
			return time01;
		}
		protected set
		{
			time01 = value;
		}
	}

	public float Time01Inverse => 1f - Time01;

	public bool AutoDestroy
	{
		get
		{
			return autoDestroy;
		}
		set
		{
			autoDestroy = value;
		}
	}

	public bool IsPlaying { get; protected set; }

	public bool IsDelayWaiting { get; protected set; }

	public float GetCurve01(EaseType easeType = EaseType.Linear)
	{
		return Easing.GetCurve01(Time01, easeType);
	}

	public float GetCurve01Inverse(EaseType easeType = EaseType.Linear)
	{
		return Easing.GetCurve01(Time01Inverse, easeType);
	}

	public float GetCurve(float start, float end)
	{
		return GetCurve(start, end, EaseType.Linear);
	}

	public float GetCurve(float start, float end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01, easeType);
	}

	public Vector2 GetCurve(Vector2 start, Vector2 end)
	{
		return GetCurve(start, end, EaseType.Linear);
	}

	public Vector2 GetCurve(Vector2 start, Vector2 end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01, easeType);
	}

	public Vector3 GetCurve(Vector3 start, Vector3 end)
	{
		return GetCurve(start, end, EaseType.Linear);
	}

	public Vector3 GetCurve(Vector3 start, Vector3 end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01, easeType);
	}

	public Vector4 GetCurve(Vector4 start, Vector4 end)
	{
		return GetCurve(start, end, EaseType.Linear);
	}

	public Vector4 GetCurve(Vector4 start, Vector4 end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01, easeType);
	}

	public float GetCurveInverse(float start, float end)
	{
		return GetCurveInverse(start, end, EaseType.Linear);
	}

	public float GetCurveInverse(float start, float end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01Inverse, easeType);
	}

	public Vector2 GetCurveInverse(Vector2 start, Vector2 end)
	{
		return GetCurveInverse(start, end, EaseType.Linear);
	}

	public Vector2 GetCurveInverse(Vector2 start, Vector2 end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01Inverse, easeType);
	}

	public Vector3 GetCurveInverse(Vector3 start, Vector3 end)
	{
		return GetCurveInverse(start, end, EaseType.Linear);
	}

	public Vector3 GetCurveInverse(Vector3 start, Vector3 end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01Inverse, easeType);
	}

	public Vector4 GetCurveInverse(Vector4 start, Vector4 end)
	{
		return GetCurveInverse(start, end, EaseType.Linear);
	}

	public Vector4 GetCurveInverse(Vector4 start, Vector4 end, EaseType easeType)
	{
		return Easing.GetCurve(start, end, Time01Inverse, easeType);
	}

	private void Start()
	{
		if (autoStart)
		{
			StartCoroutine(CoTimer(Duration, Delay, Unscaled));
		}
	}

	public void Cancel()
	{
		if (callbackStart != null)
		{
			callbackStart(this);
		}
		OnCompleteCallback();
		StopAllCoroutines();
	}

	public void StartTimer(float duration, bool unscaled, Action<Timer> onStart = null, Action<Timer> onUpdate = null, Action<Timer> onComplete = null, float delay = 0f)
	{
		callbackStart = onStart;
		callbackUpdate = onUpdate;
		callbackComplete = onComplete;
		PrivateStartTimer(duration, unscaled, delay);
	}

	public void StartTimer(float duration, float delay = 0f)
	{
		PrivateStartTimer(duration, Unscaled, delay);
	}

	private void PrivateStartTimer(float duration, bool unscaled, float delay = 0f)
	{
		autoStart = false;
		StopAllCoroutines();
		StartCoroutine(CoTimer(duration, delay, unscaled));
	}

	[IteratorStateMachine(typeof(_003CCoTimer_003Ed__65))]
	private IEnumerator CoTimer(float duration, float delay, bool unscaled)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoTimer_003Ed__65(0)
		{
			_003C_003E4__this = this,
			duration = duration,
			delay = delay,
			unscaled = unscaled
		};
	}

	private void OnStart()
	{
		IsDelayWaiting = false;
		if (callbackStart != null)
		{
			callbackStart(this);
		}
	}

	private void OnStart(WaitTimer timer)
	{
		IsDelayWaiting = false;
		onStart.Invoke(this);
		if (callbackStart != null)
		{
			callbackStart(this);
		}
	}

	private void OnUpdate(WaitTimer timer)
	{
		Time = timer.Time;
		Time01 = timer.Time01;
		OnUpdate();
	}

	private void OnUpdate()
	{
		onUpdate.Invoke(this);
		if (callbackUpdate != null)
		{
			callbackUpdate(this);
		}
	}

	private void OnComplete(WaitTimer timer)
	{
		OnComplete();
	}

	private void OnComplete()
	{
		OnCompleteCallback();
		if (AutoDestroy)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnCompleteCallback()
	{
		IsPlaying = false;
		onComplete.Invoke(this);
		if (callbackComplete != null)
		{
			callbackComplete(this);
		}
		callbackComplete = null;
	}

	public void SkipToEnd()
	{
		timer.IsPaused = false;
		Time = Duration;
		Time01 = 1f;
		OnStart();
		OnUpdate();
		OnComplete();
		StopAllCoroutines();
	}

	public void Resume()
	{
		if (IsDelayWaiting)
		{
			timer.IsPaused = false;
		}
	}

	public void PauseOrSkip()
	{
		if (IsDelayWaiting)
		{
			timer.IsPaused = true;
		}
		else
		{
			SkipToEnd();
		}
	}
}

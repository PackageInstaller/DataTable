using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Effect/CurveAnimation")]
public class CurveAnimation : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoAnimation_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CurveAnimation _003C_003E4__this;

		public Action<float> onUpdate;

		public Action onComplete;

		private float _003CendTime_003E5__2;

		private float _003CstartTime_003E5__3;

		private float _003CdelayStartTime_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (uint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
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
				checked
				{
					_ = (uint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}
			}
		}

		[DebuggerHidden]
		public _003CCoAnimation_003Ed__44(int _003C_003E1__state)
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
			CurveAnimation curveAnimation = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				curveAnimation.IsPlaying = true;
				if (curveAnimation.Delay >= 0f)
				{
					_003CdelayStartTime_003E5__4 = curveAnimation.Time;
					goto IL_0062;
				}
				goto IL_0077;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0062;
			case 2:
				{
					_003C_003E1__state = -1;
					curveAnimation.CurrentAnimationTime = curveAnimation.Time - _003CstartTime_003E5__3;
					break;
				}
				IL_0077:
				_003CendTime_003E5__2 = curveAnimation.Curve.keys[curveAnimation.Curve.length - 1].time;
				curveAnimation.Value = curveAnimation.Curve.Evaluate(0f);
				curveAnimation.OnStart.Invoke(curveAnimation);
				_003CstartTime_003E5__3 = curveAnimation.Time;
				curveAnimation.CurrentAnimationTime = 0f;
				break;
				IL_0062:
				if (curveAnimation.Time - _003CdelayStartTime_003E5__4 < curveAnimation.Delay)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0077;
			}
			if (curveAnimation.CurrentAnimationTime < curveAnimation.Duration)
			{
				curveAnimation.Value = curveAnimation.Curve.Evaluate(_003CendTime_003E5__2 * curveAnimation.CurrentAnimationTime / curveAnimation.Duration);
				if (onUpdate != null)
				{
					onUpdate(curveAnimation.Value);
				}
				curveAnimation.OnUpdate.Invoke(curveAnimation);
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			curveAnimation.Value = curveAnimation.Curve.Evaluate(_003CendTime_003E5__2);
			if (onUpdate != null)
			{
				onUpdate(curveAnimation.Value);
			}
			curveAnimation.OnUpdate.Invoke(curveAnimation);
			if (onComplete != null)
			{
				onComplete();
			}
			curveAnimation.OnComplete.Invoke(curveAnimation);
			curveAnimation.IsPlaying = false;
			curveAnimation.currentCoroutine = null;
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
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private float delay;

	[SerializeField]
	private float duration = 1f;

	[SerializeField]
	private bool unscaledTime = true;

	[SerializeField]
	private CurveAnimationEvent onStart = new CurveAnimationEvent();

	[SerializeField]
	private CurveAnimationEvent onUpdate = new CurveAnimationEvent();

	[SerializeField]
	private CurveAnimationEvent onComplete = new CurveAnimationEvent();

	private Coroutine currentCoroutine;

	public AnimationCurve Curve => curve;

	public float Delay
	{
		get
		{
			return delay;
		}
		set
		{
			delay = value;
		}
	}

	public float Duration
	{
		get
		{
			return duration;
		}
		set
		{
			duration = value;
		}
	}

	public bool UnscaledTime
	{
		get
		{
			return unscaledTime;
		}
		set
		{
			unscaledTime = value;
		}
	}

	public float Value { get; set; }

	public bool IsPlaying { get; protected set; }

	public CurveAnimationEvent OnStart => onStart;

	public CurveAnimationEvent OnUpdate => onUpdate;

	public CurveAnimationEvent OnComplete => onComplete;

	protected float Time => TimeUtil.GetTime(UnscaledTime);

	protected float DeltaTime => TimeUtil.GetDeltaTime(UnscaledTime);

	protected float CurrentAnimationTime { get; set; }

	public float LerpValue(float from, float to)
	{
		return Mathf.Lerp(from, to, Value);
	}

	public void PlayAnimation()
	{
		PlayAnimation(null, null);
	}

	public void PlayAnimation(Action<float> onUpdate = null, Action onComplete = null)
	{
		if (IsPlaying)
		{
			StopCoroutine(currentCoroutine);
		}
		currentCoroutine = StartCoroutine(CoAnimation(onUpdate, onComplete));
	}

	[IteratorStateMachine(typeof(_003CCoAnimation_003Ed__44))]
	private IEnumerator CoAnimation(Action<float> onUpdate, Action onComplete)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoAnimation_003Ed__44(0)
		{
			_003C_003E4__this = this,
			onUpdate = onUpdate,
			onComplete = onComplete
		};
	}
}

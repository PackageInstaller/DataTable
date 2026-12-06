using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public abstract class EyeBlinkBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoUpateWaiting_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EyeBlinkBase _003C_003E4__this;

		public float waitTime;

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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= 0)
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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoUpateWaiting_003Ed__23(int _003C_003E1__state)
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
			EyeBlinkBase eyeBlinkBase = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = TimeUtil.WaitForSeconds(eyeBlinkBase.UnscaledTime, waitTime);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				eyeBlinkBase.StartCoroutine(eyeBlinkBase.CoEyeBlink(eyeBlinkBase.OnEndBlink));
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

	[CompilerGenerated]
	private sealed class _003CCoDoubleEyeBlink_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EyeBlinkBase _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/>= 0)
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/>= 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoDoubleEyeBlink_003Ed__26(int _003C_003E1__state)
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
			EyeBlinkBase eyeBlinkBase = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = TimeUtil.WaitForSeconds(eyeBlinkBase.UnscaledTime, eyeBlinkBase.intervalDoubleEyeBlink);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				eyeBlinkBase.StartCoroutine(eyeBlinkBase.CoEyeBlink(eyeBlinkBase.StartWaiting));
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
	[MinMax(0f, 10f, "min", "max")]
	private MinMaxFloat intervalTime = new MinMaxFloat
	{
		Min = 2f,
		Max = 6f
	};

	[Range(0f, 1f)]
	[SerializeField]
	private float randomDoubleEyeBlink = 0.2f;

	[SerializeField]
	[Range(0f, 1f)]
	private float intervalDoubleEyeBlink = 0.01f;

	[SerializeField]
	private bool unscaledTime;

	[SerializeField]
	private string eyeTag = "eye";

	[SerializeField]
	private MiniAnimationData animationData = new MiniAnimationData();

	public MinMaxFloat IntervalTime
	{
		get
		{
			return intervalTime;
		}
		set
		{
			intervalTime = value;
		}
	}

	public float RandomDoubleEyeBlink
	{
		get
		{
			return randomDoubleEyeBlink;
		}
		set
		{
			randomDoubleEyeBlink = value;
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

	public string EyeTag
	{
		get
		{
			return eyeTag;
		}
		set
		{
			eyeTag = value;
		}
	}

	public MiniAnimationData AnimationData
	{
		get
		{
			return animationData;
		}
		set
		{
			animationData = value;
		}
	}

	private void Start()
	{
		StartWaiting();
	}

	private void StartWaiting()
	{
		float waitTime = intervalTime.RandomRange();
		StartCoroutine(CoUpateWaiting(waitTime));
	}

	[IteratorStateMachine(typeof(_003CCoUpateWaiting_003Ed__23))]
	private IEnumerator CoUpateWaiting(float waitTime)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoUpateWaiting_003Ed__23(0)
		{
			_003C_003E4__this = this,
			waitTime = waitTime
		};
	}

	protected abstract IEnumerator CoEyeBlink(Action onComplete);

	private void OnEndBlink()
	{
		if (randomDoubleEyeBlink > UnityEngine.Random.value)
		{
			StartCoroutine(CoDoubleEyeBlink());
		}
		else
		{
			StartWaiting();
		}
	}

	[IteratorStateMachine(typeof(_003CCoDoubleEyeBlink_003Ed__26))]
	private IEnumerator CoDoubleEyeBlink()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoDoubleEyeBlink_003Ed__26(0)
		{
			_003C_003E4__this = this
		};
	}
}

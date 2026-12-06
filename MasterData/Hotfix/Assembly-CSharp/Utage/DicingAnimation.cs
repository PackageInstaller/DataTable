using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/DicingAnimation")]
[RequireComponent(typeof(DicingImage))]
public class DicingAnimation : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoPlay_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DicingAnimation _003C_003E4__this;

		public Action onComplete;

		private List<string> _003Clist_003E5__2;

		private bool _003CisEnd_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > 0 - /*Error near IL_0003: Stack underflow*/)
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
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > 0 - /*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoPlay_003Ed__13(int _003C_003E1__state)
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
			DicingAnimation dicingAnimation = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				switch (dicingAnimation.wrapMode)
				{
				case MotionPlayType.Default:
					_003CisEnd_003E5__3 = true;
					break;
				case MotionPlayType.PingPong:
					_003Clist_003E5__2.Reverse();
					break;
				default:
					UnityEngine.Debug.LogError("NotSupport");
					_003CisEnd_003E5__3 = true;
					break;
				case MotionPlayType.Loop:
					break;
				}
			}
			else
			{
				_003C_003E1__state = -1;
				_003Clist_003E5__2 = dicingAnimation.Dicing.DicingData.GetPattenNameList();
				if (dicingAnimation.reverse)
				{
					_003Clist_003E5__2.Reverse();
				}
				if (_003Clist_003E5__2.Count <= 0)
				{
					goto IL_00ca;
				}
				_003CisEnd_003E5__3 = false;
			}
			if (!_003CisEnd_003E5__3)
			{
				_003C_003E2__current = dicingAnimation.CoPlayOnce(_003Clist_003E5__2);
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_00ca;
			IL_00ca:
			if (onComplete != null)
			{
				onComplete();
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
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoPlayOnce_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<string> patternList;

		public DicingAnimation _003C_003E4__this;

		private List<string>.Enumerator _003C_003E7__wrap1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > checked((int)(float)/*Error near IL_0003: Stack underflow*/))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > checked((int)(float)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoPlayOnce_003Ed__14(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				DicingAnimation dicingAnimation = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = patternList.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					string current = _003C_003E7__wrap1.Current;
					dicingAnimation.Dicing.ChangePattern(current);
					_003C_003E2__current = TimeUtil.WaitForSeconds(dicingAnimation.UnscaledTime, 1f / dicingAnimation.frameRate);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default;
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

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private bool playOnAwake;

	[SerializeField]
	[LimitEnum(new string[] { "Default", "Loop", "PingPong" })]
	private MotionPlayType wrapMode;

	[SerializeField]
	private bool reverse;

	[SerializeField]
	private float frameRate = 15f;

	[SerializeField]
	private bool unscaledTime;

	private DicingImage dicing;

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

	private DicingImage Dicing => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref dicing);

	private void Awake()
	{
		if (playOnAwake)
		{
			Play(null);
		}
	}

	public void Play(Action onComplete)
	{
		StartCoroutine(CoPlay(onComplete));
	}

	[IteratorStateMachine(typeof(_003CCoPlay_003Ed__13))]
	private IEnumerator CoPlay(Action onComplete)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoPlay_003Ed__13(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete
		};
	}

	[IteratorStateMachine(typeof(_003CCoPlayOnce_003Ed__14))]
	private IEnumerator CoPlayOnce(List<string> patternList)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoPlayOnce_003Ed__14(0)
		{
			_003C_003E4__this = this,
			patternList = patternList
		};
	}
}

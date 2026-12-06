using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[RequireComponent(typeof(UguiView))]
[AddComponentMenu("Utage/Lib/UI/UguiViewTransitionCrossFade")]
public class UguiViewTransitionCrossFade : MonoBehaviour, ITransition
{
	[CompilerGenerated]
	private sealed class _003CCoOpen_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiViewTransitionCrossFade _003C_003E4__this;

		private CanvasGroup _003CcanvasGroup_003E5__2;

		private float _003CcurrentTime_003E5__3;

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
		public _003CCoOpen_003Ed__11(int _003C_003E1__state)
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
			UguiViewTransitionCrossFade uguiViewTransitionCrossFade = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				uguiViewTransitionCrossFade.isPlaying = true;
				_003CcanvasGroup_003E5__2 = uguiViewTransitionCrossFade.UguiView.CanvasGroup;
				_003CcanvasGroup_003E5__2.interactable = false;
				_003CcanvasGroup_003E5__2.blocksRaycasts = false;
				_003CcurrentTime_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003CcurrentTime_003E5__3 < uguiViewTransitionCrossFade.time)
			{
				_003CcanvasGroup_003E5__2.alpha = _003CcurrentTime_003E5__3 / uguiViewTransitionCrossFade.time;
				_003CcurrentTime_003E5__3 += TimeUtil.GetDeltaTime(uguiViewTransitionCrossFade.unscaledTime);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			_003CcanvasGroup_003E5__2.alpha = 1f;
			_003CcanvasGroup_003E5__2.interactable = true;
			_003CcanvasGroup_003E5__2.blocksRaycasts = true;
			uguiViewTransitionCrossFade.isPlaying = false;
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
	private sealed class _003CCoClose_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiViewTransitionCrossFade _003C_003E4__this;

		private CanvasGroup _003CcanvasGroup_003E5__2;

		private float _003CcurrentTime_003E5__3;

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
				_ = /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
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
				_ = /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public _003CCoClose_003Ed__12(int _003C_003E1__state)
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
			UguiViewTransitionCrossFade uguiViewTransitionCrossFade = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				uguiViewTransitionCrossFade.isPlaying = true;
				_003CcanvasGroup_003E5__2 = uguiViewTransitionCrossFade.UguiView.CanvasGroup;
				_003CcanvasGroup_003E5__2.interactable = false;
				_003CcanvasGroup_003E5__2.blocksRaycasts = false;
				_003CcurrentTime_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003CcurrentTime_003E5__3 < uguiViewTransitionCrossFade.time)
			{
				_003CcanvasGroup_003E5__2.alpha = 1f - _003CcurrentTime_003E5__3 / uguiViewTransitionCrossFade.time;
				_003CcurrentTime_003E5__3 += TimeUtil.GetDeltaTime(uguiViewTransitionCrossFade.unscaledTime);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			_003CcanvasGroup_003E5__2.interactable = true;
			_003CcanvasGroup_003E5__2.blocksRaycasts = true;
			uguiViewTransitionCrossFade.EndClose();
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

	private UguiView uguiView;

	private bool isPlaying;

	public float time = 1f;

	public bool unscaledTime;

	public UguiView UguiView => LHNGKALMHLN.MCJFCCOOKJM(this, ref uguiView);

	public bool IsPlaying => isPlaying;

	public void Open()
	{
		StopCoroutine(CoClose());
		StartCoroutine(CoOpen());
	}

	public void Close()
	{
		StopCoroutine(CoOpen());
		StartCoroutine(CoClose());
	}

	public void CancelClosing()
	{
		StopCoroutine(CoClose());
		EndClose();
		isPlaying = false;
	}

	[IteratorStateMachine(typeof(_003CCoOpen_003Ed__11))]
	private IEnumerator CoOpen()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoOpen_003Ed__11(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CCoClose_003Ed__12))]
	private IEnumerator CoClose()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoClose_003Ed__12(0)
		{
			_003C_003E4__this = this
		};
	}

	private void EndClose()
	{
		UguiView.CanvasGroup.alpha = 0f;
		isPlaying = false;
	}
}

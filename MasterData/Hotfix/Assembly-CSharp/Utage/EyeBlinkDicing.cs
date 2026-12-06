using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/EyeBlinkDicing")]
[RequireComponent(typeof(DicingImage))]
public class EyeBlinkDicing : EyeBlinkBase
{
	[CompilerGenerated]
	private sealed class _003CCoEyeBlink_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EyeBlinkDicing _003C_003E4__this;

		public Action onComplete;

		private List<MiniAnimationData.Data>.Enumerator _003C_003E7__wrap1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((uint)(int)/*Error near IL_0003: Stack underflow*/ < 5u)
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
				if ((uint)(int)/*Error near IL_0003: Stack underflow*/ < 5u)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoEyeBlink_003Ed__3(int _003C_003E1__state)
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
				EyeBlinkDicing eyeBlinkDicing = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = eyeBlinkDicing.AnimationData.DataList.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					MiniAnimationData.Data current = _003C_003E7__wrap1.Current;
					eyeBlinkDicing.Dicing.TryChangePatternWithOption(eyeBlinkDicing.Dicing.MainPattern, eyeBlinkDicing.EyeTag, current.ComvertNameSimple());
					_003C_003E2__current = TimeUtil.WaitForSeconds(eyeBlinkDicing.UnscaledTime, current.Duration);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default;
				eyeBlinkDicing.Dicing.TryChangePatternWithOption(eyeBlinkDicing.Dicing.MainPattern, eyeBlinkDicing.EyeTag, "");
				if (onComplete != null)
				{
					onComplete();
				}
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

	private DicingImage dicing;

	private DicingImage Dicing => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref dicing);

	[IteratorStateMachine(typeof(_003CCoEyeBlink_003Ed__3))]
	protected override IEnumerator CoEyeBlink(Action onComplete)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoEyeBlink_003Ed__3(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete
		};
	}

	public EyeBlinkDicing()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC8*/;
	}
}

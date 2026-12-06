using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[RequireComponent(typeof(AvatarImage))]
[AddComponentMenu("Utage/Lib/UI/EyeBlinkAvatar")]
public class EyeBlinkAvatar : EyeBlinkBase
{
	[CompilerGenerated]
	private sealed class _003CCoEyeBlink_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EyeBlinkAvatar _003C_003E4__this;

		public Action onComplete;

		private string _003Cpattern_003E5__2;

		private List<MiniAnimationData.Data>.Enumerator _003C_003E7__wrap2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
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
				EyeBlinkAvatar eyeBlinkAvatar = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Cpattern_003E5__2 = AvatarData.ToPatternName(eyeBlinkAvatar.Avator.AvatarPattern.GetPatternName(eyeBlinkAvatar.EyeTag));
					if (string.IsNullOrEmpty(_003Cpattern_003E5__2))
					{
						if (onComplete != null)
						{
							onComplete();
						}
						return false;
					}
					_003C_003E7__wrap2 = eyeBlinkAvatar.AnimationData.DataList.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap2.MoveNext())
				{
					MiniAnimationData.Data current = _003C_003E7__wrap2.Current;
					eyeBlinkAvatar.Avator.ChangePattern(eyeBlinkAvatar.EyeTag, current.ComvertName(_003Cpattern_003E5__2));
					_003C_003E2__current = TimeUtil.WaitForSeconds(eyeBlinkAvatar.UnscaledTime, current.Duration);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap2 = default;
				eyeBlinkAvatar.Avator.ChangePattern(eyeBlinkAvatar.EyeTag, _003Cpattern_003E5__2);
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
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private AvatarImage avator;

	private AvatarImage Avator => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref avator);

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

	public EyeBlinkAvatar()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC8*/;
	}
}

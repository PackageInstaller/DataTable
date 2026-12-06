using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/LipSynchAvatar")]
public class LipSynchAvatar : LipSynch2d
{
	[CompilerGenerated]
	private sealed class _003CCoUpdateLipSync_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LipSynchAvatar _003C_003E4__this;

		private string _003Cpattern_003E5__2;

		private List<MiniAnimationData.Data>.Enumerator _003C_003E7__wrap2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/+ 4)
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
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/+ 4)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoUpdateLipSync_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 1u)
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
				LipSynchAvatar lipSynchAvatar = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					goto IL_019d;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0101;
				case 2:
					_003C_003E1__state = -3;
					goto IL_0101;
				case 3:
					_003C_003E1__state = -1;
					goto IL_018e;
				case 4:
					{
						_003C_003E1__state = -1;
						goto IL_018e;
					}
					IL_018e:
					if (lipSynchAvatar.IsPausing)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 4;
						return true;
					}
					_003Cpattern_003E5__2 = null;
					goto IL_019d;
					IL_019d:
					if (!lipSynchAvatar.IsPlaying)
					{
						break;
					}
					_003Cpattern_003E5__2 = AvatarData.ToPatternName(lipSynchAvatar.Avator.AvatarPattern.GetPatternName(lipSynchAvatar.LipTag));
					if (string.IsNullOrEmpty(_003Cpattern_003E5__2))
					{
						break;
					}
					_003C_003E7__wrap2 = lipSynchAvatar.AnimationData.DataList.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0109;
					IL_0109:
					if (_003C_003E7__wrap2.MoveNext())
					{
						MiniAnimationData.Data current = _003C_003E7__wrap2.Current;
						lipSynchAvatar.Avator.ChangePattern(lipSynchAvatar.LipTag, current.ComvertName(_003Cpattern_003E5__2));
						_003C_003E2__current = TimeUtil.WaitForSeconds(lipSynchAvatar.UnscaledTime, current.Duration);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap2 = default;
					lipSynchAvatar.Avator.ChangePattern(lipSynchAvatar.LipTag, _003Cpattern_003E5__2);
					if (lipSynchAvatar.IsPlaying)
					{
						_003C_003E2__current = TimeUtil.WaitForSeconds(lipSynchAvatar.UnscaledTime, lipSynchAvatar.Interval);
						_003C_003E1__state = 3;
						return true;
					}
					break;
					IL_0101:
					if (lipSynchAvatar.IsPausing)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					goto IL_0109;
				}
				lipSynchAvatar.coLypSync = null;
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

	[IteratorStateMachine(typeof(_003CCoUpdateLipSync_003Ed__3))]
	protected override IEnumerator CoUpdateLipSync()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoUpdateLipSync_003Ed__3(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void OnStopLipSync()
	{
		base.OnStopLipSync();
		string text = AvatarData.ToPatternName(Avator.AvatarPattern.GetPatternName(LipTag));
		if (!string.IsNullOrEmpty(text))
		{
			Avator.ChangePattern(LipTag, text);
		}
	}

	public LipSynchAvatar()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xBD*/;
	}
}

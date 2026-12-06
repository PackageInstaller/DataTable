using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/LipSynchDicing")]
public class LipSynchDicing : LipSynch2d
{
	[CompilerGenerated]
	private sealed class _003CCoUpdateLipSync_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LipSynchDicing _003C_003E4__this;

		private string _003Cpattern_003E5__2;

		private List<MiniAnimationData.Data>.Enumerator _003C_003E7__wrap2;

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
				checked
				{
					_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xFA*/;
				}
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
				checked
				{
					_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xFA*/;
				}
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
				LipSynchDicing lipSynchDicing = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					goto IL_0184;
				case 1:
					_003C_003E1__state = -3;
					goto IL_00e2;
				case 2:
					_003C_003E1__state = -3;
					goto IL_00e2;
				case 3:
					_003C_003E1__state = -1;
					goto IL_0175;
				case 4:
					{
						_003C_003E1__state = -1;
						goto IL_0175;
					}
					IL_0175:
					if (lipSynchDicing.IsPausing)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 4;
						return true;
					}
					_003Cpattern_003E5__2 = null;
					goto IL_0184;
					IL_0184:
					if (!lipSynchDicing.IsPlaying)
					{
						break;
					}
					_003Cpattern_003E5__2 = lipSynchDicing.Dicing.MainPattern;
					_003C_003E7__wrap2 = lipSynchDicing.AnimationData.DataList.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00ea;
					IL_00e2:
					if (lipSynchDicing.IsPausing)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					goto IL_00ea;
					IL_00ea:
					if (_003C_003E7__wrap2.MoveNext())
					{
						MiniAnimationData.Data current = _003C_003E7__wrap2.Current;
						lipSynchDicing.Dicing.TryChangePatternWithOption(_003Cpattern_003E5__2, lipSynchDicing.LipTag, current.ComvertNameSimple());
						_003C_003E2__current = TimeUtil.WaitForSeconds(lipSynchDicing.UnscaledTime, current.Duration);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap2 = default;
					lipSynchDicing.Dicing.TryChangePatternWithOption(_003Cpattern_003E5__2, lipSynchDicing.LipTag, "");
					if (lipSynchDicing.IsPlaying)
					{
						_003C_003E2__current = TimeUtil.WaitForSeconds(lipSynchDicing.UnscaledTime, lipSynchDicing.Interval);
						_003C_003E1__state = 3;
						return true;
					}
					break;
				}
				lipSynchDicing.coLypSync = null;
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

	private DicingImage dicing;

	private DicingImage Dicing => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref dicing);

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
		Dicing.TryChangePatternWithOption(Dicing.MainPattern, LipTag, "");
	}

	public LipSynchDicing()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xBD*/;
	}
}

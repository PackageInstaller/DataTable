using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MagicLightProbes;

public class AFPIJFJDHJG
{
	[CompilerGenerated]
	private sealed class BKPBCHEKDEH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public global::MagicLightProbes.MagicLightProbes parent;

		private List<FDFFBJICMBB> _003CpointsToRemove_003E5__2;

		private int _003Ci_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				/*Error near IL_0003: Unknown opcode: 0xE6*/;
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
				/*OpCode not supported: DebugBreak*/;
				/*Error near IL_0003: Unknown opcode: 0xE6*/;
			}
		}

		[DebuggerHidden]
		public BKPBCHEKDEH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				parent.currentPass = "Romoving Unused Points...";
				parent.currentPassProgressCounter = 0;
				parent.currentPassProgressFrameSkipper = 0;
				_003CpointsToRemove_003E5__2 = new List<FDFFBJICMBB>();
				if (parent.debugMode)
				{
					if (parent.subVolumesDivided.Count <= 0)
					{
						break;
					}
					_003Ci_003E5__3 = 0;
					goto IL_014d;
				}
				if (parent.subVolumesDivided.Count <= 0)
				{
					break;
				}
				_003Ci_003E5__3 = 0;
				goto IL_0288;
			case 1:
				_003C_003E1__state = -1;
				goto IL_013d;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0278;
				}
				IL_0278:
				_003Ci_003E5__3++;
				goto IL_0288;
				IL_0288:
				if (_003Ci_003E5__3 < parent.tmpNearbyGeometryPoints.Count)
				{
					if (parent.tmpNearbyGeometryPoints.get_Item(_003Ci_003E5__3).IJJOKMHFOKD == parent.xPointsCount - 1 || parent.tmpNearbyGeometryPoints.get_Item(_003Ci_003E5__3).KABDNJFGKME == parent.zPointsCount)
					{
						_003CpointsToRemove_003E5__2.Add(parent.tmpNearbyGeometryPoints.get_Item(_003Ci_003E5__3));
					}
					if (!parent.isInBackground && parent.JONMCMPPKML(parent.tmpNearbyGeometryPoints.Count))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					goto IL_0278;
				}
				for (int i = 0; i < _003CpointsToRemove_003E5__2.Count; i++)
				{
					parent.tmpNearbyGeometryPoints.Remove(_003CpointsToRemove_003E5__2.get_Item(i));
				}
				break;
				IL_014d:
				if (_003Ci_003E5__3 < parent.debugAcceptedPoints.Count)
				{
					if (parent.debugAcceptedPoints.get_Item(_003Ci_003E5__3).IJJOKMHFOKD == parent.xPointsCount - 1 || parent.debugAcceptedPoints.get_Item(_003Ci_003E5__3).KABDNJFGKME == parent.zPointsCount)
					{
						_003CpointsToRemove_003E5__2.Add(parent.debugAcceptedPoints.get_Item(_003Ci_003E5__3));
					}
					if (!parent.isInBackground && parent.JONMCMPPKML(parent.debugAcceptedPoints.Count))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_013d;
				}
				for (int j = 0; j < _003CpointsToRemove_003E5__2.Count; j++)
				{
					parent.debugAcceptedPoints.Remove(_003CpointsToRemove_003E5__2.get_Item(j));
				}
				break;
				IL_013d:
				_003Ci_003E5__3++;
				goto IL_014d;
			}
			_003CpointsToRemove_003E5__2.Clear();
			parent.calculatingVolumeSubPass = false;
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

	[IteratorStateMachine(typeof(BKPBCHEKDEH))]
	public IEnumerator EDFNNCCKBEA(global::MagicLightProbes.MagicLightProbes NMMILDIJDLE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BKPBCHEKDEH(0)
		{
			parent = NMMILDIJDLE
		};
	}

	public AFPIJFJDHJG()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

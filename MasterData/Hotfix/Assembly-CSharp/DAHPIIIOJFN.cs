using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MagicLightProbes;
using UnityEngine;

public class DAHPIIIOJFN
{
	[CompilerGenerated]
	private sealed class ELOCGHFMLIK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public global::MagicLightProbes.MagicLightProbes parent;

		private int _003Csteps_003E5__2;

		private List<FDFFBJICMBB> _003Ccandidates_003E5__3;

		private List<FDFFBJICMBB> _003CsavedNearGeometry_003E5__4;

		private int _003Ci_003E5__5;

		private List<FDFFBJICMBB>.Enumerator _003C_003E7__wrap5;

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
				_ = /*Error near IL_0003: Stack underflow*/& /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0x77*/;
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
				_ = /*Error near IL_0003: Stack underflow*/& /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0x77*/;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap5/*cast due to constrained. prefix*/).Dispose();
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					parent.currentPass = "Check For Nearby Geometry...";
					parent.currentPassProgressCounter = 0;
					parent.currentPassProgressFrameSkipper = 0;
					_003Csteps_003E5__2 = Mathf.RoundToInt(parent.verticalDublicatingHeight / parent.verticalDublicatingStep);
					_003Ccandidates_003E5__3 = new List<FDFFBJICMBB>();
					_003CsavedNearGeometry_003E5__4 = new List<FDFFBJICMBB>();
					parent.tmpSharedPointsArray.AddRange(parent.tmpNearbyGeometryPoints);
					_003Ci_003E5__5 = 0;
					goto IL_01b9;
				case 1:
					_003C_003E1__state = -1;
					goto IL_01a9;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_0345;
					}
					IL_01b9:
					if (_003Ci_003E5__5 < parent.tmpSharedPointsArray.Count)
					{
						if (parent.tmpSharedPointsArray.get_Item(_003Ci_003E5__5).LGHBMDODNNG)
						{
							if (Vector3.Dot(-Vector3.up, (parent.tmpSharedPointsArray.get_Item(_003Ci_003E5__5).FNNEEEPIPKP - parent.tmpSharedPointsArray.get_Item(_003Ci_003E5__5).OPADFCOKLIM).normalized) == 1f)
							{
								_003Ccandidates_003E5__3.Add(parent.tmpSharedPointsArray.get_Item(_003Ci_003E5__5));
							}
							else
							{
								_003CsavedNearGeometry_003E5__4.Add(parent.tmpSharedPointsArray.get_Item(_003Ci_003E5__5));
							}
						}
						if (parent.JONMCMPPKML(parent.tmpSharedPointsArray.Count, 1000))
						{
							_003C_003E2__current = null;
							_003C_003E1__state = 1;
							return true;
						}
						goto IL_01a9;
					}
					parent.tmpSharedPointsArray.Clear();
					_003Ci_003E5__5 = 0;
					goto IL_0377;
					IL_0345:
					while (_003C_003E7__wrap5.MoveNext())
					{
						FDFFBJICMBB current = _003C_003E7__wrap5.Current;
						FDFFBJICMBB fDFFBJICMBB = new FDFFBJICMBB
						{
							OPADFCOKLIM = new Vector3(current.OPADFCOKLIM.x, current.OPADFCOKLIM.y + parent.verticalDublicatingStep * (float)_003Ci_003E5__5, current.OPADFCOKLIM.z)
						};
						if (parent.probesVolume.GetComponent<MeshRenderer>().bounds.Contains(fDFFBJICMBB.OPADFCOKLIM))
						{
							parent.tmpSharedPointsArray.Add(fDFFBJICMBB);
						}
						if (!parent.isInBackground && parent.JONMCMPPKML(parent.tmpSharedPointsArray.Count, 1000))
						{
							_003C_003E2__current = null;
							_003C_003E1__state = 2;
							return true;
						}
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap5 = default;
					_003Ci_003E5__5++;
					goto IL_0377;
					IL_0377:
					if (_003Ci_003E5__5 < _003Csteps_003E5__2)
					{
						parent.currentPass = "Vertical Dublicating Step " + _003Ci_003E5__5 + "/" + _003Csteps_003E5__2;
						parent.currentPassProgressCounter = 0;
						parent.currentPassProgressFrameSkipper = 0;
						_003C_003E7__wrap5 = _003Ccandidates_003E5__3.GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_0345;
					}
					parent.tmpSharedPointsArray.AddRange(_003Ccandidates_003E5__3);
					parent.tmpSharedPointsArray.AddRange(_003CsavedNearGeometry_003E5__4);
					parent.tmpSharedPointsArray.AddRange(parent.tmpPointsNearGeometryIntersections);
					parent.calculatingVolumeSubPass = false;
					return false;
					IL_01a9:
					_003Ci_003E5__5++;
					goto IL_01b9;
				}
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

		[DebuggerHidden]
		public ELOCGHFMLIK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public DAHPIIIOJFN()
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

	[IteratorStateMachine(typeof(ELOCGHFMLIK))]
	public IEnumerator EDFNNCCKBEA(global::MagicLightProbes.MagicLightProbes NMMILDIJDLE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new ELOCGHFMLIK(0)
		{
			parent = NMMILDIJDLE
		};
	}
}

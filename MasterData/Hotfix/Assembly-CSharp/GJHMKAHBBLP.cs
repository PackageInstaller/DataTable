using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MagicLightProbes;
using UnityEngine;

public class GJHMKAHBBLP
{
	[CompilerGenerated]
	private sealed class PDICAGGGDLK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public global::MagicLightProbes.MagicLightProbes parent;

		public MLPVolume currentVolume;

		public bool realtimeEditing;

		private Vector3[] _003Cexit_003E5__2;

		private List<FDFFBJICMBB> _003CtempList_003E5__3;

		private int _003Ci_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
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
				((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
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
		public PDICAGGGDLK(int _003C_003E1__state)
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
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_02ba;
			}
			_003C_003E1__state = -1;
			parent.currentPass = "Equivalent Probes Optimization...";
			parent.currentPassProgressCounter = 0;
			parent.currentPassProgressFrameSkipper = 0;
			if (parent.debugMode)
			{
				parent.tmpSharedPointsArray.Clear();
				parent.debugAcceptedPoints.Clear();
			}
			if (currentVolume.localEquivalentPointsPositions.Count > 0)
			{
				currentVolume.resultLocalEquivalentPointsPositions.Clear();
				ComputeBuffer computeBuffer = new ComputeBuffer(currentVolume.localEquivalentPointsPositions.Count, 12, ComputeBufferType.Default);
				ComputeBuffer computeBuffer2 = new ComputeBuffer(currentVolume.localEquivalentPointsPositions.Count, 12, ComputeBufferType.Default);
				computeBuffer.SetData(currentVolume.localEquivalentPointsPositions.ToArray());
				computeBuffer2.SetData(currentVolume.localEquivalentPointsPositions.ToArray());
				parent.calculateVolumeFilling.SetBuffer(parent.calculateVolumeFilling.FindKernel("CSMain"), "inputArray", computeBuffer);
				parent.calculateVolumeFilling.SetBuffer(parent.calculateVolumeFilling.FindKernel("CSMain"), "exitArray", computeBuffer2);
				parent.calculateVolumeFilling.SetFloat("threshold", parent.equivalentVolumeFillingRate);
				parent.calculateVolumeFilling.Dispatch(parent.calculateVolumeFilling.FindKernel("CSMain"), 256, 1, 1);
				_003Cexit_003E5__2 = new Vector3[computeBuffer.count];
				computeBuffer2.GetData(_003Cexit_003E5__2);
				computeBuffer.Dispose();
				computeBuffer2.Dispose();
				_003CtempList_003E5__3 = new List<FDFFBJICMBB>();
				_003CtempList_003E5__3.AddRange(parent.tmpEqualPoints);
				_003Ci_003E5__4 = 0;
				goto IL_02ca;
			}
			goto IL_0313;
			IL_0313:
			parent.totalProbesInSubVolume = parent.tmpSharedPointsArray.Count;
			parent.calculatingVolumeSubPass = false;
			return false;
			IL_02ba:
			_003Ci_003E5__4++;
			goto IL_02ca;
			IL_02ca:
			if (_003Ci_003E5__4 < _003Cexit_003E5__2.Length)
			{
				if (!(_003Cexit_003E5__2[_003Ci_003E5__4] == Vector3.zero))
				{
					if (!realtimeEditing)
					{
						_003CtempList_003E5__3.get_Item(_003Ci_003E5__4).OPADFCOKLIM = _003Cexit_003E5__2[_003Ci_003E5__4];
						parent.tmpSharedPointsArray.Add(_003CtempList_003E5__3.get_Item(_003Ci_003E5__4));
					}
					currentVolume.resultLocalEquivalentPointsPositions.Add(_003Cexit_003E5__2[_003Ci_003E5__4]);
					if (!parent.isInBackground && parent.JONMCMPPKML(_003Cexit_003E5__2.Length, 1000))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
				}
				goto IL_02ba;
			}
			if (parent.debugMode)
			{
				parent.debugAcceptedPoints.AddRange(parent.tmpSharedPointsArray);
			}
			_003Cexit_003E5__2 = null;
			_003CtempList_003E5__3 = null;
			goto IL_0313;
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

	public GJHMKAHBBLP()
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

	[IteratorStateMachine(typeof(PDICAGGGDLK))]
	public IEnumerator EDFNNCCKBEA(global::MagicLightProbes.MagicLightProbes NMMILDIJDLE, MLPVolume BIKMGPEBBDI = null, bool PKMAJONAOIC = false)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PDICAGGGDLK(0)
		{
			parent = NMMILDIJDLE,
			currentVolume = BIKMGPEBBDI,
			realtimeEditing = PKMAJONAOIC
		};
	}
}

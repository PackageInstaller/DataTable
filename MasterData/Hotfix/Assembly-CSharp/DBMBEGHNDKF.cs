using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MagicLightProbes;
using UnityEngine;

public class DBMBEGHNDKF
{
	[CompilerGenerated]
	private sealed class HAIMNCHLHGK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MLPVolume currentVolume;

		public global::MagicLightProbes.MagicLightProbes parent;

		private Vector3[] _003Cexit_003E5__2;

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
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public HAIMNCHLHGK(int _003C_003E1__state)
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
				goto IL_0238;
			}
			_003C_003E1__state = -1;
			currentVolume.resultLocalCornerPointsPositions.Clear();
			ComputeBuffer computeBuffer = new ComputeBuffer(currentVolume.localCornerPointsPositions.Count, 12, ComputeBufferType.Default);
			ComputeBuffer computeBuffer2 = new ComputeBuffer(currentVolume.localCornerPointsPositions.Count, 12, ComputeBufferType.Default);
			ComputeBuffer computeBuffer3 = new ComputeBuffer(currentVolume.localCornerPointsPositions.Count, 12, ComputeBufferType.Default);
			computeBuffer.SetData(currentVolume.localCornerPointsPositions.ToArray());
			computeBuffer2.SetData(currentVolume.localCornerPointsPositions.ToArray());
			computeBuffer3.SetData(currentVolume.localAvaragedDirections.ToArray());
			parent.calculateDistanceFromGeometry.SetBuffer(parent.calculateDistanceFromGeometry.FindKernel("CSMain"), "inputArray", computeBuffer);
			parent.calculateDistanceFromGeometry.SetBuffer(parent.calculateDistanceFromGeometry.FindKernel("CSMain"), "exitArray", computeBuffer2);
			parent.calculateDistanceFromGeometry.SetBuffer(parent.calculateDistanceFromGeometry.FindKernel("CSMain"), "directionsArray", computeBuffer3);
			parent.calculateDistanceFromGeometry.SetFloat("distance", parent.unlitVolumeFillingRate);
			parent.calculateDistanceFromGeometry.Dispatch(parent.calculateDistanceFromGeometry.FindKernel("CSMain"), 256, 1, 1);
			_003Cexit_003E5__2 = new Vector3[computeBuffer.count];
			computeBuffer2.GetData(_003Cexit_003E5__2);
			computeBuffer.Dispose();
			computeBuffer2.Dispose();
			currentVolume.localCornerPointsPositions.Clear();
			_003Ci_003E5__3 = 0;
			goto IL_024a;
			IL_0238:
			_003Ci_003E5__3++;
			goto IL_024a;
			IL_024a:
			if (_003Ci_003E5__3 < _003Cexit_003E5__2.Length)
			{
				if (!(_003Cexit_003E5__2[_003Ci_003E5__3] == Vector3.zero))
				{
					currentVolume.localCornerPointsPositions.Add(_003Cexit_003E5__2[_003Ci_003E5__3]);
					if (parent.JONMCMPPKML(_003Cexit_003E5__2.Length, 1000))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
				}
				goto IL_0238;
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

	[IteratorStateMachine(typeof(HAIMNCHLHGK))]
	public IEnumerator EDFNNCCKBEA(global::MagicLightProbes.MagicLightProbes NMMILDIJDLE, MLPVolume BIKMGPEBBDI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HAIMNCHLHGK(0)
		{
			parent = NMMILDIJDLE,
			currentVolume = BIKMGPEBBDI
		};
	}

	public DBMBEGHNDKF()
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

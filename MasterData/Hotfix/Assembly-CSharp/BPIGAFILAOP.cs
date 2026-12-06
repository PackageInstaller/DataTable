using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MagicLightProbes;
using UnityEngine;

public class BPIGAFILAOP
{
	public enum KOMFGMOBIPB
	{
		Unlit,
		Equivalent,
		Free
	}

	[CompilerGenerated]
	private sealed class MHEIICDHMEO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KOMFGMOBIPB targetPoint;

		public global::MagicLightProbes.MagicLightProbes parent;

		public MLPVolume currentVolume;

		public bool realtimeEditing;

		private List<FDFFBJICMBB> _003CtempList_003E5__2;

		private List<Vector3> _003CrealTimeEditingList_003E5__3;

		private List<Vector3> _003CtargetPoints_003E5__4;

		private float _003CfillingRate_003E5__5;

		private Vector3[] _003Cexit_003E5__6;

		private int _003Ci_003E5__7;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((uint[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Invalid branch target*/;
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
				_ = ((uint[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public MHEIICDHMEO(int _003C_003E1__state)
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
				_003CtempList_003E5__2 = new List<FDFFBJICMBB>();
				_003CrealTimeEditingList_003E5__3 = new List<Vector3>();
				_003CtargetPoints_003E5__4 = new List<Vector3>();
				_003CfillingRate_003E5__5 = 0f;
				switch (targetPoint)
				{
				case KOMFGMOBIPB.Unlit:
					parent.currentPass = "Unlit Probes Processing Pass 1/2";
					_003CtargetPoints_003E5__4.AddRange(currentVolume.localUnlitPointsPositions);
					currentVolume.resultLocalFreePointsPositions.Clear();
					currentVolume.resultLocalUnlitPointsPositions.Clear();
					_003CfillingRate_003E5__5 = parent.unlitVolumeFillingRate;
					_003CtempList_003E5__2.AddRange(parent.tmpUnlitPoints);
					break;
				case KOMFGMOBIPB.Equivalent:
					parent.currentPass = "Equivalent Probes Processing Pass 1/2";
					_003CtargetPoints_003E5__4.AddRange(currentVolume.localEquivalentPointsPositions);
					currentVolume.resultLocalFreePointsPositions.Clear();
					currentVolume.resultLocalEquivalentPointsPositions.Clear();
					_003CfillingRate_003E5__5 = parent.equivalentVolumeFillingRate;
					_003CtempList_003E5__2.AddRange(parent.tmpEqualPoints);
					break;
				case KOMFGMOBIPB.Free:
					parent.currentPass = "Free Probes Processing";
					_003CtargetPoints_003E5__4.AddRange(currentVolume.localFreePointsPositions);
					currentVolume.resultLocalFreePointsPositions.Clear();
					currentVolume.resultLocalEquivalentPointsPositions.Clear();
					currentVolume.resultLocalUnlitPointsPositions.Clear();
					_003CfillingRate_003E5__5 = parent.freeVolumeFillingRate;
					_003CtempList_003E5__2.AddRange(parent.tmpFreePoints);
					break;
				}
				_ = realtimeEditing;
				_003CrealTimeEditingList_003E5__3.AddRange(_003CtargetPoints_003E5__4);
				parent.currentPassProgressCounter = 0;
				parent.currentPassProgressFrameSkipper = 0;
				if (_003CtargetPoints_003E5__4.Count <= 0)
				{
					break;
				}
				if (SystemInfo.supportsComputeShaders)
				{
					ComputeBuffer computeBuffer = new ComputeBuffer(_003CtargetPoints_003E5__4.Count, 12, ComputeBufferType.Default);
					ComputeBuffer computeBuffer2 = new ComputeBuffer(_003CtargetPoints_003E5__4.Count, 12, ComputeBufferType.Default);
					computeBuffer.SetData(_003CtargetPoints_003E5__4.ToArray());
					computeBuffer2.SetData(_003CtargetPoints_003E5__4.ToArray());
					parent.calculateVolumeFilling.SetBuffer(parent.calculateVolumeFilling.FindKernel("CSMain"), "inputArray", computeBuffer);
					parent.calculateVolumeFilling.SetBuffer(parent.calculateVolumeFilling.FindKernel("CSMain"), "exitArray", computeBuffer2);
					parent.calculateVolumeFilling.SetFloat("threshold", _003CfillingRate_003E5__5);
					parent.calculateVolumeFilling.Dispatch(parent.calculateVolumeFilling.FindKernel("CSMain"), 256, 1, 1);
					_003Cexit_003E5__6 = new Vector3[computeBuffer.count];
					computeBuffer2.GetData(_003Cexit_003E5__6);
					computeBuffer.Dispose();
					computeBuffer2.Dispose();
					_003Ci_003E5__7 = 0;
					goto IL_046a;
				}
				_003Ci_003E5__7 = 0;
				goto IL_0510;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0458;
			case 2:
				_003C_003E1__state = -1;
				goto IL_04fe;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0753;
				}
				IL_0765:
				if (_003Ci_003E5__7 >= _003CtempList_003E5__2.Count)
				{
					break;
				}
				if (!_003CtempList_003E5__2.get_Item(_003Ci_003E5__7).BIAADEDEHIG)
				{
					parent.FDGAACPJGDL(_003CtempList_003E5__2.get_Item(_003Ci_003E5__7));
				}
				if (!parent.isInBackground && parent.JONMCMPPKML(_003CtempList_003E5__2.Count))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				goto IL_0753;
				IL_04fe:
				_003Ci_003E5__7++;
				goto IL_0510;
				IL_046a:
				if (_003Ci_003E5__7 < _003Cexit_003E5__6.Length)
				{
					if (!(_003Cexit_003E5__6[_003Ci_003E5__7] == Vector3.zero))
					{
						if (!realtimeEditing)
						{
							_003CtempList_003E5__2.get_Item(_003Ci_003E5__7).OPADFCOKLIM = _003Cexit_003E5__6[_003Ci_003E5__7];
							parent.tmpSharedPointsArray.Add(_003CtempList_003E5__2.get_Item(_003Ci_003E5__7));
						}
						switch (targetPoint)
						{
						case KOMFGMOBIPB.Unlit:
							currentVolume.resultLocalUnlitPointsPositions.Add(_003Cexit_003E5__6[_003Ci_003E5__7]);
							break;
						case KOMFGMOBIPB.Equivalent:
							currentVolume.resultLocalEquivalentPointsPositions.Add(_003Cexit_003E5__6[_003Ci_003E5__7]);
							break;
						case KOMFGMOBIPB.Free:
							currentVolume.resultLocalFreePointsPositions.Add(_003Cexit_003E5__6[_003Ci_003E5__7]);
							break;
						}
						if (parent.JONMCMPPKML(_003Cexit_003E5__6.Length, 1000))
						{
							_003C_003E2__current = null;
							_003C_003E1__state = 1;
							return true;
						}
					}
					goto IL_0458;
				}
				_003Cexit_003E5__6 = null;
				goto IL_0697;
				IL_0458:
				_003Ci_003E5__7++;
				goto IL_046a;
				IL_0510:
				if (_003Ci_003E5__7 < Mathf.RoundToInt((float)_003CtargetPoints_003E5__4.Count * (1f - _003CfillingRate_003E5__5)))
				{
					_003CrealTimeEditingList_003E5__3.Remove(_003CrealTimeEditingList_003E5__3.get_Item(UnityEngine.Random.Range(0, _003CrealTimeEditingList_003E5__3.Count)));
					if (parent.JONMCMPPKML(Mathf.RoundToInt((float)_003CtargetPoints_003E5__4.Count * (1f - _003CfillingRate_003E5__5))))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					goto IL_04fe;
				}
				if (!realtimeEditing)
				{
					parent.tmpSharedPointsArray.AddRange(_003CtempList_003E5__2);
					for (int i = 0; i < _003CtempList_003E5__2.Count; i++)
					{
						switch (targetPoint)
						{
						case KOMFGMOBIPB.Unlit:
							currentVolume.resultLocalUnlitPointsPositions.Add(_003CtempList_003E5__2.get_Item(i).OPADFCOKLIM);
							break;
						case KOMFGMOBIPB.Equivalent:
							currentVolume.resultLocalEquivalentPointsPositions.Add(_003CtempList_003E5__2.get_Item(i).OPADFCOKLIM);
							break;
						case KOMFGMOBIPB.Free:
							currentVolume.resultLocalFreePointsPositions.Add(_003CtempList_003E5__2.get_Item(i).OPADFCOKLIM);
							break;
						}
					}
				}
				else
				{
					for (int j = 0; j < _003CrealTimeEditingList_003E5__3.Count; j++)
					{
						switch (targetPoint)
						{
						case KOMFGMOBIPB.Unlit:
							currentVolume.resultLocalUnlitPointsPositions.Add(_003CrealTimeEditingList_003E5__3.get_Item(j));
							break;
						case KOMFGMOBIPB.Equivalent:
							currentVolume.resultLocalEquivalentPointsPositions.Add(_003CrealTimeEditingList_003E5__3.get_Item(j));
							break;
						case KOMFGMOBIPB.Free:
							currentVolume.resultLocalFreePointsPositions.Add(_003CrealTimeEditingList_003E5__3.get_Item(j));
							break;
						}
					}
				}
				goto IL_0697;
				IL_0697:
				if (targetPoint != KOMFGMOBIPB.Unlit || realtimeEditing)
				{
					break;
				}
				parent.currentPass = "Unlit Probes Optimization Pass 2/2";
				parent.currentPassProgressCounter = 0;
				parent.currentPassProgressFrameSkipper = 0;
				_003Ci_003E5__7 = 0;
				goto IL_0765;
				IL_0753:
				_003Ci_003E5__7++;
				goto IL_0765;
			}
			parent.totalProbesInSubVolume = parent.tmpSharedPointsArray.Count;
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

	public BPIGAFILAOP()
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

	[IteratorStateMachine(typeof(MHEIICDHMEO))]
	public IEnumerator EDFNNCCKBEA(global::MagicLightProbes.MagicLightProbes NMMILDIJDLE, KOMFGMOBIPB ACMIPPJGMKE, MLPVolume BIKMGPEBBDI = null, bool PKMAJONAOIC = false)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MHEIICDHMEO(0)
		{
			parent = NMMILDIJDLE,
			targetPoint = ACMIPPJGMKE,
			currentVolume = BIKMGPEBBDI,
			realtimeEditing = PKMAJONAOIC
		};
	}
}

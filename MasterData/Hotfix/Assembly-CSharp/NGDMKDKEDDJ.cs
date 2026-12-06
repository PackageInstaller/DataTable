using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NGDMKDKEDDJ : global::OPNHILNJIEI<IBHBHDBDEHA>
{
	[CompilerGenerated]
	private sealed class NICPJJGFIOK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NGDMKDKEDDJ _003C_003E4__this;

		public string stateName;

		public int safeCount;

		private float _003CstartNormalizedTime_003E5__2;

		private float _003CendNormalizedTime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw /*Error near IL_0003: Stack underflow*/;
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
				throw /*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public NICPJJGFIOK(int _003C_003E1__state)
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
			NGDMKDKEDDJ nGDMKDKEDDJ = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0042;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0042;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_01b6;
				}
				IL_0042:
				if (!nGDMKDKEDDJ.LFPPIPOANDF.MJHNAKGINED(stateName) && --safeCount > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {stateName}动画出现预期外错误，容错跳过动画结束等待 当前信息 {nGDMKDKEDDJ.LFPPIPOANDF}", nGDMKDKEDDJ.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				nGDMKDKEDDJ.OGAHJJLDFAI.NHPOFICHDFB(nGDMKDKEDDJ.GFKBKBMMPCO.ONNELPALJIH);
				_003CstartNormalizedTime_003E5__2 = nGDMKDKEDDJ.JOPHHGNACBO.KHEOJPKDDPJ.SwitchCoverMatchNormalizedTime.x;
				_003CendNormalizedTime_003E5__3 = nGDMKDKEDDJ.JOPHHGNACBO.KHEOJPKDDPJ.SwitchCoverMatchNormalizedTime.y;
				goto IL_01b6;
				IL_01b6:
				if (nGDMKDKEDDJ.LFPPIPOANDF.MJHNAKGINED(stateName))
				{
					float t = Mathf.Clamp01((nGDMKDKEDDJ.LFPPIPOANDF.KANFNBPGIFB().normalizedTime - _003CstartNormalizedTime_003E5__2) / (_003CendNormalizedTime_003E5__3 - _003CstartNormalizedTime_003E5__2));
					nGDMKDKEDDJ.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(nGDMKDKEDDJ.JOPHHGNACBO.BMPKMJAHGJB, nGDMKDKEDDJ.GFKBKBMMPCO.ONNELPALJIH.EMIPJPODKKC, t);
					nGDMKDKEDDJ.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(nGDMKDKEDDJ.JOPHHGNACBO.KEDKDBNFCJF, nGDMKDKEDDJ.GFKBKBMMPCO.ONNELPALJIH.PGBPKIDOLAC, t);
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			nGDMKDKEDDJ.MHIOJJOMPLN();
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

	[IteratorStateMachine(typeof(NICPJJGFIOK))]
	private IEnumerator HAGBBHLNPLE(string BJJOMCGHLOM, int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NICPJJGFIOK(0)
		{
			_003C_003E4__this = this,
			stateName = BJJOMCGHLOM,
			safeCount = CNIFMIEAJAD
		};
	}

	protected override void HEDCNIKFCDC()
	{
		if (OGAHJJLDFAI.HCNPPNMBPCP == HHICNJACKJF.kLean)
		{
			string bJJOMCGHLOM;
			if (GFKBKBMMPCO.ONNELPALJIH.AIEFNGJIHOA)
			{
				LFPPIPOANDF.CIAEDPEJOJI("HighCoverRtoL");
				bJJOMCGHLOM = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverRtoL.ToString();
			}
			else
			{
				LFPPIPOANDF.CIAEDPEJOJI("HighCoverLtoR");
				bJJOMCGHLOM = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverLtoR.ToString();
			}
			IKHAPCFFJFC(HAGBBHLNPLE(bJJOMCGHLOM, 200), ABNJEPNAJDH: true);
		}
		else if (OGAHJJLDFAI.HCNPPNMBPCP == HHICNJACKJF.kSquat)
		{
			string bJJOMCGHLOM;
			if (GFKBKBMMPCO.ONNELPALJIH.AIEFNGJIHOA)
			{
				LFPPIPOANDF.CIAEDPEJOJI("LowCoverRtoL");
				bJJOMCGHLOM = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverRtoL.ToString();
			}
			else
			{
				LFPPIPOANDF.CIAEDPEJOJI("LowCoverLtoR");
				bJJOMCGHLOM = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverLtoR.ToString();
			}
			IKHAPCFFJFC(HAGBBHLNPLE(bJJOMCGHLOM, 200), ABNJEPNAJDH: true);
		}
		else
		{
			MHIOJJOMPLN();
		}
	}

	protected override void CPBMNOHGBKN()
	{
	}
}

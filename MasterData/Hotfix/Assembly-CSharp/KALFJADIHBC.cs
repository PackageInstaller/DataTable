using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KALFJADIHBC : global::OPNHILNJIEI<EDLAFDGPMPJ>
{
	[CompilerGenerated]
	private sealed class FAPNFPNAOEG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KALFJADIHBC _003C_003E4__this;

		public int safeCount;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > checked((nint)unchecked((short)/*Error near IL_0003: Stack underflow*/)))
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
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > checked((nint)unchecked((short)/*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FAPNFPNAOEG(int _003C_003E1__state)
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
			KALFJADIHBC kALFJADIHBC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				kALFJADIHBC.LFPPIPOANDF.CIAEDPEJOJI("SuppressFire");
				goto IL_0053;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0053;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_012f;
				}
				IL_0053:
				if (!kALFJADIHBC.LFPPIPOANDF.MJHNAKGINED(kALFJADIHBC.IJBOMJFFJFH) && --safeCount > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {EGKLCIMIGDP.NCKJMBBKBOL.SuppressFire} 动画出现预期外错误，容错跳过动画结束等待 当前信息 {kALFJADIHBC.LFPPIPOANDF}", kALFJADIHBC.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				goto IL_012f;
				IL_012f:
				if (kALFJADIHBC.LFPPIPOANDF.MJHNAKGINED(kALFJADIHBC.IJBOMJFFJFH))
				{
					if (kALFJADIHBC.LFPPIPOANDF.OIGOFJGGCIM())
					{
						AnimatorTransitionInfo animatorTransitionInfo = kALFJADIHBC.LFPPIPOANDF.BANHLIMPBEM();
						kALFJADIHBC.GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF.FMIFFBLGHPL(1f - animatorTransitionInfo.normalizedTime);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			kALFJADIHBC.MHIOJJOMPLN();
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

	private bool AIEFNGJIHOA;

	private string IJBOMJFFJFH;

	protected override void HEDCNIKFCDC()
	{
		GLIINMBDFHA gLIINMBDFHA = GFKBKBMMPCO.GIHKAGKCKEL.GLIINMBDFHA;
		if (gLIINMBDFHA == null || gLIINMBDFHA.MOBOMJOGPIK == null || !gLIINMBDFHA.MOBOMJOGPIK.MAOAIACCANA)
		{
			MHIOJJOMPLN();
			return;
		}
		AIEFNGJIHOA = gLIINMBDFHA.AIEFNGJIHOA;
		if (gLIINMBDFHA.MOBOMJOGPIK.FLCALEBFJAH)
		{
			IJBOMJFFJFH = (AIEFNGJIHOA ? EGKLCIMIGDP.NCKJMBBKBOL.SuppressFireLCIdleL.ToString() : EGKLCIMIGDP.NCKJMBBKBOL.SuppressFireLCIdleR.ToString());
		}
		else
		{
			IJBOMJFFJFH = (AIEFNGJIHOA ? EGKLCIMIGDP.NCKJMBBKBOL.SuppressFireHCIdleL.ToString() : EGKLCIMIGDP.NCKJMBBKBOL.SuppressFireHCIdleR.ToString());
		}
		GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.LHMFELNJBPH?.JAGENCAIHDA();
		if (GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF != null)
		{
			GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF.JAEFFHNAMFF(GFKBKBMMPCO.KKGEHCPMFDC.BHHDFGNPJGE.DNDDFBCEICN + UnityEngine.Random.onUnitSphere * ((float)LKPKEOCIFAI.CJBBBNEDPJE.CHBNABBICBG * 0.001f));
			GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF?.JMGMLGCOFKL(AIEFNGJIHOA ? Vector3.right : Vector3.left);
			if (GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF.BDNNBDCCHAJ < 1f)
			{
				GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF.JLDODGDMNFG(1f);
			}
		}
		IKHAPCFFJFC(CGOALDBBHIE(200));
	}

	protected override void CPBMNOHGBKN()
	{
		if (GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF != null)
		{
			GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.ACPDBHOHOEF.JAGENCAIHDA();
		}
	}

	[IteratorStateMachine(typeof(FAPNFPNAOEG))]
	private IEnumerator CGOALDBBHIE(int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FAPNFPNAOEG(0)
		{
			_003C_003E4__this = this,
			safeCount = CNIFMIEAJAD
		};
	}

	public override void DEOLKPJOOIJ()
	{
		LFPPIPOANDF.CIAEDPEJOJI("SuppressFireForceStop");
		base.DEOLKPJOOIJ();
	}
}

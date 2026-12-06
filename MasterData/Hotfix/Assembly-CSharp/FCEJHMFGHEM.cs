using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FCEJHMFGHEM : global::OPNHILNJIEI<BPDIDBOMEME>
{
	[CompilerGenerated]
	private sealed class BDAFCACFCNK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int safeCount;

		public FCEJHMFGHEM _003C_003E4__this;

		private string _003CnextStateName_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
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
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BDAFCACFCNK(int _003C_003E1__state)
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
			FCEJHMFGHEM fCEJHMFGHEM = _003C_003E4__this;
			GLIINMBDFHA gLIINMBDFHA;
			HHICNJACKJF iMBDBDFDNLH;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0054;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0054;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0054:
				if (fCEJHMFGHEM.NFEGJCNHAGD() && safeCount > 0)
				{
					safeCount--;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				gLIINMBDFHA = fCEJHMFGHEM.GFKBKBMMPCO.GLIINMBDFHA;
				if (gLIINMBDFHA == null || gLIINMBDFHA.MOBOMJOGPIK == null)
				{
					fCEJHMFGHEM.MHIOJJOMPLN();
					return false;
				}
				fCEJHMFGHEM.JOPHHGNACBO.KEDKDBNFCJF = gLIINMBDFHA.PGBPKIDOLAC;
				if (safeCount <= 0)
				{
					ICGIBJMKKJL.HCACLDKOOCC(string.Format("frame-<color={0}>{1}</color> {2}动画出现预期外错误，容错跳过动画结束等待 当前信息 {3}", DebugCenter.PCJGPPIKIKM(Time.frameCount), Time.frameCount, "Idle", fCEJHMFGHEM.LFPPIPOANDF), fCEJHMFGHEM.JOPHHGNACBO.JLJJLHALGAD);
					fCEJHMFGHEM.MHIOJJOMPLN();
					return false;
				}
				iMBDBDFDNLH = HHICNJACKJF.kStand;
				_003CnextStateName_003E5__2 = string.Empty;
				if (gLIINMBDFHA.MOBOMJOGPIK.FLCALEBFJAH)
				{
					_003CnextStateName_003E5__2 = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverIdle.ToString();
					iMBDBDFDNLH = HHICNJACKJF.kSquat;
				}
				else if (gLIINMBDFHA.MOBOMJOGPIK.COOBGELKIEI)
				{
					_003CnextStateName_003E5__2 = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverIdle.ToString();
					iMBDBDFDNLH = HHICNJACKJF.kLean;
				}
				fCEJHMFGHEM.LFPPIPOANDF.AJCJJBBPHFH("_Status", (int)iMBDBDFDNLH);
				fCEJHMFGHEM.LFPPIPOANDF.CIAEDPEJOJI("IdleToCoverIdle");
				fCEJHMFGHEM.LFPPIPOANDF.Update();
				safeCount = 150;
				break;
			}
			if (!fCEJHMFGHEM.IJMCFGNBMHP(_003CnextStateName_003E5__2) && safeCount > 0)
			{
				safeCount--;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			fCEJHMFGHEM.MHIOJJOMPLN();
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

	protected override void HEDCNIKFCDC()
	{
		OGAHJJLDFAI.NHPOFICHDFB(GFKBKBMMPCO.GLIINMBDFHA);
		(GFKBKBMMPCO.GIHKAGKCKEL as COFHOEACJMF)?.MDEJFEFODNH(PLPFJHHHODC.IBGNNHOOPDC((uint)OGAHJJLDFAI.GPNEDNDNELJ) ? HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.DzFireEnd) : HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.DzAoeFireEnd));
		if (!NFEGJCNHAGD() && GFKBKBMMPCO.GLIINMBDFHA == null)
		{
			MHIOJJOMPLN();
			return;
		}
		ILCJGPLKOLL();
		IKHAPCFFJFC(OGHEKBOPHHH(200));
	}

	private void ILCJGPLKOLL()
	{
		HHJDAHGOEAP hHJDAHGOEAP = OGAHJJLDFAI.JILALONNJLE.ACPDBHOHOEF;
		hHJDAHGOEAP.JAGENCAIHDA();
		hHJDAHGOEAP.JLDODGDMNFG(0f, KOIOGLNOFPH: true);
	}

	[IteratorStateMachine(typeof(BDAFCACFCNK))]
	protected IEnumerator OGHEKBOPHHH(int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BDAFCACFCNK(0)
		{
			_003C_003E4__this = this,
			safeCount = CNIFMIEAJAD
		};
	}

	protected override void CPBMNOHGBKN()
	{
		ILCJGPLKOLL();
	}

	private bool NFEGJCNHAGD()
	{
		if (!LFPPIPOANDF.MJHNAKGINED("DzFire"))
		{
			return LFPPIPOANDF.MJHNAKGINED("dzAoeFire");
		}
		return true;
	}

	private bool IJMCFGNBMHP(string CNFABFCBMFH)
	{
		return LFPPIPOANDF.MJHNAKGINED(CNFABFCBMFH);
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FPOCJGACGDE : global::OPNHILNJIEI<LBLDLNDMCHK>
{
	[CompilerGenerated]
	private sealed class HOFIMBMIBHB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FPOCJGACGDE _003C_003E4__this;

		public int safeCount;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -1;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = -1;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public HOFIMBMIBHB(int _003C_003E1__state)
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
			FPOCJGACGDE fPOCJGACGDE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				fPOCJGACGDE.HBLMEIDOLAP();
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!fPOCJGACGDE.LFPPIPOANDF.MJHNAKGINED("Idle") && safeCount > 0)
			{
				if (fPOCJGACGDE.LFPPIPOANDF.OIGOFJGGCIM())
				{
					if (fPOCJGACGDE.LFPPIPOANDF.DJPCDDEDMMM().IsName("Idle"))
					{
						goto IL_00a2;
					}
					safeCount--;
				}
				safeCount--;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_00a2;
			IL_00a2:
			if (safeCount <= 0)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("frame-<color={0}>{1}</color> {2}动画出现预期外错误，容错跳过动画结束等待 当前信息 {3}", DebugCenter.PCJGPPIKIKM(Time.frameCount), Time.frameCount, "Idle", fPOCJGACGDE.LFPPIPOANDF), fPOCJGACGDE.JOPHHGNACBO.JLJJLHALGAD);
				fPOCJGACGDE.MHIOJJOMPLN();
				return false;
			}
			fPOCJGACGDE.FKGGALIJDPK();
			fPOCJGACGDE.MHIOJJOMPLN();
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

	protected override void CPBMNOHGBKN()
	{
		GFKBKBMMPCO.JJDLNBBABMN();
	}

	[IteratorStateMachine(typeof(HOFIMBMIBHB))]
	protected IEnumerator CONJBOPPCJL(int CNIFMIEAJAD, bool EMCOJHCOBOI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HOFIMBMIBHB(0)
		{
			_003C_003E4__this = this,
			safeCount = CNIFMIEAJAD
		};
	}

	private bool ELKPEBNJNJE()
	{
		return LFPPIPOANDF.MJHNAKGINED("Idle");
	}

	private bool GDBBJCACCJM()
	{
		if (KEMCFBNJCDK())
		{
			MHIOJJOMPLN();
			return true;
		}
		return false;
	}

	protected override void HEDCNIKFCDC()
	{
		if (!GDBBJCACCJM())
		{
			bool eMCOJHCOBOI = true;
			if (!ELKPEBNJNJE())
			{
				LFPPIPOANDF.AJCJJBBPHFH("_Status", 0);
				LFPPIPOANDF.EHMDJBPDNHP("Reset");
				LFPPIPOANDF.CIAEDPEJOJI("Reset");
				eMCOJHCOBOI = false;
			}
			IKHAPCFFJFC(CONJBOPPCJL(200, eMCOJHCOBOI));
		}
	}

	private void FKGGALIJDPK()
	{
		if (GFKBKBMMPCO.IEELGIJIDAL != null)
		{
			HHJDAHGOEAP hHJDAHGOEAP = OGAHJJLDFAI.JILALONNJLE.ACPDBHOHOEF;
			Vector3 vector = GFKBKBMMPCO.IEELGIJIDAL.DIMLPEDMIBI.EKJFIIHOJHE();
			if (GFKBKBMMPCO.IEELGIJIDAL.KFBECIBMOEF != null && GFKBKBMMPCO.IEELGIJIDAL.KFBECIBMOEF.JILALONNJLE != null)
			{
				vector = GFKBKBMMPCO.IEELGIJIDAL.KFBECIBMOEF.JILALONNJLE.HFGLPCNFDFP().position;
			}
			hHJDAHGOEAP.JAEFFHNAMFF(vector - DCKLMGPOEDG.BBADOHEPMDO, KOIOGLNOFPH: true);
			hHJDAHGOEAP.JLDODGDMNFG(1f, KOIOGLNOFPH: true);
		}
	}

	private bool KEMCFBNJCDK()
	{
		if (LFPPIPOANDF.OIGOFJGGCIM())
		{
			AnimatorStateInfo animatorStateInfo = LFPPIPOANDF.DJPCDDEDMMM();
			if (animatorStateInfo.IsName("DzFire") || animatorStateInfo.IsName("dzAoeFire"))
			{
				return true;
			}
		}
		if (!LFPPIPOANDF.MJHNAKGINED("DzFire"))
		{
			return LFPPIPOANDF.MJHNAKGINED("dzAoeFire");
		}
		return true;
	}

	private void HBLMEIDOLAP()
	{
		if (GFKBKBMMPCO.IEELGIJIDAL != null && JOPHHGNACBO != null)
		{
			Vector3 iMBDBDFDNLH = GFKBKBMMPCO.IEELGIJIDAL.DIMLPEDMIBI.EKJFIIHOJHE() - JOPHHGNACBO.BMPKMJAHGJB;
			iMBDBDFDNLH.y = 0f;
			JOPHHGNACBO.KEDKDBNFCJF = iMBDBDFDNLH;
		}
	}
}

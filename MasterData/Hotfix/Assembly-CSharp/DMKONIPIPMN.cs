using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class DMKONIPIPMN : global::ANCBEFNHEDD<AFFJKAMCMBP>
{
	[CompilerGenerated]
	private sealed class GJBGONFDGIB
	{
		public DMKONIPIPMN _003C_003E4__this;

		public Action delayCallback;

		internal void FFEHPBGJJAK(object o)
		{
			_003C_003E4__this.CMKLIOPHPCB = null;
			_003C_003E4__this.AJEIKDPGGEK.JHKBBAOEMDB(ECACABAAFDJ: false);
			delayCallback?.Invoke();
		}

		public GJBGONFDGIB()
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

	private AJKNCHEJGEA CMKLIOPHPCB;

	public void FCJDEAAHIDN(Action DMHLOPFJMHI)
	{
		GJBGONFDGIB CS_0024_003C_003E8__locals6 = new GJBGONFDGIB();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.delayCallback = DMHLOPFJMHI;
		if (!AJEIKDPGGEK.IFBPOELPLMI())
		{
			CS_0024_003C_003E8__locals6.delayCallback?.Invoke();
			return;
		}
		AJEIKDPGGEK.EHMDJBPDNHP("FadeIn");
		AJEIKDPGGEK.CIAEDPEJOJI("FadeOut");
		CMKLIOPHPCB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.34f, (object o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.CMKLIOPHPCB = null;
			CS_0024_003C_003E8__locals6._003C_003E4__this.AJEIKDPGGEK.JHKBBAOEMDB(ECACABAAFDJ: false);
			CS_0024_003C_003E8__locals6.delayCallback?.Invoke();
		});
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (CMKLIOPHPCB != null)
		{
			CMKLIOPHPCB.CMDIPCEEPHO();
			CMKLIOPHPCB = null;
		}
		AJEIKDPGGEK.EHMDJBPDNHP("FadeOut");
		AJEIKDPGGEK.CIAEDPEJOJI("FadeIn");
		AJEIKDPGGEK.JHKBBAOEMDB(ECACABAAFDJ);
	}

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI CKAAEELGKDP)
	{
		AJEIKDPGGEK.BECGLGNGOJH();
		OFCKCMGJIOH oFCKCMGJIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.FJLMGKBKABL;
		oFCKCMGJIOH.LOAIONJPMJP.BKLNOBHICGJ(AGHHMENBCAK);
		if (oFCKCMGJIOH.LLHKEKEPJBK)
		{
			AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.FJLMGKBKABL.LOAIONJPMJP.MODICEEOPPK(AGHHMENBCAK);
		AJEIKDPGGEK.GNNCIJMMCPK();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IDJOLHPECMD)
		{
			FPNPPHIPMGF(ECACABAAFDJ: true);
		}
		else
		{
			FCJDEAAHIDN(null);
		}
	}
}

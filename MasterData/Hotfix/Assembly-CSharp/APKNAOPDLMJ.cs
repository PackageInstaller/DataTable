using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class APKNAOPDLMJ : MKIHAIJBCMN
{
	[CompilerGenerated]
	private sealed class BEELDODGMPM
	{
		public APKNAOPDLMJ _003C_003E4__this;

		public CCLIEPEBJPB data;

		public BEELDODGMPM()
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

		internal void BKLCDEBOFEM()
		{
			_003C_003E4__this.GIHMMLNNCLB(data);
		}
	}

	private ComScreenItemV2 DEHEFBAMMLN;

	private List<CCLIEPEBJPB> EHFJPHKOADN = new List<CCLIEPEBJPB>();

	private ulong JJBCLCOGGMF;

	protected override void CGECMKLPJAO()
	{
		HLJGLJDHNLF();
	}

	private void CEBJLCPCADL()
	{
		EHFJPHKOADN.Clear();
		if (DEHEFBAMMLN.FNOOFEDENDP() is List<CCLIEPEBJPB> collection)
		{
			EHFJPHKOADN.AddRange(collection);
		}
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, MJHJCPICCOD OIAPNLFMIFI)
	{
		BEELDODGMPM CS_0024_003C_003E8__locals6 = new BEELDODGMPM();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (JFDBEBMJNEE < EHFJPHKOADN.Count)
		{
			CS_0024_003C_003E8__locals6.data = EHFJPHKOADN.get_Item(JFDBEBMJNEE);
			OIAPNLFMIFI.KAEKFEPMOGF(JJBCLCOGGMF == CS_0024_003C_003E8__locals6.data.IHCHOJFOAAJ);
			OIAPNLFMIFI.HGPHAOJIIHC(CS_0024_003C_003E8__locals6.data, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.GIHMMLNNCLB(CS_0024_003C_003E8__locals6.data);
			}, NCJKIJFDPJD: false, OIAPNLFMIFI.HOODHEPCCMM);
		}
	}

	private void ANIDKABJFMB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	private void HLJGLJDHNLF()
	{
		CEBJLCPCADL();
		int jFDBEBMJNEE = 0;
		if (EHFJPHKOADN.Count > 0)
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: false);
			ulong num = Singleton<KOBBPNOHLFJ>.Instance.FMOBADCBDJF();
			JJBCLCOGGMF = EHFJPHKOADN.get_Item(0).IHCHOJFOAAJ;
			if (num != 0L)
			{
				for (int i = 0; i < EHFJPHKOADN.Count; i++)
				{
					if (EHFJPHKOADN.get_Item(i).IHCHOJFOAAJ == num)
					{
						JJBCLCOGGMF = num;
						jFDBEBMJNEE = i;
						break;
					}
				}
			}
		}
		else
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: true);
		}
		CIKOMNEDFOD.FALEJHDBIMD(EHFJPHKOADN.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(jFDBEBMJNEE);
		CIKOMNEDFOD.GFCKKOMNKPG().NCJLKIDMCGP(JJBCLCOGGMF);
		CIKOMNEDFOD.ANMEMMOFLPD(EHFJPHKOADN.Count, (int)PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.GunWeapon));
	}

	protected override void OHFINPJHGHO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29021u, ANIDKABJFMB);
		List<CCLIEPEBJPB> jPFCMHEDDEJ = Singleton<KOBBPNOHLFJ>.Instance.NFHIBJJKPID();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.GIPMDINICKO(CIKOMNEDFOD.ADOAMOFNPGJ(), jPFCMHEDDEJ, KDMCPMIPHJK);
		DEHEFBAMMLN.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		CIKOMNEDFOD.KBGGNFGDKCJ(LHHHPBKIBJF);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		Singleton<KOBBPNOHLFJ>.Instance.PEAEKJOLDPO(0uL);
		HLJGLJDHNLF();
	}

	private void GIHMMLNNCLB(CCLIEPEBJPB DMLAAAJAFLL)
	{
		CIKOMNEDFOD.GFCKKOMNKPG().NCJLKIDMCGP(DMLAAAJAFLL.IHCHOJFOAAJ);
		JJBCLCOGGMF = DMLAAAJAFLL.IHCHOJFOAAJ;
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	protected override void CBNHIAGIGNK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29021u, ANIDKABJFMB);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
		Singleton<KOBBPNOHLFJ>.Instance.PEAEKJOLDPO(0uL);
	}

	private void KDMCPMIPHJK()
	{
		CEBJLCPCADL();
		if (EHFJPHKOADN.Count > 0)
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: false);
			JJBCLCOGGMF = EHFJPHKOADN.get_Item(0).IHCHOJFOAAJ;
		}
		else
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: true);
		}
		CIKOMNEDFOD.FALEJHDBIMD(EHFJPHKOADN.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(0);
		CIKOMNEDFOD.GFCKKOMNKPG().NCJLKIDMCGP(JJBCLCOGGMF);
		CIKOMNEDFOD.ANMEMMOFLPD(EHFJPHKOADN.Count, (int)PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.GunWeapon));
	}

	protected override void MHEEICBDOEE()
	{
	}
}

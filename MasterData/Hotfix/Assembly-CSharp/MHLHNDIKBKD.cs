using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class MHLHNDIKBKD : MKIHAIJBCMN
{
	[CompilerGenerated]
	private sealed class PBLJCLPAPDJ
	{
		public MHLHNDIKBKD _003C_003E4__this;

		public uint tmpSelectId;

		public MJHJCPICCOD item;

		internal void BICOMKGPMGH(MJHJCPICCOD t)
		{
			_003C_003E4__this.EKPOIBLAHKO = tmpSelectId;
			LGKMAACCKOO pAPJDGEPNMB = LGKMAACCKOO.SupportStandardpart;
			_003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().ABPHCLCEEDL(pAPJDGEPNMB, _003C_003E4__this.EKPOIBLAHKO);
			_003C_003E4__this.CIKOMNEDFOD.IBOGEKPICKM();
			item.OLFBJKKJLAN(KGLHBNLBMMA: false);
			PGCDLFJOLEL.JPCNGMNFEIE(Singleton<CDKEAIBCBLG>.Instance.IADNFDFDJCH(tmpSelectId));
		}

		public PBLJCLPAPDJ()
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

	private ComScreenItemV2SupportChip.OBIJJIOKNNN DDEHHBBKKME = new ComScreenItemV2SupportChip.OBIJJIOKNNN();

	private ComScreenItemV2 DEHEFBAMMLN;

	private uint EKPOIBLAHKO;

	private void HLJGLJDHNLF()
	{
		ComScreenItemV2SupportChip.OBIJJIOKNNN oBIJJIOKNNN = DEHEFBAMMLN.FNOOFEDENDP() as ComScreenItemV2SupportChip.OBIJJIOKNNN;
		DDEHHBBKKME.ADOJKENBDPO = new List<CCACJCMPLPE>(oBIJJIOKNNN.ADOJKENBDPO);
		if (DDEHHBBKKME.ADOJKENBDPO == null)
		{
			DDEHHBBKKME.ADOJKENBDPO = new List<CCACJCMPLPE>();
		}
		EKPOIBLAHKO = 0u;
		List<CCACJCMPLPE> aDOJKENBDPO = DDEHHBBKKME.ADOJKENBDPO;
		if (aDOJKENBDPO.Count > 0 && aDOJKENBDPO.get_Item(0) != null)
		{
			EKPOIBLAHKO = aDOJKENBDPO.get_Item(0).BJHIGAPDGBP;
		}
		CIKOMNEDFOD.CNKLBGJDCPN(aDOJKENBDPO.Count == 0);
		CIKOMNEDFOD.FALEJHDBIMD(aDOJKENBDPO.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(0);
		CIKOMNEDFOD.GFCKKOMNKPG().ABPHCLCEEDL(LGKMAACCKOO.SupportStandardpart, EKPOIBLAHKO);
		CIKOMNEDFOD.ANMEMMOFLPD(aDOJKENBDPO.Count, (int)PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.SupportStandardpart));
	}

	private void FMBDAPKBEON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	protected override void MHEEICBDOEE()
	{
	}

	protected override void CGECMKLPJAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	private void IBKHNIKNMJB(int FBLOLLOFEGM, MJHJCPICCOD OIAPNLFMIFI)
	{
		PBLJCLPAPDJ CS_0024_003C_003E8__locals17 = new PBLJCLPAPDJ();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.item = OIAPNLFMIFI;
		if (DDEHHBBKKME != null && DDEHHBBKKME.ADOJKENBDPO != null && FBLOLLOFEGM >= 0 && FBLOLLOFEGM < DDEHHBBKKME.ADOJKENBDPO.Count)
		{
			CS_0024_003C_003E8__locals17.tmpSelectId = 0u;
			CS_0024_003C_003E8__locals17.tmpSelectId = DDEHHBBKKME.ADOJKENBDPO.get_Item(FBLOLLOFEGM).BJHIGAPDGBP;
			CS_0024_003C_003E8__locals17.item.HIEGOIPGMAI(DDEHHBBKKME.ADOJKENBDPO.get_Item(FBLOLLOFEGM), null, OFHHHEICDGH: true);
			CS_0024_003C_003E8__locals17.item.PPCLPDHBEPJ((MJHJCPICCOD t) =>
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.EKPOIBLAHKO = CS_0024_003C_003E8__locals17.tmpSelectId;
				LGKMAACCKOO pAPJDGEPNMB = LGKMAACCKOO.SupportStandardpart;
				CS_0024_003C_003E8__locals17._003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().ABPHCLCEEDL(pAPJDGEPNMB, CS_0024_003C_003E8__locals17._003C_003E4__this.EKPOIBLAHKO);
				CS_0024_003C_003E8__locals17._003C_003E4__this.CIKOMNEDFOD.IBOGEKPICKM();
				CS_0024_003C_003E8__locals17.item.OLFBJKKJLAN(KGLHBNLBMMA: false);
				PGCDLFJOLEL.JPCNGMNFEIE(Singleton<CDKEAIBCBLG>.Instance.IADNFDFDJCH(CS_0024_003C_003E8__locals17.tmpSelectId));
			});
			CS_0024_003C_003E8__locals17.item.KAEKFEPMOGF(CS_0024_003C_003E8__locals17.tmpSelectId == EKPOIBLAHKO);
			CS_0024_003C_003E8__locals17.item.OLFBJKKJLAN(PGCDLFJOLEL.OOCOIBFDPPE(Singleton<CDKEAIBCBLG>.Instance.IADNFDFDJCH(CS_0024_003C_003E8__locals17.tmpSelectId)) == 1);
		}
	}

	protected override void OHFINPJHGHO()
	{
		DDEHHBBKKME.ADOJKENBDPO = Singleton<CDKEAIBCBLG>.Instance.KAKFPHEGJPC();
		DDEHHBBKKME.GDDOBNLKFIG = null;
		CIKOMNEDFOD.KBGGNFGDKCJ(IBKHNIKNMJB);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.EKPIHELLMDC();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.FMGIOJJCDMH(CIKOMNEDFOD.ADOAMOFNPGJ(), DDEHHBBKKME, KDMCPMIPHJK);
		DEHEFBAMMLN.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		DEHEFBAMMLN.SortId = 250048;
		DEHEFBAMMLN.LGCNDICBEGJ();
		HLJGLJDHNLF();
		Singleton<MessageSystemEx>.Instance.AddListener(29106u, FMBDAPKBEON);
		CIKOMNEDFOD.JFFLKDHPLHK(EGNIPPHJCNK);
	}

	private void KDMCPMIPHJK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	private void EGNIPPHJCNK(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositorySupportBaseChipLockingPanel);
	}

	protected override void CBNHIAGIGNK()
	{
		CIKOMNEDFOD.KBGGNFGDKCJ(null);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(29106u, FMBDAPKBEON);
	}
}

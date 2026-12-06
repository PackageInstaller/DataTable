using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class EEPNJDBFIEK : MKIHAIJBCMN
{
	[CompilerGenerated]
	private sealed class HFJGOJEKDFA
	{
		public EEPNJDBFIEK _003C_003E4__this;

		public uint tmpSelectId;

		public MJHJCPICCOD item;

		public HFJGOJEKDFA()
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

		internal void BICOMKGPMGH(MJHJCPICCOD t)
		{
			_003C_003E4__this.EKPOIBLAHKO = tmpSelectId;
			LGKMAACCKOO pAPJDGEPNMB = LGKMAACCKOO.SupportFoundationpart;
			_003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().ABPHCLCEEDL(pAPJDGEPNMB, _003C_003E4__this.EKPOIBLAHKO);
			_003C_003E4__this.CIKOMNEDFOD.IBOGEKPICKM();
			item.OLFBJKKJLAN(KGLHBNLBMMA: false);
			PGCDLFJOLEL.JPCNGMNFEIE(Singleton<CDKEAIBCBLG>.Instance.KPJOKKJMNHH(tmpSelectId));
		}
	}

	private ComScreenItemV2SupportChip.OBIJJIOKNNN DDEHHBBKKME = new ComScreenItemV2SupportChip.OBIJJIOKNNN();

	private ComScreenItemV2 DEHEFBAMMLN;

	private uint EKPOIBLAHKO;

	private void FMBDAPKBEON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CIKOMNEDFOD.IBOGEKPICKM();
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
		Singleton<MessageSystemEx>.Instance.RemoveListener(29107u, FMBDAPKBEON);
	}

	protected override void OHFINPJHGHO()
	{
		DDEHHBBKKME.GDDOBNLKFIG = Singleton<CDKEAIBCBLG>.Instance.PJLKEKFBLOK();
		DDEHHBBKKME.ADOJKENBDPO = null;
		CIKOMNEDFOD.KBGGNFGDKCJ(IBKHNIKNMJB);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.EKPIHELLMDC();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.FMGIOJJCDMH(CIKOMNEDFOD.ADOAMOFNPGJ(), DDEHHBBKKME, KDMCPMIPHJK);
		DEHEFBAMMLN.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		DEHEFBAMMLN.SortId = 250048;
		DEHEFBAMMLN.LGCNDICBEGJ();
		HLJGLJDHNLF();
		Singleton<MessageSystemEx>.Instance.AddListener(29107u, FMBDAPKBEON);
		CIKOMNEDFOD.JFFLKDHPLHK(EGNIPPHJCNK);
	}

	private void KDMCPMIPHJK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCC*/;
	}

	private void EGNIPPHJCNK(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositorySupportCoreChipLockingPanel);
	}

	protected override void CGECMKLPJAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCC*/;
	}

	private void HLJGLJDHNLF()
	{
		ComScreenItemV2SupportChip.OBIJJIOKNNN oBIJJIOKNNN = DEHEFBAMMLN.FNOOFEDENDP() as ComScreenItemV2SupportChip.OBIJJIOKNNN;
		DDEHHBBKKME.GDDOBNLKFIG = new List<GFPDJEOLCMC>(oBIJJIOKNNN.GDDOBNLKFIG);
		if (DDEHHBBKKME.GDDOBNLKFIG == null)
		{
			DDEHHBBKKME.GDDOBNLKFIG = new List<GFPDJEOLCMC>();
		}
		EKPOIBLAHKO = 0u;
		List<GFPDJEOLCMC> gDDOBNLKFIG = DDEHHBBKKME.GDDOBNLKFIG;
		if (gDDOBNLKFIG.Count > 0 && gDDOBNLKFIG.get_Item(0) != null)
		{
			EKPOIBLAHKO = gDDOBNLKFIG.get_Item(0).BJHIGAPDGBP;
		}
		CIKOMNEDFOD.CNKLBGJDCPN(gDDOBNLKFIG.Count == 0);
		CIKOMNEDFOD.FALEJHDBIMD(gDDOBNLKFIG.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(0);
		CIKOMNEDFOD.GFCKKOMNKPG().ABPHCLCEEDL(LGKMAACCKOO.SupportFoundationpart, EKPOIBLAHKO);
		CIKOMNEDFOD.ANMEMMOFLPD(gDDOBNLKFIG.Count, (int)PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.SupportFoundationpart));
	}

	private void IBKHNIKNMJB(int FBLOLLOFEGM, MJHJCPICCOD OIAPNLFMIFI)
	{
		HFJGOJEKDFA CS_0024_003C_003E8__locals17 = new HFJGOJEKDFA();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.item = OIAPNLFMIFI;
		if (DDEHHBBKKME != null && DDEHHBBKKME.GDDOBNLKFIG != null && FBLOLLOFEGM >= 0 && FBLOLLOFEGM < DDEHHBBKKME.GDDOBNLKFIG.Count)
		{
			CS_0024_003C_003E8__locals17.tmpSelectId = 0u;
			CS_0024_003C_003E8__locals17.tmpSelectId = DDEHHBBKKME.GDDOBNLKFIG.get_Item(FBLOLLOFEGM).BJHIGAPDGBP;
			CS_0024_003C_003E8__locals17.item.CCHABJBDALL(DDEHHBBKKME.GDDOBNLKFIG.get_Item(FBLOLLOFEGM), null, OFHHHEICDGH: true);
			CS_0024_003C_003E8__locals17.item.PPCLPDHBEPJ((MJHJCPICCOD t) =>
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.EKPOIBLAHKO = CS_0024_003C_003E8__locals17.tmpSelectId;
				LGKMAACCKOO pAPJDGEPNMB = LGKMAACCKOO.SupportFoundationpart;
				CS_0024_003C_003E8__locals17._003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().ABPHCLCEEDL(pAPJDGEPNMB, CS_0024_003C_003E8__locals17._003C_003E4__this.EKPOIBLAHKO);
				CS_0024_003C_003E8__locals17._003C_003E4__this.CIKOMNEDFOD.IBOGEKPICKM();
				CS_0024_003C_003E8__locals17.item.OLFBJKKJLAN(KGLHBNLBMMA: false);
				PGCDLFJOLEL.JPCNGMNFEIE(Singleton<CDKEAIBCBLG>.Instance.KPJOKKJMNHH(CS_0024_003C_003E8__locals17.tmpSelectId));
			});
			CS_0024_003C_003E8__locals17.item.KAEKFEPMOGF(CS_0024_003C_003E8__locals17.tmpSelectId == EKPOIBLAHKO);
			CS_0024_003C_003E8__locals17.item.OLFBJKKJLAN(PGCDLFJOLEL.OOCOIBFDPPE(Singleton<CDKEAIBCBLG>.Instance.KPJOKKJMNHH(CS_0024_003C_003E8__locals17.tmpSelectId)) == 1);
		}
	}

	protected override void MHEEICBDOEE()
	{
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class FAIKGLNHLCP : MKIHAIJBCMN
{
	[CompilerGenerated]
	private sealed class PJEGMADFDAJ
	{
		public FAIKGLNHLCP _003C_003E4__this;

		public FKLGDKPLALF data;

		public PJEGMADFDAJ()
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
			_003C_003E4__this.EKPOIBLAHKO = data.EJNJEKKMDMC;
			data.FBFCHIFCLBO();
			_003C_003E4__this.CIKOMNEDFOD.IBOGEKPICKM();
			_003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().IGBEAEPJCKL(data.EJNJEKKMDMC);
		}
	}

	private ComScreenItemV2RemouldPluginBase DEHEFBAMMLN;

	private List<FKLGDKPLALF> MOLLBAIAKEA = new List<FKLGDKPLALF>();

	private ulong EKPOIBLAHKO;

	private void KDMCPMIPHJK()
	{
		MOLLBAIAKEA.Clear();
		List<FKLGDKPLALF> list = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		for (int i = 0; i < list.Count; i++)
		{
			MOLLBAIAKEA.Add(list.get_Item(i));
		}
		if (MOLLBAIAKEA.Count > 0)
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: false);
			EKPOIBLAHKO = MOLLBAIAKEA.get_Item(0).EJNJEKKMDMC;
		}
		else
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: true);
			EKPOIBLAHKO = 0uL;
		}
		CIKOMNEDFOD.FALEJHDBIMD(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(0);
		CIKOMNEDFOD.GFCKKOMNKPG().IGBEAEPJCKL(EKPOIBLAHKO);
		CIKOMNEDFOD.ANMEMMOFLPD(MOLLBAIAKEA.Count, (int)PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.RemouldingPattern));
	}

	protected override void OHFINPJHGHO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29023u, FMBDAPKBEON);
		CIKOMNEDFOD.JFFLKDHPLHK(EGNIPPHJCNK);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.KBGGNFGDKCJ(IBKHNIKNMJB);
		MOLLBAIAKEA = Singleton<LIKELBFEHGG>.Instance.JFBEMOLGKOO();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.JJEPDEHBGLI(CIKOMNEDFOD.ADOAMOFNPGJ(), MOLLBAIAKEA, KDMCPMIPHJK);
		DEHEFBAMMLN.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		DEHEFBAMMLN.SortId = 250048;
		DEHEFBAMMLN.LGCNDICBEGJ();
		Singleton<LIKELBFEHGG>.Instance.PDMEIDBDDDD(0uL);
		OLFNBCDFKEK();
		HLJGLJDHNLF();
	}

	private void HLJGLJDHNLF()
	{
		MOLLBAIAKEA.Clear();
		List<FKLGDKPLALF> list = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		for (int i = 0; i < list.Count; i++)
		{
			MOLLBAIAKEA.Add(list.get_Item(i));
		}
		int jFDBEBMJNEE = 0;
		if (MOLLBAIAKEA.Count > 0)
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: false);
			ulong num = Singleton<LIKELBFEHGG>.Instance.KNBMJNINAED();
			EKPOIBLAHKO = MOLLBAIAKEA.get_Item(0).EJNJEKKMDMC;
			if (num != 0L)
			{
				for (int j = 0; j < MOLLBAIAKEA.Count; j++)
				{
					if (MOLLBAIAKEA.get_Item(j).EJNJEKKMDMC == num)
					{
						EKPOIBLAHKO = num;
						jFDBEBMJNEE = j;
						break;
					}
				}
			}
		}
		else
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: true);
			EKPOIBLAHKO = 0uL;
		}
		CIKOMNEDFOD.FALEJHDBIMD(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(jFDBEBMJNEE);
		CIKOMNEDFOD.GFCKKOMNKPG().IGBEAEPJCKL(EKPOIBLAHKO);
		CIKOMNEDFOD.ANMEMMOFLPD(MOLLBAIAKEA.Count, (int)PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.RemouldingPattern));
	}

	private void FMBDAPKBEON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	private void EGNIPPHJCNK(GameObject ILBHDFODPJI)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.StorageRemouldingPattern))
		{
			Singleton<LIKELBFEHGG>.Instance.NINBJDBCCKI();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryRemouldChipLockingPanel);
		}
		else
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(17009L);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
			}
		}
		OLFNBCDFKEK();
	}

	private void OLFNBCDFKEK()
	{
		bool flag = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100018) == 1;
		CIKOMNEDFOD.LKBIGOJMJJH(flag && Singleton<LIKELBFEHGG>.Instance.LCBEODAECNI());
	}

	protected override void CGECMKLPJAO()
	{
		HLJGLJDHNLF();
	}

	protected override void CBNHIAGIGNK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29023u, FMBDAPKBEON);
		CIKOMNEDFOD.EKPIHELLMDC();
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
		Singleton<LIKELBFEHGG>.Instance.PDMEIDBDDDD(0uL);
		CIKOMNEDFOD.LKBIGOJMJJH(ECACABAAFDJ: false);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, MJHJCPICCOD OIAPNLFMIFI)
	{
		PJEGMADFDAJ CS_0024_003C_003E8__locals14 = new PJEGMADFDAJ();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.data = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		if (OIAPNLFMIFI != null)
		{
			OIAPNLFMIFI.ANNIBBKJHLA(CS_0024_003C_003E8__locals14.data.EJNJEKKMDMC, CS_0024_003C_003E8__locals14.data.EEIHHPDOLBF, CS_0024_003C_003E8__locals14.data.NLCEOGLCJCH, CS_0024_003C_003E8__locals14.data.AAFADPIBLFO, CS_0024_003C_003E8__locals14.data.CJDBGAAANPA, null, IEIJKAKKJDO: true, EOIFINEGPDO: true);
			OIAPNLFMIFI.KAEKFEPMOGF(EKPOIBLAHKO == CS_0024_003C_003E8__locals14.data.EJNJEKKMDMC);
			OIAPNLFMIFI.PPCLPDHBEPJ((MJHJCPICCOD t) =>
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.EKPOIBLAHKO = CS_0024_003C_003E8__locals14.data.EJNJEKKMDMC;
				CS_0024_003C_003E8__locals14.data.FBFCHIFCLBO();
				CS_0024_003C_003E8__locals14._003C_003E4__this.CIKOMNEDFOD.IBOGEKPICKM();
				CS_0024_003C_003E8__locals14._003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().IGBEAEPJCKL(CS_0024_003C_003E8__locals14.data.EJNJEKKMDMC);
			});
		}
	}

	protected override void MHEEICBDOEE()
	{
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class HPKKNNMLJDB : BGGABENBCNN
{
	[CompilerGenerated]
	private sealed class CLDHBOFIMMC
	{
		public HPKKNNMLJDB _003C_003E4__this;

		public FKLGDKPLALF data;

		public CLDHBOFIMMC()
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
			_003C_003E4__this.CFHIPHDPNFF(data);
		}
	}

	[CompilerGenerated]
	private sealed class BKMEBIPEGLJ
	{
		public int ret;

		public HPKKNNMLJDB _003C_003E4__this;

		public BKMEBIPEGLJ()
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

		internal void GEPLFMKEGAG()
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
				{
					_003C_003E4__this.FENDNNEPMOB.Clear();
					_003C_003E4__this.KDLOMBJIKBG();
					_003C_003E4__this.HLJGLJDHNLF();
				}));
			}
		}

		internal void ODFFPNBJCGD()
		{
			_003C_003E4__this.FENDNNEPMOB.Clear();
			_003C_003E4__this.KDLOMBJIKBG();
			_003C_003E4__this.HLJGLJDHNLF();
		}
	}

	private ComScreenItemV2RemouldPluginBase DEHEFBAMMLN;

	private List<FKLGDKPLALF> MOLLBAIAKEA = new List<FKLGDKPLALF>();

	private ulong EKPOIBLAHKO;

	private HashSet<ulong> FENDNNEPMOB = new HashSet<ulong>();

	private Dictionary<uint, uint> EOHHFANOCMP = new Dictionary<uint, uint>();

	private void CFHIPHDPNFF(FKLGDKPLALF DMLAAAJAFLL)
	{
		EKPOIBLAHKO = DMLAAAJAFLL.EJNJEKKMDMC;
		DMLAAAJAFLL.FBFCHIFCLBO();
		CIKOMNEDFOD.GFCKKOMNKPG().IGBEAEPJCKL(DMLAAAJAFLL.EJNJEKKMDMC, NCLIFGJMABN.HMPIAHGAOHN());
		if (!DMLAAAJAFLL.CJDBGAAANPA)
		{
			if (FENDNNEPMOB.Contains(EKPOIBLAHKO))
			{
				FENDNNEPMOB.Remove(EKPOIBLAHKO);
			}
			else if (FENDNNEPMOB.Count >= CIKOMNEDFOD.DKGOJOBGHMO())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1106));
			}
			else
			{
				FENDNNEPMOB.Add(EKPOIBLAHKO);
			}
			GMKMMHEHNEO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(398057));
		}
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	protected override void OHFINPJHGHO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29023u, FMBDAPKBEON);
		CIKOMNEDFOD.CCHIOKEJGCF();
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.KBGGNFGDKCJ(IBKHNIKNMJB);
		KDLOMBJIKBG();
		DEHEFBAMMLN = CIKOMNEDFOD.KBMPLFLNJAG<ComScreenItemV2RemouldPluginDecompose>(MOLLBAIAKEA, HLJGLJDHNLF, null, EMOIPPNLMFM: true);
		DEHEFBAMMLN.mBtn_TypeScreen.EJIOKCJNFOL(JMIBAFKJDJF: true);
		DEHEFBAMMLN.IsDown = false;
		DEHEFBAMMLN.ELJBEGGFCNM(MOLLBAIAKEA);
		DEHEFBAMMLN.LGCNDICBEGJ();
		HLJGLJDHNLF();
	}

	private void HLJGLJDHNLF()
	{
		MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		EKPOIBLAHKO = 0uL;
		CIKOMNEDFOD.CNKLBGJDCPN(MOLLBAIAKEA.Count <= 0);
		FENDNNEPMOB.Clear();
		GMKMMHEHNEO();
		CIKOMNEDFOD.FALEJHDBIMD(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(0);
		CIKOMNEDFOD.GFCKKOMNKPG().IGBEAEPJCKL(EKPOIBLAHKO, NCLIFGJMABN.HMPIAHGAOHN());
		CIKOMNEDFOD.ANMEMMOFLPD(MOLLBAIAKEA.Count, (int)LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(99L).GPOMDCDLLJJ);
	}

	private void FMBDAPKBEON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ulong item = (ulong)IHIJNGMLPPK.NGKDJOAJPGD;
		if (FENDNNEPMOB.Contains(item))
		{
			FENDNNEPMOB.Remove(item);
			GMKMMHEHNEO();
		}
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, MJHJCPICCOD OIAPNLFMIFI)
	{
		CLDHBOFIMMC CS_0024_003C_003E8__locals11 = new CLDHBOFIMMC();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.data = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		if (OIAPNLFMIFI != null)
		{
			OIAPNLFMIFI.ANNIBBKJHLA(CS_0024_003C_003E8__locals11.data.EJNJEKKMDMC, CS_0024_003C_003E8__locals11.data.EEIHHPDOLBF, CS_0024_003C_003E8__locals11.data.NLCEOGLCJCH, CS_0024_003C_003E8__locals11.data.AAFADPIBLFO, CS_0024_003C_003E8__locals11.data.CJDBGAAANPA, null, IEIJKAKKJDO: true, EOIFINEGPDO: true);
			OIAPNLFMIFI.KAEKFEPMOGF(EKPOIBLAHKO == CS_0024_003C_003E8__locals11.data.EJNJEKKMDMC);
			OIAPNLFMIFI.NKKEJDKGIKJ(FENDNNEPMOB.Contains(CS_0024_003C_003E8__locals11.data.EJNJEKKMDMC));
			OIAPNLFMIFI.PPCLPDHBEPJ((MJHJCPICCOD t) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals11.data);
			});
		}
	}

	private void OPFAIELGIBF(int FBALCCPOKGO)
	{
		BKMEBIPEGLJ CS_0024_003C_003E8__locals6 = new BKMEBIPEGLJ();
		CS_0024_003C_003E8__locals6.ret = FBALCCPOKGO;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryDecomposingDialog, (Action)(() =>
		{
			if (CS_0024_003C_003E8__locals6.ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.FENDNNEPMOB.Clear();
					CS_0024_003C_003E8__locals6._003C_003E4__this.KDLOMBJIKBG();
					CS_0024_003C_003E8__locals6._003C_003E4__this.HLJGLJDHNLF();
				}));
			}
		}));
	}

	public override void GKNNKFOHCAP()
	{
		List<ulong> ePJINMCEHJF = new List<ulong>(FENDNNEPMOB);
		Singleton<LIKELBFEHGG>.Instance.OGDCLHLGNBG(ePJINMCEHJF, OPFAIELGIBF);
	}

	public override void IAECACHJLLL()
	{
		ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG sortId = (ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG)DEHEFBAMMLN.SortId;
		int num = 5;
		switch (sortId)
		{
		case ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG.Rank3:
			num = 3;
			break;
		case ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG.Rank4:
			num = 4;
			break;
		}
		for (int i = 0; i < MOLLBAIAKEA.Count; i++)
		{
			if (FENDNNEPMOB.Count >= CIKOMNEDFOD.DKGOJOBGHMO())
			{
				break;
			}
			if (!MOLLBAIAKEA.get_Item(i).CJDBGAAANPA && MOLLBAIAKEA.get_Item(i).IILPPJKCLIO <= num && !FENDNNEPMOB.Contains(MOLLBAIAKEA.get_Item(i).EJNJEKKMDMC))
			{
				FENDNNEPMOB.Add(MOLLBAIAKEA.get_Item(i).EJNJEKKMDMC);
			}
		}
		if (FENDNNEPMOB.Count != 0)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220077));
			GMKMMHEHNEO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1094));
		}
		GMKMMHEHNEO();
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	protected override void MHEEICBDOEE()
	{
	}

	public override void IJMKHKEKHMP()
	{
		EKPOIBLAHKO = 0uL;
		CIKOMNEDFOD.GFCKKOMNKPG().IGBEAEPJCKL(EKPOIBLAHKO, NCLIFGJMABN.HMPIAHGAOHN());
		FENDNNEPMOB.Clear();
		GMKMMHEHNEO();
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	private void GMKMMHEHNEO()
	{
		EOHHFANOCMP.Clear();
		foreach (ulong item in FENDNNEPMOB)
		{
			FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(item);
			string[] array = LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(fKLGDKPLALF.EEIHHPDOLBF).KELCKCNKEKC.Split(':');
			if (array.Length == 2)
			{
				uint.TryParse(array[0], out var result);
				uint.TryParse(array[1], out var result2);
				EOHHFANOCMP.TryGetValue(result, out var value);
				EOHHFANOCMP.set_Item(result, value + result2);
			}
		}
		CIKOMNEDFOD.IPJPAEIELIM(FENDNNEPMOB.Count, EOHHFANOCMP);
	}

	protected override void CBNHIAGIGNK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29023u, FMBDAPKBEON);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		CIKOMNEDFOD.KBGGNFGDKCJ(null);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
	}

	private void KDLOMBJIKBG()
	{
		MOLLBAIAKEA.Clear();
		List<FKLGDKPLALF> list = Singleton<LIKELBFEHGG>.Instance.JFBEMOLGKOO();
		list.Sort((FKLGDKPLALF l, FKLGDKPLALF r) => -l.IILPPJKCLIO.CompareTo(r.IILPPJKCLIO));
		for (int num = list.Count - 1; num >= 0; num--)
		{
			FKLGDKPLALF fKLGDKPLALF = list.get_Item(num);
			if (fKLGDKPLALF != null && fKLGDKPLALF.AAFADPIBLFO == 0 && !FKLGDKPLALF.LEHBEBCMBCK(fKLGDKPLALF.EJNJEKKMDMC))
			{
				MOLLBAIAKEA.Add(list.get_Item(num));
			}
		}
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.ELJBEGGFCNM(MOLLBAIAKEA);
			DEHEFBAMMLN.LGCNDICBEGJ();
			MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		}
	}
}

using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class PGFEENBHCCP
{
	private class CNNKNAMLJMM
	{
		public GJELGMKCGAJ OJBADDCFKGM;

		public KANCDGPDJMG EGMIIDGMKND;

		public int FGEAMGGKPMF;

		public CNNKNAMLJMM()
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

	private PEBNCONNAOL HANKOBNJAOG;

	private Dictionary<uint, BIPLOOFGEMF> AAJCKOBIOJE = new Dictionary<uint, BIPLOOFGEMF>();

	private Dictionary<PNDKIMMLKGH, IGDGJNOHABC> OAEJEMNDDKF = new Dictionary<PNDKIMMLKGH, IGDGJNOHABC>();

	private List<PNDKIMMLKGH> EFAMDFGEIGI = new List<PNDKIMMLKGH>();

	private readonly Dictionary<FNMJHICJPND, GJELGMKCGAJ> NMABNJANNKN = new Dictionary<FNMJHICJPND, GJELGMKCGAJ>();

	private readonly Dictionary<uint, CNNKNAMLJMM> FGAMGAPDDHH = new Dictionary<uint, CNNKNAMLJMM>();

	private ScrollListChild EFKGGADIBKG;

	private readonly Dictionary<uint, AKBNMNBOIOB> FJHBHFKIAGI = new Dictionary<uint, AKBNMNBOIOB>();

	private readonly List<AKBNMNBOIOB> ALMAIEOBFPD = new List<AKBNMNBOIOB>();

	public void FCGEFLHFKGN(BCBCGBMKDHJ HJAHJPAFDDF, uint MFMILBNKCPM, Action NBMEINEPCOJ)
	{
		if (HJAHJPAFDDF != null)
		{
			HANKOBNJAOG.FCGEFLHFKGN(HJAHJPAFDDF.DIGBPALPCIE(), MFMILBNKCPM, NBMEINEPCOJ);
		}
	}

	public GameObject MOHABAKIBLG(BCBCGBMKDHJ HJAHJPAFDDF)
	{
		if (AAJCKOBIOJE.TryGetValue(HJAHJPAFDDF.LAAEEFGDILH, out var value))
		{
			return value.ICNMHJIFCEF();
		}
		return null;
	}

	public void EIHCNKILOPO(BCBCGBMKDHJ LDILMFCJKFP)
	{
		if (LDILMFCJKFP != null)
		{
			HANKOBNJAOG.IEPLOEMOPCB();
		}
	}

	private void MNMFHBAJAGJ(BCBCGBMKDHJ HJAHJPAFDDF, NJJIFINPNME ENJDHOKAKCC)
	{
		EFAMDFGEIGI.Clear();
		ENJDHOKAKCC.PBHFMDPNICM<OPMNBKMCBHA>().DBOABIIKNMH(EFAMDFGEIGI);
		for (int num = EFAMDFGEIGI.Count - 1; num >= 0; num--)
		{
			PNDKIMMLKGH key = EFAMDFGEIGI.get_Item(num);
			if (!OAEJEMNDDKF.TryGetValue(key, out var value) || !value.CANKHMGGNKG(ENJDHOKAKCC))
			{
				EFAMDFGEIGI.RemoveAt(num);
			}
		}
		if (EFAMDFGEIGI.Count == 0)
		{
			GBCHPHCJGMO(HJAHJPAFDDF);
			return;
		}
		if (!AAJCKOBIOJE.TryGetValue(HJAHJPAFDDF.LAAEEFGDILH, out var value2))
		{
			value2 = HANKOBNJAOG.ELLCBNFMONA();
			AAJCKOBIOJE.Add(HJAHJPAFDDF.LAAEEFGDILH, value2);
			value2.ACLEPJGIBNK(HJAHJPAFDDF.LAAEEFGDILH, LAFMIEFFCIA);
		}
		value2.PGKKDBIALGB(EFAMDFGEIGI);
		value2.JMIDHKHGANO(HJAHJPAFDDF.DIGBPALPCIE());
		value2.AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public void NBCFAMHFJIK()
	{
		foreach (KeyValuePair<uint, BIPLOOFGEMF> item in AAJCKOBIOJE)
		{
			HANKOBNJAOG.DADPNDOGNNI(item.Value);
		}
		AAJCKOBIOJE.Clear();
	}

	public void CFHDKBNDPEP()
	{
		foreach (AKBNMNBOIOB value in FJHBHFKIAGI.Values)
		{
			IHMNHIDBIDH(value);
		}
		FJHBHFKIAGI.Clear();
	}

	public void LPGHBBNLIFA(Transform AOIBBGHNIJK, ScrollListChild OMHCCCKNAGK)
	{
		HANKOBNJAOG = new PEBNCONNAOL(AOIBBGHNIJK);
		EFKGGADIBKG = OMHCCCKNAGK;
		KKJOEDLIBNM();
		KCOHKMGCAML();
	}

	public void OJNGNKCEHDG(uint LCOENBNFJBE)
	{
		if (FJHBHFKIAGI.TryGetValue(LCOENBNFJBE, out var value) && value != null)
		{
			IHMNHIDBIDH(value);
			FJHBHFKIAGI.Remove(LCOENBNFJBE);
		}
	}

	private void KKJOEDLIBNM()
	{
		NMABNJANNKN.Add(FNMJHICJPND.Transport, new JOJFDOMIDPP());
		NMABNJANNKN.Add(FNMJHICJPND.RangeSiege, new HELENDDPEIB());
	}

	public void HKJFKIMDFAN(BCBCGBMKDHJ HJAHJPAFDDF, uint MFMILBNKCPM, Action NBMEINEPCOJ)
	{
		if (HJAHJPAFDDF != null)
		{
			HANKOBNJAOG.HKJFKIMDFAN(HJAHJPAFDDF.DIGBPALPCIE(), MFMILBNKCPM, NBMEINEPCOJ);
		}
	}

	public void CBAFEACHABK(KANCDGPDJMG EENGCDJOFIM)
	{
		if (EENGCDJOFIM == null)
		{
			return;
		}
		uint key = EENGCDJOFIM.MAPBNAFHLBB;
		if (FGAMGAPDDHH.TryGetValue(key, out var value))
		{
			value.FGEAMGGKPMF--;
			if (value.FGEAMGGKPMF <= 0)
			{
				value.OJBADDCFKGM.GEGFABIJJBP(this, value.EGMIIDGMKND);
				FGAMGAPDDHH.Remove(key);
			}
		}
	}

	private void IHMNHIDBIDH(AKBNMNBOIOB OIAPNLFMIFI)
	{
		OIAPNLFMIFI.AGHHMENBCAK(IDJOLHPECMD: false);
		if (!ALMAIEOBFPD.Contains(OIAPNLFMIFI))
		{
			ALMAIEOBFPD.Add(OIAPNLFMIFI);
		}
	}

	public void MIBOEHGFMNO(BCBCGBMKDHJ HJAHJPAFDDF)
	{
		if (!HJAHJPAFDDF.DFBFJCBHAJE.OGKNKBKNBDH)
		{
			NJJIFINPNME nJJIFINPNME = HJAHJPAFDDF.DFBFJCBHAJE.AEDEGIPMMPG;
			if (nJJIFINPNME.MDCLOOEMMDH == null)
			{
				MNMFHBAJAGJ(HJAHJPAFDDF, nJJIFINPNME);
			}
		}
	}

	public void GBCHPHCJGMO(BCBCGBMKDHJ HJAHJPAFDDF)
	{
		if (AAJCKOBIOJE.TryGetValue(HJAHJPAFDDF.LAAEEFGDILH, out var value))
		{
			HANKOBNJAOG.DADPNDOGNNI(value);
			AAJCKOBIOJE.Remove(HJAHJPAFDDF.LAAEEFGDILH);
		}
	}

	private void BJDCPLJLCNP(IGDGJNOHABC LPBELFMCEEJ)
	{
		if (OAEJEMNDDKF.ContainsKey(LPBELFMCEEJ.GFPMIPKCCDN))
		{
			LoggerHelper.Error($"[GuildWar]重复注册交互逻辑：{LPBELFMCEEJ.GFPMIPKCCDN}");
		}
		else
		{
			OAEJEMNDDKF.Add(LPBELFMCEEJ.GFPMIPKCCDN, LPBELFMCEEJ);
		}
	}

	public void FPEBFMPDEGP(KANCDGPDJMG EENGCDJOFIM)
	{
		if (EENGCDJOFIM != null)
		{
			uint key = EENGCDJOFIM.MAPBNAFHLBB;
			GJELGMKCGAJ value2;
			if (FGAMGAPDDHH.TryGetValue(key, out var value))
			{
				value.FGEAMGGKPMF++;
			}
			else if (NMABNJANNKN.TryGetValue((FNMJHICJPND)EENGCDJOFIM.MDBGKGEPCJF, out value2))
			{
				value = new CNNKNAMLJMM
				{
					OJBADDCFKGM = value2,
					EGMIIDGMKND = EENGCDJOFIM,
					FGEAMGGKPMF = 1
				};
				FGAMGAPDDHH.Add(key, value);
				value2.CPGLFFCKFCI(this, EENGCDJOFIM);
			}
		}
	}

	private void LAFMIEFFCIA(uint ENCPFIOCOPG, PNDKIMMLKGH OCKGJEECIDH)
	{
		MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(ENCPFIOCOPG);
		IGDGJNOHABC value;
		if (mIJGPIOECCC == null)
		{
			LoggerHelper.Error($"[GuildWar]不存在的玩家队伍({ENCPFIOCOPG})，无法进行地块交互");
		}
		else if (!mIJGPIOECCC.AEDEGIPMMPG.PBHFMDPNICM<OPMNBKMCBHA>().FHDDGKIGIJL(OCKGJEECIDH))
		{
			LoggerHelper.Error($"[GuildWar]玩家队伍({ENCPFIOCOPG})所在的地块({mIJGPIOECCC.AEDEGIPMMPG.OMLLHNECHED})不存在对应的交互类型({OCKGJEECIDH})，无法交互");
		}
		else if (OAEJEMNDDKF.TryGetValue(OCKGJEECIDH, out value))
		{
			value.EJJKBMDMLEO(ENCPFIOCOPG, mIJGPIOECCC.AEDEGIPMMPG);
		}
		else
		{
			LoggerHelper.Error($"[GuildWar]没有注册交互类型为{OCKGJEECIDH}相关的交互逻辑");
		}
	}

	public void OLJFCBBLBIP(BCBCGBMKDHJ HJAHJPAFDDF, Action NBMEINEPCOJ)
	{
		if (HJAHJPAFDDF != null)
		{
			HANKOBNJAOG.AEMPMJCEMBL(HJAHJPAFDDF.DIGBPALPCIE(), NBMEINEPCOJ);
		}
	}

	public void JHILCBDHIOP(BCBCGBMKDHJ HJAHJPAFDDF, uint MFMILBNKCPM, Action NBMEINEPCOJ)
	{
		if (HJAHJPAFDDF != null)
		{
			HANKOBNJAOG.JHILCBDHIOP(HJAHJPAFDDF.DIGBPALPCIE(), MFMILBNKCPM, NBMEINEPCOJ);
		}
	}

	public void GIMFCJPKPLI(uint LCOENBNFJBE, Vector3 OPADFCOKLIM, float KKLLNAOJDIL, int NDMNMGOMDAJ)
	{
		if (EFKGGADIBKG == null)
		{
			return;
		}
		if (!FJHBHFKIAGI.TryGetValue(LCOENBNFJBE, out var value) || value == null)
		{
			value = BOJEAJFKKFD();
			if (value == null)
			{
				return;
			}
			FJHBHFKIAGI.set_Item(LCOENBNFJBE, value);
		}
		value.CEIJEHKHIGG(NDMNMGOMDAJ);
		value.IKFEKJOELCN(OPADFCOKLIM);
		value.FHOHKHLGAMM(KKLLNAOJDIL * (float)LKPKEOCIFAI.KBFJJEPNPOD.OOLODIOKKKN);
		value.AGHHMENBCAK(IDJOLHPECMD: true);
	}

	private void DJPMCLICPPN()
	{
		for (int i = 0; i < ALMAIEOBFPD.Count; i++)
		{
			ALMAIEOBFPD.get_Item(i).MHEEICBDOEE();
		}
		ALMAIEOBFPD.Clear();
		EFKGGADIBKG?.PNIJEOPHBEE();
	}

	public void GCOIBHGFMOC()
	{
		KDKINDEMPMB();
		JPDKFDBPCIK();
		DJPMCLICPPN();
		NMABNJANNKN.Clear();
		EFKGGADIBKG = null;
		NBCFAMHFJIK();
		HANKOBNJAOG.MHEEICBDOEE();
	}

	public void KDKINDEMPMB()
	{
		foreach (CNNKNAMLJMM value in FGAMGAPDDHH.Values)
		{
			value.OJBADDCFKGM.GEGFABIJJBP(this, value.EGMIIDGMKND);
		}
		FGAMGAPDDHH.Clear();
	}

	private void JPDKFDBPCIK()
	{
		CFHDKBNDPEP();
	}

	private AKBNMNBOIOB BOJEAJFKKFD()
	{
		int count = ALMAIEOBFPD.Count;
		if (count > 0)
		{
			AKBNMNBOIOB result = ALMAIEOBFPD.get_Item(count - 1);
			ALMAIEOBFPD.RemoveAt(count - 1);
			return result;
		}
		Transform transform = EFKGGADIBKG.JBJILGPFMHJ();
		if (transform == null)
		{
			return null;
		}
		return new AKBNMNBOIOB(transform);
	}

	private void KCOHKMGCAML()
	{
		BJDCPLJLCNP(new LKKEKGIEFMD(PNDKIMMLKGH.Collect));
		BJDCPLJLCNP(new LKKEKGIEFMD(PNDKIMMLKGH.Exploration));
		BJDCPLJLCNP(new LKKEKGIEFMD(PNDKIMMLKGH.Mapping));
		BJDCPLJLCNP(new GNMDKGCICML());
		BJDCPLJLCNP(new NLJLHLLHHNI());
		BJDCPLJLCNP(new ANEBHAJMJED());
	}
}

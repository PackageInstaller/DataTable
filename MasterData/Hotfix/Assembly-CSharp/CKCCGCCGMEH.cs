using System;
using System.Runtime.CompilerServices;
using LogEngine;

public class CKCCGCCGMEH : NNMDFGDHBIO, MIJDIDLBAPH
{
	private struct OKDECMPBAEA
	{
		public long FGCAFGGKPAI;

		public long ADFJIOPPCGK;
	}

	private struct EEIMOECEMKF
	{
		public long LONGHMDCFFI;

		public long DPJKAALOJDB;

		public bool KHDOHAOPMGH;
	}

	private int PFHGFFJHMAN = 5000;

	private int KDPLOEEHLDJ = 15000;

	private int OMGEHJLGFBI = 10;

	private int FJFEKLDNCOM = 7;

	private int KBEHCKGHNCL = 200;

	private int HNKIDAFOBBG = 100;

	private int GFFGDPJJMBC = 500;

	private int PBPKPEFMOFP = 10;

	private int NLKJNGHOKAK = 100;

	private int JHDELFKBFCA = 1000;

	private OKDECMPBAEA[] IALANOJCDHN;

	private int JIOBNKMOABI;

	private int EBODLJBCIKE;

	private long[] IOGEOJJADEG;

	private long[] KCGNGLONCMN;

	private const int MMLHJPPOBKP = 15;

	private const int HNFILEOAFGD = 0;

	private const int JFDJBHAKMPK = 20;

	private const int PFLFDLFHOHK = 200;

	private const int ANNAPLCCKDL = 50;

	private const int BJKEBJKNPJE = 900;

	private const int BBPFFOBEPNH = 4;

	private EEIMOECEMKF[] HNKHHBIOIKM;

	private int KNDNHMKHOJK;

	private long[] OMLEGOJJEPE;

	private int ALKHAHOEBEJ;

	private int PCHAFJKFJNO;

	private long[] MKEHKMKLNJN;

	private long DFIPNJFFCGO;

	private long HIAELJGDICD;

	private long FNCEJJAOIDM;

	private long AEEAGLDKIEL;

	private bool OJNLLIDKJNH;

	private long EDJBNNLHDMO;

	private long EBOOGLPDBLD;

	private bool COKLECNMGAH;

	private string KCMECEOEHFM;

	private bool ONOFAMNIJHJ;

	private int JAPNJMAOPNH;

	private bool HKBPJABMNCB;

	private long INJKCJBFHFJ;

	private const int HBIDFHNHHCO = 10000;

	private uint PNDLHOPEPDH;

	[CompilerGenerated]
	private long MKANEOFMAHO__BackingField;

	[CompilerGenerated]
	private long PLABMBEIKAC__BackingField;

	public bool CJMIODAMPAK => OJNLLIDKJNH;

	public long KJKFNJHDNDL
	{
		[CompilerGenerated]
		get
		{
			return MKANEOFMAHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKANEOFMAHO__BackingField = value;
		}
	}

	public long DIFLDJPAPPP => AEEAGLDKIEL;

	public long JGLNLFIILDM => FNCEJJAOIDM;

	public long DLPMLJHODKN
	{
		[CompilerGenerated]
		get
		{
			return PLABMBEIKAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLABMBEIKAC__BackingField = value;
		}
	}

	public long FNLDCLEDHGB => DFIPNJFFCGO;

	public long DMPGKCOBGBN => HIAELJGDICD;

	public uint IAHMBKEDGPN => PNDLHOPEPDH;

	public float PPOBBOGGBPO => (float)PFHGFFJHMAN / 1000f;

	public bool GPFCAMBKMHI => HKBPJABMNCB;

	public bool PCPHFLPDGMC => ONOFAMNIJHJ;

	public bool PMHKPMNPCKK => COKLECNMGAH;

	private int KFLKIDBPKAL => Math.Max(1, (KDPLOEEHLDJ + PFHGFFJHMAN - 1) / Math.Max(1, PFHGFFJHMAN));

	private void PKFJLFFFLIL()
	{
		HNKHHBIOIKM = null;
		KNDNHMKHOJK = 0;
		OMLEGOJJEPE = null;
		ALKHAHOEBEJ = 0;
		PCHAFJKFJNO = 0;
		DFIPNJFFCGO = 50L;
		HIAELJGDICD = MPDLKNDCLPK(65L);
		DLPMLJHODKN = 0L;
	}

	private void CHGOJBLAGMM()
	{
		if (JIOBNKMOABI > 0)
		{
			int dDNKILICPNC = Math.Min(JIOBNKMOABI, Math.Max(1, JIOBNKMOABI * Math.Max(FJFEKLDNCOM, 1) / Math.Max(OMGEHJLGFBI, 1)));
			long num = OABABMEHNAB(dDNKILICPNC);
			long fNCEJJAOIDM = FNCEJJAOIDM;
			FNCEJJAOIDM = (fNCEJJAOIDM * (1000 - KBEHCKGHNCL) + num * KBEHCKGHNCL) / 1000;
			OPGEMJGJBOP.GMNLNKKLJIA(KJKFNJHDNDL, JIOBNKMOABI, dDNKILICPNC, num, fNCEJJAOIDM, FNCEJJAOIDM, KBEHCKGHNCL, AEEAGLDKIEL);
		}
	}

	public long MFNEGFDAJDO()
	{
		long num = IHBGNKGIPJF.EAOHMLGKOBF();
		ABNCHDFHIFO(num);
		return num;
	}

	private long OABABMEHNAB(int DDNKILICPNC)
	{
		if (IOGEOJJADEG == null || IOGEOJJADEG.Length < IALANOJCDHN.Length)
		{
			IOGEOJJADEG = new long[IALANOJCDHN.Length];
			KCGNGLONCMN = new long[IALANOJCDHN.Length];
		}
		for (int i = 0; i < JIOBNKMOABI; i++)
		{
			IOGEOJJADEG[i] = IALANOJCDHN[i].FGCAFGGKPAI;
			KCGNGLONCMN[i] = IALANOJCDHN[i].ADFJIOPPCGK;
		}
		Array.Sort(IOGEOJJADEG, KCGNGLONCMN, 0, JIOBNKMOABI);
		long num = 0L;
		for (int j = 0; j < DDNKILICPNC; j++)
		{
			num += KCGNGLONCMN[j];
		}
		return num / DDNKILICPNC;
	}

	private void IMOAFHIFJPE(long ABAODFIEMOO)
	{
		if (!OJNLLIDKJNH)
		{
			return;
		}
		long num = ABAODFIEMOO - EDJBNNLHDMO;
		if (num <= 0)
		{
			if (num < 0)
			{
				KCLEJNALBLK($"mono clock 回退 delta={num}");
			}
			return;
		}
		long num2 = FNCEJJAOIDM - AEEAGLDKIEL;
		if (num2 == 0L)
		{
			EDJBNNLHDMO = ABAODFIEMOO;
			return;
		}
		int num3 = PDBGKGDLKMA(num2);
		long num4 = num * (num3 - 1000) / 1000;
		if (num4 != 0L)
		{
			EDJBNNLHDMO = ABAODFIEMOO;
			long aEEAGLDKIEL = AEEAGLDKIEL;
			AEEAGLDKIEL += num4;
			bool flag = (num2 > 0 && AEEAGLDKIEL > FNCEJJAOIDM) || (num2 < 0 && AEEAGLDKIEL < FNCEJJAOIDM);
			if (flag)
			{
				AEEAGLDKIEL = FNCEJJAOIDM;
			}
			OPGEMJGJBOP.JLDEADOIBLM(num, num2, num3, num4, aEEAGLDKIEL, AEEAGLDKIEL, flag);
		}
	}

	private void IGNHNFGGJJO(long OAOGNLALFOE)
	{
		int num = Math.Max(1, OMGEHJLGFBI);
		if (OMLEGOJJEPE == null || OMLEGOJJEPE.Length != num)
		{
			OMLEGOJJEPE = new long[num];
			ALKHAHOEBEJ = 0;
			PCHAFJKFJNO = 0;
		}
		OMLEGOJJEPE[PCHAFJKFJNO] = OAOGNLALFOE;
		PCHAFJKFJNO = (PCHAFJKFJNO + 1) % OMLEGOJJEPE.Length;
		if (ALKHAHOEBEJ < OMLEGOJJEPE.Length)
		{
			ALKHAHOEBEJ++;
		}
	}

	public void OIKPPPGIHPB()
	{
		if (OJNLLIDKJNH)
		{
			OJNLLIDKJNH = false;
			ONOFAMNIJHJ = false;
			JAPNJMAOPNH = 0;
			AJPCNENGEMD();
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
			{
				LoggerHelper.Info("[DarKovTimeSync] 重连开始, 作废当前对时, 等待 SC_DarkovLoaded 重建");
			}
		}
	}

	private void JPBDMGPPBCA()
	{
		if (ONOFAMNIJHJ && ++JAPNJMAOPNH >= KFLKIDBPKAL)
		{
			ONOFAMNIJHJ = false;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network);
			JAPNJMAOPNH = 0;
		}
	}

	public bool EFCNGNCIDBK(out uint OHIEAEDCIGB)
	{
		OHIEAEDCIGB = 0u;
		if (!OJNLLIDKJNH || PNDLHOPEPDH == 0)
		{
			return false;
		}
		long num = ELAHAJNAMMN();
		if (num < 0)
		{
			num = 0L;
		}
		OHIEAEDCIGB = (uint)(num / PNDLHOPEPDH);
		return true;
	}

	private void CBJLNBNHBPH(long FFPFENOIJCO, long MKEMAJFGGCH, long ABAODFIEMOO)
	{
		if (ABAODFIEMOO - INJKCJBFHFJ >= 10000)
		{
			INJKCJBFHFJ = ABAODFIEMOO;
		}
	}

	private void NLLJMIPFNLB()
	{
		if (ALKHAHOEBEJ <= 0)
		{
			DFIPNJFFCGO = 50L;
			return;
		}
		if (MKEHKMKLNJN == null || MKEHKMKLNJN.Length < OMLEGOJJEPE.Length)
		{
			MKEHKMKLNJN = new long[OMLEGOJJEPE.Length];
		}
		for (int i = 0; i < ALKHAHOEBEJ; i++)
		{
			MKEHKMKLNJN[i] = OMLEGOJJEPE[i];
		}
		Array.Sort(MKEHKMKLNJN, 0, ALKHAHOEBEJ);
		int num = (9 * ALKHAHOEBEJ + 9) / 10 - 1;
		if (num < 0)
		{
			num = 0;
		}
		if (num > ALKHAHOEBEJ - 1)
		{
			num = ALKHAHOEBEJ - 1;
		}
		DFIPNJFFCGO = MKEHKMKLNJN[num];
	}

	public long OFPKFFJGFGC()
	{
		long num = IHBGNKGIPJF.EAOHMLGKOBF();
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
		{
			LoggerHelper.Info($"[DarKovTimeSync] Loaded 对时开始 t0={num}");
		}
		return num;
	}

	private void KCLEJNALBLK(string MOCNOCHBIGD)
	{
		if (!COKLECNMGAH)
		{
			COKLECNMGAH = true;
			KCMECEOEHFM = MOCNOCHBIGD;
		}
	}

	public bool JDBBDLAJJIF(out string MOCNOCHBIGD)
	{
		if (OJNLLIDKJNH && !COKLECNMGAH)
		{
			long num = IHBGNKGIPJF.EAOHMLGKOBF() - EBOOGLPDBLD;
			if (num >= KDPLOEEHLDJ)
			{
				KCLEJNALBLK($"连续 {num}ms 未收到有效 HeartbeatRsp");
			}
		}
		MOCNOCHBIGD = KCMECEOEHFM;
		return COKLECNMGAH;
	}

	public override void DMACILDKJIL()
	{
	}

	public bool PHBCILAELOM(out uint OOAENABFEOF)
	{
		OOAENABFEOF = 0u;
		if (!OJNLLIDKJNH || PNDLHOPEPDH == 0)
		{
			return false;
		}
		OOAENABFEOF = (uint)((OFCPKDCIAPN() + PNDLHOPEPDH - 1) / PNDLHOPEPDH);
		return true;
	}

	private static void HKPDOIKGEGI(ref int DMBANKANKKK, int NECKPKCEBJM)
	{
		if (NECKPKCEBJM > 0)
		{
			DMBANKANKKK = NECKPKCEBJM;
		}
	}

	private void OOGBAEOBCPD()
	{
		if (FJFEKLDNCOM < 1)
		{
			FJFEKLDNCOM = 1;
		}
		if (FJFEKLDNCOM > OMGEHJLGFBI)
		{
			FJFEKLDNCOM = OMGEHJLGFBI;
		}
		if (GFFGDPJJMBC <= HNKIDAFOBBG)
		{
			GFFGDPJJMBC = HNKIDAFOBBG + 500;
		}
	}

	private static bool CNHOJCLCPBE(long MLBLAIMAANE, long PKOADKJKGLN, long GEMFDICKGIG, long CBEPKGCGNMF, out long FFPFENOIJCO, out long MKEMAJFGGCH)
	{
		FFPFENOIJCO = 0L;
		MKEMAJFGGCH = 0L;
		if (MLBLAIMAANE <= 0 || PKOADKJKGLN <= 0 || GEMFDICKGIG <= 0)
		{
			return false;
		}
		FFPFENOIJCO = CBEPKGCGNMF - MLBLAIMAANE - (GEMFDICKGIG - PKOADKJKGLN);
		MKEMAJFGGCH = (PKOADKJKGLN - MLBLAIMAANE + (GEMFDICKGIG - CBEPKGCGNMF)) / 2;
		return true;
	}

	public long OFCPKDCIAPN()
	{
		if (!OJNLLIDKJNH)
		{
			return 0L;
		}
		long num = ELAHAJNAMMN() + HIAELJGDICD;
		if (num >= 0)
		{
			return num;
		}
		return 0L;
	}

	public override void MKIBMFGPFHB(bool MPPODPFAKAE)
	{
		if (!MPPODPFAKAE && OJNLLIDKJNH)
		{
			KCLEJNALBLK("Application Resume, mono clock 可能已不连续");
		}
	}

	private bool HPMEAOMPOBH(long MLBLAIMAANE, out long LDKEBFLMFBD)
	{
		LDKEBFLMFBD = 0L;
		if (HNKHHBIOIKM == null || MLBLAIMAANE <= 0)
		{
			return false;
		}
		for (int i = 0; i < HNKHHBIOIKM.Length; i++)
		{
			if (HNKHHBIOIKM[i].KHDOHAOPMGH && HNKHHBIOIKM[i].LONGHMDCFFI == MLBLAIMAANE)
			{
				LDKEBFLMFBD = HNKHHBIOIKM[i].DPJKAALOJDB;
				HNKHHBIOIKM[i].KHDOHAOPMGH = false;
				return true;
			}
		}
		return false;
	}

	private void GGMBBFPLMHH()
	{
		IALANOJCDHN = null;
		JIOBNKMOABI = 0;
		EBODLJBCIKE = 0;
		FNCEJJAOIDM = 0L;
		AEEAGLDKIEL = 0L;
		OJNLLIDKJNH = false;
		HKBPJABMNCB = false;
		PNDLHOPEPDH = 0u;
		KJKFNJHDNDL = 0L;
		ONOFAMNIJHJ = false;
		JAPNJMAOPNH = 0;
		PKFJLFFFLIL();
		AJPCNENGEMD();
	}

	public bool EENBCLNCBGL(out double OHIEAEDCIGB)
	{
		OHIEAEDCIGB = 0.0;
		if (!OJNLLIDKJNH || PNDLHOPEPDH == 0)
		{
			return false;
		}
		long num = ELAHAJNAMMN();
		if (num < 0)
		{
			num = 0L;
		}
		OHIEAEDCIGB = (double)num / (double)PNDLHOPEPDH;
		return true;
	}

	public void AJPCNENGEMD()
	{
		COKLECNMGAH = false;
		KCMECEOEHFM = null;
	}

	private int PDBGKGDLKMA(long NHEGDIIJCCL)
	{
		if (NHEGDIIJCCL == 0L)
		{
			return 1000;
		}
		int num = ((Math.Abs(NHEGDIIJCCL) < HNKIDAFOBBG) ? PBPKPEFMOFP : NLKJNGHOKAK);
		if (NHEGDIIJCCL <= 0)
		{
			return 1000 - num;
		}
		return 1000 + num;
	}

	public override void HFDIIEGCJFF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void JOPPJNIEDBM(LFGNEJAIBNN FJIJPJEHALB)
	{
		if (FJIJPJEHALB == null)
		{
			return;
		}
		HKBPJABMNCB = true;
		OPAFPDJDGGB(FJIJPJEHALB.PFJHNNMCGNO);
		if (FJIJPJEHALB.JDBDEHBAPIG != 0)
		{
			PNDLHOPEPDH = FJIJPJEHALB.JDBDEHBAPIG;
		}
		long num = IHBGNKGIPJF.EAOHMLGKOBF();
		if (!CNHOJCLCPBE(FJIJPJEHALB.BKAGOCOOCAE, FJIJPJEHALB.KHEBMNDGKHN, FJIJPJEHALB.FDLFCLPKGFD, num, out var FFPFENOIJCO, out var MKEMAJFGGCH))
		{
			LoggerHelper.Error("[DarKovTimeSync] SC_DarkovLoaded 缺少四时间戳, 对时无法建立");
			return;
		}
		if (FFPFENOIJCO < 0 || FFPFENOIJCO > JHDELFKBFCA)
		{
			LoggerHelper.Error($"[DarKovTimeSync] 首次对时 RTT 异常 rtt={FFPFENOIJCO} (阈值 {JHDELFKBFCA}ms), " + $"offset={MKEMAJFGGCH} 误差最多 {FFPFENOIJCO / 2}ms, 先采信并等心跳修正");
		}
		MIIIKKLLEBL(FFPFENOIJCO, MKEMAJFGGCH, num);
		ONOFAMNIJHJ = FFPFENOIJCO < 0 || FFPFENOIJCO > JHDELFKBFCA;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
		{
			LoggerHelper.Info($"[DarKovTimeSync] 首次对时完成 rtt={FFPFENOIJCO} offset={MKEMAJFGGCH} intervalMs={PNDLHOPEPDH}");
		}
	}

	public override void BIAFEHHDHEF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void MOMJJFBIEGI(OLHHFICLEKO FJIJPJEHALB)
	{
		if (FJIJPJEHALB == null || !OJNLLIDKJNH)
		{
			return;
		}
		long num = IHBGNKGIPJF.EAOHMLGKOBF();
		if (!CNHOJCLCPBE(FJIJPJEHALB.BKAGOCOOCAE, FJIJPJEHALB.KHEBMNDGKHN, FJIJPJEHALB.FDLFCLPKGFD, num, out var FFPFENOIJCO, out var MKEMAJFGGCH))
		{
			return;
		}
		EBOOGLPDBLD = num;
		if (FFPFENOIJCO < 0 || FFPFENOIJCO > JHDELFKBFCA)
		{
			OPGEMJGJBOP.MJIBDFACMOB(FFPFENOIJCO, MKEMAJFGGCH, JHDELFKBFCA);
			CBJLNBNHBPH(FFPFENOIJCO, MKEMAJFGGCH, num);
			JPBDMGPPBCA();
			return;
		}
		if (ONOFAMNIJHJ)
		{
			MIIIKKLLEBL(FFPFENOIJCO, MKEMAJFGGCH, num);
			return;
		}
		KJKFNJHDNDL = FFPFENOIJCO;
		NHIDMPGFCPN(FFPFENOIJCO, MKEMAJFGGCH);
		if (HPMEAOMPOBH(FJIJPJEHALB.BKAGOCOOCAE, out var LDKEBFLMFBD))
		{
			long num2 = FJIJPJEHALB.KHEBMNDGKHN - (FJIJPJEHALB.BKAGOCOOCAE + LDKEBFLMFBD);
			long oAOGNLALFOE = (DLPMLJHODKN = ((num2 > 0) ? num2 : 0));
			IGNHNFGGJJO(oAOGNLALFOE);
			long dFIPNJFFCGO = DFIPNJFFCGO;
			long hIAELJGDICD = HIAELJGDICD;
			NLLJMIPFNLB();
			PLPCKHOKMEO();
			OPGEMJGJBOP.BPGPOJBAKOJ(num2, oAOGNLALFOE, LDKEBFLMFBD, ALKHAHOEBEJ, dFIPNJFFCGO, DFIPNJFFCGO, hIAELJGDICD, HIAELJGDICD);
		}
		CHGOJBLAGMM();
		HBLIOLKOGCD();
	}

	private void OPAFPDJDGGB(HNNANBFLGEE KJLDMPIDMEC)
	{
		if (KJLDMPIDMEC != null)
		{
			HKPDOIKGEGI(ref PFHGFFJHMAN, (int)KJLDMPIDMEC.HDGEPDJKDDF);
			HKPDOIKGEGI(ref KDPLOEEHLDJ, (int)KJLDMPIDMEC.NOACKCNOMGA);
			HKPDOIKGEGI(ref OMGEHJLGFBI, (int)KJLDMPIDMEC.PMMLJPJFJLK);
			HKPDOIKGEGI(ref FJFEKLDNCOM, (int)KJLDMPIDMEC.GPCJJJMPLCC);
			HKPDOIKGEGI(ref KBEHCKGHNCL, (int)KJLDMPIDMEC.BLJDBBHNCCO);
			HKPDOIKGEGI(ref HNKIDAFOBBG, (int)KJLDMPIDMEC.AAAEPFBFEGC);
			HKPDOIKGEGI(ref GFFGDPJJMBC, (int)KJLDMPIDMEC.PLOOMHMLAGI);
			HKPDOIKGEGI(ref PBPKPEFMOFP, (int)KJLDMPIDMEC.OKHIGDGKFKJ);
			HKPDOIKGEGI(ref NLKJNGHOKAK, (int)KJLDMPIDMEC.HEDHBEJEKPF);
			HKPDOIKGEGI(ref JHDELFKBFCA, (int)KJLDMPIDMEC.JJLJGCBENFB);
			OOGBAEOBCPD();
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
			{
				LoggerHelper.Info($"[DarKovTimeSync] 配置注入 hb={PFHGFFJHMAN} disc={KDPLOEEHLDJ} " + $"arr={OMGEHJLGFBI} eff={FJFEKLDNCOM} ema={KBEHCKGHNCL} " + $"low={HNKIDAFOBBG} high={GFFGDPJJMBC} " + $"lowRate={PBPKPEFMOFP} highRate={NLKJNGHOKAK}");
			}
		}
	}

	public long ELAHAJNAMMN()
	{
		long num = IHBGNKGIPJF.EAOHMLGKOBF();
		IMOAFHIFJPE(num);
		return num + AEEAGLDKIEL;
	}

	private void MIIIKKLLEBL(long FFPFENOIJCO, long MKEMAJFGGCH, long ABAODFIEMOO)
	{
		IALANOJCDHN = new OKDECMPBAEA[Math.Max(1, OMGEHJLGFBI)];
		JIOBNKMOABI = 0;
		EBODLJBCIKE = 0;
		NHIDMPGFCPN(FFPFENOIJCO, MKEMAJFGGCH);
		HNKHHBIOIKM = null;
		KNDNHMKHOJK = 0;
		KJKFNJHDNDL = FFPFENOIJCO;
		FNCEJJAOIDM = MKEMAJFGGCH;
		AEEAGLDKIEL = MKEMAJFGGCH;
		EDJBNNLHDMO = ABAODFIEMOO;
		EBOOGLPDBLD = ABAODFIEMOO;
		OJNLLIDKJNH = true;
		ONOFAMNIJHJ = false;
		JAPNJMAOPNH = 0;
		AJPCNENGEMD();
		OPGEMJGJBOP.GGMBBFPLMHH(FFPFENOIJCO, MKEMAJFGGCH);
	}

	private void NHIDMPGFCPN(long FFPFENOIJCO, long MKEMAJFGGCH)
	{
		int num = Math.Max(1, OMGEHJLGFBI);
		if (IALANOJCDHN == null || IALANOJCDHN.Length != num)
		{
			IALANOJCDHN = new OKDECMPBAEA[num];
			JIOBNKMOABI = 0;
			EBODLJBCIKE = 0;
		}
		IALANOJCDHN[EBODLJBCIKE] = new OKDECMPBAEA
		{
			FGCAFGGKPAI = FFPFENOIJCO,
			ADFJIOPPCGK = MKEMAJFGGCH
		};
		EBODLJBCIKE = (EBODLJBCIKE + 1) % IALANOJCDHN.Length;
		if (JIOBNKMOABI < IALANOJCDHN.Length)
		{
			JIOBNKMOABI++;
		}
	}

	private void ABNCHDFHIFO(long MLBLAIMAANE)
	{
		if (HNKHHBIOIKM == null)
		{
			HNKHHBIOIKM = new EEIMOECEMKF[4];
			KNDNHMKHOJK = 0;
		}
		HNKHHBIOIKM[KNDNHMKHOJK] = new EEIMOECEMKF
		{
			LONGHMDCFFI = MLBLAIMAANE,
			DPJKAALOJDB = FNCEJJAOIDM,
			KHDOHAOPMGH = true
		};
		KNDNHMKHOJK = (KNDNHMKHOJK + 1) % HNKHHBIOIKM.Length;
	}

	private void HBLIOLKOGCD()
	{
		IMOAFHIFJPE(IHBGNKGIPJF.EAOHMLGKOBF());
		long num = FNCEJJAOIDM - AEEAGLDKIEL;
		if (Math.Abs(num) >= GFFGDPJJMBC)
		{
			KCLEJNALBLK($"offset_error={num} 超过 high 阈值 {GFFGDPJJMBC}");
		}
	}

	private static long MPDLKNDCLPK(long NECKPKCEBJM)
	{
		if (NECKPKCEBJM < 20)
		{
			return 20L;
		}
		if (NECKPKCEBJM > 200)
		{
			return 200L;
		}
		return NECKPKCEBJM;
	}

	private void PLPCKHOKMEO()
	{
		long num = MPDLKNDCLPK(DFIPNJFFCGO + 15);
		if (num >= HIAELJGDICD)
		{
			HIAELJGDICD = num;
		}
		else
		{
			HIAELJGDICD = (HIAELJGDICD * 900 + num * 100) / 1000;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using LogEngine;

internal sealed class PNJKHCPAPLG
{
	private sealed class JMJMGNIAKJJ
	{
		public uint HGHBNPOAOEP;

		public long OJDKAACMHMJ;

		public uint KKKCENBMFKI;

		public readonly List<CJPBKHCEOHB> OCKCOBONFIB = new List<CJPBKHCEOHB>(8);
	}

	private readonly List<JMJMGNIAKJJ> DGGEKACJLAN = new List<JMJMGNIAKJJ>(16);

	private readonly List<JMJMGNIAKJJ> IPBFGHCFBOF = new List<JMJMGNIAKJJ>(16);

	private int CMBDNIDNOFK;

	private const long JFFNIBNOGNB = 10000L;

	private long CJCIIAGCIGE;

	private bool PDIDBJOOLFH;

	private int EOOMOGDKNLG;

	private const long FLABHPDKNCC = 5000L;

	private long AMOOKHEEPFB;

	private bool PKOECCNBFCI;

	private int NHKBALOKBPO;

	private long KIEONHHANCA;

	private readonly Stack<JMJMGNIAKJJ> HMMLHMLCPON = new Stack<JMJMGNIAKJJ>(16);

	private readonly List<JMJMGNIAKJJ> ICNKLNFPCBJ = new List<JMJMGNIAKJJ>(16);

	private JMJMGNIAKJJ KMCIJIFLGCH;

	private readonly CMCCFGIMAEE OENIGEBHFKN;

	public int NALBNEIPEFA => DGGEKACJLAN.Count;

	public bool ACICCCDGLIF => DGGEKACJLAN.Count == 0;

	public int NJFGKIHNPPN => IPBFGHCFBOF.Count;

	public int OMICANBOIGH => CMBDNIDNOFK;

	public int BOJPBKKAMKH
	{
		get
		{
			int num = 0;
			for (int i = 0; i < DGGEKACJLAN.Count; i++)
			{
				num += DGGEKACJLAN.get_Item(i).OCKCOBONFIB.Count;
			}
			return num;
		}
	}

	public void MDNPDCJPFFO(long EABCADAOLGF, long IDHCCHAAMMH)
	{
		int num = 0;
		uint fFJILONBMHE = 0u;
		uint gBJLIDOBIOO = 0u;
		while (DGGEKACJLAN.Count > 0 && EABCADAOLGF - DGGEKACJLAN.get_Item(0).OJDKAACMHMJ > IDHCCHAAMMH)
		{
			JMJMGNIAKJJ jMJMGNIAKJJ = DGGEKACJLAN.get_Item(0);
			DGGEKACJLAN.RemoveAt(0);
			if (num == 0)
			{
				fFJILONBMHE = jMJMGNIAKJJ.HGHBNPOAOEP;
			}
			gBJLIDOBIOO = jMJMGNIAKJJ.HGHBNPOAOEP;
			num++;
			FPBPIOONNMF(jMJMGNIAKJJ, EABCADAOLGF - jMJMGNIAKJJ.OJDKAACMHMJ);
			OENIGEBHFKN?.KKBFJJFBNAC(jMJMGNIAKJJ.OCKCOBONFIB.Count);
			for (int i = 0; i < jMJMGNIAKJJ.OCKCOBONFIB.Count; i++)
			{
				jMJMGNIAKJJ.OCKCOBONFIB.get_Item(i).FBCAPAELLKH();
			}
			IPBFGHCFBOF.Add(jMJMGNIAKJJ);
			CMBDNIDNOFK += jMJMGNIAKJJ.OCKCOBONFIB.Count;
		}
		LEPKEAGPBKO.EJDAKGLMJKI(num, fFJILONBMHE, gBJLIDOBIOO);
	}

	public void NJNNJGHMPKD()
	{
		if (KMCIJIFLGCH != null)
		{
			if (KMCIJIFLGCH.OCKCOBONFIB.Count > 0)
			{
				DGGEKACJLAN.Add(KMCIJIFLGCH);
			}
			else
			{
				HMMLHMLCPON.Push(KMCIJIFLGCH);
			}
			KMCIJIFLGCH = null;
		}
	}

	public void PALNCDFIDBH(uint ECBCNGFNLMP, long DOKFHHNEEFI, uint HOLGLJJKALN)
	{
		KMCIJIFLGCH = ((HMMLHMLCPON.Count > 0) ? HMMLHMLCPON.Pop() : new JMJMGNIAKJJ());
		KMCIJIFLGCH.OCKCOBONFIB.Clear();
		KMCIJIFLGCH.HGHBNPOAOEP = ECBCNGFNLMP;
		KMCIJIFLGCH.OJDKAACMHMJ = DOKFHHNEEFI;
		KMCIJIFLGCH.KKKCENBMFKI = HOLGLJJKALN;
	}

	private int DFJEJEEKBNC(uint OHIEAEDCIGB, uint HOLGLJJKALN)
	{
		List<JMJMGNIAKJJ> IMJEPJKHLDA;
		int MFKPKHGPOCK;
		return LHFDHKDNOOO(OHIEAEDCIGB, HOLGLJJKALN, out IMJEPJKHLDA, out MFKPKHGPOCK);
	}

	public void GDDMCBKGHCA(bool GPAMNKMLKMG)
	{
		ICNKLNFPCBJ.Clear();
		ICNKLNFPCBJ.AddRange(IPBFGHCFBOF);
		int count = IPBFGHCFBOF.Count;
		IPBFGHCFBOF.Clear();
		CMBDNIDNOFK = 0;
		ICNKLNFPCBJ.AddRange(DGGEKACJLAN);
		DGGEKACJLAN.Clear();
		JMJMGNIAKJJ kMCIJIFLGCH = KMCIJIFLGCH;
		KMCIJIFLGCH = null;
		int num = 0;
		uint fFJILONBMHE = 0u;
		for (int i = 0; i < ICNKLNFPCBJ.Count; i++)
		{
			bool flag = i < count;
			if (!flag)
			{
				OENIGEBHFKN?.HMKNHOBNPKA(ICNKLNFPCBJ.get_Item(i).OCKCOBONFIB.Count);
			}
			if (GPAMNKMLKMG)
			{
				if (num == 0)
				{
					fFJILONBMHE = ICNKLNFPCBJ.get_Item(i).HGHBNPOAOEP;
				}
				num++;
				DJAJOOMOMMP(ICNKLNFPCBJ.get_Item(i), GLMMPCMMOAN.Expired, flag ? "force-sync-overdue" : "force-sync-waiting");
			}
			else
			{
				DJAJOOMOMMP(ICNKLNFPCBJ.get_Item(i), GLMMPCMMOAN.Settled, flag ? "teardown-overdue" : "teardown");
			}
		}
		ICNKLNFPCBJ.Clear();
		FFMEBKDKKLG(num, fFJILONBMHE, "force-sync");
		if (kMCIJIFLGCH != null)
		{
			OENIGEBHFKN?.HMKNHOBNPKA(kMCIJIFLGCH.OCKCOBONFIB.Count);
			DJAJOOMOMMP(kMCIJIFLGCH, GLMMPCMMOAN.Settled, "teardown");
		}
	}

	private void NALMLFBHNBK(JMJMGNIAKJJ NFBGPDPNNKD)
	{
		NFBGPDPNNKD.OCKCOBONFIB.Clear();
		HMMLHMLCPON.Push(NFBGPDPNNKD);
	}

	private void FFMEBKDKKLG(int PLELCBIMPGP, uint FFJILONBMHE, string LOFEPLCMEAB)
	{
		if (PLELCBIMPGP != 0)
		{
			long num = IHBGNKGIPJF.EAOHMLGKOBF();
			if (PDIDBJOOLFH && num - CJCIIAGCIGE < 10000)
			{
				EOOMOGDKNLG += PLELCBIMPGP;
				return;
			}
			PDIDBJOOLFH = true;
			CJCIIAGCIGE = num;
			EOOMOGDKNLG = 0;
		}
	}

	private static int ANNMJKEGNPM(JMJMGNIAKJJ NFBGPDPNNKD, uint JFDBEBMJNEE)
	{
		for (int i = 0; i < NFBGPDPNNKD.OCKCOBONFIB.Count; i++)
		{
			if (NFBGPDPNNKD.OCKCOBONFIB.get_Item(i) != null && NFBGPDPNNKD.OCKCOBONFIB.get_Item(i).IAFJDOGNNLM.JFDBEBMJNEE == JFDBEBMJNEE)
			{
				return i;
			}
		}
		return -1;
	}

	private static void BGIBPLLGJMG(CJPBKHCEOHB MEOJCIHJJNN)
	{
		try
		{
			MEOJCIHJJNN.GCOIBHGFMOC();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovOp] op 归还异常 type={MEOJCIHJJNN.GetType().Name}\n{arg}");
		}
	}

	public void EIJKEGCGHJP(long EABCADAOLGF, int BMEPAGOMAIF)
	{
		int num = 0;
		uint fFJILONBMHE = 0u;
		while (CMBDNIDNOFK > BMEPAGOMAIF && IPBFGHCFBOF.Count > 0)
		{
			JMJMGNIAKJJ jMJMGNIAKJJ = IPBFGHCFBOF.get_Item(0);
			IPBFGHCFBOF.RemoveAt(0);
			CMBDNIDNOFK -= jMJMGNIAKJJ.OCKCOBONFIB.Count;
			if (num == 0)
			{
				fFJILONBMHE = jMJMGNIAKJJ.HGHBNPOAOEP;
			}
			num++;
			DJAJOOMOMMP(jMJMGNIAKJJ, GLMMPCMMOAN.Expired, "overdue-cap");
		}
		FFMEBKDKKLG(num, fFJILONBMHE, "overdue-cap");
	}

	public void EMIHFHCMNDI(CJPBKHCEOHB MEOJCIHJJNN)
	{
		if (KMCIJIFLGCH != null && MEOJCIHJJNN != null)
		{
			MEOJCIHJJNN.IFEKDGBKCCE();
			KMCIJIFLGCH.OCKCOBONFIB.Add(MEOJCIHJJNN);
		}
	}

	private void BIGLDPCLOLN(JMJMGNIAKJJ NFBGPDPNNKD, uint OHIEAEDCIGB, BAHDMNOPHGH FFGMMGJLELC, int BNLBHOMDIFI, long EABCADAOLGF, bool NDBJPFKDBJI)
	{
		if (LEPKEAGPBKO.LKCNAFOBLND)
		{
			StringBuilder gLGNFCLLIKL = LEPKEAGPBKO.PDGMKOOECGL();
			OAECKLHNJID(NFBGPDPNNKD, gLGNFCLLIKL);
			LEPKEAGPBKO.GHBMOGLGNPK(NFBGPDPNNKD.HGHBNPOAOEP, OHIEAEDCIGB, NFBGPDPNNKD.OCKCOBONFIB.Count, gLGNFCLLIKL, "ack");
		}
		for (int i = 0; i < BNLBHOMDIFI; i++)
		{
			uint num = FFGMMGJLELC.CENJNBJIMMA(i);
			LEPKEAGPBKO.JOGACHFOFBI(OHIEAEDCIGB, num, FFGMMGJLELC.OPGAJGIJBED(i));
			if (ANNMJKEGNPM(NFBGPDPNNKD, num) < 0)
			{
				LoggerHelper.Error($"[DarKovOp] 回执 index 不在本批次内 seq={OHIEAEDCIGB} idx={num} 批次ops={DLFIHGGHDGK(NFBGPDPNNKD)}");
			}
		}
		for (int j = 0; j < NFBGPDPNNKD.OCKCOBONFIB.Count; j++)
		{
			CJPBKHCEOHB cJPBKHCEOHB = NFBGPDPNNKD.OCKCOBONFIB.get_Item(j);
			NFBGPDPNNKD.OCKCOBONFIB.set_Item(j, (CJPBKHCEOHB)null);
			if (cJPBKHCEOHB == null)
			{
				continue;
			}
			try
			{
				if (!NDBJPFKDBJI)
				{
					OENIGEBHFKN?.JCMFFIEKFNH(EABCADAOLGF - cJPBKHCEOHB.PJIPLDBEADD);
				}
				int num2 = IEELDIAIFKB(FFGMMGJLELC, BNLBHOMDIFI, cJPBKHCEOHB.IAFJDOGNNLM.JFDBEBMJNEE);
				if (num2 < 0)
				{
					LoggerHelper.Error("[DarKovOp] 回执缺少该 op 的 index，判定未执行并撤销预测 " + $"seq={OHIEAEDCIGB} idx={cJPBKHCEOHB.IAFJDOGNNLM.JFDBEBMJNEE} type={cJPBKHCEOHB.GetType().Name} results={BNLBHOMDIFI}");
					cJPBKHCEOHB.JLMICOGNMBA(GLMMPCMMOAN.Absent, null, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
				}
				else if (FFGMMGJLELC.OPGAJGIJBED(num2) != JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal)
				{
					JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC pFDEDHDHDGC = FFGMMGJLELC.OPGAJGIJBED(num2);
					LoggerHelper.Error($"[DarKovOp] op 被服务器拒绝，撤销预测 seq={OHIEAEDCIGB} idx={cJPBKHCEOHB.IAFJDOGNNLM.JFDBEBMJNEE} " + $"code={pFDEDHDHDGC} type={cJPBKHCEOHB.GetType().Name} hint={FFGMMGJLELC.FCLOCLLOOAG(num2)}");
					cJPBKHCEOHB.JLMICOGNMBA(GLMMPCMMOAN.Rejected, null, pFDEDHDHDGC);
				}
				else
				{
					cJPBKHCEOHB.JLMICOGNMBA(GLMMPCMMOAN.Acked, FFGMMGJLELC, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
				}
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[DarKovOp] 回执裁决异常 seq={OHIEAEDCIGB} type={cJPBKHCEOHB.GetType().Name}\n{arg}");
			}
			finally
			{
				BGIBPLLGJMG(cJPBKHCEOHB);
			}
		}
		NALMLFBHNBK(NFBGPDPNNKD);
	}

	private int LHFDHKDNOOO(uint OHIEAEDCIGB, uint HOLGLJJKALN, out List<JMJMGNIAKJJ> IMJEPJKHLDA, out int MFKPKHGPOCK)
	{
		IMJEPJKHLDA = null;
		MFKPKHGPOCK = -1;
		int num = 0;
		for (int i = 0; i < DGGEKACJLAN.Count; i++)
		{
			if (BGFGPHMJEIH(DGGEKACJLAN.get_Item(i), OHIEAEDCIGB, MDGBLMOMPFD: false, 0u))
			{
				num++;
				IMJEPJKHLDA = DGGEKACJLAN;
				MFKPKHGPOCK = i;
			}
		}
		for (int j = 0; j < IPBFGHCFBOF.Count; j++)
		{
			if (BGFGPHMJEIH(IPBFGHCFBOF.get_Item(j), OHIEAEDCIGB, MDGBLMOMPFD: true, HOLGLJJKALN))
			{
				num++;
				IMJEPJKHLDA = IPBFGHCFBOF;
				MFKPKHGPOCK = j;
			}
		}
		return num;
	}

	private static int IEELDIAIFKB(BAHDMNOPHGH FFGMMGJLELC, int BNLBHOMDIFI, uint JFDBEBMJNEE)
	{
		for (int i = 0; i < BNLBHOMDIFI; i++)
		{
			if (FFGMMGJLELC.CENJNBJIMMA(i) == JFDBEBMJNEE)
			{
				return i;
			}
		}
		return -1;
	}

	public PNJKHCPAPLG(CMCCFGIMAEE DKHJOAHEHJO)
	{
		OENIGEBHFKN = DKHJOAHEHJO;
	}

	private void DJAJOOMOMMP(JMJMGNIAKJJ NFBGPDPNNKD, GLMMPCMMOAN MOBLHFOFOGI, string LOFEPLCMEAB)
	{
		if (LEPKEAGPBKO.LKCNAFOBLND)
		{
			StringBuilder gLGNFCLLIKL = LEPKEAGPBKO.PDGMKOOECGL();
			OAECKLHNJID(NFBGPDPNNKD, gLGNFCLLIKL);
			LEPKEAGPBKO.GHBMOGLGNPK(NFBGPDPNNKD.HGHBNPOAOEP, 0u, NFBGPDPNNKD.OCKCOBONFIB.Count, gLGNFCLLIKL, LOFEPLCMEAB);
		}
		for (int i = 0; i < NFBGPDPNNKD.OCKCOBONFIB.Count; i++)
		{
			CJPBKHCEOHB cJPBKHCEOHB = NFBGPDPNNKD.OCKCOBONFIB.get_Item(i);
			NFBGPDPNNKD.OCKCOBONFIB.set_Item(i, (CJPBKHCEOHB)null);
			if (cJPBKHCEOHB == null)
			{
				continue;
			}
			try
			{
				cJPBKHCEOHB.JLMICOGNMBA(MOBLHFOFOGI, null, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
			}
			catch (Exception ex)
			{
				LoggerHelper.Error($"[DarKovOp] 批次终结异常 seq={NFBGPDPNNKD.HGHBNPOAOEP} by={LOFEPLCMEAB} type={cJPBKHCEOHB.GetType().Name}\n{ex}");
			}
			finally
			{
				BGIBPLLGJMG(cJPBKHCEOHB);
			}
		}
		NALMLFBHNBK(NFBGPDPNNKD);
	}

	public void KPLGDDEOFEJ(uint OHIEAEDCIGB, BAHDMNOPHGH FFGMMGJLELC, long EABCADAOLGF, uint HOLGLJJKALN)
	{
		int num = FFGMMGJLELC?.BCPKHBFOPCD ?? 0;
		bool flag = DGGEKACJLAN.Count > 0;
		LEPKEAGPBKO.KJGHOFBNCMA(OHIEAEDCIGB, num, DGGEKACJLAN.Count, flag ? DGGEKACJLAN.get_Item(0).HGHBNPOAOEP : 0u, flag);
		List<JMJMGNIAKJJ> IMJEPJKHLDA;
		int MFKPKHGPOCK;
		if (num > 0)
		{
			uint num2 = FFGMMGJLELC.CENJNBJIMMA(0);
			IMJEPJKHLDA = DGGEKACJLAN;
			MFKPKHGPOCK = MLIDIGGILPA(DGGEKACJLAN, OHIEAEDCIGB, num2, MDGBLMOMPFD: false, 0u);
			if (MFKPKHGPOCK < 0)
			{
				IMJEPJKHLDA = IPBFGHCFBOF;
				MFKPKHGPOCK = MLIDIGGILPA(IPBFGHCFBOF, OHIEAEDCIGB, num2, MDGBLMOMPFD: true, HOLGLJJKALN);
			}
			if (MFKPKHGPOCK < 0)
			{
				LoggerHelper.Error($"[DarKovOp] ack matched no waiting or overdue batch by (seq, index), not settled seq={OHIEAEDCIGB} idx={num2} " + $"results={num} sameSeqBatches={DFJEJEEKBNC(OHIEAEDCIGB, HOLGLJJKALN)} waiting={DGGEKACJLAN.Count} overdue={IPBFGHCFBOF.Count}");
				return;
			}
		}
		else
		{
			int num3 = LHFDHKDNOOO(OHIEAEDCIGB, HOLGLJJKALN, out IMJEPJKHLDA, out MFKPKHGPOCK);
			if (num3 != 1)
			{
				LoggerHelper.Error($"[DarKovOp] ack without result index cannot pick a batch, not settled seq={OHIEAEDCIGB} sameSeqBatches={num3} " + $"waiting={DGGEKACJLAN.Count} overdue={IPBFGHCFBOF.Count}");
				return;
			}
		}
		bool flag2 = IMJEPJKHLDA == IPBFGHCFBOF;
		JMJMGNIAKJJ jMJMGNIAKJJ = IMJEPJKHLDA.get_Item(MFKPKHGPOCK);
		if (BBPAEBCFJHG.FBPJDDNOMMK && jMJMGNIAKJJ.OCKCOBONFIB.Exists((CJPBKHCEOHB op) => op is PIBMKIHOMKK || op is HJJEMHCOGCE || op is PBIJGBLNLHM || op is CNHMKFGPFFE || op is CFIENGNONEK || op is FLKNPIJBCGB))
		{
			BBPAEBCFJHG.CDJBPCBDBGM("ProtocolReceived", $"SC_DarkovOp 确认操作结果（物品数据另行同步） seq={OHIEAEDCIGB} 整包结果数={num}");
		}
		IMJEPJKHLDA.RemoveAt(MFKPKHGPOCK);
		if (flag2)
		{
			CMBDNIDNOFK -= jMJMGNIAKJJ.OCKCOBONFIB.Count;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
			{
				LoggerHelper.Info($"[DarKovOp] late ack resolved from overdue seq={OHIEAEDCIGB} ops={jMJMGNIAKJJ.OCKCOBONFIB.Count} age={EABCADAOLGF - jMJMGNIAKJJ.OJDKAACMHMJ}ms results={num}");
			}
		}
		BIGLDPCLOLN(jMJMGNIAKJJ, OHIEAEDCIGB, FFGMMGJLELC, num, EABCADAOLGF, flag2);
	}

	private static int MLIDIGGILPA(List<JMJMGNIAKJJ> PLELCBIMPGP, uint OHIEAEDCIGB, uint JFDBEBMJNEE, bool MDGBLMOMPFD, uint HOLGLJJKALN)
	{
		for (int i = 0; i < PLELCBIMPGP.Count; i++)
		{
			if (BGFGPHMJEIH(PLELCBIMPGP.get_Item(i), OHIEAEDCIGB, MDGBLMOMPFD, HOLGLJJKALN) && ANNMJKEGNPM(PLELCBIMPGP.get_Item(i), JFDBEBMJNEE) >= 0)
			{
				return i;
			}
		}
		return -1;
	}

	private static string DLFIHGGHDGK(JMJMGNIAKJJ NFBGPDPNNKD)
	{
		StringBuilder stringBuilder = new StringBuilder(64);
		OAECKLHNJID(NFBGPDPNNKD, stringBuilder);
		return stringBuilder.ToString();
	}

	private void FPBPIOONNMF(JMJMGNIAKJJ NFBGPDPNNKD, long CKGLLKEGLJA)
	{
		long num = IHBGNKGIPJF.EAOHMLGKOBF();
		if (!PKOECCNBFCI)
		{
			PKOECCNBFCI = true;
			AMOOKHEEPFB = num;
			return;
		}
		NHKBALOKBPO++;
		if (CKGLLKEGLJA > KIEONHHANCA)
		{
			KIEONHHANCA = CKGLLKEGLJA;
		}
		if (num - AMOOKHEEPFB >= 5000)
		{
			AMOOKHEEPFB = num;
			NHKBALOKBPO = 0;
			KIEONHHANCA = 0L;
		}
	}

	private static void OAECKLHNJID(JMJMGNIAKJJ NFBGPDPNNKD, StringBuilder GLGNFCLLIKL)
	{
		for (int i = 0; i < NFBGPDPNNKD.OCKCOBONFIB.Count; i++)
		{
			if (i > 0)
			{
				GLGNFCLLIKL.Append(',');
			}
			CJPBKHCEOHB cJPBKHCEOHB = NFBGPDPNNKD.OCKCOBONFIB.get_Item(i);
			GLGNFCLLIKL.Append((cJPBKHCEOHB != null) ? cJPBKHCEOHB.IAFJDOGNNLM.JFDBEBMJNEE.ToString() : "?").Append(':').Append((cJPBKHCEOHB != null) ? cJPBKHCEOHB.GetType().Name : "null");
		}
	}

	private static bool BGFGPHMJEIH(JMJMGNIAKJJ NFBGPDPNNKD, uint OHIEAEDCIGB, bool MDGBLMOMPFD, uint HOLGLJJKALN)
	{
		if (NFBGPDPNNKD.HGHBNPOAOEP == OHIEAEDCIGB)
		{
			if (MDGBLMOMPFD)
			{
				return NFBGPDPNNKD.KKKCENBMFKI == HOLGLJJKALN;
			}
			return true;
		}
		return false;
	}
}

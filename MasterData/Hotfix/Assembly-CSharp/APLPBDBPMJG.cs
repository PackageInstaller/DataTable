using System.Collections.Generic;

public class APLPBDBPMJG
{
	private readonly Dictionary<uint, GHCJGELIJML> MGFIMFLFFCK = new Dictionary<uint, GHCJGELIJML>();

	private readonly Dictionary<uint, MHFIKIPKGJJ> CDLIFMGPADL = new Dictionary<uint, MHFIKIPKGJJ>();

	private readonly HashSet<uint> JBDHAHFLBIB = new HashSet<uint>();

	private readonly List<GHCJGELIJML> PIBDCKIMPGC = new List<GHCJGELIJML>();

	public IReadOnlyDictionary<uint, GHCJGELIJML> JBPDIDKHCFN => MGFIMFLFFCK;

	private static int NFIALIKKEOB(IReadOnlyList<BAFGDOHJGHK> FCCLKAPJDNH, uint MDGKPNMCALN)
	{
		for (int i = 0; i < FCCLKAPJDNH.Count; i++)
		{
			if (FCCLKAPJDNH.get_Item(i).AEBGIGLHENM == MDGKPNMCALN)
			{
				return i;
			}
		}
		return -1;
	}

	public bool BDBFECLFMJG(uint DONIJOKCEHD, out GHCJGELIJML NLNIODAMACF)
	{
		return MGFIMFLFFCK.TryGetValue(DONIJOKCEHD, out NLNIODAMACF);
	}

	public void KNGJGKOHOAJ(EHLNLGMDLCK DMIPNMCOHFF)
	{
		CDLIFMGPADL.Clear();
		JBDHAHFLBIB.Clear();
		DFDNBMNMBDG();
		if (DMIPNMCOHFF != null)
		{
			for (int i = 0; i < DMIPNMCOHFF.IPGIMOAEKGF.Count; i++)
			{
				JBDHAHFLBIB.Add(DMIPNMCOHFF.IPGIMOAEKGF[i]);
			}
			for (int j = 0; j < DMIPNMCOHFF.BKBOJJGDJMC.Count; j++)
			{
				NAIJFNJFLNK(DMIPNMCOHFF.BKBOJJGDJMC[j]);
			}
		}
	}

	public void IPKBMLEGKCJ(List<GHCJGELIJML> FDHAKJMAHMA)
	{
		MGFIMFLFFCK.Clear();
		if (FDHAKJMAHMA == null)
		{
			return;
		}
		for (int i = 0; i < FDHAKJMAHMA.Count; i++)
		{
			GHCJGELIJML gHCJGELIJML = FDHAKJMAHMA.get_Item(i);
			if (gHCJGELIJML != null && !MGFIMFLFFCK.ContainsKey(gHCJGELIJML.NIGNAOPNOIE))
			{
				MGFIMFLFFCK.Add(gHCJGELIJML.NIGNAOPNOIE, gHCJGELIJML);
			}
		}
	}

	private static bool BNKDONPPCAA(IReadOnlyList<BAFGDOHJGHK> FCCLKAPJDNH, uint MDGKPNMCALN)
	{
		return NFIALIKKEOB(FCCLKAPJDNH, MDGKPNMCALN) >= 0;
	}

	private void NAIJFNJFLNK(MHFIKIPKGJJ LNNNDNCIHAF)
	{
		if (LNNNDNCIHAF == null)
		{
			return;
		}
		if (!MGFIMFLFFCK.TryGetValue(LNNNDNCIHAF.BJJDGJBHGNC, out var value))
		{
			CDLIFMGPADL.Remove(LNNNDNCIHAF.BJJDGJBHGNC);
			return;
		}
		CDLIFMGPADL.set_Item(LNNNDNCIHAF.BJJDGJBHGNC, LNNNDNCIHAF);
		value.LMGPKPMOCLI(AIHJPFCHABH: true);
		for (int i = 0; i < LNNNDNCIHAF.CELBPCHDMMA.Count; i++)
		{
			EIDAIFAAELJ(value, LNNNDNCIHAF.CELBPCHDMMA[i]);
		}
	}

	public bool INHNNPGJLIJ(uint MBEJEOAELJK, FAACMEBJGNH DCNCKLOKFJM, out uint BEHOHADJICK, out string PGJKIKKCAPJ)
	{
		return INHNNPGJLIJ(MBEJEOAELJK, DCNCKLOKFJM, null, out BEHOHADJICK, out PGJKIKKCAPJ);
	}

	public HashSet<uint> BDEJHHDFNFN(EHLNLGMDLCK DMIPNMCOHFF)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		if (DMIPNMCOHFF == null)
		{
			return hashSet;
		}
		for (int i = 0; i < DMIPNMCOHFF.BKBOJJGDJMC.Count; i++)
		{
			hashSet.Add(DMIPNMCOHFF.BKBOJJGDJMC[i].BJJDGJBHGNC);
		}
		hashSet.UnionWith(DMIPNMCOHFF.IPGIMOAEKGF);
		hashSet.UnionWith(DMIPNMCOHFF.IDEKMPCEKKL);
		hashSet.Remove(0u);
		foreach (uint item in hashSet)
		{
			MGFIMFLFFCK.Remove(item);
			CDLIFMGPADL.Remove(item);
			JBDHAHFLBIB.Remove(item);
		}
		PIBDCKIMPGC.Clear();
		return hashSet;
	}

	private static uint BEOLJJLBIGI(BAFGDOHJGHK IEELGIJIDAL, BAFGDOHJGHK ABINFKFLAKI, FAACMEBJGNH DCNCKLOKFJM)
	{
		if (IEELGIJIDAL.BFCPKCNHCAK)
		{
			return 0u;
		}
		switch (DCNCKLOKFJM)
		{
		case FAACMEBJGNH.CanFinish:
			return IEELGIJIDAL.NAEJIDJEDKH.HDHPJINHOMO;
		case FAACMEBJGNH.LastRequiredTargetPending:
			if (IEELGIJIDAL != ABINFKFLAKI)
			{
				return IEELGIJIDAL.NAEJIDJEDKH.HDHPJINHOMO;
			}
			if (IEELGIJIDAL.NAEJIDJEDKH.HDHPJINHOMO == 0)
			{
				return 0u;
			}
			return IEELGIJIDAL.NAEJIDJEDKH.HDHPJINHOMO - 1;
		default:
			return 0u;
		}
	}

	public KKNKMJONKGF OHHJEMIFFLB()
	{
		EHLNLGMDLCK eHLNLGMDLCK = new EHLNLGMDLCK();
		foreach (uint item in JBDHAHFLBIB)
		{
			eHLNLGMDLCK.IPGIMOAEKGF.Add(item);
		}
		foreach (KeyValuePair<uint, MHFIKIPKGJJ> item2 in CDLIFMGPADL)
		{
			eHLNLGMDLCK.BKBOJJGDJMC.Add(item2.Value.Clone());
		}
		return new KKNKMJONKGF(eHLNLGMDLCK);
	}

	public void ALKBOJGCEKJ(DFBCCPBCCKC LPFJFOBLBHP)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, GHCJGELIJML> item in MGFIMFLFFCK)
		{
			if (!JLMMBKBOCMB.CKMHKGEOJLO(item.Value.NLCEOGLCJCH, LPFJFOBLBHP))
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			uint key = list.get_Item(i);
			MGFIMFLFFCK.Remove(key);
			CDLIFMGPADL.Remove(key);
		}
		PIBDCKIMPGC.Clear();
	}

	public bool LPEBCBDMANM(IReadOnlyList<uint> BDGOKNBCGJH, FAACMEBJGNH DCNCKLOKFJM, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (BDGOKNBCGJH == null || BDGOKNBCGJH.Count == 0)
		{
			PGJKIKKCAPJ = "未找到可用于批量测试的任务。";
			return false;
		}
		HashSet<uint> lDCCLDJOKLG = new HashSet<uint>(BDGOKNBCGJH);
		for (int i = 0; i < BDGOKNBCGJH.Count; i++)
		{
			if (!INHNNPGJLIJ(BDGOKNBCGJH.get_Item(i), DCNCKLOKFJM, lDCCLDJOKLG, out var _, out PGJKIKKCAPJ))
			{
				return false;
			}
		}
		return true;
	}

	private static BAFGDOHJGHK AIJFBILLLOK(GHCJGELIJML NLNIODAMACF)
	{
		for (int i = 0; i < NLNIODAMACF.FPCNNLCKPJB.Count; i++)
		{
			if (!NLNIODAMACF.FPCNNLCKPJB.get_Item(i).BFCPKCNHCAK)
			{
				return NLNIODAMACF.FPCNNLCKPJB.get_Item(i);
			}
		}
		if (NLNIODAMACF.BKACMKKHNOC.Count <= 0)
		{
			return null;
		}
		return NLNIODAMACF.BKACMKKHNOC.get_Item(0);
	}

	public void DFAGOOFADJL()
	{
		CDLIFMGPADL.Clear();
		JBDHAHFLBIB.Clear();
		DFDNBMNMBDG();
	}

	public bool ODOLKENALLG(uint MBEJEOAELJK, uint MDGKPNMCALN, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (!MGFIMFLFFCK.TryGetValue(MBEJEOAELJK, out var value) || !value.HOAOCHJOAKC(MDGKPNMCALN, out var KLNKAJLCJLM))
		{
			PGJKIKKCAPJ = $"任务或目标不存在: quest={MBEJEOAELJK}, target={MDGKPNMCALN}";
			return false;
		}
		if (!CDLIFMGPADL.ContainsKey(MBEJEOAELJK))
		{
			PGJKIKKCAPJ = $"任务 {MBEJEOAELJK} 当前没有进行中数据。";
			return false;
		}
		IEGHBMMIOCB(value, KLNKAJLCJLM, KLNKAJLCJLM.NAEJIDJEDKH.HDHPJINHOMO);
		return true;
	}

	private bool INHNNPGJLIJ(uint MBEJEOAELJK, FAACMEBJGNH DCNCKLOKFJM, HashSet<uint> LDCCLDJOKLG, out uint BEHOHADJICK, out string PGJKIKKCAPJ)
	{
		BEHOHADJICK = 0u;
		PGJKIKKCAPJ = string.Empty;
		if (!MGFIMFLFFCK.TryGetValue(MBEJEOAELJK, out var value) || value == null)
		{
			PGJKIKKCAPJ = $"任务不存在: {MBEJEOAELJK}";
			return false;
		}
		BAFGDOHJGHK bAFGDOHJGHK = ((DCNCKLOKFJM == FAACMEBJGNH.FailureReady) ? JKEIEDMMDEM(value) : AIJFBILLLOK(value));
		if (DCNCKLOKFJM != FAACMEBJGNH.AutoAcceptReady && bAFGDOHJGHK == null)
		{
			PGJKIKKCAPJ = $"任务 {MBEJEOAELJK} 没有可用于测试的必做目标。";
			return false;
		}
		PCKMLDIJOIK(value, LDCCLDJOKLG, new HashSet<uint>());
		JBDHAHFLBIB.Remove(MBEJEOAELJK);
		CDLIFMGPADL.Remove(MBEJEOAELJK);
		value.LMGPKPMOCLI(AIHJPFCHABH: false);
		HNDIDCLLKMI(value);
		if (DCNCKLOKFJM == FAACMEBJGNH.AutoAcceptReady)
		{
			return true;
		}
		MHFIKIPKGJJ mHFIKIPKGJJ = new MHFIKIPKGJJ
		{
			BJJDGJBHGNC = MBEJEOAELJK
		};
		for (int i = 0; i < value.CPKAEMIMMKK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK2 = value.CPKAEMIMMKK.get_Item(i);
			uint num = BEOLJJLBIGI(bAFGDOHJGHK2, bAFGDOHJGHK, DCNCKLOKFJM);
			bAFGDOHJGHK2.NHNJKIAMACP(num);
			MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN aGPKCDDOGJN = new MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN
			{
				AEBGIGLHENM = bAFGDOHJGHK2.AEBGIGLHENM,
				NAEJIDJEDKH = num
			};
			if (DCNCKLOKFJM == FAACMEBJGNH.FailureReady && bAFGDOHJGHK2 == bAFGDOHJGHK && bAFGDOHJGHK2.IEHCJGBNGGE.Count > 0)
			{
				IKGHFAOKOCG iKGHFAOKOCG = bAFGDOHJGHK2.IEHCJGBNGGE.get_Item(0);
				bAFGDOHJGHK2.CFMIKJBCKCD(iKGHFAOKOCG.BJHIGAPDGBP, iKGHFAOKOCG.MNNAJCJBGPO);
				aGPKCDDOGJN.IGKILMKGMBL.Add(new MHFIKIPKGJJ.INDNEIBFNCC.OGFEENHFKCB
				{
					AEBGIGLHENM = iKGHFAOKOCG.BJHIGAPDGBP,
					NAEJIDJEDKH = iKGHFAOKOCG.MNNAJCJBGPO
				});
			}
			mHFIKIPKGJJ.CELBPCHDMMA.Add(aGPKCDDOGJN);
		}
		CDLIFMGPADL.set_Item(MBEJEOAELJK, mHFIKIPKGJJ);
		value.LMGPKPMOCLI(AIHJPFCHABH: true);
		BEHOHADJICK = bAFGDOHJGHK.AEBGIGLHENM;
		return true;
	}

	private void DFDNBMNMBDG()
	{
		foreach (KeyValuePair<uint, GHCJGELIJML> item in MGFIMFLFFCK)
		{
			GHCJGELIJML value = item.Value;
			if (value != null)
			{
				value.LMGPKPMOCLI(AIHJPFCHABH: false);
				for (int i = 0; i < value.CPKAEMIMMKK.Count; i++)
				{
					value.CPKAEMIMMKK.get_Item(i).NHNJKIAMACP(0u);
					value.CPKAEMIMMKK.get_Item(i).CNAEJHKGELK();
				}
			}
		}
	}

	private void EIDAIFAAELJ(GHCJGELIJML NLNIODAMACF, MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN DEFOAMHMDLH)
	{
		for (int i = 0; i < NLNIODAMACF.CPKAEMIMMKK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = NLNIODAMACF.CPKAEMIMMKK.get_Item(i);
			if (bAFGDOHJGHK.AEBGIGLHENM == DEFOAMHMDLH.AEBGIGLHENM)
			{
				bAFGDOHJGHK.NHNJKIAMACP(DEFOAMHMDLH.NAEJIDJEDKH);
				BMEPMMBNOCH(bAFGDOHJGHK, DEFOAMHMDLH.IGKILMKGMBL);
				break;
			}
		}
	}

	public List<GHCJGELIJML> CELHLAAMEDA()
	{
		PIBDCKIMPGC.Clear();
		foreach (KeyValuePair<uint, GHCJGELIJML> item in MGFIMFLFFCK)
		{
			PIBDCKIMPGC.Add(item.Value);
		}
		return PIBDCKIMPGC;
	}

	public bool JOMJFLHBMJD(uint MBEJEOAELJK, uint MDGKPNMCALN, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (!MGFIMFLFFCK.TryGetValue(MBEJEOAELJK, out var value) || value == null || !value.HOAOCHJOAKC(MDGKPNMCALN, out var KLNKAJLCJLM))
		{
			PGJKIKKCAPJ = $"任务或目标不存在: quest={MBEJEOAELJK}, target={MDGKPNMCALN}";
			return false;
		}
		PCKMLDIJOIK(value, null, new HashSet<uint>());
		JBDHAHFLBIB.Remove(MBEJEOAELJK);
		CDLIFMGPADL.Remove(MBEJEOAELJK);
		value.LMGPKPMOCLI(AIHJPFCHABH: false);
		HNDIDCLLKMI(value);
		int num = -1;
		for (int i = 0; i < value.BKACMKKHNOC.Count; i++)
		{
			if (value.BKACMKKHNOC.get_Item(i).AEBGIGLHENM == MDGKPNMCALN)
			{
				num = i;
				break;
			}
		}
		MHFIKIPKGJJ value2 = new MHFIKIPKGJJ
		{
			BJJDGJBHGNC = MBEJEOAELJK
		};
		CDLIFMGPADL.set_Item(MBEJEOAELJK, value2);
		value.LMGPKPMOCLI(AIHJPFCHABH: true);
		for (int j = 0; j < value.CPKAEMIMMKK.Count; j++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = value.CPKAEMIMMKK.get_Item(j);
			uint dEFOAMHMDLH = 0u;
			if (num >= 0)
			{
				if (!bAFGDOHJGHK.BFCPKCNHCAK && BNKDONPPCAA(value.FPCNNLCKPJB, bAFGDOHJGHK.AEBGIGLHENM))
				{
					dEFOAMHMDLH = bAFGDOHJGHK.NAEJIDJEDKH.HDHPJINHOMO;
				}
				else
				{
					int num2 = NFIALIKKEOB(value.BKACMKKHNOC, bAFGDOHJGHK.AEBGIGLHENM);
					if (num2 >= 0 && num2 < num)
					{
						dEFOAMHMDLH = bAFGDOHJGHK.NAEJIDJEDKH.HDHPJINHOMO;
					}
				}
			}
			if (bAFGDOHJGHK == KLNKAJLCJLM)
			{
				dEFOAMHMDLH = 0u;
			}
			IEGHBMMIOCB(value, bAFGDOHJGHK, dEFOAMHMDLH);
		}
		return true;
	}

	public void KLDJICALEHL(KKNKMJONKGF MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			KNGJGKOHOAJ(MJCKAFAFJCH.BJGBJENNIAN?.Clone());
		}
	}

	public bool CHBHOPHEGHL(uint DONIJOKCEHD)
	{
		return JBDHAHFLBIB.Contains(DONIJOKCEHD);
	}

	public void OGOCJGMCCCI(EHLNLGMDLCK DMIPNMCOHFF)
	{
		if (DMIPNMCOHFF == null)
		{
			return;
		}
		for (int i = 0; i < DMIPNMCOHFF.IPGIMOAEKGF.Count; i++)
		{
			JBDHAHFLBIB.Add(DMIPNMCOHFF.IPGIMOAEKGF[i]);
			CDLIFMGPADL.Remove(DMIPNMCOHFF.IPGIMOAEKGF[i]);
			if (MGFIMFLFFCK.TryGetValue(DMIPNMCOHFF.IPGIMOAEKGF[i], out var value))
			{
				value.LMGPKPMOCLI(AIHJPFCHABH: false);
			}
		}
		for (int j = 0; j < DMIPNMCOHFF.BKBOJJGDJMC.Count; j++)
		{
			NAIJFNJFLNK(DMIPNMCOHFF.BKBOJJGDJMC[j]);
		}
	}

	private void IEGHBMMIOCB(GHCJGELIJML NLNIODAMACF, BAFGDOHJGHK IEELGIJIDAL, uint DEFOAMHMDLH)
	{
		IEELGIJIDAL.NHNJKIAMACP(DEFOAMHMDLH);
		if (!CDLIFMGPADL.TryGetValue(NLNIODAMACF.NIGNAOPNOIE, out var value))
		{
			return;
		}
		for (int i = 0; i < value.CELBPCHDMMA.Count; i++)
		{
			if (value.CELBPCHDMMA[i].AEBGIGLHENM == IEELGIJIDAL.AEBGIGLHENM)
			{
				value.CELBPCHDMMA[i].NAEJIDJEDKH = DEFOAMHMDLH;
				return;
			}
		}
		value.CELBPCHDMMA.Add(new MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN
		{
			AEBGIGLHENM = IEELGIJIDAL.AEBGIGLHENM,
			NAEJIDJEDKH = DEFOAMHMDLH
		});
	}

	public bool HJHOLPMFFKA(uint DONIJOKCEHD)
	{
		if (!MGFIMFLFFCK.TryGetValue(DONIJOKCEHD, out var value))
		{
			return false;
		}
		CDLIFMGPADL.Remove(DONIJOKCEHD);
		value.LMGPKPMOCLI(AIHJPFCHABH: false);
		for (int i = 0; i < value.CPKAEMIMMKK.Count; i++)
		{
			value.CPKAEMIMMKK.get_Item(i).NHNJKIAMACP(0u);
			value.CPKAEMIMMKK.get_Item(i).CNAEJHKGELK();
		}
		return true;
	}

	private void PCKMLDIJOIK(GHCJGELIJML NLNIODAMACF, HashSet<uint> LDCCLDJOKLG, HashSet<uint> LGIDOBOFPCG)
	{
		if (NLNIODAMACF == null || !LGIDOBOFPCG.Add(NLNIODAMACF.NIGNAOPNOIE))
		{
			return;
		}
		for (int i = 0; i < NLNIODAMACF.LNJFCHCCFOF.Count; i++)
		{
			uint num = NLNIODAMACF.LNJFCHCCFOF.get_Item(i);
			if (MGFIMFLFFCK.TryGetValue(num, out var value))
			{
				PCKMLDIJOIK(value, LDCCLDJOKLG, LGIDOBOFPCG);
				if (LDCCLDJOKLG == null || !LDCCLDJOKLG.Contains(num))
				{
					JBDHAHFLBIB.Add(num);
					CDLIFMGPADL.Remove(num);
					value.LMGPKPMOCLI(AIHJPFCHABH: false);
				}
			}
		}
	}

	public bool HEHDEEEKPPC(uint MBEJEOAELJK, uint MDGKPNMCALN, uint ADJPNLHAAGF, out uint EDLOJDGCNOB, out string PGJKIKKCAPJ)
	{
		EDLOJDGCNOB = 0u;
		PGJKIKKCAPJ = string.Empty;
		if (ADJPNLHAAGF == 0)
		{
			PGJKIKKCAPJ = "推进数量必须大于 0。";
			return false;
		}
		if (!MGFIMFLFFCK.TryGetValue(MBEJEOAELJK, out var value) || !value.HOAOCHJOAKC(MDGKPNMCALN, out var KLNKAJLCJLM))
		{
			PGJKIKKCAPJ = $"任务或目标不存在: quest={MBEJEOAELJK}, target={MDGKPNMCALN}";
			return false;
		}
		if (!CDLIFMGPADL.ContainsKey(MBEJEOAELJK))
		{
			PGJKIKKCAPJ = $"任务 {MBEJEOAELJK} 尚未在本地初始化为进行中。";
			return false;
		}
		uint num = KLNKAJLCJLM.NAEJIDJEDKH.HDHPJINHOMO;
		if (KLNKAJLCJLM.JNJADJHHPID >= num)
		{
			EDLOJDGCNOB = KLNKAJLCJLM.JNJADJHHPID;
			PGJKIKKCAPJ = $"Target {MDGKPNMCALN} 已完成。";
			return false;
		}
		ulong num2 = (ulong)KLNKAJLCJLM.JNJADJHHPID + (ulong)ADJPNLHAAGF;
		EDLOJDGCNOB = (uint)((num2 >= num) ? num : num2);
		IEGHBMMIOCB(value, KLNKAJLCJLM, EDLOJDGCNOB);
		return true;
	}

	public List<GHCJGELIJML> AMCFJEGCAJC(PABGMDOBDPM DCNCKLOKFJM)
	{
		PIBDCKIMPGC.Clear();
		foreach (KeyValuePair<uint, GHCJGELIJML> item in MGFIMFLFFCK)
		{
			if (item.Value.BFNMHCFDELN == DCNCKLOKFJM)
			{
				PIBDCKIMPGC.Add(item.Value);
			}
		}
		return PIBDCKIMPGC;
	}

	private static BAFGDOHJGHK JKEIEDMMDEM(GHCJGELIJML NLNIODAMACF)
	{
		for (int i = 0; i < NLNIODAMACF.CPKAEMIMMKK.Count; i++)
		{
			if (NLNIODAMACF.CPKAEMIMMKK.get_Item(i).IEHCJGBNGGE.Count > 0)
			{
				return NLNIODAMACF.CPKAEMIMMKK.get_Item(i);
			}
		}
		return null;
	}

	public bool IJLGCHCEAHK(uint DONIJOKCEHD)
	{
		return CDLIFMGPADL.ContainsKey(DONIJOKCEHD);
	}

	public bool FKPGCGJOCME(uint DONIJOKCEHD)
	{
		if (!MGFIMFLFFCK.TryGetValue(DONIJOKCEHD, out var value))
		{
			return false;
		}
		JBDHAHFLBIB.Add(DONIJOKCEHD);
		CDLIFMGPADL.Remove(DONIJOKCEHD);
		value.LMGPKPMOCLI(AIHJPFCHABH: false);
		return true;
	}

	public bool IECPIFHGHOM(uint MBEJEOAELJK, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (!MGFIMFLFFCK.TryGetValue(MBEJEOAELJK, out var value) || value == null)
		{
			PGJKIKKCAPJ = $"任务不存在: {MBEJEOAELJK}";
			return false;
		}
		if (!CDLIFMGPADL.ContainsKey(MBEJEOAELJK))
		{
			PGJKIKKCAPJ = $"任务 {MBEJEOAELJK} 尚未在本地初始化为进行中。";
			return false;
		}
		for (int i = 0; i < value.FPCNNLCKPJB.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = value.FPCNNLCKPJB.get_Item(i);
			if (!bAFGDOHJGHK.BFCPKCNHCAK)
			{
				IEGHBMMIOCB(value, bAFGDOHJGHK, bAFGDOHJGHK.NAEJIDJEDKH.HDHPJINHOMO);
			}
		}
		for (int j = 0; j < value.BKACMKKHNOC.Count; j++)
		{
			BAFGDOHJGHK bAFGDOHJGHK2 = value.BKACMKKHNOC.get_Item(j);
			IEGHBMMIOCB(value, bAFGDOHJGHK2, bAFGDOHJGHK2.NAEJIDJEDKH.HDHPJINHOMO);
		}
		return true;
	}

	private static void BMEPMMBNOCH(BAFGDOHJGHK IEELGIJIDAL, IEnumerable<MHFIKIPKGJJ.INDNEIBFNCC.OGFEENHFKCB> JNLPDOOEADK)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		if (JNLPDOOEADK != null)
		{
			foreach (MHFIKIPKGJJ.INDNEIBFNCC.OGFEENHFKCB item in JNLPDOOEADK)
			{
				if (item != null && IEELGIJIDAL.HCHKODMMPLN(item.AEBGIGLHENM, out var _))
				{
					dictionary.set_Item(item.AEBGIGLHENM, item.NAEJIDJEDKH);
				}
			}
		}
		for (int i = 0; i < IEELGIJIDAL.IEHCJGBNGGE.Count; i++)
		{
			uint num = IEELGIJIDAL.IEHCJGBNGGE.get_Item(i).BJHIGAPDGBP;
			IEELGIJIDAL.CFMIKJBCKCD(num, dictionary.TryGetValue(num, out var value) ? value : 0u);
		}
	}

	private static void HNDIDCLLKMI(GHCJGELIJML NLNIODAMACF)
	{
		for (int i = 0; i < NLNIODAMACF.CPKAEMIMMKK.Count; i++)
		{
			NLNIODAMACF.CPKAEMIMMKK.get_Item(i).NHNJKIAMACP(0u);
			NLNIODAMACF.CPKAEMIMMKK.get_Item(i).CNAEJHKGELK();
			NLNIODAMACF.CPKAEMIMMKK.get_Item(i).EFNODPDPDBH(new FIJPHGPMPIL(0u, NLNIODAMACF.CPKAEMIMMKK.get_Item(i).NAEJIDJEDKH.HDHPJINHOMO));
		}
	}
}

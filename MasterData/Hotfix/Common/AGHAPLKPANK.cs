using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class AGHAPLKPANK<T> : HCEJBJJELAC, GBGKODMIKAO, AGJJAJMOEEO, ADBLGNPIBCJ where T : EKCFANBOHEA
{
	[CompilerGenerated]
	private sealed class LDJDMPJPOGC
	{
		public uint grid;

		internal int JBGPCNIGBLO(EKCFANBOHEA a, EKCFANBOHEA b)
		{
			return a.FFIOMBKBLNI(grid) - b.FFIOMBKBLNI(grid);
		}

		public LDJDMPJPOGC()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	protected INNEPKDCCGK PEIMNEINELE;

	protected int IABEHOBLGNN;

	public int IAFJDOGNNLM => IABEHOBLGNN;

	protected abstract Dictionary<long, T> GHCPDDPBDKG { get; set; }

	protected abstract Dictionary<long, T> PBNCNOGJIMK { get; set; }

	protected abstract Dictionary<int, List<EKCFANBOHEA>> GPHGAJLMAKE { get; set; }

	protected abstract Dictionary<uint, T> BMFADILOAIE { get; set; }

	protected abstract Dictionary<uint, T> KLMNPILLICC { get; set; }

	protected abstract Dictionary<JIOLBPBKNIG, T> KJLJEFCPKEF { get; set; }

	protected abstract Dictionary<uint, List<T>> LEMOLMPNLJH { get; set; }

	protected abstract Dictionary<uint, JNBCJCLLOFI> APIDNGCKOAA { get; set; }

	public IReadOnlyDictionary<long, T> IINLELPBAPI => GHCPDDPBDKG;

	public IReadOnlyDictionary<uint, T> JDMLLGALGAL => BMFADILOAIE;

	private void IHBIPMAGBAI(T FGKOBABLIJG, bool NCONIFMDEFN = true)
	{
		if (!GHCPDDPBDKG.ContainsKey(FGKOBABLIJG.GPNEDNDNELJ))
		{
			GHCPDDPBDKG.Add(FGKOBABLIJG.GPNEDNDNELJ, FGKOBABLIJG);
		}
		else
		{
			NKPCJIMOOLG.HCACLDKOOCC($"m_GridCoverObjects ContainsKey {FGKOBABLIJG.GPNEDNDNELJ}");
		}
		if (!BMFADILOAIE.ContainsKey(FGKOBABLIJG.EGFEGPBOOPE))
		{
			BMFADILOAIE.Add(FGKOBABLIJG.EGFEGPBOOPE, FGKOBABLIJG);
		}
		else if (NCONIFMDEFN)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"m_GridCoverObjectsForGUID ContainsKey {FGKOBABLIJG.EGFEGPBOOPE}");
		}
		if (!FGKOBABLIJG.MAOAIACCANA)
		{
			if (!PBNCNOGJIMK.ContainsKey(FGKOBABLIJG.GPNEDNDNELJ))
			{
				PBNCNOGJIMK.Add(FGKOBABLIJG.GPNEDNDNELJ, FGKOBABLIJG);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"m_EmptyCoverObjects ContainsKey {FGKOBABLIJG.GPNEDNDNELJ}");
			}
		}
		if (!GPHGAJLMAKE.TryGetValue(FGKOBABLIJG.MBKFGKEGDKO, out var value))
		{
			value = global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.BPNNBLKPKGL();
			GPHGAJLMAKE.Add(FGKOBABLIJG.MBKFGKEGDKO, value);
		}
		value.Add(FGKOBABLIJG);
	}

	private void HFFPMKOHIKM(T MMOHFEEAEBN, JIOLBPBKNIG AJHEJJCKGMP)
	{
		KJLJEFCPKEF.Add(AJHEJJCKGMP, MMOHFEEAEBN);
		uint bMIIGAFHLBN = MMOHFEEAEBN.LLKEKCFKIME[0].BMIIGAFHLBN;
		List<T> list = NOALNHBLECI(bMIIGAFHLBN);
		uint num = ((bMIIGAFHLBN == AJHEJJCKGMP.PHEDDMOBEBD) ? AJHEJJCKGMP.DKLDMOIJKBG : AJHEJJCKGMP.PHEDDMOBEBD);
		if (bMIIGAFHLBN != num)
		{
			PHIKKEPADGA pHIKKEPADGA = FJFPBNGMIDK.HJGCCNLPFKH(bMIIGAFHLBN, num);
			list.set_Item((int)pHIKKEPADGA, MMOHFEEAEBN);
			if (MMOHFEEAEBN.LLKEKCFKIME.Length > 1)
			{
				List<T> list2 = NOALNHBLECI(num);
				PHIKKEPADGA index = FJFPBNGMIDK.FMCFDNGMLGC(pHIKKEPADGA);
				list2.set_Item((int)index, MMOHFEEAEBN);
			}
		}
	}

	public bool KDHCHGKPFAD(uint HBHJPAJAFIH)
	{
		if (KLMNPILLICC.TryGetValue(HBHJPAJAFIH, out var value))
		{
			return !value.COOBGELKIEI;
		}
		if (LEMOLMPNLJH.TryGetValue(HBHJPAJAFIH, out var value2))
		{
			foreach (T item in value2)
			{
				if (item != null && !item.COOBGELKIEI)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool EKCGLNHHPGD(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out T ODGIBDIELGO)
	{
		if (LEMOLMPNLJH.TryGetValue(JCMPGFFGENB, out var value))
		{
			ODGIBDIELGO = value.get_Item((int)JHFANBOIACB);
			return ODGIBDIELGO != null;
		}
		ODGIBDIELGO = default;
		return false;
	}

	public void FMNNBHLFLLL(T FGKOBABLIJG)
	{
		if (!FGKOBABLIJG.MAOAIACCANA == PBNCNOGJIMK.ContainsKey(FGKOBABLIJG.GPNEDNDNELJ))
		{
			return;
		}
		if (FGKOBABLIJG.MAOAIACCANA)
		{
			if (FGKOBABLIJG.MIEDEBMLGDC == PPDNHDBFLLD.CenterCover)
			{
				KLMNPILLICC.Add(FGKOBABLIJG.LLKEKCFKIME[0].BMIIGAFHLBN, FGKOBABLIJG);
			}
			else if (FGKOBABLIJG.MIEDEBMLGDC == PPDNHDBFLLD.EdgeCover)
			{
				JIOLBPBKNIG aJHEJJCKGMP = FJFPBNGMIDK.FMCFKCAAGAP(FGKOBABLIJG);
				HFFPMKOHIKM(FGKOBABLIJG, aJHEJJCKGMP);
			}
			PBNCNOGJIMK.Remove(FGKOBABLIJG.GPNEDNDNELJ);
		}
		else
		{
			if (FGKOBABLIJG.MIEDEBMLGDC == PPDNHDBFLLD.CenterCover)
			{
				KLMNPILLICC.Remove(FGKOBABLIJG.LLKEKCFKIME[0].BMIIGAFHLBN);
			}
			else if (FGKOBABLIJG.MIEDEBMLGDC == PPDNHDBFLLD.EdgeCover)
			{
				FBKJGGFDBOL(FGKOBABLIJG);
			}
			PBNCNOGJIMK.Add(FGKOBABLIJG.GPNEDNDNELJ, FGKOBABLIJG);
		}
		IABEHOBLGNN++;
	}

	public bool NBCIKMCKILA(uint HBHJPAJAFIH)
	{
		foreach (KeyValuePair<long, T> item in PBNCNOGJIMK)
		{
			if (item.Value.MIEDEBMLGDC != PPDNHDBFLLD.EdgeCover)
			{
				continue;
			}
			HNBPNAEGPEP[] array = item.Value.LLKEKCFKIME;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].BMIIGAFHLBN == HBHJPAJAFIH)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void LNEDOPHCIOM(T KOEGEALHCLK)
	{
		KLMNPILLICC.Remove(KOEGEALHCLK.LLKEKCFKIME[0].BMIIGAFHLBN);
		ABJOLPKKEGA(KOEGEALHCLK);
		IABEHOBLGNN++;
	}

	public bool PNHJJGEINKO(uint HBHJPAJAFIH, out EKCFANBOHEA PDDNCBMGJHJ)
	{
		if (KLMNPILLICC.TryGetValue(HBHJPAJAFIH, out var value))
		{
			PDDNCBMGJHJ = value;
			return true;
		}
		PDDNCBMGJHJ = null;
		return false;
	}

	public bool DPJAOOCAANP(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out T ODGIBDIELGO)
	{
		if (EKCGLNHHPGD(JCMPGFFGENB, JHFANBOIACB, out ODGIBDIELGO))
		{
			return true;
		}
		foreach (KeyValuePair<long, T> item in PBNCNOGJIMK)
		{
			if (item.Value.MIEDEBMLGDC != PPDNHDBFLLD.EdgeCover)
			{
				continue;
			}
			HNBPNAEGPEP[] array = item.Value.LLKEKCFKIME;
			for (int i = 0; i < array.Length; i++)
			{
				HNBPNAEGPEP hNBPNAEGPEP = array[i];
				if (hNBPNAEGPEP.BMIIGAFHLBN == JCMPGFFGENB && hNBPNAEGPEP.ABJMHMEFHOE == JHFANBOIACB)
				{
					ODGIBDIELGO = item.Value;
					return true;
				}
			}
		}
		return false;
	}

	public void NOALNHBLECI(uint JCMPGFFGENB, List<EKCFANBOHEA> FCFIEGGCCGG, bool HDLBLNMJEIF = false)
	{
		LDJDMPJPOGC CS_0024_003C_003E8__locals4 = new LDJDMPJPOGC();
		CS_0024_003C_003E8__locals4.grid = JCMPGFFGENB;
		if (LEMOLMPNLJH.TryGetValue(CS_0024_003C_003E8__locals4.grid, out var value))
		{
			foreach (T item in value)
			{
				if (item != null)
				{
					FCFIEGGCCGG.Add(item);
				}
			}
		}
		if (HDLBLNMJEIF)
		{
			BOEOHOCBNND.BMFMGKKPNFG(FCFIEGGCCGG, (EKCFANBOHEA a, EKCFANBOHEA b) => a.FFIOMBKBLNI(CS_0024_003C_003E8__locals4.grid) - b.FFIOMBKBLNI(CS_0024_003C_003E8__locals4.grid));
		}
	}

	private List<T> NOALNHBLECI(uint JCMPGFFGENB)
	{
		if (!LEMOLMPNLJH.TryGetValue(JCMPGFFGENB, out var value))
		{
			value = new List<T>
			{
				default,
				default,
				default,
				default
			};
			LEMOLMPNLJH.Add(JCMPGFFGENB, value);
		}
		return value;
	}

	public void KAJECDMOBLH(T MMOHFEEAEBN, JIOLBPBKNIG AJHEJJCKGMP, bool NCONIFMDEFN = true)
	{
		IHBIPMAGBAI(MMOHFEEAEBN, NCONIFMDEFN);
		if (MMOHFEEAEBN.MAOAIACCANA)
		{
			HFFPMKOHIKM(MMOHFEEAEBN, AJHEJJCKGMP);
		}
	}

	public void NIJCKENBIHJ()
	{
		if (GPHGAJLMAKE != null)
		{
			foreach (KeyValuePair<int, List<EKCFANBOHEA>> item in GPHGAJLMAKE)
			{
				item.Value.Clear();
				global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.ReleaseGlobal(item.Value);
			}
			GPHGAJLMAKE.Clear();
		}
		GHCPDDPBDKG?.Clear();
		BMFADILOAIE?.Clear();
		KLMNPILLICC?.Clear();
		KJLJEFCPKEF?.Clear();
		LEMOLMPNLJH?.Clear();
		APIDNGCKOAA?.Clear();
		PBNCNOGJIMK?.Clear();
	}

	public bool MCFGFBNCNHD(uint HBHJPAJAFIH)
	{
		if (KLMNPILLICC.TryGetValue(HBHJPAJAFIH, out var value))
		{
			return value.COOBGELKIEI;
		}
		if (LEMOLMPNLJH.TryGetValue(HBHJPAJAFIH, out var value2))
		{
			foreach (T item in value2)
			{
				if (item != null && item.COOBGELKIEI)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool GNNOHOLMCOD(uint HBHJPAJAFIH)
	{
		foreach (KeyValuePair<long, T> item in PBNCNOGJIMK)
		{
			if (item.Value.MIEDEBMLGDC == PPDNHDBFLLD.CenterCover && item.Value.LLKEKCFKIME[0].BMIIGAFHLBN == HBHJPAJAFIH)
			{
				return true;
			}
		}
		return false;
	}

	public IReadOnlyList<EKCFANBOHEA> ELKPGCCHDKL(int DONIJOKCEHD)
	{
		if (GPHGAJLMAKE.TryGetValue(DONIJOKCEHD, out var value))
		{
			return value;
		}
		return Array.Empty<EKCFANBOHEA>();
	}

	public void FLHKIEGHIBA(NCNLJOAEJGK AHPBDLGGLLM, PJMCJFAEDFP MCFCFONAKIL)
	{
		for (PHIKKEPADGA pHIKKEPADGA = PHIKKEPADGA.eLeft; pHIKKEPADGA < PHIKKEPADGA.eNum; pHIKKEPADGA++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EGBAEEOLIMJ(AHPBDLGGLLM, pHIKKEPADGA);
			if (nCNLJOAEJGK != null && KBIKDFPICMO(nCNLJOAEJGK.GPNEDNDNELJ, GLOHNDDICHG.AKDGIOJOCBG(AHPBDLGGLLM.DNDDFBCEICN - nCNLJOAEJGK.DNDDFBCEICN), out var _))
			{
				bool flag = AHPBDLGGLLM.HIIPEIBDAAI(nCNLJOAEJGK);
				List<T> list = NOALNHBLECI(AHPBDLGGLLM.GPNEDNDNELJ);
				List<T> list2 = NOALNHBLECI(nCNLJOAEJGK.GPNEDNDNELJ);
				list.set_Item((int)pHIKKEPADGA, flag ? list2.get_Item((int)FJFPBNGMIDK.LLDMJDCDFDC(pHIKKEPADGA)) : default(T));
			}
		}
	}

	public bool KBIKDFPICMO(uint OGGDADCDNOP, uint KGDLJMDFCPI, out EKCFANBOHEA PDDNCBMGJHJ)
	{
		if (KJLJEFCPKEF.TryGetValue(new JIOLBPBKNIG(OGGDADCDNOP, KGDLJMDFCPI), out var value))
		{
			PDDNCBMGJHJ = value;
			return true;
		}
		PDDNCBMGJHJ = null;
		return false;
	}

	public void NLOOBNJEODE(T KOEGEALHCLK, bool NCONIFMDEFN = true)
	{
		IHBIPMAGBAI(KOEGEALHCLK, NCONIFMDEFN);
		if (KOEGEALHCLK.MAOAIACCANA)
		{
			if (!KLMNPILLICC.ContainsKey(KOEGEALHCLK.LLKEKCFKIME[0].BMIIGAFHLBN))
			{
				KLMNPILLICC.Add(KOEGEALHCLK.LLKEKCFKIME[0].BMIIGAFHLBN, KOEGEALHCLK);
			}
			else
			{
				KLMNPILLICC.set_Item(KOEGEALHCLK.LLKEKCFKIME[0].BMIIGAFHLBN, KOEGEALHCLK);
			}
		}
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, ONHANBNKLAP(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	private void FBKJGGFDBOL(T MMOHFEEAEBN)
	{
		HNBPNAEGPEP hNBPNAEGPEP = MMOHFEEAEBN.LLKEKCFKIME[0];
		NOALNHBLECI(hNBPNAEGPEP.BMIIGAFHLBN).set_Item((int)hNBPNAEGPEP.ABJMHMEFHOE, default(T));
		if (MMOHFEEAEBN.LLKEKCFKIME.Length > 1)
		{
			HNBPNAEGPEP hNBPNAEGPEP2 = MMOHFEEAEBN.LLKEKCFKIME[1];
			NOALNHBLECI(hNBPNAEGPEP2.BMIIGAFHLBN).set_Item((int)hNBPNAEGPEP2.ABJMHMEFHOE, default(T));
		}
		else if (MMOHFEEAEBN.LLKEKCFKIME.Length == 1)
		{
			PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.NKGFNBPBCGI<MHGNBDFBDCB>().ICELANLPIMM(hNBPNAEGPEP.BMIIGAFHLBN);
			if (pJMCJFAEDFP != null)
			{
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.BOGCIJHBKPK(pJMCJFAEDFP.EFNOKNLJFLE(hNBPNAEGPEP.BMIIGAFHLBN), hNBPNAEGPEP.ABJMHMEFHOE);
				if (nCNLJOAEJGK != null)
				{
					NOALNHBLECI(nCNLJOAEJGK.GPNEDNDNELJ).set_Item((int)FJFPBNGMIDK.LLDMJDCDFDC(hNBPNAEGPEP.ABJMHMEFHOE), default(T));
				}
			}
		}
		JIOLBPBKNIG key = FJFPBNGMIDK.FMCFKCAAGAP(MMOHFEEAEBN);
		KJLJEFCPKEF.Remove(key);
	}

	protected AGHAPLKPANK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public void LJKBCEOCMCH(T CNIKPAFMCLK, long IHCHOJFOAAJ, uint HBHJPAJAFIH, uint OGJCPNODNPN)
	{
		if (!APIDNGCKOAA.TryGetValue(HBHJPAJAFIH, out var value) || value.NKIHHKCEDHC != OGJCPNODNPN)
		{
			value = new JNBCJCLLOFI(IHCHOJFOAAJ, HBHJPAJAFIH, OGJCPNODNPN);
			APIDNGCKOAA.set_Item(HBHJPAJAFIH, value);
			IHBIPMAGBAI(CNIKPAFMCLK, NCONIFMDEFN: false);
		}
	}

	public bool PPPNJMKFDJB(uint HBHJPAJAFIH)
	{
		if (LEMOLMPNLJH.TryGetValue(HBHJPAJAFIH, out var value))
		{
			foreach (T item in value)
			{
				if (item != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool KBIKDFPICMO(uint JCMPGFFGENB, BCMOLLNFFII ONIMFFHEJJI, out EKCFANBOHEA PDDNCBMGJHJ)
	{
		return KBIKDFPICMO(JCMPGFFGENB, FJFPBNGMIDK.EDLCIHKAKGA(ONIMFFHEJJI), out PDDNCBMGJHJ);
	}

	public virtual void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC;
	}

	public bool NBCIKMCKILA(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB)
	{
		foreach (KeyValuePair<long, T> item in PBNCNOGJIMK)
		{
			if (item.Value.MIEDEBMLGDC != PPDNHDBFLLD.EdgeCover)
			{
				continue;
			}
			HNBPNAEGPEP[] array = item.Value.LLKEKCFKIME;
			for (int i = 0; i < array.Length; i++)
			{
				HNBPNAEGPEP hNBPNAEGPEP = array[i];
				if (hNBPNAEGPEP.BMIIGAFHLBN == JCMPGFFGENB && hNBPNAEGPEP.ABJMHMEFHOE == JHFANBOIACB)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void BIDHNPPLIHH(T MMOHFEEAEBN)
	{
		FBKJGGFDBOL(MMOHFEEAEBN);
		ABJOLPKKEGA(MMOHFEEAEBN);
	}

	public virtual void Release()
	{
		NIJCKENBIHJ();
		GHCPDDPBDKG = null;
		GPHGAJLMAKE = null;
		BMFADILOAIE = null;
		KLMNPILLICC = null;
		PBNCNOGJIMK = null;
		KJLJEFCPKEF = null;
		LEMOLMPNLJH = null;
		APIDNGCKOAA = null;
		IABEHOBLGNN++;
	}

	public EKCFANBOHEA HEONOLNPPJC(uint HBHJPAJAFIH, uint OGJCPNODNPN)
	{
		if (!APIDNGCKOAA.TryGetValue(HBHJPAJAFIH, out var value) || value.NKIHHKCEDHC != OGJCPNODNPN)
		{
			if (value == null)
			{
				value = new JNBCJCLLOFI(HBHJPAJAFIH, OGJCPNODNPN);
			}
			else
			{
				value.JBNLOBHIONN(OGJCPNODNPN);
			}
			APIDNGCKOAA.set_Item(HBHJPAJAFIH, value);
		}
		return value;
	}

	public bool KBIKDFPICMO(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out EKCFANBOHEA PDDNCBMGJHJ)
	{
		if (LEMOLMPNLJH.TryGetValue(JCMPGFFGENB, out var value))
		{
			PDDNCBMGJHJ = value.get_Item((int)JHFANBOIACB);
			return PDDNCBMGJHJ != null;
		}
		PDDNCBMGJHJ = null;
		return false;
	}

	public EKCFANBOHEA IOEFDHAJLCE(long IHCHOJFOAAJ)
	{
		GHCPDDPBDKG.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public MHBELFCGHBP ONHANBNKLAP(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new MHBELFCGHBP
		{
			PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE),
			IABEHOBLGNN = IABEHOBLGNN
		};
	}

	public bool PDBOGHDKNJB(uint JCMPGFFGENB, out T ODGIBDIELGO)
	{
		return KLMNPILLICC.TryGetValue(JCMPGFFGENB, out ODGIBDIELGO);
	}

	public void NDMJLJJFNOI()
	{
		IABEHOBLGNN++;
	}

	public bool GGAOIALFAJE(uint JCMPGFFGENB, out T ODGIBDIELGO)
	{
		if (PDBOGHDKNJB(JCMPGFFGENB, out ODGIBDIELGO))
		{
			return true;
		}
		foreach (KeyValuePair<long, T> item in PBNCNOGJIMK)
		{
			if (item.Value.MIEDEBMLGDC != PPDNHDBFLLD.CenterCover)
			{
				continue;
			}
			HNBPNAEGPEP[] array = item.Value.LLKEKCFKIME;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].BMIIGAFHLBN == JCMPGFFGENB)
				{
					ODGIBDIELGO = item.Value;
					return true;
				}
			}
		}
		return false;
	}

	public EKCFANBOHEA HEONOLNPPJC(uint HBHJPAJAFIH)
	{
		if (APIDNGCKOAA.TryGetValue(HBHJPAJAFIH, out var value))
		{
			return value;
		}
		return null;
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		PEIMNEINELE = null;
		IABEHOBLGNN = 0;
	}

	public bool KOEALMIMPHH(uint HBHJPAJAFIH, out EKCFANBOHEA PDDNCBMGJHJ)
	{
		foreach (KeyValuePair<long, T> item in PBNCNOGJIMK)
		{
			if (item.Value.MIEDEBMLGDC == PPDNHDBFLLD.CenterCover && item.Value.LLKEKCFKIME[0].BMIIGAFHLBN == HBHJPAJAFIH)
			{
				PDDNCBMGJHJ = item.Value;
				return true;
			}
		}
		PDDNCBMGJHJ = null;
		return false;
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<MHBELFCGHBP>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public void LJKBCEOCMCH(long IHCHOJFOAAJ, uint HBHJPAJAFIH, uint OGJCPNODNPN)
	{
		if (!APIDNGCKOAA.TryGetValue(HBHJPAJAFIH, out var value) || value.NKIHHKCEDHC != OGJCPNODNPN)
		{
			if (value != null)
			{
				value.JIOGJAIEDCC(IHCHOJFOAAJ);
				value.JBNLOBHIONN(OGJCPNODNPN);
			}
			else
			{
				value = new JNBCJCLLOFI(IHCHOJFOAAJ, HBHJPAJAFIH, OGJCPNODNPN);
			}
			APIDNGCKOAA.set_Item(HBHJPAJAFIH, value);
		}
	}

	public bool FNNNDCOOGLJ(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out EKCFANBOHEA PDDNCBMGJHJ)
	{
		foreach (KeyValuePair<long, T> item in PBNCNOGJIMK)
		{
			if (item.Value.MIEDEBMLGDC != PPDNHDBFLLD.EdgeCover)
			{
				continue;
			}
			HNBPNAEGPEP[] array = item.Value.LLKEKCFKIME;
			for (int i = 0; i < array.Length; i++)
			{
				HNBPNAEGPEP hNBPNAEGPEP = array[i];
				if (hNBPNAEGPEP.BMIIGAFHLBN == JCMPGFFGENB && hNBPNAEGPEP.ABJMHMEFHOE == JHFANBOIACB)
				{
					PDDNCBMGJHJ = item.Value;
					return true;
				}
			}
		}
		PDDNCBMGJHJ = null;
		return false;
	}

	public bool IELDPCDONIK(uint HBHJPAJAFIH)
	{
		return KLMNPILLICC.ContainsKey(HBHJPAJAFIH);
	}

	public bool PPPNJMKFDJB(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB)
	{
		if (LEMOLMPNLJH.TryGetValue(JCMPGFFGENB, out var value))
		{
			return value.get_Item((int)JHFANBOIACB) != null;
		}
		return false;
	}

	protected void KDDHKNKGMEJ(in MHBELFCGHBP HBDNALHJFHC, EEOOCJKKFLF MLJAAIOBKGA)
	{
		PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(HBDNALHJFHC.PEIMNEINELE);
		IABEHOBLGNN = HBDNALHJFHC.IABEHOBLGNN;
	}

	private void ABJOLPKKEGA(T FGKOBABLIJG)
	{
		GHCPDDPBDKG.Remove(FGKOBABLIJG.GPNEDNDNELJ);
		BMFADILOAIE.Remove(FGKOBABLIJG.EGFEGPBOOPE);
		PBNCNOGJIMK.Remove(FGKOBABLIJG.GPNEDNDNELJ);
		if (GPHGAJLMAKE.TryGetValue(FGKOBABLIJG.MBKFGKEGDKO, out var value))
		{
			value.Remove(FGKOBABLIJG);
			_ = value.Count;
			global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.ReleaseGlobal(value);
			GPHGAJLMAKE.Remove(FGKOBABLIJG.MBKFGKEGDKO);
		}
	}

	public T EBBJKAIHLHO(long IHCHOJFOAAJ)
	{
		GHCPDDPBDKG.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}
}

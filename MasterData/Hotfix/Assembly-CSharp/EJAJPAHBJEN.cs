using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

internal static class EJAJPAHBJEN
{
	[CompilerGenerated]
	private sealed class KEGGMIPIMIJ
	{
		public DMKADGNKAHF attributes;

		public DMKADGNKAHF runtimeAttributes;

		public KEGGMIPIMIJ()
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

		internal int? NPNKCCBKCPE(KPNIDJECOML attrType)
		{
			return DEFGDNFAHNL(attributes, attrType, runtimeAttributes != null);
		}
	}

	private static void NOMGIGEHDNL(ICollection<GHFJBDFJMEM> PLDNADKNAIA, uint CMIJCFHPPEM)
	{
		if (CMIJCFHPPEM != 0)
		{
			AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM);
			if (dataById != null)
			{
				PLDNADKNAIA.Add(new GHFJBDFJMEM(CMIJCFHPPEM, dataById.MOLMKCBPIAH?.EFBNCCHMFCE, dataById.LFGKLDPELDJ?.EFBNCCHMFCE));
			}
		}
	}

	private static string IOFNKEPGDLM(IReadOnlyList<LEANIKHENJN> NFKHNKCGMMP)
	{
		if (NFKHNKCGMMP.Count == 0 || !NFKHNKCGMMP.get_Item(0).AHKDFDHOCED || NFKHNKCGMMP.get_Item(0).ABIBHIOHHEL == 0)
		{
			return string.Empty;
		}
		CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(NFKHNKCGMMP.get_Item(0).ABIBHIOHHEL);
		if (dataById?.JECGNLBOHDK == null || dataById.JECGNLBOHDK.Count == 0)
		{
			return string.Empty;
		}
		return LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(dataById.JECGNLBOHDK[0])?.MOLMKCBPIAH?.EFBNCCHMFCE ?? string.Empty;
	}

	private static GDFLOOPKHLF LNKPBAOOBCL(uint LALKNDJHFJA, string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		return new GDFLOOPKHLF(LALKNDJHFJA, IMBDBDFDNLH, 0u, 0u, LOFOELMBDBM, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)LALKNDJHFJA, IMBDBDFDNLH), string.Empty);
	}

	private static IReadOnlyList<GHFJBDFJMEM> FEADLLMJJGO(uint CMIJCFHPPEM)
	{
		List<GHFJBDFJMEM> list = new List<GHFJBDFJMEM>();
		NOMGIGEHDNL(list, CMIJCFHPPEM);
		return list;
	}

	internal static int? DEFGDNFAHNL(DMKADGNKAHF DCIAPEFGHDL, KPNIDJECOML OLLFOONEOBL, bool NIOFEHALBOA)
	{
		if (!DCIAPEFGHDL.HJIKLJHBBCE((int)OLLFOONEOBL))
		{
			return null;
		}
		return NIOFEHALBOA ? DCIAPEFGHDL.JOKJKBCBJAG((int)OLLFOONEOBL) : FLMECONOJPA.BDCJABPHONE(DCIAPEFGHDL, OLLFOONEOBL);
	}

	private static IReadOnlyList<LEANIKHENJN> GCNOGMFBGKN(uint INJCHNFONDA, FGIOKKHPEEG PICBEFOMNIB)
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance != null && Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(INJCHNFONDA);
		int num = (flag ? MHJIIPMGNOD.NLFJOMJLAKP() : MHJIIPMGNOD.ICBGDMFOPCH());
		List<LEANIKHENJN> list = new List<LEANIKHENJN>(num);
		for (int i = 0; i < num; i++)
		{
			LCBANOFJPJE lCBANOFJPJE = (LCBANOFJPJE)i;
			HIHIFAFGBPG oEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
			if (PICBEFOMNIB != null && PICBEFOMNIB.NGHAKBKGOLE(lCBANOFJPJE, out var MJCKAFAFJCH))
			{
				oEDJAIAEONJ = MJCKAFAFJCH.HLBEMDFFEFE;
			}
			bool eOKNKNBAMJD = BNGIIKOMADA.LMBCAJLGMPM(INJCHNFONDA, lCBANOFJPJE, out var _);
			bool aNIGFJEMAFD = MHJIIPMGNOD.LMPKJCMNIEN(INJCHNFONDA, i, out var _);
			list.Add(new LEANIKHENJN(lCBANOFJPJE, oEDJAIAEONJ, eOKNKNBAMJD, aNIGFJEMAFD, flag && lCBANOFJPJE == LCBANOFJPJE.Slot0, BNGIIKOMADA.EOCOHDKLMGK(INJCHNFONDA, lCBANOFJPJE)));
		}
		return list;
	}

	public static bool PFMOKNBCNKK(uint INJCHNFONDA, uint DNMCDPDMKCM, int BGDOLMNJGOA, FGIOKKHPEEG PICBEFOMNIB, out KMIIMDPMFPJ IJGCFGNDKJK, Dictionary<int, int> PNOCMCFAPOP = null, DMKADGNKAHF BGJMFDGFFPN = null, IReadOnlyDictionary<uint, uint> NLONLLFJOEJ = null)
	{
		IJGCFGNDKJK = null;
		if (INJCHNFONDA == 0 || (PICBEFOMNIB != null && PICBEFOMNIB.CMAPDLIOADJ != BGDOLMNJGOA))
		{
			return false;
		}
		uint cMIJCFHPPEM = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(INJCHNFONDA, ignoreEmpty: true)?.KNBHFLHNPHF ?? 0;
		IReadOnlyList<LEANIKHENJN> nFKHNKCGMMP = GCNOGMFBGKN(INJCHNFONDA, PICBEFOMNIB);
		IJGCFGNDKJK = new KMIIMDPMFPJ(INJCHNFONDA, BGDOLMNJGOA, nFKHNKCGMMP, BGHMMDAIJBG(INJCHNFONDA, DNMCDPDMKCM, PICBEFOMNIB, PNOCMCFAPOP, BGJMFDGFFPN, NLONLLFJOEJ), FEADLLMJJGO(cMIJCFHPPEM), IMABKPEHCFI(nFKHNKCGMMP), IOFNKEPGDLM(nFKHNKCGMMP));
		return true;
	}

	private static IReadOnlyList<GHFJBDFJMEM> IMABKPEHCFI(IReadOnlyList<LEANIKHENJN> NFKHNKCGMMP)
	{
		List<GHFJBDFJMEM> list = new List<GHFJBDFJMEM>();
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(NFKHNKCGMMP.get_Item(i).ABIBHIOHHEL);
			if (dataById?.JECGNLBOHDK != null)
			{
				for (int j = 0; j < dataById.JECGNLBOHDK.Count; j++)
				{
					NOMGIGEHDNL(list, dataById.JECGNLBOHDK[j]);
				}
			}
		}
		return list;
	}

	public static IReadOnlyList<GDFLOOPKHLF> BGHMMDAIJBG(uint INJCHNFONDA, uint DNMCDPDMKCM, FGIOKKHPEEG PICBEFOMNIB, Dictionary<int, int> PNOCMCFAPOP = null, DMKADGNKAHF BGJMFDGFFPN = null, IReadOnlyDictionary<uint, uint> NLONLLFJOEJ = null)
	{
		KEGGMIPIMIJ CS_0024_003C_003E8__locals5 = new KEGGMIPIMIJ();
		CS_0024_003C_003E8__locals5.runtimeAttributes = BGJMFDGFFPN;
		List<HEOKCNMKBJH> bGEBNFNDGLK = MHJIIPMGNOD.KKBNIOHGBJE();
		CS_0024_003C_003E8__locals5.attributes = CS_0024_003C_003E8__locals5.runtimeAttributes ?? NFJJHAGJLPN(INJCHNFONDA, DNMCDPDMKCM, PICBEFOMNIB, PNOCMCFAPOP, bGEBNFNDGLK, NLONLLFJOEJ);
		List<MHJIIPMGNOD.KHCACHCHBKD> list = new List<MHJIIPMGNOD.KHCACHCHBKD>();
		MHJIIPMGNOD.IJOJPIAOPKE(bGEBNFNDGLK, (KPNIDJECOML attrType) => DEFGDNFAHNL(CS_0024_003C_003E8__locals5.attributes, attrType, CS_0024_003C_003E8__locals5.runtimeAttributes != null), list);
		MHJIIPMGNOD.LMALPLIFEDJ(list);
		List<GDFLOOPKHLF> list2 = new List<GDFLOOPKHLF>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			MHJIIPMGNOD.KHCACHCHBKD kHCACHCHBKD = list.get_Item(num);
			list2.Add(LNKPBAOOBCL(kHCACHCHBKD.DLKKBCBFDIO.IHCHOJFOAAJ, kHCACHCHBKD.DLKKBCBFDIO.LNCOPPOEFLL?.EFBNCCHMFCE, kHCACHCHBKD.DNKINNAGKKE));
		}
		return list2;
	}

	private static Dictionary<int, int> ENNKOOILMIC(uint INJCHNFONDA, FGIOKKHPEEG PICBEFOMNIB)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (PICBEFOMNIB == null)
		{
			return dictionary;
		}
		NJEDNGHNLKB nJEDNGHNLKB = new NJEDNGHNLKB
		{
			LPPNHNIELOA = INJCHNFONDA,
			PEHCALJNMGF = new HEKAMPMHNIM()
		};
		IReadOnlyList<NECLILPFLMN> readOnlyList = PICBEFOMNIB.CGEIPFNNNGC;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			nJEDNGHNLKB.PEHCALJNMGF.AMOLAHHJGOH.Add(new PDGMKLNKBLL
			{
				IMCLALOFABK = ELDKNEJKGPD.IFDFIEDLHFN(readOnlyList.get_Item(i).HLBEMDFFEFE)
			});
		}
		MHJIIPMGNOD.CGKPFLCJPNO(nJEDNGHNLKB, dictionary);
		return dictionary;
	}

	private static DMKADGNKAHF NFJJHAGJLPN(uint INJCHNFONDA, uint DNMCDPDMKCM, FGIOKKHPEEG PICBEFOMNIB, Dictionary<int, int> PNOCMCFAPOP, IList<HEOKCNMKBJH> BGEBNFNDGLK, IReadOnlyDictionary<uint, uint> NLONLLFJOEJ)
	{
		Dictionary<int, int> dictionary = ENNKOOILMIC(INJCHNFONDA, PICBEFOMNIB);
		if (PNOCMCFAPOP != null)
		{
			foreach (KeyValuePair<int, int> item in PNOCMCFAPOP)
			{
				dictionary.TryGetValue(item.Key, out var value);
				dictionary.set_Item(item.Key, value + item.Value);
			}
		}
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		for (int i = 0; i < BGEBNFNDGLK.Count; i++)
		{
			int num = (int)BGEBNFNDGLK.get_Item(i).IHCHOJFOAAJ;
			int iMBDBDFDNLH = MHJIIPMGNOD.FMFEJKHHCAE(INJCHNFONDA, (KPNIDJECOML)num, DNMCDPDMKCM);
			iMBDBDFDNLH = AHMHPBHMAMM.JGKMGDHCKBG(iMBDBDFDNLH, (uint)num, NLONLLFJOEJ);
			if (dictionary.TryGetValue(num, out var value2))
			{
				iMBDBDFDNLH += value2;
				dictionary.Remove(num);
			}
			dMKADGNKAHF.JAIJAOGNCNJ(num, iMBDBDFDNLH, GBCCFMNBJAG.Equip);
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			dMKADGNKAHF.JAIJAOGNCNJ(item2.Key, item2.Value, GBCCFMNBJAG.Equip);
		}
		return dMKADGNKAHF;
	}
}

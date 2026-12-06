using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using GF2.Battle.Meta;
using GF2.Data;

internal class EHIBOLNPKAD : global::CFILPADODBN<KCBGKGAINJM, IAJLDOBKEIN>, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NEPACMEKMEM
	{
		public bool collectMsg;

		public CNNMCGMNMIJ collectSys;

		public IAJLDOBKEIN settlement;

		public GPCIGLFGLEC casterAttr;
	}

	private static DevelopProperty BFFPEAFIIKD(DevelopProperty HNNMOMAKMBJ)
	{
		return HNNMOMAKMBJ switch
		{
			DevelopProperty.MaxHp => DevelopProperty.Hp, 
			DevelopProperty.MaxWillValue => DevelopProperty.WillValue, 
			_ => DevelopProperty.None, 
		};
	}

	private static int EFJANJDJHGJ(KPMGCBPIFBH FAHIIGEJDBB)
	{
		if (FAHIIGEJDBB.CIDMEPDFGNC(out PILEAFKLJDG AAKDAINNPBB))
		{
			return ((int?)AAKDAINNPBB.HNOBDDMAMNP?.BGNGHDPGLFL) ?? (-1);
		}
		if (FAHIIGEJDBB.CIDMEPDFGNC(out ILEFGMELCHO AAKDAINNPBB2))
		{
			return ((int?)AAKDAINNPBB2.HAFNBBGCHFJ?.BGNGHDPGLFL) ?? (-1);
		}
		if (!FAHIIGEJDBB.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB3))
		{
			return -1;
		}
		int result = -1;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AAKDAINNPBB3.MIABCLNMFMN.OMPKIALFHKL, ignoreEmpty: true);
		if (dataById != null)
		{
			result = (int)dataById.BGNGHDPGLFL;
		}
		return result;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, MFOBAKPHHNK(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	protected override IAJLDOBKEIN KIKALFCHKMB(KCBGKGAINJM MMBNLDFNDCD, in DCMACIGMHFB LLANINCPIBN)
	{
		if (!LLANINCPIBN.KKGEHCPMFDC.PMNBAHFIOLA())
		{
			return null;
		}
		IAJLDOBKEIN iAJLDOBKEIN = HANPJDAKFBH(in LLANINCPIBN);
		iAJLDOBKEIN.ONBGLBNCEJB = MMBNLDFNDCD.ONBGLBNCEJB;
		iAJLDOBKEIN.FLNHPJFCEBN = MMBNLDFNDCD.FLNHPJFCEBN;
		iAJLDOBKEIN.LGCKKDKNONF = MMBNLDFNDCD.LGCKKDKNONF;
		iAJLDOBKEIN.PLJNFEKEBJB = MMBNLDFNDCD.PLJNFEKEBJB;
		iAJLDOBKEIN.BDDKCBFIKKE = MMBNLDFNDCD.BDDKCBFIKKE;
		iAJLDOBKEIN.AGJPCPGEDCH = MMBNLDFNDCD.AGJPCPGEDCH;
		iAJLDOBKEIN.HKMIEGMJEGK = MMBNLDFNDCD.HKMIEGMJEGK;
		iAJLDOBKEIN.BBDMFAENIEC = MMBNLDFNDCD.BBDMFAENIEC;
		iAJLDOBKEIN.ICDHDHJIAHH = MMBNLDFNDCD.ICDHDHJIAHH;
		iAJLDOBKEIN.NHFFAAIHPBF = MMBNLDFNDCD.NHFFAAIHPBF;
		iAJLDOBKEIN.CPLBMKEJCPO = MMBNLDFNDCD.CPLBMKEJCPO;
		return iAJLDOBKEIN;
	}

	private void CNIMLJAFMBG(IAJLDOBKEIN HANDLCHDCOC)
	{
		NEPACMEKMEM nEPACMEKMEM = default;
		nEPACMEKMEM.settlement = HANDLCHDCOC;
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(nEPACMEKMEM.settlement.HDNOFLPMLOE);
		if (!MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(nEPACMEKMEM.settlement.CJFMKBOELMI).CIDMEPDFGNC(out GPCIGLFGLEC AAKDAINNPBB) || !kPMGCBPIFBH.CIDMEPDFGNC(out nEPACMEKMEM.casterAttr))
		{
			return;
		}
		IReadOnlyList<DevelopProperty> readOnlyList = ((nEPACMEKMEM.settlement.BBDMFAENIEC.Count == 0) ? NALGPDJGEOG.PEKIFAEDCJA : nEPACMEKMEM.settlement.BBDMFAENIEC);
		nEPACMEKMEM.collectSys = MLIILGAIONG.NGKGFIJBBBO;
		nEPACMEKMEM.collectMsg = nEPACMEKMEM.collectSys.EDFGEAHLHIH;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			DevelopProperty developProperty = readOnlyList.get_Item(i);
			int num = AAKDAINNPBB.JOKJKBCBJAG(developProperty, nEPACMEKMEM.settlement.HKMIEGMJEGK);
			if (num == 0)
			{
				continue;
			}
			int num2 = ((nEPACMEKMEM.settlement.ICDHDHJIAHH != null && i < nEPACMEKMEM.settlement.ICDHDHJIAHH.Count) ? nEPACMEKMEM.settlement.ICDHDHJIAHH.get_Item(i) : 1000);
			if (num2 != 1000)
			{
				num = (num * num2 + 999) / 1000;
			}
			int num3 = nEPACMEKMEM.casterAttr.JOKJKBCBJAG(developProperty, true);
			int num4 = nEPACMEKMEM.casterAttr.JOKJKBCBJAG(developProperty, false);
			DevelopProperty developProperty2 = developProperty.EOAAEMDGJDP();
			if (developProperty2 != DevelopProperty.None)
			{
				int val = nEPACMEKMEM.casterAttr.JOKJKBCBJAG(developProperty2, false);
				num = Math.Min(num + num4, val) - num4;
				if (num <= 0)
				{
					continue;
				}
			}
			nEPACMEKMEM.casterAttr.AACCIKDCCKO(developProperty, num3 + num);
			nEPACMEKMEM.casterAttr.HABMCHPHLKJ(developProperty, num4 + num);
			PGNBNCKJAMG(developProperty, num3, true, ref nEPACMEKMEM);
			PGNBNCKJAMG(developProperty, num4, false, ref nEPACMEKMEM);
			(DevelopProperty, int, int)? tuple = KMFDAKHNMED(nEPACMEKMEM.casterAttr, developProperty, num);
			if (tuple.HasValue)
			{
				PGNBNCKJAMG(tuple.Value.Item1, tuple.Value.Item2, false, ref nEPACMEKMEM);
			}
		}
		MLIILGAIONG.MEIBOCOIAKB.HPLCLOBNHMM(nEPACMEKMEM.settlement.HDNOFLPMLOE);
	}

	private void OBFMNGPKLEG(IAJLDOBKEIN HANDLCHDCOC)
	{
		CEDEECGPBPA aJHOHMNKFJH = new CEDEECGPBPA
		{
			MNLOBDNHMLN = HANDLCHDCOC.ONBGLBNCEJB,
			NFFKJPBFJEF = HANDLCHDCOC.FLNHPJFCEBN,
			KLIAPIGAIHH = -1,
			PJFCEJNDFLH = -1,
			NGNDOEPOOJK = -1,
			PNLNNEAOHFK = HANDLCHDCOC.CJFMKBOELMI,
			OLGAMPAGFCE = HANDLCHDCOC.HDNOFLPMLOE,
			OCFBLCNHAAD = true
		};
		MLIILGAIONG.FDEDCICJEHF.AIBANLGPMHI(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.HandleBuffDispel), aJHOHMNKFJH);
		if (IOINIALOHPK == null || !IOINIALOHPK.JEKKLONAJKK)
		{
			return;
		}
		StringBuilder stringBuilder = IOINIALOHPK.NOADEBEKHEE;
		stringBuilder.Clear();
		foreach (int item in MLIILGAIONG.MEIBOCOIAKB.AGNPOOFHJIF)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(item.ToString());
		}
		HANDLCHDCOC.EOMFOOFHMMM = stringBuilder.ToString();
	}

	private void DEFEBKDKHNL(IAJLDOBKEIN HANDLCHDCOC)
	{
		IReadOnlyList<(int, uint)> nHFFAAIHPBF = HANDLCHDCOC.NHFFAAIHPBF;
		if (nHFFAAIHPBF == null || nHFFAAIHPBF.Count == 0)
		{
			return;
		}
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(HANDLCHDCOC.CJFMKBOELMI);
		if (kPMGCBPIFBH == null)
		{
			return;
		}
		IReadOnlyList<uint> cPLBMKEJCPO = HANDLCHDCOC.CPLBMKEJCPO;
		long num = JEKLHIKNBCP(kPMGCBPIFBH);
		int num2 = ((num != 0L && cPLBMKEJCPO != null && cPLBMKEJCPO.Count > 0 && CAILPLGDEJB(cPLBMKEJCPO, (uint)num)) ? IEMPFPOHPKC(HANDLCHDCOC) : EFJANJDJHGJ(kPMGCBPIFBH));
		if (num2 < 0)
		{
			return;
		}
		uint num3 = 0u;
		for (int i = 0; i < nHFFAAIHPBF.Count; i++)
		{
			(int, uint) tuple = nHFFAAIHPBF.get_Item(i);
			if (tuple.Item1 == num2)
			{
				num3 = tuple.Item2;
				break;
			}
		}
		if (num3 != 0)
		{
			GIKNDMOJLAH LMEPMFFCJEA = new GIKNDMOJLAH
			{
				MCECGOJNAPA = (int)num3,
				NJJJDBMOLJG = 1,
				CHOJAILHNIJ = HANDLCHDCOC.HDNOFLPMLOE,
				PNLNNEAOHFK = HANDLCHDCOC.HDNOFLPMLOE,
				KMHNECFDNGD = HANDLCHDCOC.AOLNEMEDBHL,
				PHLCGOHMEBK = HANDLCHDCOC.AOLNEMEDBHL.PIEMDGAANNC
			};
			MLIILGAIONG.MEIBOCOIAKB.MGENFCLAJHM(in LMEPMFFCJEA);
		}
	}

	protected void KDDHKNKGMEJ(in IGPMLHHJJMB BAGBCNGNGPO, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in BAGBCNGNGPO.NDLNINNCHLP, MLJAAIOBKGA);
	}

	private static bool CAILPLGDEJB(IReadOnlyList<uint> CDAGNOLAFDL, uint CCHKHABFNNM)
	{
		for (int i = 0; i < CDAGNOLAFDL.Count; i++)
		{
			if (CDAGNOLAFDL.get_Item(i) == CCHKHABFNNM)
			{
				return true;
			}
		}
		return false;
	}

	private uint JEKLHIKNBCP(KPMGCBPIFBH FAHIIGEJDBB)
	{
		if (!FAHIIGEJDBB.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB))
		{
			return 0u;
		}
		if (MEIMFDABNLB.Preset == AAKDAINNPBB.MIABCLNMFMN.EIJECAKIIIM)
		{
			return LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL, ignoreEmpty: true)?.PMFHNCIIDAG ?? 0;
		}
		return AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL;
	}

	public override void GCOIBHGFMOC()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void HGACKFCLHPB(IAJLDOBKEIN HANDLCHDCOC)
	{
		GHJODNPIFGG gHJODNPIFGG = global::CBJBMMNFNCJ<GHJODNPIFGG>.BPNNBLKPKGL();
		HANDLCHDCOC.LAHNGHFCINH(gHJODNPIFGG);
		gHJODNPIFGG.AOLNEMEDBHL = GGDHJOHFDPA.JECALPKCGAH(-2147483647);
		gHJODNPIFGG.AFKHHOFGAEI = new ulong[1] { HANDLCHDCOC.PLJNFEKEBJB };
		gHJODNPIFGG.GIJJHFENFML = Array.Empty<int>();
		gHJODNPIFGG.IBAAMOLIOGD = HANDLCHDCOC.LGCKKDKNONF;
		gHJODNPIFGG.GHFNAJCOONA = false;
		MLIILGAIONG.MEIBOCOIAKB.PMDNEJDAFCH(gHJODNPIFGG);
		JNIOMFNJBID.EJCOJJOOHFG(gHJODNPIFGG);
	}

	private void JLDMHBALGPC(IAJLDOBKEIN HANDLCHDCOC)
	{
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(HANDLCHDCOC.CJFMKBOELMI);
		KPMGCBPIFBH kPMGCBPIFBH2 = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(HANDLCHDCOC.HDNOFLPMLOE);
		kPMGCBPIFBH.HPAGMGFIOLA<FBOIALFIDIK>().HFEIPAIKHKJ = HANDLCHDCOC.HDNOFLPMLOE;
		if (kPMGCBPIFBH.CIDMEPDFGNC(out AGECHJHCAIN AAKDAINNPBB))
		{
			kPMGCBPIFBH.BBLFBNKGGFJ(AAKDAINNPBB);
		}
		MLIILGAIONG.MJPOGGIHKBJ.KEAFADPHBHK(kPMGCBPIFBH, kPMGCBPIFBH2.BHHDFGNPJGE, HANDLCHDCOC.HDNOFLPMLOE);
		HANDLCHDCOC.LFGFKFCCPAH = kPMGCBPIFBH.BMIIGAFHLBN;
	}

	[CompilerGenerated]
	internal static void PGNBNCKJAMG(DevelopProperty PDEEOEDOEGA, int EJKDDJEMFNJ, bool GMBJCDEDILC, ref NEPACMEKMEM P_3)
	{
		if (P_3.collectMsg)
		{
			BKKINDJJCBA bKKINDJJCBA = P_3.collectSys.KDNFMLGBEHE<BKKINDJJCBA>();
			bKKINDJJCBA.GPNEDNDNELJ = P_3.settlement.HDNOFLPMLOE;
			bKKINDJJCBA.NLCEOGLCJCH = (int)PDEEOEDOEGA;
			bKKINDJJCBA.PNLGLJCACPE = (GMBJCDEDILC ? P_3.casterAttr.JOKJKBCBJAG(PDEEOEDOEGA, true) : P_3.casterAttr.JOKJKBCBJAG(PDEEOEDOEGA, false));
			bKKINDJJCBA.JCCIOMCKNOH = bKKINDJJCBA.PNLGLJCACPE - EJKDDJEMFNJ;
			bKKINDJJCBA.NFNFKMFMJEF = GMBJCDEDILC;
			P_3.collectSys.JKDPAJJLLPG(bKKINDJJCBA);
		}
	}

	private int IEMPFPOHPKC(IAJLDOBKEIN HANDLCHDCOC)
	{
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(HANDLCHDCOC.HDNOFLPMLOE);
		if (kPMGCBPIFBH == null)
		{
			return -1;
		}
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		MLIILGAIONG.IDHPIPJFOED.PMINAKDMNBP(kPMGCBPIFBH.HPMLIOLJFFH, list, (KPMGCBPIFBH obj) =>
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/% /*Error near IL_000a: Stack underflow*/;
			/*Error near IL_000a: Unknown opcode: 0xF4*/;
		});
		Dictionary<int, int> dictionary = global::CBJBMMNFNCJ<Dictionary<int, int>>.BPNNBLKPKGL();
		int num = 0;
		foreach (KPMGCBPIFBH item in list)
		{
			if (Unique.DPCKPIFHMEG(item.LHDLJFHBFHA, HANDLCHDCOC.CJFMKBOELMI))
			{
				continue;
			}
			int num2 = EFJANJDJHGJ(item);
			if (num2 >= 0)
			{
				dictionary.TryGetValue(num2, out var value);
				dictionary.set_Item(num2, value + 1);
				if (value + 1 > num)
				{
					num = value + 1;
				}
			}
		}
		global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
		if (num == 0)
		{
			JNIOMFNJBID.EJCOJJOOHFG(dictionary);
			return -1;
		}
		int num3 = 0;
		int result = 0;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			if (item2.Value == num)
			{
				num3++;
				result = item2.Key;
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(dictionary);
		if (num3 <= 1)
		{
			return result;
		}
		return 31;
	}

	protected override void ABONHMPJBLO(IAJLDOBKEIN HANDLCHDCOC)
	{
		CNIMLJAFMBG(HANDLCHDCOC);
		OBFMNGPKLEG(HANDLCHDCOC);
		HGACKFCLHPB(HANDLCHDCOC);
		DBDLCLJBJMH(HANDLCHDCOC);
		JLDMHBALGPC(HANDLCHDCOC);
		DEFEBKDKHNL(HANDLCHDCOC);
	}

	public IGPMLHHJJMB MFOBAKPHHNK(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new IGPMLHHJJMB
		{
			NDLNINNCHLP = ELKHJDAJDDG(MLJAAIOBKGA)
		};
	}

	public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private static (DevelopProperty currentProp, int oldVal, int newVal)? KMFDAKHNMED(GPCIGLFGLEC IKDFCIMHPDA, DevelopProperty LOFOELMBDBM, int IHKFLHPLJGC)
	{
		DevelopProperty developProperty = BFFPEAFIIKD(LOFOELMBDBM);
		if (developProperty == DevelopProperty.None)
		{
			return null;
		}
		int num = IKDFCIMHPDA.JOKJKBCBJAG(developProperty, false);
		int val = IKDFCIMHPDA.JOKJKBCBJAG(LOFOELMBDBM, false);
		int num2 = Math.Min(num + IHKFLHPLJGC, val);
		if (num2 == num)
		{
			return null;
		}
		IKDFCIMHPDA.HABMCHPHLKJ(developProperty, num2);
		return (developProperty, num, num2);
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<IGPMLHHJJMB>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	private void DBDLCLJBJMH(IAJLDOBKEIN HANDLCHDCOC)
	{
		AHMODJMIMEG aHMODJMIMEG = global::CBJBMMNFNCJ<AHMODJMIMEG>.BPNNBLKPKGL();
		HANDLCHDCOC.LAHNGHFCINH(aHMODJMIMEG);
		aHMODJMIMEG.GGDCDLDLNBM.AddRange(HANDLCHDCOC.BDDKCBFIKKE);
		aHMODJMIMEG.NFFKJPBFJEF = HANDLCHDCOC.AGJPCPGEDCH;
		aHMODJMIMEG.KGNHMMBIPBI = false;
		aHMODJMIMEG.KBNKFGLPKGM = 2;
		MLIILGAIONG.MEIBOCOIAKB.KJAIGIOOODH(int.MinValue, aHMODJMIMEG);
		JNIOMFNJBID.EJCOJJOOHFG(aHMODJMIMEG);
	}
}

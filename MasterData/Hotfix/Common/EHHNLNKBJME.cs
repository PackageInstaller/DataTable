using System.Collections.Generic;

internal class EHHNLNKBJME : PDBOOFLJLAI, AGJJAJMOEEO, ADBLGNPIBCJ
{
	public HLNOFELGGJO JAIBIMCFEOK(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new HLNOFELGGJO
		{
			NDLNINNCHLP = HMKFPKINAMP(MLJAAIOBKGA)
		};
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<HLNOFELGGJO>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	private void EMHJPNJBNAD(List<JGLEJONPJJG> OPPKCPKFOMM, HashSet<uint> ADDJLKNABHI, HOOKCBGHHLC LKALAAJENMF)
	{
		if (OPPKCPKFOMM.Count != 0)
		{
			List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
			CNCNIMPHOAM.ELAEOKOONPP(NLFNBAOCONH, MCKOCMCOHLI.EMNMIIFDECP, MCKOCMCOHLI.IONGNCKDGBP, MCKOCMCOHLI.CGLPBBDCDBE, ref PLDNADKNAIA, (int)LKALAAJENMF.MNJOIOEHOLD, MCKOCMCOHLI.HLEKGBFMOEP);
			if (PLDNADKNAIA.Count == 0)
			{
				JNIOMFNJBID.EJCOJJOOHFG(PLDNADKNAIA);
				return;
			}
			MNEGOAINGKI(NLFNBAOCONH, MCKOCMCOHLI.EMNMIIFDECP, PLDNADKNAIA, OPPKCPKFOMM, ADDJLKNABHI);
			JNIOMFNJBID.EJCOJJOOHFG(PLDNADKNAIA);
		}
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, JAIBIMCFEOK(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
	}

	private static void JGPEMJNBJPM(int IBELIJGMBIE, int PKOADKJKGLN, int FDNNDMIBFEN, int GEMFDICKGIG, PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> PANKMBIHPPB)
	{
		int num = ((FDNNDMIBFEN > IBELIJGMBIE) ? (FDNNDMIBFEN - IBELIJGMBIE) : (IBELIJGMBIE - FDNNDMIBFEN));
		int num2 = ((IBELIJGMBIE < FDNNDMIBFEN) ? 1 : (-1));
		int num3 = ((GEMFDICKGIG > PKOADKJKGLN) ? (PKOADKJKGLN - GEMFDICKGIG) : (GEMFDICKGIG - PKOADKJKGLN));
		int num4 = ((PKOADKJKGLN < GEMFDICKGIG) ? 1 : (-1));
		int num5 = num + num3;
		while (true)
		{
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)IBELIJGMBIE, (ushort)PKOADKJKGLN);
			if (nCNLJOAEJGK != null)
			{
				PANKMBIHPPB.Add(nCNLJOAEJGK);
			}
			if (IBELIJGMBIE != FDNNDMIBFEN || PKOADKJKGLN != GEMFDICKGIG)
			{
				int num6 = 2 * num5;
				if (num6 >= num3)
				{
					num5 += num3;
					IBELIJGMBIE += num2;
				}
				if (num6 <= num)
				{
					num5 += num;
					PKOADKJKGLN += num4;
				}
				continue;
			}
			break;
		}
	}

	private void ALCHIGOCDIE(KPMGCBPIFBH EBMBKEMFICN, DKKCLPNLJGG NDBFGEKGMKL, List<JGLEJONPJJG> OPPKCPKFOMM)
	{
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		EDAKGPGPHHA.IDHPIPJFOED.AFMOPCJIFLJ(StageSide.Player1 | StageSide.Player2 | StageSide.Player3 | StageSide.Player4 | StageSide.Player5, list, (KPMGCBPIFBH o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Read out of bounds.*/;
		});
		foreach (KPMGCBPIFBH item in list)
		{
			if (HNIJBMEOMAP.APHGJKGJLOM(DHLGBHIAGFO, NDBFGEKGMKL, item, EBMBKEMFICN, EBMBKEMFICN, item.BHHDFGNPJGE, null, HMJGDCEJONC.Ability_TargetSeekManual))
			{
				OPPKCPKFOMM.Add(item);
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}

	protected void KDDHKNKGMEJ(in HLNOFELGGJO ABHEGPGNGHI, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in ABHEGPGNGHI.NDLNINNCHLP, MLJAAIOBKGA);
	}

	public override bool PANPEMNPLON(in GGEFEKENEIP MFKHCOAKFMJ)
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public static void MNEGOAINGKI(PJMCJFAEDFP MCFCFONAKIL, uint EKNJPIADIOI, List<NCNLJOAEJGK> AKGKPBBBMIL, IList<JGLEJONPJJG> PFNDALCMLJI, HashSet<uint> ADDJLKNABHI)
	{
		if (PFNDALCMLJI == null || PFNDALCMLJI.Count == 0 || AKGKPBBBMIL == null || AKGKPBBBMIL.Count == 0)
		{
			return;
		}
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EFNOKNLJFLE(EKNJPIADIOI);
		int num = nCNLJOAEJGK.HMAFMFPMMAA;
		int num2 = nCNLJOAEJGK.PDJKLHDPGMC;
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		List<int> list2 = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		List<int> list3 = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		for (int i = 0; i < PFNDALCMLJI.Count; i++)
		{
			JGLEJONPJJG jGLEJONPJJG = PFNDALCMLJI.get_Item(i);
			list.Clear();
			jGLEJONPJJG.OBCDBHEOIGG(list);
			if (list.Count == 0)
			{
				continue;
			}
			int num3 = 0;
			int num4 = 0;
			foreach (uint item in list)
			{
				pPJPCMMKKCL.Add(item);
				NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.EFNOKNLJFLE(item);
				num3 += nCNLJOAEJGK2.HMAFMFPMMAA;
				num4 += nCNLJOAEJGK2.PDJKLHDPGMC;
			}
			list2.Add(num3 / list.Count - num);
			list3.Add(num4 / list.Count - num2);
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		List<NCNLJOAEJGK> list4 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		foreach (NCNLJOAEJGK item2 in AKGKPBBBMIL)
		{
			if (ADDJLKNABHI.Contains(item2.GPNEDNDNELJ) || pPJPCMMKKCL.Contains(item2.GPNEDNDNELJ))
			{
				continue;
			}
			int num5 = item2.HMAFMFPMMAA - num;
			int num6 = item2.PDJKLHDPGMC - num2;
			bool flag = false;
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j) * num5 + list3.get_Item(j) * num6 > 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			list4.Clear();
			JGPEMJNBJPM(num, num2, item2.HMAFMFPMMAA, item2.PDJKLHDPGMC, MCFCFONAKIL, list4);
			for (int k = 1; k < list4.Count; k++)
			{
				NCNLJOAEJGK nCNLJOAEJGK3 = list4.get_Item(k);
				if (pPJPCMMKKCL.Contains(nCNLJOAEJGK3.GPNEDNDNELJ) && nCNLJOAEJGK3.BEKHOLNEJPB == item2.BEKHOLNEJPB)
				{
					ADDJLKNABHI.Add(item2.GPNEDNDNELJ);
					break;
				}
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list4);
		JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
		JNIOMFNJBID.EJCOJJOOHFG(list2);
		JNIOMFNJBID.EJCOJJOOHFG(list3);
	}

	public override bool CPHPFEJNAKA(in GGEFEKENEIP MOALOLBHFCA)
	{
		return KNBGICCJKNM(in MOALOLBHFCA, this);
	}

	private void IIJNIJDHJAN(List<AKMOPIFGKBB> FCCLKAPJDNH, HashSet<uint> ADDJLKNABHI)
	{
		if (ADDJLKNABHI.Count == 0)
		{
			return;
		}
		for (int num = FCCLKAPJDNH.Count - 1; num >= 0; num--)
		{
			AKMOPIFGKBB aKMOPIFGKBB = FCCLKAPJDNH.get_Item(num);
			if (aKMOPIFGKBB.PMNBAHFIOLA())
			{
				KPMGCBPIFBH kPMGCBPIFBH = JOGCLGAAKLB.DNBBMBFIJIP(aKMOPIFGKBB.LHDLJFHBFHA);
				if (kPMGCBPIFBH != null)
				{
					bool flag = true;
					List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
					EDAKGPGPHHA.GCHKIALMBPP.KFJIBPKCDIP(kPMGCBPIFBH, list);
					foreach (uint item in list)
					{
						if (!ADDJLKNABHI.Contains(item))
						{
							flag = false;
							break;
						}
					}
					JNIOMFNJBID.EJCOJJOOHFG(list);
					if (flag)
					{
						FCCLKAPJDNH.RemoveAt(num);
					}
				}
			}
		}
	}

	public override void NHPIJJBGBCP(INNEPKDCCGK LBAGFFMFJLC, in GGEFEKENEIP MFKHCOAKFMJ, List<AKMOPIFGKBB> FCCLKAPJDNH, ICollection<uint> CAFHIMKOCPH = null, List<AKMOPIFGKBB> NGCIFDBJAPD = null)
	{
		MCKOCMCOHLI = MFKHCOAKFMJ;
		KPMGCBPIFBH kPMGCBPIFBH = JOGCLGAAKLB.DNBBMBFIJIP(MCKOCMCOHLI.ACALEEPEELK);
		if (kPMGCBPIFBH == null || FCCLKAPJDNH.Count == 0)
		{
			return;
		}
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(MCKOCMCOHLI.FPMEPANLPBP);
		if (dataById != null)
		{
			DKKCLPNLJGG fKOGEMNIPBN = dataById.FKOGEMNIPBN;
			if (fKOGEMNIPBN != null && fKOGEMNIPBN.PLOJGEPEHHL != 0)
			{
				List<JGLEJONPJJG> list = global::CBJBMMNFNCJ<List<JGLEJONPJJG>>.BPNNBLKPKGL();
				ALCHIGOCDIE(kPMGCBPIFBH, fKOGEMNIPBN, list);
				global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
				EMHJPNJBNAD(list, pPJPCMMKKCL, dataById);
				IIJNIJDHJAN(FCCLKAPJDNH, pPJPCMMKKCL);
				JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
				JNIOMFNJBID.EJCOJJOOHFG(list);
			}
		}
	}
}

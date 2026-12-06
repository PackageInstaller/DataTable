using System;
using System.Collections.Generic;
using GF2.Battle.Meta;
using ProtoObject;

internal class LHLHJBGBGFM : AGJJAJMOEEO, ADBLGNPIBCJ
{
	private JHIPCCLDIPC MLIILGAIONG;

	private Dictionary<ADAKIFIPEIP, List<uint>> ADCNMDOHGGM;

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, LLKKNEHLACP(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void BPPPLLEIOLJ()
	{
		MLIILGAIONG.FDEDCICJEHF.BPPPLLEIOLJ<StageBattle>(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.StageInto), GOIMGBLHBPK);
		MLIILGAIONG.FDEDCICJEHF.BPPPLLEIOLJ<long>(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.RoleBorn), DGMGMPLCNMA);
		ADCNMDOHGGM = null;
	}

	private void FGBGAMHANGJ(ADAKIFIPEIP FBIBINCCICL, uint CMIJCFHPPEM)
	{
		ADAKIFIPEIP[] eEJDOMEICDN = global::EHMGGOLKPLN<ADAKIFIPEIP>.EEJDOMEICDN;
		foreach (ADAKIFIPEIP aDAKIFIPEIP in eEJDOMEICDN)
		{
			if (aDAKIFIPEIP != ADAKIFIPEIP.None && (FBIBINCCICL & aDAKIFIPEIP) == aDAKIFIPEIP)
			{
				if (!ADCNMDOHGGM.TryGetValue(aDAKIFIPEIP, out var value))
				{
					value = new List<uint>();
					ADCNMDOHGGM.Add(aDAKIFIPEIP, value);
				}
				if (!value.Contains(CMIJCFHPPEM))
				{
					value.Add(CMIJCFHPPEM);
				}
			}
		}
	}

	private ADAKIFIPEIP POMKBLJIJOD(Unique FJLPDJOIEAI)
	{
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(FJLPDJOIEAI);
		if (kPMGCBPIFBH == null || kPMGCBPIFBH.HPMLIOLJFFH != StageSide.Player1)
		{
			return ADAKIFIPEIP.None;
		}
		switch ((FEEBKCEFLHH)FJLPDJOIEAI.Type)
		{
		case FEEBKCEFLHH.ePlayer:
			return ADAKIFIPEIP.Player1Gun;
		case FEEBKCEFLHH.eGod:
			return ADAKIFIPEIP.Player1God;
		case FEEBKCEFLHH.eSupport:
			return ADAKIFIPEIP.Player1SupportTeam;
		case FEEBKCEFLHH.eMirage:
			return ADAKIFIPEIP.Player1Summon;
		case FEEBKCEFLHH.eSummoned:
			if (!kPMGCBPIFBH.OCKGAKBIJOF<AGECHJHCAIN>())
			{
				return ADAKIFIPEIP.Player1NotEntitySummon;
			}
			return ADAKIFIPEIP.Player1Summon;
		default:
			return ADAKIFIPEIP.None;
		}
	}

	private IReadOnlyList<uint> BCOOJBANGLL(StageBattle FJFCNJHFGLO)
	{
		for (int i = 0; i < FJFCNJHFGLO.Camps.Length; i++)
		{
			FCLLMKKDFJD fCLLMKKDFJD = FJFCNJHFGLO.Camps[i];
			if (fCLLMKKDFJD.ABJMHMEFHOE != DFPALOMGKIL.Player1)
			{
				continue;
			}
			for (int j = 0; j < fCLLMKKDFJD.JMBPCDFFAIA.Length; j++)
			{
				if (fCLLMKKDFJD.JMBPCDFFAIA[j].OCBKOKIHDOB == FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP.CCMHDOKPBLK.Support)
				{
					return fCLLMKKDFJD.JMBPCDFFAIA[j].NPEBCGMOLHB.EJDJJAOGPIC;
				}
			}
		}
		return Array.Empty<uint>();
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<JIGONKADMDO>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public void HBADCEFODGB()
	{
		MLIILGAIONG.FDEDCICJEHF.HBADCEFODGB<StageBattle>(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.StageInto), GOIMGBLHBPK);
		MLIILGAIONG.FDEDCICJEHF.HBADCEFODGB<long>(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.RoleBorn), DGMGMPLCNMA);
	}

	public JIGONKADMDO LLKKNEHLACP(EEOOCJKKFLF MLJAAIOBKGA)
	{
		JIGONKADMDO result = new JIGONKADMDO
		{
			MLIILGAIONG = MLJAAIOBKGA.DCNPFJFDNCK(MLIILGAIONG),
			ADCNMDOHGGM = MLJAAIOBKGA.LCFLIKEAFNJ(ADCNMDOHGGM)
		};
		if (ADCNMDOHGGM != null)
		{
			foreach (KeyValuePair<ADAKIFIPEIP, List<uint>> item in ADCNMDOHGGM)
			{
				MLJAAIOBKGA.JFMHLCOKBOA(item.Value);
			}
		}
		return result;
	}

	public void LPGHBBNLIFA(JHIPCCLDIPC JGKAHBPHPFO)
	{
		MLIILGAIONG = JGKAHBPHPFO;
	}

	private void DGMGMPLCNMA(long MGCHOMNCHKJ)
	{
		if (ADCNMDOHGGM == null || ADCNMDOHGGM.Count == 0 || !Unique.HKCCDPJNJKL(MGCHOMNCHKJ, out var FJLPDJOIEAI))
		{
			return;
		}
		ADAKIFIPEIP key = POMKBLJIJOD(FJLPDJOIEAI);
		if (!ADCNMDOHGGM.TryGetValue(key, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			MLIILGAIONG.AGPDMHOLDNP.BJPDAGAFBLE(LKPKEOCIFAI.FHDAGNCLMFK(item), FJLPDJOIEAI);
		}
	}

	private void GOIMGBLHBPK(StageBattle FJFCNJHFGLO)
	{
		IReadOnlyList<uint> readOnlyList = BCOOJBANGLL(FJFCNJHFGLO);
		if (readOnlyList.Count == 0)
		{
			return;
		}
		ADCNMDOHGGM = new Dictionary<ADAKIFIPEIP, List<uint>>();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			uint num = readOnlyList.get_Item(i);
			DJLMPMPJEBI dataById = LKPKEOCIFAI.BNJMKFADMKO.GetDataById(num);
			if (dataById != null)
			{
				FGBGAMHANGJ((ADAKIFIPEIP)dataById.FEBKFAOHGBJ, dataById.BOEJKPDMCBH);
			}
		}
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		MLIILGAIONG.IDHPIPJFOED.AFMOPCJIFLJ(StageSide.Player1, list);
		foreach (KPMGCBPIFBH item in list)
		{
			DGMGMPLCNMA(item.LHDLJFHBFHA.ID);
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.OHBIFCKAMBO(MLIILGAIONG);
		MLIILGAIONG = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<ADAKIFIPEIP, List<uint>>, ADAKIFIPEIP, List<uint>>(ADCNMDOHGGM);
		ADCNMDOHGGM = null;
	}

	public LHLHJBGBGFM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	protected void KDDHKNKGMEJ(in JIGONKADMDO MABJDCEAFGA, EEOOCJKKFLF MLJAAIOBKGA)
	{
		MLIILGAIONG = MLJAAIOBKGA.DIIELFEDCEA<JHIPCCLDIPC>(MABJDCEAFGA.MLIILGAIONG);
		Dictionary<ADAKIFIPEIP, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<ADAKIFIPEIP, OGLGGHCHOLG>, ADAKIFIPEIP, OGLGGHCHOLG>(MABJDCEAFGA.ADCNMDOHGGM, DNHLBKCLKLM: true);
		Dictionary<ADAKIFIPEIP, List<uint>> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<ADAKIFIPEIP, List<uint>>();
			foreach (KeyValuePair<ADAKIFIPEIP, OGLGGHCHOLG> item in dictionary)
			{
				List<uint> value = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(item.Value);
				dictionary2.Add(item.Key, value);
			}
		}
		ADCNMDOHGGM = dictionary2;
	}

	public void GCOIBHGFMOC()
	{
		ADCNMDOHGGM = null;
		MLIILGAIONG = null;
	}
}

using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class AIDHEEIEJIH
{
	private static readonly Vector3 PKDHPCNBINL = new Vector3(0f, 0.03f, 0f);

	private LJDMKEIMDCM PCCOADKMDPB;

	private MLGCBFDMNPA PEIMNEINELE;

	private readonly List<uint> EJLILJMHNFH = new List<uint>(9);

	private EFHAFGNGNDK MFNPFCDMICB;

	private MBEHNNDHJDD IHCLNDKBPGG;

	private EOCNHCBHJFJ JGHHBEOCEFO;

	private int FFCLAPGEIJB;

	public AIDHEEIEJIH(MLGCBFDMNPA LBAGFFMFJLC, int PFNPEEJGDCC, LJDMKEIMDCM BEPMHKHLFNH, EOCNHCBHJFJ CDPFFKGKEEL)
	{
		FFCLAPGEIJB = PFNPEEJGDCC;
		PCCOADKMDPB = BEPMHKHLFNH;
		PEIMNEINELE = LBAGFFMFJLC;
		JGHHBEOCEFO = CDPFFKGKEEL;
	}

	public void FELOGJNNOLP()
	{
		if (IHCLNDKBPGG != null)
		{
			IHCLNDKBPGG.FDPMGGCBKAK(EJLILJMHNFH);
		}
	}

	public void NDKFMADJJAA()
	{
		if (IHCLNDKBPGG != null)
		{
			IHCLNDKBPGG.GCOIBHGFMOC();
		}
		IHCLNDKBPGG = null;
	}

	public void HMPHFGBJMPB()
	{
		if (MFNPFCDMICB != null && MFNPFCDMICB.JLIAIMCGKJK != null)
		{
			SceneGridEffectController[] array = MFNPFCDMICB.JLIAIMCGKJK;
			for (int i = 0; i < array.Length; i++)
			{
				array[i]?.HMPHFGBJMPB();
			}
		}
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		MFNPFCDMICB?.ABDJHMBFMBN(ECACABAAFDJ);
		if (IHCLNDKBPGG != null)
		{
			IHCLNDKBPGG.CLMHKIKNFKA = ECACABAAFDJ;
		}
	}

	public void APEDGCGGJFN()
	{
		if (!MFOJJCADFLK.FNGCCMMKDEK(PCCOADKMDPB.DIDECFAOCKC))
		{
			IHCLNDKBPGG = new MBEHNNDHJDD(PEIMNEINELE, PCCOADKMDPB, JGHHBEOCEFO);
		}
		FELOGJNNOLP();
	}

	public void GEAJDFPLJBD(bool MHKLJMECMIP, int BCJDLMGNIEJ)
	{
		if (!KDGPLBMJDCD())
		{
			return;
		}
		bool oFLINCFGGDG = BCJDLMGNIEJ != 0;
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in PEIMNEINELE.HCLHDBKIEJN.IIEGJNKJJEB)
		{
			if (!item.Value.FNPEKDGCHHJ && item.Value.GNMPEMELNBJ.IPPIOEIBEEM == PCCOADKMDPB.IPPIOEIBEEM && FFCLAPGEIJB == item.Value.BNFMIPDHKBK && !item.Value.CPBHCKIFHKK)
			{
				list.AddRange(item.Value.PPGIAPCPFCP);
			}
		}
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(FFCLAPGEIJB);
		foreach (uint item2 in list)
		{
			if (EJLILJMHNFH.Contains(item2))
			{
				continue;
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item2);
			if (!pJMCJFAEDFP.BJLHJLFKMMM(nCNLJOAEJGK) || !pJMCJFAEDFP.NDINPIDCIKK(nCNLJOAEJGK))
			{
				continue;
			}
			EFHAFGNGNDK eFHAFGNGNDK = MKFHBEBFCNC();
			if (eFHAFGNGNDK.JLIAIMCGKJK != null)
			{
				SceneGridEffectController[] array = eFHAFGNGNDK.JLIAIMCGKJK;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].BHMEFHHAHBH(new Vector3Int(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, nCNLJOAEJGK.BEKHOLNEJPB ? 1 : 0), oFLINCFGGDG);
				}
			}
			EJLILJMHNFH.Add(item2);
		}
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		foreach (uint item3 in EJLILJMHNFH)
		{
			if (list.Contains(item3))
			{
				continue;
			}
			NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE(item3);
			if (MFNPFCDMICB.JLIAIMCGKJK != null)
			{
				SceneGridEffectController[] array = MFNPFCDMICB.JLIAIMCGKJK;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].GAALILJBDIK(new Vector3Int(nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC, nCNLJOAEJGK2.BEKHOLNEJPB ? 1 : 0), oFLINCFGGDG);
				}
			}
			list2.Add(item3);
		}
		foreach (uint item4 in list2)
		{
			EJLILJMHNFH.Remove(item4);
		}
		FELOGJNNOLP();
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	public void GCOIBHGFMOC()
	{
		MFNPFCDMICB?.ICNEAHCIBDP();
		MFNPFCDMICB = null;
		EJLILJMHNFH.Clear();
		NDKFMADJJAA();
	}

	private EFHAFGNGNDK MKFHBEBFCNC()
	{
		if (MFNPFCDMICB == null)
		{
			MFNPFCDMICB = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(PCCOADKMDPB.FBIKMFNNANL);
			MFNPFCDMICB.PADJHECFOCO();
			MFNPFCDMICB.BMPKMJAHGJB = PKDHPCNBINL;
		}
		return MFNPFCDMICB;
	}

	public void LDNICEHJBKE(uint NPOFEPKANDK, bool HFFAIFCMHBP)
	{
		if (!KDGPLBMJDCD())
		{
			return;
		}
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(FFCLAPGEIJB);
		foreach (uint item in EJLILJMHNFH)
		{
			if (item != NPOFEPKANDK || MFNPFCDMICB == null)
			{
				continue;
			}
			EFHAFGNGNDK eFHAFGNGNDK = MKFHBEBFCNC();
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item);
			if (nCNLJOAEJGK.BEKHOLNEJPB == HFFAIFCMHBP && eFHAFGNGNDK.JLIAIMCGKJK != null)
			{
				SceneGridEffectController[] array = eFHAFGNGNDK.JLIAIMCGKJK;
				foreach (SceneGridEffectController obj in array)
				{
					obj.GAALILJBDIK(new Vector3Int(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, (!HFFAIFCMHBP) ? 1 : 0));
					obj.BHMEFHHAHBH(new Vector3Int(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, HFFAIFCMHBP ? 1 : 0));
				}
			}
			break;
		}
		FELOGJNNOLP();
	}

	private bool KDGPLBMJDCD()
	{
		return !string.IsNullOrEmpty(PCCOADKMDPB.FBIKMFNNANL);
	}
}

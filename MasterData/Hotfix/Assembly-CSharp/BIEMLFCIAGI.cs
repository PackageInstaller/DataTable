using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BIEMLFCIAGI
{
	public MHJIIPMGNOD.OOLIBLJFHCB JPCDKDEOKMG;

	private Action<MHJIIPMGNOD.OOLIBLJFHCB> CDIHOMMOPPK;

	private Action<MHJIIPMGNOD.OOLIBLJFHCB> OAKODILJCJM;

	private Action<MHJIIPMGNOD.OOLIBLJFHCB> PCPCJKLDGJH;

	private AJKNCHEJGEA LDOCLHFANED;

	private bool IELNJBLKJHM = true;

	private uint GDCABEFLPPN = 1u;

	private uint FAMLOPLLNEP = 50u;

	private List<OEFPEGAGHMF> NPKKHFDJMJP = new List<OEFPEGAGHMF>();

	private const int FAHMIAAPIKN = 0;

	private const int GCBKHMGBKCM = 1;

	private const int BLKMMDIIFPM = 2;

	private const int HGAIJLCLMFJ = 3;

	private const int CDBDCAEGGLG = 4;

	private const int LKCMCPLFHAI = 5;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text EGGFMCMCMOK;

	private Text ALECGJNLLNK;

	private Image DFPALKFMADL;

	private GFButton GHDMDAPFCCB;

	private Button GLJLECKEDLM;

	private GFButton LDCNPBDAFHA;

	private Animator KNLOEPNJDIK;

	private ScrollListChild ANLEAFFGLFJ;

	private Image AHDHDLDMNKO;

	private Text CHHNCCPJEFJ;

	private RectTransform PMDODLIHCME;

	private Text IDELPIJMEEI;

	private Image NIDGNEDHHJA;

	private Image APHHEIOHOAA;

	[CompilerGenerated]
	private void ECHAGMGPCLO(GameObject PJIBLJBPEAO)
	{
		OAKODILJCJM?.Invoke(JPCDKDEOKMG);
	}

	[CompilerGenerated]
	private void HJKHMIPBAOM(GameObject PJIBLJBPEAO)
	{
		PCPCJKLDGJH?.Invoke(JPCDKDEOKMG);
	}

	public void EMIGAJGBGLH(int FJNECCFGFAL)
	{
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetInteger("Switch", FJNECCFGFAL);
		}
		LDCNPBDAFHA.interactable = FJNECCFGFAL == 0;
		GLJLECKEDLM.interactable = FJNECCFGFAL == 1;
		GHDMDAPFCCB.interactable = FJNECCFGFAL == 5;
	}

	private void GHBGPMGOCDN()
	{
		if (JPCDKDEOKMG == null || JPCDKDEOKMG.JDHFDOCGBMJ != 1 || JPCDKDEOKMG.DCNCKLOKFJM != PNJFNFMIEAA.NotComplete)
		{
			return;
		}
		MapField<uint, uint> mapField = LKPKEOCIFAI.PBKDJDIEMAG.FIMLEIHOGLH;
		if (JPCDKDEOKMG.JJDBINEHHEK == 2)
		{
			mapField = LKPKEOCIFAI.PBKDJDIEMAG.IAKPAPHJFIA;
		}
		else if (JPCDKDEOKMG.JJDBINEHHEK == 3)
		{
			mapField = LKPKEOCIFAI.PBKDJDIEMAG.DECBJJBIDJN;
		}
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			GDCABEFLPPN = item.Key;
			FAMLOPLLNEP = item.Value;
		}
		AHDHDLDMNKO.sprite = APCFNMEIDEM.NKNPPPJIJLH(GDCABEFLPPN);
		CHHNCCPJEFJ.text = $"{FAMLOPLLNEP}{HOMJKCMHFCE.OEFJKLGKDEC(2019072)}";
	}

	[CompilerGenerated]
	private void LAHIIFGOAIH(object BPHHALPPCME)
	{
		IPPHGLHMOEI();
	}

	private void IPPHGLHMOEI()
	{
		MDPHBEDHNFI.text = JPCDKDEOKMG.LOFOELMBDBM ?? "";
		EGGFMCMCMOK.text = JPCDKDEOKMG.CKDEHPPKOEB ?? "";
		NIDGNEDHHJA.sprite = APCFNMEIDEM.CJNGONEAOEM("Season", $"Img_ESSeasonQuest_Tag{JPCDKDEOKMG.JJDBINEHHEK}");
		int num = Mathf.Min((int)JPCDKDEOKMG.EDLOJDGCNOB, (int)JPCDKDEOKMG.HKIJBFKOHAJ);
		ALECGJNLLNK.text = $"{num}/{JPCDKDEOKMG.HKIJBFKOHAJ}";
		float fillAmount = ((JPCDKDEOKMG.HKIJBFKOHAJ != 0) ? ((float)num / (float)JPCDKDEOKMG.HKIJBFKOHAJ) : 0f);
		DFPALKFMADL.fillAmount = fillAmount;
		GHBGPMGOCDN();
		FMLOJIJGJJI();
		BIMMBILKMHD();
		CGIKDAHDDOK();
	}

	public void MHEEICBDOEE()
	{
		NPKKHFDJMJP.Clear();
		LDOCLHFANED?.OFCHJEBIIKP();
		LDOCLHFANED = null;
	}

	public BIEMLFCIAGI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		HPEDFOGKOID();
	}

	public void PKBKGFGNFBL(MHJIIPMGNOD.OOLIBLJFHCB DMLAAAJAFLL, Action<MHJIIPMGNOD.OOLIBLJFHCB> MJOIPNPBIKH, Action<MHJIIPMGNOD.OOLIBLJFHCB> IIPMFMPDKFC = null, Action<MHJIIPMGNOD.OOLIBLJFHCB> CNKDGGHJBID = null, bool PLHOAAHFFMB = true)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		CDIHOMMOPPK = MJOIPNPBIKH;
		OAKODILJCJM = IIPMFMPDKFC;
		PCPCJKLDGJH = CNKDGGHJBID;
		IELNJBLKJHM = PLHOAAHFFMB;
		OOBMAFNFHCM();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void FMLOJIJGJJI()
	{
		int fJNECCFGFAL;
		switch (JPCDKDEOKMG.DCNCKLOKFJM)
		{
		case PNJFNFMIEAA.NotComplete:
		{
			fJNECCFGFAL = ((JPCDKDEOKMG.JDHFDOCGBMJ != 1) ? 4 : 0);
			if (JPCDKDEOKMG.JDHFDOCGBMJ == 2 && PCPCJKLDGJH != null && Singleton<MHJIIPMGNOD>.Instance.LLPAOHPIEGN(JPCDKDEOKMG.JIIPEPEMJPO, out var HJIEKEMOAPE))
			{
				fJNECCFGFAL = 5;
				APHHEIOHOAA.sprite = APCFNMEIDEM.NKNPPPJIJLH(HJIEKEMOAPE.Key);
			}
			break;
		}
		case PNJFNFMIEAA.Received:
			fJNECCFGFAL = 2;
			break;
		case PNJFNFMIEAA.CanReceive:
			fJNECCFGFAL = 1;
			break;
		default:
			fJNECCFGFAL = ((JPCDKDEOKMG.JDHFDOCGBMJ != 1) ? 4 : 0);
			break;
		}
		EMIGAJGBGLH(fJNECCFGFAL);
	}

	private void BIMMBILKMHD()
	{
		if (PMDODLIHCME != null)
		{
			PMDODLIHCME.KJKHOEOBEPE(IELNJBLKJHM && JPCDKDEOKMG.PKIFBJAAECL);
		}
		if (IDELPIJMEEI != null && JPCDKDEOKMG.PKIFBJAAECL)
		{
			IDELPIJMEEI.text = HOMJKCMHFCE.OEFJKLGKDEC(2019059);
		}
	}

	public void OOBMAFNFHCM()
	{
		if (JPCDKDEOKMG == null)
		{
			return;
		}
		if (JPCDKDEOKMG.OJBDOJMCDLO)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
			JPCDKDEOKMG.OJBDOJMCDLO = false;
			LDOCLHFANED?.OFCHJEBIIKP();
			LDOCLHFANED = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				IPPHGLHMOEI();
			});
		}
		else
		{
			IPPHGLHMOEI();
		}
	}

	private void CGIKDAHDDOK()
	{
		foreach (OEFPEGAGHMF item in NPKKHFDJMJP)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		List<Tuple<uint, uint>> pJHKPEDMNDN = JPCDKDEOKMG.PJHKPEDMNDN;
		List<Tuple<uint, uint>> jMMPEPIEJMM = JPCDKDEOKMG.JMMPEPIEJMM;
		int num = 0;
		for (int i = 0; i < pJHKPEDMNDN.Count; i++)
		{
			OEFPEGAGHMF oEFPEGAGHMF;
			if (num < NPKKHFDJMJP.Count)
			{
				oEFPEGAGHMF = NPKKHFDJMJP.get_Item(num);
			}
			else
			{
				oEFPEGAGHMF = new OEFPEGAGHMF(ANLEAFFGLFJ.GHHMGPGKEBD());
				NPKKHFDJMJP.Add(oEFPEGAGHMF);
			}
			oEFPEGAGHMF.AGHHMENBCAK(IDJOLHPECMD: true);
			oEFPEGAGHMF.IBNHLGCDEBO(pJHKPEDMNDN.get_Item(i).Item1, pJHKPEDMNDN.get_Item(i).Item2, JPCDKDEOKMG.DCNCKLOKFJM == PNJFNFMIEAA.Received);
			num++;
		}
		for (int j = 0; j < jMMPEPIEJMM.Count; j++)
		{
			OEFPEGAGHMF oEFPEGAGHMF2;
			if (num < NPKKHFDJMJP.Count)
			{
				oEFPEGAGHMF2 = NPKKHFDJMJP.get_Item(num);
			}
			else
			{
				oEFPEGAGHMF2 = new OEFPEGAGHMF(ANLEAFFGLFJ.GHHMGPGKEBD());
				NPKKHFDJMJP.Add(oEFPEGAGHMF2);
			}
			oEFPEGAGHMF2.AGHHMENBCAK(IDJOLHPECMD: true);
			oEFPEGAGHMF2.HIFJHEGMBHF(jMMPEPIEJMM.get_Item(j).Item1, jMMPEPIEJMM.get_Item(j).Item2, JPCDKDEOKMG.DCNCKLOKFJM == PNJFNFMIEAA.Received);
			num++;
		}
	}

	private void HPEDFOGKOID()
	{
		LDCNPBDAFHA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OAKODILJCJM?.Invoke(JPCDKDEOKMG);
		});
		GLJLECKEDLM.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			CDIHOMMOPPK?.Invoke(JPCDKDEOKMG);
		});
		GHDMDAPFCCB.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			PCPCJKLDGJH?.Invoke(JPCDKDEOKMG);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		GLJLECKEDLM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Claim");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Refresh");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ANLEAFFGLFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		AHDHDLDMNKO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RefreshIcon");
		CHHNCCPJEFJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshNum");
		PMDODLIHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		NIDGNEDHHJA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgQuality");
		APHHEIOHOAA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BuyIcon");
	}

	[CompilerGenerated]
	private void OPJHHOIIGHL(GameObject PJIBLJBPEAO)
	{
		CDIHOMMOPPK?.Invoke(JPCDKDEOKMG);
	}
}

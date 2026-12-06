using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CGEJOEFIPEC
{
	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	[CompilerGenerated]
	private AAINJJBBNDM FMDPGLEGGOJ__BackingField;

	private Action<AAINJJBBNDM> LBIHAHBLBAJ;

	private Animator JODIKCJCEIP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BGHJINEDLEI;

	private GFButton BHMBNPHKLKN;

	private RectTransform HCCCMKBBEIF;

	private Image GBPKIOJKBPO;

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public AAINJJBBNDM DMLAAAJAFLL
	{
		[CompilerGenerated]
		get
		{
			return FMDPGLEGGOJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FMDPGLEGGOJ__BackingField = value;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = NIKANBHBPND;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BGHJINEDLEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Difficulty");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	private void NIKANBHBPND(GameObject PJIBLJBPEAO)
	{
		LBIHAHBLBAJ?.Invoke(DMLAAAJAFLL);
	}

	public CGEJOEFIPEC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JODIKCJCEIP = IIOABMACGMK.Find("Root").GetComponent<Animator>();
		BAPLPIKFMKH();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = null;
	}

	public void PKBKGFGNFBL(AAINJJBBNDM IAODALOHIHI)
	{
		if (IAODALOHIHI != null)
		{
			DMLAAAJAFLL = IAODALOHIHI;
			GBPKIOJKBPO.color = Singleton<MGAKAMGODCN>.Instance.OHLPDEDNPDO(DMLAAAJAFLL.IHCHOJFOAAJ);
			FMLOJIJGJJI();
		}
	}

	public void OFGHPEHAJFA(Action<AAINJJBBNDM> JJKNCOLEFOO)
	{
		LBIHAHBLBAJ = JJKNCOLEFOO;
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		BGHJINEDLEI.text = EFAOABPGIJN;
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		BHMBNPHKLKN.interactable = !JGOFOKFGDKI;
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
	}

	public void FMLOJIJGJJI()
	{
		if (DMLAAAJAFLL != null)
		{
			bool flag = Singleton<MGAKAMGODCN>.Instance.JOOBFFIAAOM(DMLAAAJAFLL.PFINJNBFBFG, out var _) != -1;
			bool flag2 = MHCKECCEIAH.DDJAFONMJDC(DMLAAAJAFLL.AKJFLNJEBCF).Length > 0 || !flag;
			bool flag3 = Singleton<MGAKAMGODCN>.Instance.ONBAMADCPKL(DMLAAAJAFLL.BJHIGAPDGBP) == -1 && DMLAAAJAFLL.NLCEOGLCJCH != 3;
			HCCCMKBBEIF.KJKHOEOBEPE((!flag2 && ((Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(DMLAAAJAFLL.BJHIGAPDGBP) != 0) | flag3)) & flag);
			if (JODIKCJCEIP != null)
			{
				JODIKCJCEIP.SetBool("Locked", flag2);
			}
		}
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
	}
}

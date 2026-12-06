using System.Runtime.CompilerServices;
using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OGKGHCNMOMC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MLIJHIJMPPP FBOPMLIMLFL;

	private NPMNHFOAPPF AEAEHDGCPHH;

	private bool OMCPKBHKFLO;

	private string[] CCMLDGNKANK;

	private float BKAHDCCPEHL;

	private float JIOKLLGBMKC;

	private AJKNCHEJGEA PEGHNLFOCIL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private TextMeshProUGUI HKBFFCPCLEB;

	private RectTransform HFGHFMJGDEH;

	private Text ALECGJNLLNK;

	private RectTransform EGPKPHOIFCI;

	private RectTransform LBJAMBJGDIO;

	private UguiTextFadeTMP CCFENEOJELN;

	private UIEffectNoiseSpectrum DDPMOHOGFID;

	private Button EBKJPOHGDOK;

	private GFButton CHBNMACBGOO;

	private Animator IPBBNFAEBDO;

	private Image HBIICEPNCLH;

	[CompilerGenerated]
	private void HHHPHOCGFAN(GameObject MDLJCPCEJCM)
	{
		CCFENEOJELN.HBBBCLOIDPP();
	}

	private void LPGLMNFLDEG()
	{
		OMODPDLPGIE();
		PEGHNLFOCIL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object MDLJCPCEJCM) =>
		{
			BKAHDCCPEHL++;
			if (BKAHDCCPEHL >= JIOKLLGBMKC)
			{
				HBIICEPNCLH.fillAmount = 1f;
				OMODPDLPGIE();
			}
			else
			{
				HBIICEPNCLH.fillAmount = BKAHDCCPEHL / JIOKLLGBMKC;
			}
		}, null, -1);
	}

	public void PMFPKGHKKNI()
	{
		CCFENEOJELN.HBBBCLOIDPP();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrRecordDialog);
	}

	public void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			PMFPKGHKKNI();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			CCFENEOJELN.HBBBCLOIDPP();
		};
		MHCKECCEIAH.DCCGIKDBLPO(CHBNMACBGOO.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				OMCPKBHKFLO = !OMCPKBHKFLO;
				IPBBNFAEBDO.SetBool("UnLock", OMCPKBHKFLO);
				if (!OMCPKBHKFLO)
				{
					CriWareAudioController.NIFKNICFMKK();
				}
				else
				{
					HBIICEPNCLH.fillAmount = 0f;
					CriWareAudioController.BDMJNEDNEBM(CCMLDGNKANK[0], CCMLDGNKANK[1]);
					BKAHDCCPEHL = 0f;
					LPGLMNFLDEG();
				}
			}
		};
	}

	public OGKGHCNMOMC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			if (BLBAOLKJKLI.CEGOMBCLFEM is MLIJHIJMPPP)
			{
				FBOPMLIMLFL = BLBAOLKJKLI.CEGOMBCLFEM as MLIJHIJMPPP;
			}
			if (BLBAOLKJKLI.CEGOMBCLFEM is NPMNHFOAPPF)
			{
				AEAEHDGCPHH = BLBAOLKJKLI.CEGOMBCLFEM as NPMNHFOAPPF;
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FAPICEEJJGF();
		GEODFLMPBKA();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (AEAEHDGCPHH != null)
		{
			CriWareAudioController.NIFKNICFMKK();
		}
		OMODPDLPGIE();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void OPGELLEJGDF(GameObject MDLJCPCEJCM)
	{
		PMFPKGHKKNI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (FBOPMLIMLFL != null)
		{
			string eFAOABPGIJN = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? FBOPMLIMLFL.EFAOABPGIJN.EFBNCCHMFCE : FBOPMLIMLFL.OOCDACDOOPE.EFBNCCHMFCE);
			CCFENEOJELN.GOPNKEHHEGD(eFAOABPGIJN);
		}
		else if (AEAEHDGCPHH != null)
		{
			CCFENEOJELN.GOPNKEHHEGD(JPKBLHJDOAI.MEKONCAOKFG(AEAEHDGCPHH.OHMPBKJHAEB));
		}
		CCFENEOJELN.HBBBCLOIDPP();
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private void OMODPDLPGIE()
	{
		if (PEGHNLFOCIL != null)
		{
			PEGHNLFOCIL.OFCHJEBIIKP();
			PEGHNLFOCIL = null;
		}
	}

	[CompilerGenerated]
	private void FAHFNMDOOIF(object MDLJCPCEJCM)
	{
		BKAHDCCPEHL++;
		if (BKAHDCCPEHL >= JIOKLLGBMKC)
		{
			HBIICEPNCLH.fillAmount = 1f;
			OMODPDLPGIE();
		}
		else
		{
			HBIICEPNCLH.fillAmount = BKAHDCCPEHL / JIOKLLGBMKC;
		}
	}

	[CompilerGenerated]
	private void NNLKBMMMMBO(GameObject MDLJCPCEJCM)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			OMCPKBHKFLO = !OMCPKBHKFLO;
			IPBBNFAEBDO.SetBool("UnLock", OMCPKBHKFLO);
			if (!OMCPKBHKFLO)
			{
				CriWareAudioController.NIFKNICFMKK();
				return;
			}
			HBIICEPNCLH.fillAmount = 0f;
			CriWareAudioController.BDMJNEDNEBM(CCMLDGNKANK[0], CCMLDGNKANK[1]);
			BKAHDCCPEHL = 0f;
			LPGLMNFLDEG();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void GEODFLMPBKA()
	{
		HFGHFMJGDEH.anchoredPosition = Vector2.zero;
		if (FBOPMLIMLFL != null)
		{
			CHBNMACBGOO.gameObject.SetActive(value: false);
			EGPKPHOIFCI.gameObject.SetActive(value: false);
			LBJAMBJGDIO.gameObject.SetActive(value: true);
			DCLHIBHKHKB.text = FBOPMLIMLFL.FGEANDDHBBM.EFBNCCHMFCE;
			if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1)
			{
				HKBFFCPCLEB.text = FBOPMLIMLFL.OOCDACDOOPE.EFBNCCHMFCE;
			}
			else
			{
				HKBFFCPCLEB.text = FBOPMLIMLFL.EFAOABPGIJN.EFBNCCHMFCE;
			}
			ALECGJNLLNK.text = $"{FBOPMLIMLFL.IHLBHNFAMGG:00}";
		}
		else if (AEAEHDGCPHH != null)
		{
			HBIICEPNCLH.fillAmount = 0f;
			OMCPKBHKFLO = true;
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(AEAEHDGCPHH.FCKECCJMLBP);
			CCMLDGNKANK = dataById.OALBLBHCHJH.Split('/');
			CriWareAudioController.BDMJNEDNEBM(CCMLDGNKANK[0], CCMLDGNKANK[1]);
			LBJAMBJGDIO.gameObject.SetActive(value: false);
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(AEAEHDGCPHH.HCOFMKGEPLK);
			HKBFFCPCLEB.text = JPKBLHJDOAI.MEKONCAOKFG(AEAEHDGCPHH.OHMPBKJHAEB);
			EGPKPHOIFCI.gameObject.SetActive(value: true);
			CHBNMACBGOO.gameObject.SetActive(value: true);
			EGPKPHOIFCI.gameObject.SetActive(AEAEHDGCPHH.FCKECCJMLBP != 0);
			string text = CriWareAudioController.POCDNCEIBAI();
			string eMMOGKMBEIP = CCMLDGNKANK[0] + "_" + text;
			long FOKONLPKFEG = 0L;
			if (CriWareAudioController.DLGFEHLGDPI(eMMOGKMBEIP, CCMLDGNKANK[1], out FOKONLPKFEG))
			{
				BKAHDCCPEHL = 0f;
				JIOKLLGBMKC = FOKONLPKFEG / 1000;
				LPGLMNFLDEG();
			}
		}
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mText_Detail");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EGPKPHOIFCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Audio");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		CCFENEOJELN = EBPOFLJGDIC.GMBACJEEACH<UguiTextFadeTMP>("mTweenText_Details");
		DDPMOHOGFID = EBPOFLJGDIC.GMBACJEEACH<UIEffectNoiseSpectrum>("mUIEffectNoiseSpectrum_Effect");
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		CHBNMACBGOO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Audio");
		IPBBNFAEBDO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Audio");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IPBBNFAEBDO.SetBool("UnLock", OMCPKBHKFLO);
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.isDebug = false;
		}
	}
}

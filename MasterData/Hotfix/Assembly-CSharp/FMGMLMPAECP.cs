using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FMGMLMPAECP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint GLMHFKJLMDP;

	private PCODPEIDJAH KHPNDKKKENF;

	private bool DNDCMGGIKJM;

	private float AAPCMFDBFAE = 5.5f;

	private AJKNCHEJGEA MDFHNGJNPJK;

	private AJKNCHEJGEA POMJAFHMFNI;

	private AJKNCHEJGEA BDEEAPMPHJN;

	private bool AHICKFEHOPC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text PGNJGOFEKHH;

	private Text DCLHIBHKHKB;

	private Text CCCKGMCOKIN;

	private Component MIFDJNKHAEC;

	private Button GDAFPBPJKPG;

	private Image GCLAMIDCKEG;

	private Image LBHEJMDLBEI;

	private Text BENCIODCELI;

	private Text PHFCKFEONJG;

	private Image HFBNPHKJLBK;

	private Image JLBKIALJNHP;

	private Image CJJNCHLLDOD;

	private Image ADNBNCHADCC;

	private Image CINPFFBDKPC;

	private Image KNMKNOLCKGD;

	private Image IAAOAICEHHP;

	private Image GOOPBGDABOI;

	private Image JECHLKLEJJA;

	private Image GEJDEBKKECA;

	private void BILNMCEEAFE()
	{
		MDFHNGJNPJK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(AAPCMFDBFAE, (object BPNAMLNEDMJ) =>
		{
			MDFHNGJNPJK = null;
			DNDCMGGIKJM = true;
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(KHPNDKKKENF.EPPGFNADOHI);
			if (dataById != null)
			{
				string[] array = dataById.BBDOLBLPCNO.Split('/');
				AHICKFEHOPC = false;
				CriWareAudioController.BDMJNEDNEBM(array[0], array[1]);
				POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
				{
					if (!CriWareAudioController.JGFCMPIDEGA())
					{
						POPGKLPEHED();
					}
				}, null, -1);
				BDEEAPMPHJN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(30f, (object BPHHALPPCME) =>
				{
					POPGKLPEHED();
				});
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public FMGMLMPAECP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		MDFHNGJNPJK?.OFCHJEBIIKP();
		MDFHNGJNPJK = null;
		POPGKLPEHED();
		base.FALCDMCOLAO();
	}

	private void POPGKLPEHED()
	{
		if (!AHICKFEHOPC)
		{
			AHICKFEHOPC = true;
			POMJAFHMFNI?.OFCHJEBIIKP();
			POMJAFHMFNI = null;
			BDEEAPMPHJN?.OFCHJEBIIKP();
			BDEEAPMPHJN = null;
			CriWareAudioController.NIFKNICFMKK();
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (DNDCMGGIKJM)
		{
			PJOKPBJCEIJ.AFNCPJFDAOP = GLMHFKJLMDP;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrRenovationLoadingDialog);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CCCKGMCOKIN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDeco");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		HFBNPHKJLBK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic1");
		JLBKIALJNHP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic2");
		CJJNCHLLDOD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic3");
		ADNBNCHADCC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo1");
		CINPFFBDKPC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo2");
		KNMKNOLCKGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo3");
		IAAOAICEHHP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo2_1");
		GOOPBGDABOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Name");
		JECHLKLEJJA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Noise");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
	}

	protected override void HEIOIBOCHLK()
	{
		DNDCMGGIKJM = false;
		AHICKFEHOPC = true;
		base.HEIOIBOCHLK();
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		DCLHIBHKHKB.text = KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
		CLHFHGJABNF dataById = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(KHPNDKKKENF.HFEHAIICHFN);
		PHFCKFEONJG.text = dataById.BPKJECDDBJM.EFBNCCHMFCE;
		PGNJGOFEKHH.text = dataById.BPKJECDDBJM.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NICJEEFJIAD(KHPNDKKKENF.NLICOIEBJDC);
		LBHEJMDLBEI.sprite = APCFNMEIDEM.CEDEKFNOHFJ(KHPNDKKKENF.CLPIBAHMDDP);
		HFBNPHKJLBK.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Deco1");
		JLBKIALJNHP.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Deco1");
		CJJNCHLLDOD.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Deco2");
		ADNBNCHADCC.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Logo1");
		CINPFFBDKPC.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Logo1");
		KNMKNOLCKGD.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Logo1");
		IAAOAICEHHP.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Logo2");
		GOOPBGDABOI.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Name");
		JECHLKLEJJA.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Name");
		GEJDEBKKECA.sprite = APCFNMEIDEM.OBIKBPODOEO(dataById.KDOFGHLOOCC, "Img_ChrRenovationLoadingDialog_Name");
		BENCIODCELI.text = KHPNDKKKENF.ACCIGPJMFCH.EFBNCCHMFCE;
		BILNMCEEAFE();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void ONDLHKHLPDF(object BPNAMLNEDMJ)
	{
		MDFHNGJNPJK = null;
		DNDCMGGIKJM = true;
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(KHPNDKKKENF.EPPGFNADOHI);
		if (dataById == null)
		{
			return;
		}
		string[] array = dataById.BBDOLBLPCNO.Split('/');
		AHICKFEHOPC = false;
		CriWareAudioController.BDMJNEDNEBM(array[0], array[1]);
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (!CriWareAudioController.JGFCMPIDEGA())
			{
				POPGKLPEHED();
			}
		}, null, -1);
		BDEEAPMPHJN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(30f, (object BPHHALPPCME) =>
		{
			POPGKLPEHED();
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIChrRenovationPanel);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is uint gLMHFKJLMDP)
		{
			GLMHFKJLMDP = gLMHFKJLMDP;
		}
		KHPNDKKKENF = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
	}

	[CompilerGenerated]
	private void DFICGBDPDGD(object BPHHALPPCME)
	{
		if (!CriWareAudioController.JGFCMPIDEGA())
		{
			POPGKLPEHED();
		}
	}

	[CompilerGenerated]
	private void GCAJIMAJKKB(object BPHHALPPCME)
	{
		POPGKLPEHED();
	}
}

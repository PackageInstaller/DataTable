using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OEBCPOINKJD
{
	public uint FBLOLLOFEGM;

	private MOHIIAGNJIK AJEACFMKEAL;

	private uint DONIJOKCEHD;

	private int ADKNKBKGJFI;

	private int ABGAPFGAKIH;

	private int JKCHAACFLJH;

	private int CCJOONABDDF;

	private int OKJKEACOCKH;

	private bool NCEBBNCOBCO;

	private bool FGHPJNKLJLD;

	private bool GFDABLKFBKG;

	private Action<OEBCPOINKJD> ELBFPGKNNID;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DJFGIDFAJON;

	private Text ABHDIFCKBDB;

	private Text FPPLLCOJKHB;

	private Image NELCJDNCFMC;

	private RectTransform FDFABMENLCI;

	private RectTransform NHGDCMKNHDC;

	private Animator KJANDKJKEPE;

	private Text MACFLMBJBNJ;

	private Text AGEECMNNOHI;

	private Image KMONHPEIBDO;

	private RectTransform EKIOALJFJIE;

	private Image OGCKHDGBECK;

	private RectTransform MCJIFKLNJIN;

	private RectTransform LKEALOJGMIA;

	private Text OAKECNEBBAK;

	private Text LOMHPEGLBLM;

	private RectTransform OPPNJLOFDBB;

	private Animator CFOGKJCFJDE;

	private RectTransform DEOLIBEJOOO;

	private Animator KIDIGEFANFG;

	private RectTransform MAIJIEFJIGO;

	private Text LBEMKLOAPCD;

	private Image ABNAOMAGIOA;

	private Text AEAEMNGPIFA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DJFGIDFAJON = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_Normal");
		ABHDIFCKBDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle_Normal");
		FPPLLCOJKHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress_Normal");
		NELCJDNCFMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Chapter_Normal");
		FDFABMENLCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_LockNormal");
		NHGDCMKNHDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_Item_Normal");
		KJANDKJKEPE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimatior_Normal");
		MACFLMBJBNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_Slc");
		AGEECMNNOHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle_Slc");
		KMONHPEIBDO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Chapter_Slc");
		EKIOALJFJIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Boss_Slc");
		OGCKHDGBECK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Boss_Slc");
		MCJIFKLNJIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Boss_Complete_Slc");
		LKEALOJGMIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Lock_Slc");
		OAKECNEBBAK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content_Slc");
		LOMHPEGLBLM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress_Slc");
		OPPNJLOFDBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_Item_Slc");
		CFOGKJCFJDE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Item");
		DEOLIBEJOOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target_Slc");
		KIDIGEFANFG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Slc");
		MAIJIEFJIGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TragetNormal");
		LBEMKLOAPCD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RecommendLv");
		ABNAOMAGIOA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Infinite");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
	}

	private void CFHIPHDPNFF(GameObject PJIBLJBPEAO)
	{
		if (GFDABLKFBKG)
		{
			if (!FGHPJNKLJLD)
			{
				if (Singleton<HNKJJLDNLFI>.Instance.OCPJFJMFHKN(DONIJOKCEHD) == 1)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103108));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103121), AJEACFMKEAL.JJDBINEHHEK));
				}
			}
			else
			{
				FNCOAHGDLBB.BIGNPJFNKAP = 0u;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicDifficultySelectionPanel, AJEACFMKEAL.BJHIGAPDGBP);
			}
		}
		ELBFPGKNNID?.Invoke(this);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public OEBCPOINKJD(Transform NMMILDIJDLE)
	{
		Transform transform = UnityEngine.Object.Instantiate(NMMILDIJDLE.gameObject.GetComponent<ScrollListChild>().childItem);
		CABFAEFNFJI(transform);
		GCHGHJONMIB();
		MHCKECCEIAH.AEADHDGMMFL(transform.gameObject, NMMILDIJDLE);
		MHCKECCEIAH.DCCGIKDBLPO(NHGDCMKNHDC).onClick = CFHIPHDPNFF;
		MHCKECCEIAH.DCCGIKDBLPO(OPPNJLOFDBB).onClick = CFHIPHDPNFF;
	}

	private void PNEEPLALPDA(bool BPLAIKECKJD)
	{
		CFOGKJCFJDE.GetComponent<Animator>().SetInteger("ModeSwitch", (!BPLAIKECKJD) ? 1 : 0);
	}

	private void GCHGHJONMIB()
	{
		AJEACFMKEAL = null;
		DONIJOKCEHD = 0u;
		ADKNKBKGJFI = 0;
		ABGAPFGAKIH = 0;
		JKCHAACFLJH = 0;
		CCJOONABDDF = 0;
		OKJKEACOCKH = 0;
		NCEBBNCOBCO = false;
		FBLOLLOFEGM = 0u;
		FGHPJNKLJLD = false;
		GFDABLKFBKG = false;
	}

	public void OCJHPGDFPFE(bool HAGLNLAFGNA)
	{
		GFDABLKFBKG = HAGLNLAFGNA;
		CFOGKJCFJDE.GetComponent<Animator>().SetInteger("Switch", HAGLNLAFGNA ? 1 : 2);
	}

	public void BIAOPJMJOEO(Action<OEBCPOINKJD> HHEGMCDEJNF)
	{
		ELBFPGKNNID = HHEGMCDEJNF;
	}

	private void BIKFKNAMNIA()
	{
		ABHDIFCKBDB.text = AJEACFMKEAL.KLBBPLLAAOO.EFBNCCHMFCE;
		AGEECMNNOHI.text = AJEACFMKEAL.KLBBPLLAAOO.EFBNCCHMFCE;
		if (AJEACFMKEAL.MOCPBJJIDNB == 1)
		{
			uint num = 0u;
			for (int i = 0; i < LKPKEOCIFAI.DIIIDJKAMAD.Count; i++)
			{
				MOHIIAGNJIK mOHIIAGNJIK = LKPKEOCIFAI.DIIIDJKAMAD[i];
				if (mOHIIAGNJIK.MOCPBJJIDNB != 1 && mOHIIAGNJIK.IHCHOJFOAAJ > num)
				{
					num = mOHIIAGNJIK.IHCHOJFOAAJ;
				}
			}
			DJFGIDFAJON.text = $"E 00{num + 1}";
			MACFLMBJBNJ.text = $"E 00{num + 1}";
		}
		else
		{
			DJFGIDFAJON.text = $"E 00{FBLOLLOFEGM + 1}";
			MACFLMBJBNJ.text = $"E 00{FBLOLLOFEGM + 1}";
		}
		NELCJDNCFMC.sprite = APCFNMEIDEM.IPFGCIILFIL(AJEACFMKEAL.NAIFMGHBAOK + "_S");
		KMONHPEIBDO.sprite = APCFNMEIDEM.IPFGCIILFIL(AJEACFMKEAL.NAIFMGHBAOK + "_L");
		OAKECNEBBAK.text = AJEACFMKEAL.EAOFEBCIPEO.EFBNCCHMFCE;
		uint num2 = AJEACFMKEAL.JJDBINEHHEK;
		LBEMKLOAPCD.transform.parent.gameObject.SetActive(num2 != 0);
		if (num2 != 0)
		{
			LBEMKLOAPCD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103113), AJEACFMKEAL.JJDBINEHHEK);
		}
		uint num3 = Singleton<HNKJJLDNLFI>.Instance.IDIGOAEHHMK(DONIJOKCEHD);
		PKIOLEODKOH dataById = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(num3);
		OGCKHDGBECK.sprite = APCFNMEIDEM.AFDBCCAENOM(dataById.BMDGEEILGFI);
		FGHPJNKLJLD = Singleton<HNKJJLDNLFI>.Instance.DNHBPGGHDGD(DONIJOKCEHD);
		DEOLIBEJOOO.gameObject.SetActive(FGHPJNKLJLD);
		MAIJIEFJIGO.gameObject.SetActive(FGHPJNKLJLD);
		KJANDKJKEPE.SetBool("Bool", FGHPJNKLJLD);
		KIDIGEFANFG.SetBool("Bool", FGHPJNKLJLD);
		ABNAOMAGIOA.gameObject.SetActive(AJEACFMKEAL.MOCPBJJIDNB == 1);
		AEAEMNGPIFA.gameObject.SetActive(AJEACFMKEAL.MOCPBJJIDNB == 1);
		if (FGHPJNKLJLD)
		{
			ABNAOMAGIOA.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("SimCombatMythicPic/Img_SimCombatMythic_Infinite");
			if (Singleton<HNKJJLDNLFI>.Instance.LLOAHBDIIBN(DONIJOKCEHD))
			{
				FPPLLCOJKHB.text = "<color=#ed6a2bff>100%</color>";
				LOMHPEGLBLM.text = "<color=#ed6a2bff>100%</color>";
				MCJIFKLNJIN.gameObject.SetActive(value: true);
			}
			else
			{
				int num4 = Singleton<HNKJJLDNLFI>.Instance.PHNHEGJCKPL(DONIJOKCEHD);
				FPPLLCOJKHB.text = $"{num4}%";
				LOMHPEGLBLM.text = $"{num4}%";
				MCJIFKLNJIN.gameObject.SetActive(value: false);
			}
		}
		else
		{
			ABNAOMAGIOA.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("SimCombatMythicPic/Img_SimCombatMythic_Infinite_Lock");
		}
		if (AJEACFMKEAL.MOCPBJJIDNB == 1)
		{
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(Singleton<HNKJJLDNLFI>.Instance.BFDDLMIANIM);
			if (dataById2 != null)
			{
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById2.INGKKACELNO);
				DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById2.ONICPOLHFEP);
				string arg = dateTime.ToString("yyyy.MM.dd");
				string arg2 = dateTime2.ToString("yyyy.MM.dd");
				AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273016), arg, arg2);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void FABOJDPIMLK()
	{
		CFHIPHDPNFF(NHGDCMKNHDC.gameObject);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, MOHIIAGNJIK DMLAAAJAFLL)
	{
		IIOABMACGMK.gameObject.SetActive(value: true);
		AJEACFMKEAL = DMLAAAJAFLL;
		DONIJOKCEHD = DMLAAAJAFLL.BJHIGAPDGBP;
		FBLOLLOFEGM = (uint)JFDBEBMJNEE;
		BIKFKNAMNIA();
		OCJHPGDFPFE(HAGLNLAFGNA: false);
	}
}

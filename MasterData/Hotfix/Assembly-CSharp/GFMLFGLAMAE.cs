using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFMLFGLAMAE : AMJOFOKMMOL
{
	public static bool DNDBOHANMDC;

	private uint FNGJOOCFPDL;

	private long NILKLGIPNMI;

	private long DFENLGALDEA;

	private bool INBBPLCHIDH;

	private bool PLHLCDMAHEJ;

	private bool OHIAKECFHIK;

	private Color FMEPEDEDCMI = new Color(0.3294f, 0.3294f, 0.3294f, 0.9f);

	private Color CFEBDHOBLCC = new Color(0.3608f, 0.4471f, 0.6f, 0.85f);

	private Color LNCOMJNMJHH = new Color(0.3294f, 0.3294f, 0.3294f, 0.9f);

	private Color FPMBOADFKPK = new Color(0.102f, 0.1725f, 0.2f, 0.64f);

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private UICountdown AEAEMNGPIFA;

	private UICountdown CBGKNPIKOOG;

	private Image JGAHDBDOCOK;

	private Text ALECGJNLLNK;

	private GFButton HPOJMAGEJJC;

	private UICountdown OAJFPFOLIED;

	private Image ELBGMBGONBG;

	private GFButton NAOJIKOGCMD;

	private GFButton GGMOOAPGDEF;

	private RectTransform GKDDENBLEGI;

	private RectTransform HDNOCBKKKCH;

	private RectTransform JJIFHJMIBNG;

	private RectTransform OJKAONPCBKH;

	private Text OFPEDEFACEM;

	private Animator KNLOEPNJDIK;

	public string MKOAPFHOOAG => "Activity/Regress/RegressActivityItemV1.prefab";

	public void OHFINPJHGHO()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		ILLEHGEPANM(AEAEMNGPIFA, DFENLGALDEA);
		JCCPKIKHAMA dataById2 = LKPKEOCIFAI.FBPOPDGBECP.GetDataById(1L);
		uint num = dataById2.GMGBFNBIPIE;
		uint num2 = dataById2.DCHHBJBFKKI;
		ILLEHGEPANM(CBGKNPIKOOG, NILKLGIPNMI + 86400 * num);
		ILLEHGEPANM(OAJFPFOLIED, NILKLGIPNMI + 86400 * num2);
		BGHDKLHLGAE();
		INBBPLCHIDH = Singleton<MKEEOCNKMMM>.Instance.MOFJEIECGMD();
		PLHLCDMAHEJ = Singleton<MKEEOCNKMMM>.Instance.NNEJACGIDAL();
		OHIAKECFHIK = Singleton<MKEEOCNKMMM>.Instance.PNOLIJAACKE();
		BHIPKCOFOKP();
		GLKGDNLEHLA();
		JMIMJLGFKGJ();
		ANFPFLOKNOL();
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, BEELJPFHPGB);
		Singleton<MessageSystemEx>.Instance.AddListener(1504u, OLHNFKGJDGH);
		Singleton<MessageSystemEx>.Instance.AddListener(1505u, IJIFBIPKCIG);
	}

	private void ILLEHGEPANM(UICountdown AFBCAAPGAIL, long LMPKNNDBFFF)
	{
		AFBCAAPGAIL.GMBABDPHHIL(LMPKNNDBFFF);
	}

	private void IJIFBIPKCIG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OHIAKECFHIK = true;
		BHIPKCOFOKP();
	}

	private void GLKGDNLEHLA()
	{
		if (!INBBPLCHIDH)
		{
			uint num = Singleton<MKEEOCNKMMM>.Instance.FNLAEGOPHLI(190001u);
			uint num2 = Singleton<MKEEOCNKMMM>.Instance.FNLAEGOPHLI(190001u);
			if (num2 != 0)
			{
				ALECGJNLLNK.gameObject.SetActive(value: true);
				OFPEDEFACEM.text = HOMJKCMHFCE.OEFJKLGKDEC(260074);
				ALECGJNLLNK.text = $"<color=#F36814>{num2}</color>/{num}";
			}
			else
			{
				ALECGJNLLNK.gameObject.SetActive(value: false);
				OFPEDEFACEM.text = HOMJKCMHFCE.OEFJKLGKDEC(260170);
			}
		}
	}

	private void BEELJPFHPGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GLKGDNLEHLA();
	}

	private void GEDELEIGCHC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<MKEEOCNKMMM>.Instance.EPGJDCCMJKP(DFENLGALDEA);
		}
	}

	private void JMIMJLGFKGJ()
	{
		uint num = Singleton<MKEEOCNKMMM>.Instance.CADDLHBELKO() + Singleton<MKEEOCNKMMM>.Instance.ANFDHAGLIOH();
		HDNOCBKKKCH.gameObject.SetActive(num != 0);
		MFNAEIDHGFJ mFNAEIDHGFJ = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM();
		bool active = mFNAEIDHGFJ.PFBIHIAOKBP && mFNAEIDHGFJ.FKMHEHCPOFH >= 7;
		GKDDENBLEGI.gameObject.SetActive(active);
		uint num2 = Singleton<MKEEOCNKMMM>.Instance.GAEFMFMJCME() + Singleton<MKEEOCNKMMM>.Instance.APNNCBJELCO();
		JJIFHJMIBNG.gameObject.SetActive(num2 != 0);
	}

	public void FALCDMCOLAO()
	{
	}

	public void HEKGDJBHLCE()
	{
		INBBPLCHIDH = Singleton<MKEEOCNKMMM>.Instance.MOFJEIECGMD();
		PLHLCDMAHEJ = Singleton<MKEEOCNKMMM>.Instance.NNEJACGIDAL();
		OHIAKECFHIK = Singleton<MKEEOCNKMMM>.Instance.PNOLIJAACKE();
		BHIPKCOFOKP();
		GLKGDNLEHLA();
		JMIMJLGFKGJ();
		ANFPFLOKNOL();
	}

	private void BGHDKLHLGAE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HPOJMAGEJJC).onClick = PEOEKLBPMDC;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJIKOGCMD).onClick = KHJGDCLLIOG;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = GEDELEIGCHC;
	}

	private void ANFPFLOKNOL()
	{
		if (DNDBOHANMDC)
		{
			DNDBOHANMDC = false;
			KHJGDCLLIOG(null);
		}
	}

	private void OLHNFKGJDGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PLHLCDMAHEJ = true;
		BHIPKCOFOKP();
	}

	private void BHIPKCOFOKP()
	{
		if (PLHLCDMAHEJ)
		{
			ALECGJNLLNK.gameObject.SetActive(value: false);
			OFPEDEFACEM.text = HOMJKCMHFCE.OEFJKLGKDEC(260170);
		}
		JGAHDBDOCOK.color = (PLHLCDMAHEJ ? FMEPEDEDCMI : CFEBDHOBLCC);
		ELBGMBGONBG.color = (OHIAKECFHIK ? LNCOMJNMJHH : FPMBOADFKPK);
	}

	public void FAGHHFMMNLH()
	{
		PEFEECLIDJG();
	}

	public void PKBKGFGNFBL(ABODIJCIPCF OBEPKIONOOC)
	{
		FNGJOOCFPDL = OBEPKIONOOC.BJHIGAPDGBP;
		NILKLGIPNMI = OBEPKIONOOC.INGKKACELNO;
		DFENLGALDEA = OBEPKIONOOC.ONICPOLHFEP;
	}

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		CBGKNPIKOOG = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_TimeSimCombat");
		JGAHDBDOCOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SimCombat");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HPOJMAGEJJC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SimCombat");
		OAJFPFOLIED = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_TimeTarget");
		ELBGMBGONBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Target");
		NAOJIKOGCMD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Target");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		JJIFHJMIBNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskRedPoint");
		OJKAONPCBKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SimCombat");
		OFPEDEFACEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Remain");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void GJALCCPPOBL()
	{
		KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
	}

	private void PEOEKLBPMDC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (INBBPLCHIDH || PLHLCDMAHEJ)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260044));
				return;
			}
			PICGKEGKANA lCHDHKPOFMB = new PICGKEGKANA
			{
				EANJAPGEDGE = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleIndexPanel, lCHDHKPOFMB);
		}
	}

	private void KHJGDCLLIOG(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (INBBPLCHIDH || OHIAKECFHIK)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260044));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRegressQuestDialog, DFENLGALDEA);
			}
		}
	}
}

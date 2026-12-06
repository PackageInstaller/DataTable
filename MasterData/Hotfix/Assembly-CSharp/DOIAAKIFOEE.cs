using System;
using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using CriWare;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class DOIAAKIFOEE
{
	public enum JEIFNAKHAIM
	{
		Normal,
		BattleTwiceSpeed,
		BattleThriceSpeed,
		MAX
	}

	public static float KCCLIJGLKCL = 1f;

	public static float HHLHPDLIIPD = 1f;

	public static float ALOOJLMFALO = 1f;

	public static float ONLMAENOHFI = 1f;

	public static float MJKLHBDGAIL = 1f;

	public static float MILMFJPNHFM = 0.8f;

	public static float LOHNAPAKFDF = 0.8f;

	public static float HDOCGOACKJI = 0.8f;

	public static float EHDJONAHHCD = 0.8f;

	public static float DNBBEOMEMJI = 1f;

	private static string FHOBKLKNBDM = "";

	public const string HBBDHKIFBAN = "facilitySetting_";

	private static bool DGKILFMEIAJ = false;

	private static StringBuilder FLCABICDLFA = new StringBuilder();

	private static List<uint> IFMOJFEPGOF = new List<uint>(4);

	private static StringBuilder EGOMDHOLNEL = new StringBuilder();

	private static List<uint> DFLANJPJIJM = new List<uint>(4);

	private static StringBuilder NHGJPKPIFOP = new StringBuilder();

	private static List<uint> OEGPMJIMJKH = new List<uint>(4);

	private const char DCLLIBPBALE = ':';

	private static MapField<uint, int> HBDELHIJMML = new MapField<uint, int>();

	private static JEIFNAKHAIM LJLEGLFNIEE = JEIFNAKHAIM.BattleTwiceSpeed;

	private static bool PPCNKBIPGAO = true;

	private static bool PDNBAKNMDGB = true;

	private static bool BOHNHFJBOCK = false;

	private static bool ALHIEALCKFI = false;

	public static bool NFGCMOAANEH;

	private static bool BPOBHJJAOFL = true;

	public static bool PIMKAACGIJB = false;

	private static bool OGEBFJIGOMO = false;

	private static bool JCEFPAAKMAM = false;

	private static bool GCPMHBBOPKN = false;

	private static int LBMCDMKFEKH;

	private static bool DEDIGLBFAHC;

	private static bool JCEJLJLIMKM = false;

	private static bool GKFMLLHPNCE;

	public const float AAKFLEPFDDL = 40f;

	public const float ONEAAGFLGND = 40f;

	public const float CBONNGNLMCN = 40f;

	private static float HAKGFNNKOPC;

	private static bool BMIEDHLAHAN;

	private static float DIPABIGNKAF = 40f;

	private static JEDDCELOEPH.JEEDBIGHHOM AJHFDHFKBMD = JEDDCELOEPH.JEEDBIGHHOM.Performance;

	private static bool EINIBAHJBEG = false;

	public static bool LCBCGPOGKPE = true;

	private static bool CNONOFEDMPN = true;

	private static int EKHJNAILGPN = 0;

	private static bool CMEPBBLKCKL = false;

	private static bool PDMBNOPMBGD = false;

	private static int CEPOIPJFNHO = 0;

	public static float POCCNBNAEGD = 0.51f;

	public static float CADDDGNAKEF = 0.51f;

	private static float PLEGAMLHBFI = 0.51f;

	private static float KLJCEINMNDI = 0.51f;

	private static float BKLJHGFALMH = 0.51f;

	public static readonly int[] OIELNBPCAKG = new int[4] { 1, 3, 4, 5 };

	private static int JIIHMBOGNDM = -1;

	private static int FBACBIKBDDK = 0;

	private static int DHIFFOBDAOB = 0;

	private static int COFFCDBGBBD = 0;

	private static int FMMCBEHMADP = 0;

	private static int HLMGOGKLEEJ = 1;

	private static int PABPLIBLDGF = 0;

	private static int AAIMHCOJGKO = 0;

	private static int OGKAKILGHFP = 1;

	private static int OLBBDNDPIGA = 0;

	private static int NEBHKNBOOEF = 0;

	private static int EFNDCPFCNGM = 0;

	private static int JBDLLNCHEOF = 1;

	private static int DHHLFBJDMGG = 0;

	private static int IFCJGICLDKA = 0;

	private static int NBHHCCFPKNE = 0;

	private static bool BLGAIMPAKJA = true;

	private static bool MABLGBPCLKI = true;

	private static string GHKCNCJPCJC = string.Empty;

	private static string BCCNEBKBHML = string.Empty;

	private static string EHPFIMFFJNI = string.Empty;

	private static int BEOHCPBBFBE = 1;

	public static float[] CJCNMFMKLGE = new float[4] { 0.85f, 1f, 1.15f, 1.3f };

	public static MapField<uint, int> EELNNCJFJGE => HBDELHIJMML;

	public static JEIFNAKHAIM AJMJMLOJEIL
	{
		get
		{
			return LJLEGLFNIEE;
		}
		set
		{
			LJLEGLFNIEE = value;
		}
	}

	public static float EKFEFNHELMJ => DJOCEAILIGL(LJLEGLFNIEE);

	public static bool PNBJBJPHJOC
	{
		get
		{
			return PPCNKBIPGAO;
		}
		set
		{
			if (value != PPCNKBIPGAO)
			{
				PPCNKBIPGAO = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eAimCloseUp", value ? 1 : 0);
			}
		}
	}

	public static bool BNDFCFKDLHG
	{
		get
		{
			return PDNBAKNMDGB;
		}
		set
		{
			if (value != PDNBAKNMDGB)
			{
				PDNBAKNMDGB = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eCameraRotateBtn", value ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(101046u, value);
			}
		}
	}

	public static bool AMPOBADPODP
	{
		get
		{
			return BOHNHFJBOCK;
		}
		set
		{
			if (value != BOHNHFJBOCK)
			{
				BOHNHFJBOCK = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eCameraRotateBtnMode", value ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(101046u, value);
			}
		}
	}

	public static bool PJPPBEMAMON
	{
		get
		{
			return ALHIEALCKFI;
		}
		set
		{
			if (value != ALHIEALCKFI)
			{
				ALHIEALCKFI = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eNewOperateMode", value ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(101047u, value);
			}
		}
	}

	public static bool KIMKDLCAMMK
	{
		get
		{
			return NFGCMOAANEH;
		}
		set
		{
			if (value != NFGCMOAANEH)
			{
				NFGCMOAANEH = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eSplitScreenMode", value ? 1 : 0);
			}
		}
	}

	public static bool BLBDAEKDPGO
	{
		get
		{
			return BPOBHJJAOFL;
		}
		set
		{
			if (value != BPOBHJJAOFL)
			{
				BPOBHJJAOFL = value;
				PlayerPrefs.SetInt("eCameraZoom", value ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(101050u, value);
			}
		}
	}

	public static bool KHDFLLJPEFN
	{
		get
		{
			return PIMKAACGIJB;
		}
		set
		{
			if (value != PIMKAACGIJB)
			{
				PIMKAACGIJB = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eCameraTest", value ? 1 : 0);
			}
		}
	}

	public static bool IFGABDAGPOK
	{
		get
		{
			return DGKILFMEIAJ;
		}
		set
		{
			DGKILFMEIAJ = value;
		}
	}

	public static bool AFHCPDKOJLJ
	{
		get
		{
			if (PlayerPrefs.HasKey(FHOBKLKNBDM + "ePreArrangeEnable"))
			{
				OGEBFJIGOMO = PlayerPrefs.GetInt(FHOBKLKNBDM + "ePreArrangeEnable") == 0;
			}
			else
			{
				OGEBFJIGOMO = LKPKEOCIFAI.FNDKCHDODEH.HKNNHEDKHPD == 0;
			}
			return OGEBFJIGOMO;
		}
		set
		{
			if (value != OGEBFJIGOMO)
			{
				OGEBFJIGOMO = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "ePreArrangeEnable", (!value) ? 1 : 0);
			}
		}
	}

	public static bool LDMAFDHNODL
	{
		get
		{
			if (PlayerPrefs.HasKey(FHOBKLKNBDM + "eScopeTypeState"))
			{
				JCEFPAAKMAM = PlayerPrefs.GetInt(FHOBKLKNBDM + "eScopeTypeState") == 1;
			}
			return JCEFPAAKMAM;
		}
		set
		{
			if (value != JCEFPAAKMAM)
			{
				JCEFPAAKMAM = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eScopeTypeState", value ? 1 : 0);
			}
		}
	}

	public static bool DEDDOLDGEDP
	{
		get
		{
			if (PlayerPrefs.HasKey(FHOBKLKNBDM + "eQuickkill"))
			{
				GCPMHBBOPKN = PlayerPrefs.GetInt(FHOBKLKNBDM + "eQuickkill", 0) == 0;
			}
			if (GCPMHBBOPKN)
			{
				return !KNOHAFAPDHF.GJOKPCGDMIF();
			}
			return false;
		}
		set
		{
			if (value != GCPMHBBOPKN)
			{
				GCPMHBBOPKN = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eQuickkill", (!value) ? 1 : 0);
			}
		}
	}

	public static int FCLBEGOAOPM
	{
		get
		{
			if (PlayerPrefs.HasKey(FHOBKLKNBDM + "ChangeBattleSpeed"))
			{
				LBMCDMKFEKH = PlayerPrefs.GetInt(FHOBKLKNBDM + "ChangeBattleSpeed");
			}
			return LBMCDMKFEKH;
		}
		set
		{
			if (value != LBMCDMKFEKH)
			{
				LBMCDMKFEKH = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "ChangeBattleSpeed", value);
			}
		}
	}

	public static bool NMCKCGOLLLK
	{
		get
		{
			if (PlayerPrefs.HasKey(FHOBKLKNBDM + "eGridLine"))
			{
				DEDIGLBFAHC = PlayerPrefs.GetInt(FHOBKLKNBDM + "eGridLine") == 1;
			}
			return DEDIGLBFAHC;
		}
		set
		{
			if (value != DEDIGLBFAHC)
			{
				DEDIGLBFAHC = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eGridLine", value ? 1 : 0);
			}
		}
	}

	public static bool LBEADNHFGAP
	{
		get
		{
			return JCEJLJLIMKM;
		}
		set
		{
			if (value != JCEJLJLIMKM)
			{
				JCEJLJLIMKM = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eShowSkillSimple", value ? 1 : 0);
			}
		}
	}

	public static bool GAIOIGJDCKD
	{
		get
		{
			return GKFMLLHPNCE;
		}
		set
		{
			if (value != GKFMLLHPNCE)
			{
				GKFMLLHPNCE = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eSubStageGuid, GKFMLLHPNCE ? 1 : 0);
			}
		}
	}

	public static float HLGMCCPMDPJ => LKPKEOCIFAI.CAHFMCNKGKL.PEFLGKMEJBF[0];

	public static float APPKFCMCALF => LKPKEOCIFAI.CAHFMCNKGKL.PEFLGKMEJBF[1];

	public static float OJGNEOGHMAJ => LKPKEOCIFAI.CAHFMCNKGKL.PEFLGKMEJBF[2];

	public static float NKHPFEJAKMB
	{
		get
		{
			if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
			{
				return 40f;
			}
			return DIPABIGNKAF;
		}
		set
		{
			if (Math.Abs(DIPABIGNKAF - value) > 0.001f)
			{
				DIPABIGNKAF = value;
			}
		}
	}

	public static float JJCKEGMLLEG
	{
		get
		{
			if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
			{
				return LKPKEOCIFAI.FNDKCHDODEH.OKMNAAKCFDK;
			}
			return HAKGFNNKOPC;
		}
		set
		{
			if (Math.Abs(HAKGFNNKOPC - value) > 0.001f)
			{
				HAKGFNNKOPC = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eCameraAngle, (int)HAKGFNNKOPC);
				Singleton<MessageSystemEx>.Instance.SendMessage(101051u, value, NKHPFEJAKMB);
			}
		}
	}

	public static bool MEADEDBENEP
	{
		get
		{
			return BMIEDHLAHAN;
		}
		set
		{
			if (value != BMIEDHLAHAN)
			{
				BMIEDHLAHAN = value;
				Singleton<MessageSystemEx>.Instance.SendMessage(101051u, value, NKHPFEJAKMB);
			}
		}
	}

	public static JEDDCELOEPH.JEEDBIGHHOM HGIFCJABNKJ
	{
		get
		{
			return AJHFDHFKBMD;
		}
		set
		{
			if (AJHFDHFKBMD != value)
			{
				AJHFDHFKBMD = value;
				Singleton<GHGCBIIEHFO>.Instance.KMNDMMPJMPK();
				IHIDEOFKNCA(FEJNIKEFGAD.eCameraMode, (int)AJHFDHFKBMD);
				Singleton<MessageSystemEx>.Instance.SendMessage(101052u, value);
			}
		}
	}

	public static bool DMBKNJJLPEJ
	{
		get
		{
			return EINIBAHJBEG;
		}
		set
		{
			if (EINIBAHJBEG != value)
			{
				EINIBAHJBEG = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eAutoCamera, EINIBAHJBEG ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(101052u, value);
			}
		}
	}

	public static bool BFBDHJLNFPM
	{
		get
		{
			return LCBCGPOGKPE;
		}
		set
		{
			if (value != LCBCGPOGKPE)
			{
				LCBCGPOGKPE = value;
			}
		}
	}

	public static bool MEFGNCFIJIH
	{
		get
		{
			return CNONOFEDMPN;
		}
		set
		{
			if (value != CNONOFEDMPN)
			{
				CNONOFEDMPN = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eSkillDouble, value ? 1 : 0);
			}
		}
	}

	public static int ABFFILNACLK
	{
		get
		{
			return EKHJNAILGPN;
		}
		set
		{
			if (value != EKHJNAILGPN)
			{
				EKHJNAILGPN = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eSubStageWarnType, value);
				Singleton<MessageSystemEx>.Instance.SendMessage(98u);
			}
		}
	}

	public static bool HGLFLOIKNKO
	{
		get
		{
			CMEPBBLKCKL = BDIIAKKDLLD(FEJNIKEFGAD.eMagicFieldEffectShow) == 1;
			return CMEPBBLKCKL;
		}
		set
		{
			if (value != CMEPBBLKCKL)
			{
				CMEPBBLKCKL = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eMagicFieldEffectShow, value ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(new DNJBEJGCEKM(75u, value));
			}
		}
	}

	public static bool AAMBFOCKJKN
	{
		get
		{
			return PDMBNOPMBGD;
		}
		set
		{
			if (value != PDMBNOPMBGD)
			{
				PDMBNOPMBGD = value;
				PlayerPrefs.SetInt(FHOBKLKNBDM + "eNameplateThreeD", value ? 1 : 0);
			}
		}
	}

	public static int FPGMLHJBCMP
	{
		get
		{
			CEPOIPJFNHO = BDIIAKKDLLD(FEJNIKEFGAD.eCameraDir);
			return CEPOIPJFNHO;
		}
		set
		{
			if (value != CEPOIPJFNHO)
			{
				CEPOIPJFNHO = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eCameraDir, value);
			}
		}
	}

	public static float LNPBNIKKHLI
	{
		get
		{
			float num = ONLMAENOHFI;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.KPMNMCHJFGI;
			}
			return Mathf.Min(1f, BEKFODABDDP / num);
		}
	}

	public static float BEKFODABDDP
	{
		get
		{
			if (GameSettingConfig.CheckHasAttribute("facilitySetting_eVolumeValue"))
			{
				return GameSettingConfig.GetFloat("facilitySetting_eVolumeValue");
			}
			return POCCNBNAEGD;
		}
		set
		{
			float num = ONLMAENOHFI;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.KPMNMCHJFGI;
			}
			if (value * num != POCCNBNAEGD)
			{
				POCCNBNAEGD = value * num;
				GameSettingConfig.SetFloat("facilitySetting_eVolumeValue", value * num);
				CriWareAudioController.DAFGJFLFHLM(value * num);
			}
		}
	}

	public static float OHDOFCPBNLE
	{
		get
		{
			float num = ALOOJLMFALO;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.PBIBEAIALJL;
			}
			return BFGNNBJIFNA / num;
		}
	}

	public static float BFGNNBJIFNA
	{
		get
		{
			if (GameSettingConfig.CheckHasAttribute("facilitySetting_eVoiceValue"))
			{
				return GameSettingConfig.GetFloat("facilitySetting_eVoiceValue");
			}
			return CADDDGNAKEF;
		}
		set
		{
			float num = ALOOJLMFALO;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.PBIBEAIALJL;
			}
			if (value * num != CADDDGNAKEF)
			{
				CADDDGNAKEF = value * num;
				GameSettingConfig.SetFloat("facilitySetting_eVoiceValue", value * num);
			}
			CriWareAudioController.BACFCADKHIF(value * num);
		}
	}

	public static float FFGBBDDCILB
	{
		get
		{
			float num = HHLHPDLIIPD;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.NNIENGFMCOJ;
			}
			return Mathf.Min(1f, LFAJGENDKND / num);
		}
	}

	public static float LFAJGENDKND
	{
		get
		{
			if (GameSettingConfig.CheckHasAttribute("facilitySetting_eBGMVolumeValue"))
			{
				return GameSettingConfig.GetFloat("facilitySetting_eBGMVolumeValue");
			}
			return PLEGAMLHBFI;
		}
		set
		{
			float num = HHLHPDLIIPD;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.NNIENGFMCOJ;
			}
			if (value * num != PLEGAMLHBFI)
			{
				PLEGAMLHBFI = value * num;
				GameSettingConfig.SetFloat("facilitySetting_eBGMVolumeValue", value * num);
				CriWareAudioController.DCPFMGHBIND(value * num);
			}
		}
	}

	public static float PJGLKFAMJJI
	{
		get
		{
			float num = KCCLIJGLKCL;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.HJDPMBACFCE;
			}
			return OHMCGEGGBBE / num;
		}
	}

	public static float OHMCGEGGBBE
	{
		get
		{
			if (!GameSettingConfig.CheckHasAttribute("facilitySetting_eMovieVolumeValue"))
			{
				return KLJCEINMNDI;
			}
			return GameSettingConfig.GetFloat("facilitySetting_eMovieVolumeValue");
		}
		set
		{
			float num = Mathf.Clamp01(value);
			float num2 = KCCLIJGLKCL;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num2 = (float)LKPKEOCIFAI.HJEOEEHIBHG.HJDPMBACFCE;
			}
			if (num * num2 != KLJCEINMNDI)
			{
				KLJCEINMNDI = num * num2;
				GameSettingConfig.SetFloat("facilitySetting_eMovieVolumeValue", num * num2);
				CriWareAudioController.ICLAOFGNGHK(num * num2);
			}
		}
	}

	public static float JCEPCLHGDFG
	{
		get
		{
			float num = MJKLHBDGAIL;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.GGBALIHALIN;
			}
			return IJBCNLAHKKD / num;
		}
	}

	public static float IJBCNLAHKKD
	{
		get
		{
			if (!GameSettingConfig.CheckHasAttribute("facilitySetting_eMasterBusVolumeValue"))
			{
				return BKLJHGFALMH;
			}
			return GameSettingConfig.GetFloat("facilitySetting_eMasterBusVolumeValue");
		}
		set
		{
			float num = Mathf.Clamp01(value);
			float num2 = MJKLHBDGAIL;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num2 = (float)LKPKEOCIFAI.HJEOEEHIBHG.GGBALIHALIN;
			}
			num *= num2;
			if (num != BKLJHGFALMH)
			{
				BKLJHGFALMH = num;
				GameSettingConfig.SetFloat("facilitySetting_eMasterBusVolumeValue", num);
				CriWareAudioController.FKPJBMEECKE(num);
			}
		}
	}

	public static bool PCAKKGEOIDP
	{
		get
		{
			return GameSettingConfig.GetInt("facilitySetting_eBackenBgmPlay") > 0;
		}
		set
		{
			if (value != PCAKKGEOIDP)
			{
				GameSettingConfig.SetInt("facilitySetting_eBackenBgmPlay", value ? 1 : 0);
				Singleton<AccountNetCmdHandler>.Instance.BMFPFENLLIL(BLMMGGMMKEH.BackendBgmPlay, value);
				CriAtomServer.KeepPlayingSoundOnPause = value;
			}
		}
	}

	public static bool MKILGKBFCIO
	{
		get
		{
			return GameSettingConfig.GetInt("facilitySetting_eLoginVoice") > 0;
		}
		set
		{
			if (value != MKILGKBFCIO)
			{
				GameSettingConfig.SetInt("facilitySetting_eLoginVoice", value ? 1 : 0);
				Singleton<AccountNetCmdHandler>.Instance.BMFPFENLLIL(BLMMGGMMKEH.CloseLoginVoice, value);
			}
		}
	}

	public static int MJJPFPHICKM
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eAllQualityVale"))
			{
				JIIHMBOGNDM = PlayerPrefs.GetInt("facilitySetting_eAllQualityVale");
			}
			return JIIHMBOGNDM;
		}
		set
		{
			if (value != JIIHMBOGNDM)
			{
				JIIHMBOGNDM = value;
				PlayerPrefs.SetInt("facilitySetting_eAllQualityVale", value);
			}
		}
	}

	public static int POJKAANGHOA
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eRenderQualityValue"))
			{
				FBACBIKBDDK = PlayerPrefs.GetInt("facilitySetting_eRenderQualityValue");
			}
			return FBACBIKBDDK;
		}
		set
		{
			if (value != FBACBIKBDDK)
			{
				FBACBIKBDDK = value;
				PlayerPrefs.SetInt("facilitySetting_eRenderQualityValue", value);
				Singleton<MBHDLHCPHHN>.Instance.LMJKLKJBHPG();
			}
		}
	}

	public static int HNFLNBHJGCK
	{
		get
		{
			return IMGCCKBNKIG(11u);
		}
		set
		{
			OCMEOIBBIEC(11u, value);
		}
	}

	public static float IDGGLNFCIIC
	{
		get
		{
			return FAODFLICIHC(12u);
		}
		set
		{
			OCMEOIBBIEC(12u, value);
		}
	}

	public static float DFMCOOGKOKE
	{
		get
		{
			return FAODFLICIHC(13u);
		}
		set
		{
			OCMEOIBBIEC(13u, value);
		}
	}

	public static float NABMPGHGJJA
	{
		get
		{
			return FAODFLICIHC(14u);
		}
		set
		{
			OCMEOIBBIEC(14u, value);
		}
	}

	public static bool ILNIBBMIJMB
	{
		get
		{
			return IMGCCKBNKIG(15u) > 0;
		}
		set
		{
			OCMEOIBBIEC(15u, value ? 1 : 0);
		}
	}

	public static int HHGJECGMJNH
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eShadowValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eShadowValue");
			}
			return DHIFFOBDAOB;
		}
		set
		{
			if (value != DHIFFOBDAOB)
			{
				DHIFFOBDAOB = value;
				PlayerPrefs.SetInt("facilitySetting_eShadowValue", value);
				Singleton<MBHDLHCPHHN>.Instance.EMGKNFFEFAF();
			}
		}
	}

	public static int MPPAGKFMHBN
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_ePostprocessingValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_ePostprocessingValue");
			}
			return COFFCDBGBBD;
		}
		set
		{
			if (value != COFFCDBGBBD)
			{
				COFFCDBGBBD = value;
				PlayerPrefs.SetInt("facilitySetting_ePostprocessingValue", value);
				Singleton<MBHDLHCPHHN>.Instance.HCOBOFAEIHC();
			}
		}
	}

	public static int KLHHMEGAGHN
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eEffectValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eEffectValue");
			}
			return FMMCBEHMADP;
		}
		set
		{
			if (value != FMMCBEHMADP)
			{
				FMMCBEHMADP = value;
				PlayerPrefs.SetInt("facilitySetting_eEffectValue", value);
				Singleton<MBHDLHCPHHN>.Instance.FFLGMECCCPJ();
			}
		}
	}

	public static int JHLLFFMEEAA
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eFPSValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eFPSValue");
			}
			return HLMGOGKLEEJ;
		}
		set
		{
			if (value != HLMGOGKLEEJ)
			{
				HLMGOGKLEEJ = value;
				PlayerPrefs.SetInt("facilitySetting_eFPSValue", value);
				Singleton<MBHDLHCPHHN>.Instance.JKJACODPAKN();
			}
		}
	}

	public static int FOICAJBKGLO
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eBloomValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eBloomValue");
			}
			return PABPLIBLDGF;
		}
		set
		{
			if (value != PABPLIBLDGF)
			{
				PABPLIBLDGF = value;
				PlayerPrefs.SetInt("facilitySetting_eBloomValue", value);
				Singleton<MBHDLHCPHHN>.Instance.LKAAIILLGJE();
			}
		}
	}

	public static int HIKIJHBDEBB
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eVSyncValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eVSyncValue");
			}
			return AAIMHCOJGKO;
		}
		set
		{
			if (value != AAIMHCOJGKO)
			{
				AAIMHCOJGKO = value;
				PlayerPrefs.SetInt("facilitySetting_eVSyncValue", value);
				Singleton<MBHDLHCPHHN>.Instance.IMAIFHEGJBG();
			}
		}
	}

	public static int GLDIHAJJGLH
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eAntiAliasingValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eAntiAliasingValue");
			}
			return OGKAKILGHFP;
		}
		set
		{
			if (value != OGKAKILGHFP)
			{
				OGKAKILGHFP = value;
				PlayerPrefs.SetInt("facilitySetting_eAntiAliasingValue", value);
				Singleton<MBHDLHCPHHN>.Instance.IOKIHNIKGLE();
			}
		}
	}

	public static int DBEDDCBLEMP
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eOutlineValue"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eOutlineValue");
			}
			return OLBBDNDPIGA;
		}
		set
		{
			if (value != OLBBDNDPIGA)
			{
				OLBBDNDPIGA = value;
				PlayerPrefs.SetInt("facilitySetting_eOutlineValue", value);
				Singleton<MBHDLHCPHHN>.Instance.OBGGPALDDAL();
			}
		}
	}

	public static int BOPBGHBOAFG
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eSuperResolution"))
			{
				NEBHKNBOOEF = PlayerPrefs.GetInt("facilitySetting_eSuperResolution");
			}
			return NEBHKNBOOEF;
		}
		set
		{
			if (value != NEBHKNBOOEF)
			{
				NEBHKNBOOEF = value;
				PlayerPrefs.SetInt("facilitySetting_eSuperResolution", value);
				Singleton<MBHDLHCPHHN>.Instance.DOLCDACJAGB();
			}
		}
	}

	public static int IGECGDACECE
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eResolutionValue"))
			{
				EFNDCPFCNGM = PlayerPrefs.GetInt("facilitySetting_eResolutionValue");
			}
			return EFNDCPFCNGM;
		}
		set
		{
			if (value != EFNDCPFCNGM)
			{
				EFNDCPFCNGM = value;
				PlayerPrefs.SetInt("facilitySetting_eResolutionValue", value);
				FOHPIPFKGBP(EFNDCPFCNGM);
			}
		}
	}

	public static int BMMABFOLLPO
	{
		get
		{
			JBDLLNCHEOF = BDIIAKKDLLD(FEJNIKEFGAD.eShowElementType, 1);
			return JBDLLNCHEOF;
		}
		set
		{
			if (value != JBDLLNCHEOF)
			{
				JBDLLNCHEOF = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eShowElementType, JBDLLNCHEOF);
				Singleton<MessageSystemEx>.Instance.SendMessage(new DNJBEJGCEKM(79u, value));
			}
		}
	}

	public static int PNAIJIOMCBO
	{
		get
		{
			return DHHLFBJDMGG;
		}
		set
		{
			if (value != DHHLFBJDMGG)
			{
				DHHLFBJDMGG = value;
				IHIDEOFKNCA(FEJNIKEFGAD.ePlayUltraType, DHHLFBJDMGG);
			}
		}
	}

	public static int EILABNCCLCN
	{
		get
		{
			return IFCJGICLDKA;
		}
		set
		{
			if (value != IFCJGICLDKA)
			{
				IFCJGICLDKA = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eSpecialPerformType, IFCJGICLDKA);
			}
		}
	}

	public static int FNPFFHAGKMJ
	{
		get
		{
			return NBHHCCFPKNE;
		}
		set
		{
			if (value != NBHHCCFPKNE)
			{
				NBHHCCFPKNE = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eSupportSkillCutsceneType, NBHHCCFPKNE);
			}
		}
	}

	public static bool GBHNNEPCAEG
	{
		get
		{
			return BLGAIMPAKJA;
		}
		set
		{
			if (value != BLGAIMPAKJA)
			{
				BLGAIMPAKJA = value;
				IHIDEOFKNCA(FEJNIKEFGAD.ePreviewReduceDamage, value ? 1 : 0);
			}
		}
	}

	public static bool MLFKOCCGEKG
	{
		get
		{
			return MABLGBPCLKI;
		}
		set
		{
			if (value != MABLGBPCLKI)
			{
				MABLGBPCLKI = value;
				IHIDEOFKNCA(FEJNIKEFGAD.eSkillAnimationSpeedSetting, value ? 1 : 0);
			}
		}
	}

	public static string CPHPHDBECNH
	{
		get
		{
			return GHKCNCJPCJC;
		}
		set
		{
			if (value != GHKCNCJPCJC)
			{
				GHKCNCJPCJC = value;
				PlayerPrefs.SetString(FHOBKLKNBDM + "eLastCacheTime", GHKCNCJPCJC);
			}
		}
	}

	public static string EOKAEHOHFFO
	{
		get
		{
			return BCCNEBKBHML;
		}
		set
		{
			if (value != BCCNEBKBHML)
			{
				BCCNEBKBHML = value;
				PlayerPrefs.SetString(FHOBKLKNBDM + "ePlayUltraRoles", BCCNEBKBHML);
			}
		}
	}

	public static string IIINGKKPHAA
	{
		get
		{
			return EHPFIMFFJNI;
		}
		set
		{
			if (value != EHPFIMFFJNI)
			{
				EHPFIMFFJNI = value;
				PlayerPrefs.SetString(FHOBKLKNBDM + "eSpecialPerformType", EHPFIMFFJNI);
			}
		}
	}

	public static int BGKALMEMHPN
	{
		get
		{
			if (PlayerPrefs.HasKey("facilitySetting_eRenderScale"))
			{
				return PlayerPrefs.GetInt("facilitySetting_eRenderScale");
			}
			return BEOHCPBBFBE;
		}
		set
		{
			if (value != BEOHCPBBFBE)
			{
				BEOHCPBBFBE = value;
				PlayerPrefs.SetInt("facilitySetting_eRenderScale", value);
				Singleton<MBHDLHCPHHN>.Instance.CEDHGPOIIGK();
			}
		}
	}

	public static void GGMBBFPLMHH()
	{
	}

	public static void HPLMDIJLJMP()
	{
		PNAIJIOMCBO = BDIIAKKDLLD(FEJNIKEFGAD.ePlayUltraType);
		EILABNCCLCN = BDIIAKKDLLD(FEJNIKEFGAD.eSpecialPerformType);
		FNPFFHAGKMJ = BDIIAKKDLLD(FEJNIKEFGAD.eSupportSkillCutsceneType);
		GBHNNEPCAEG = BDIIAKKDLLD(FEJNIKEFGAD.ePreviewReduceDamage, 1) == 1;
		HGIFCJABNKJ = (JEDDCELOEPH.JEEDBIGHHOM)BDIIAKKDLLD(FEJNIKEFGAD.eCameraMode, 2);
		DMBKNJJLPEJ = BDIIAKKDLLD(FEJNIKEFGAD.eAutoCamera, 1) == 1;
		if (HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Standard)
		{
			HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Performance;
		}
		JJCKEGMLLEG = BDIIAKKDLLD(FEJNIKEFGAD.eCameraAngle, (int)APPKFCMCALF);
		MEFGNCFIJIH = BDIIAKKDLLD(FEJNIKEFGAD.eSkillDouble) == 1;
		MLFKOCCGEKG = BDIIAKKDLLD(FEJNIKEFGAD.eSkillAnimationSpeedSetting) > 0;
		ABFFILNACLK = BDIIAKKDLLD(FEJNIKEFGAD.eSubStageWarnType);
		GAIOIGJDCKD = BDIIAKKDLLD(FEJNIKEFGAD.eSubStageGuid, 1) == 1;
		FNHHJLNCDCI fNHHJLNCDCI = Singleton<OGNDAJIEOHA>.Instance.FNHHJLNCDCI;
		if (fNHHJLNCDCI != null && fNHHJLNCDCI.CEJHGHDMNPM)
		{
			MEADEDBENEP = true;
		}
		else
		{
			MEADEDBENEP = false;
		}
	}

	public static void JJFNGIMNJJM()
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();
		FHOBKLKNBDM = "dev" + "_" + text;
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eAimCloseUp");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eCameraTest");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eCameraRotateBtn");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eCameraRotateBtnMode");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eNewOperateMode");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eSplitScreenMode");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "ChangeBattleSpeed");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "ePlayUltraRoles");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eSpecialPerformType");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eLastCacheTime");
		PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eShowSkillSimple");
		LJLEGLFNIEE = JEIFNAKHAIM.Normal;
	}

	public static void IALPOGIKMDL(uint MGCHOMNCHKJ)
	{
		if (IFCJGICLDKA != 2)
		{
			return;
		}
		foreach (uint item in DFLANJPJIJM)
		{
			if (item == MGCHOMNCHKJ)
			{
				return;
			}
		}
		EGOMDHOLNEL.Append(MGCHOMNCHKJ.ToString());
		EGOMDHOLNEL.Append(':');
		DFLANJPJIJM.Add(MGCHOMNCHKJ);
		IIINGKKPHAA = EGOMDHOLNEL.ToString();
	}

	public static void GNPIIBCPNHE()
	{
		CPHPHDBECNH = PlayerPrefs.GetString(FHOBKLKNBDM + "eLastCacheTime", string.Empty);
		if (DHGPGLOPAKF())
		{
			MIMJCDFOPFH();
			PlayerPrefs.DeleteKey(FHOBKLKNBDM + "eSpecialPerformType");
		}
		string text = PlayerPrefs.GetString(FHOBKLKNBDM + "eSpecialPerformType", string.Empty);
		EGOMDHOLNEL.Clear();
		EGOMDHOLNEL.Append(text);
		string[] array = text.Split(':');
		DFLANJPJIJM.Clear();
		if (array == null)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(text2))
			{
				int item = int.Parse(text2);
				DFLANJPJIJM.Add((uint)item);
			}
		}
	}

	public static int IMGCCKBNKIG(uint DHLHHABHHHN)
	{
		EGEBICHCFIF eGEBICHCFIF = DFAGEAKKMCP(DHLHHABHHHN);
		if (eGEBICHCFIF == null)
		{
			return 0;
		}
		if (!eGEBICHCFIF.KGLHBNLBMMA || !OIAGLJAHGAJ(DHLHHABHHHN))
		{
			return Mathf.RoundToInt((float)LCIBIODDKIJ.LPHOPLDGEAP(eGEBICHCFIF));
		}
		return PGCDLFJOLEL.OOCOIBFDPPE($"GameCommonSetting{DHLHHABHHHN}");
	}

	public static float NCHKIAGPHFK(uint DHLHHABHHHN)
	{
		EGEBICHCFIF eGEBICHCFIF = DFAGEAKKMCP(DHLHHABHHHN);
		if (eGEBICHCFIF == null)
		{
			return 0f;
		}
		if (!eGEBICHCFIF.KGLHBNLBMMA || !OIAGLJAHGAJ(DHLHHABHHHN))
		{
			return (float)LCIBIODDKIJ.LPHOPLDGEAP(eGEBICHCFIF);
		}
		return PGCDLFJOLEL.EMNDFIBKDBE($"GameCommonSetting{DHLHHABHHHN}", 0f);
	}

	private static float FAODFLICIHC(uint IHCHOJFOAAJ)
	{
		float result = 1f;
		int num = IMGCCKBNKIG(IHCHOJFOAAJ);
		EGEBICHCFIF eGEBICHCFIF = DFAGEAKKMCP(IHCHOJFOAAJ);
		if (eGEBICHCFIF == null)
		{
			return result;
		}
		if (eGEBICHCFIF.DFALODJPFCH == 2)
		{
			switch (num)
			{
			case 0:
				float.TryParse(JPKBLHJDOAI.MEKONCAOKFG(eGEBICHCFIF.ABFKGPHCJNC), out result);
				break;
			case 1:
				float.TryParse(JPKBLHJDOAI.MEKONCAOKFG(eGEBICHCFIF.LIHFBCJFLGA), out result);
				break;
			case 2:
				float.TryParse(JPKBLHJDOAI.MEKONCAOKFG(eGEBICHCFIF.KHNBJBPGOPM), out result);
				break;
			case 3:
				float.TryParse(JPKBLHJDOAI.MEKONCAOKFG(eGEBICHCFIF.FCHDBBGJHGC), out result);
				break;
			case 4:
				float.TryParse(JPKBLHJDOAI.MEKONCAOKFG(eGEBICHCFIF.JPOPPBIBNMC), out result);
				break;
			default:
				float.TryParse(JPKBLHJDOAI.MEKONCAOKFG(eGEBICHCFIF.ABFKGPHCJNC), out result);
				break;
			}
		}
		else
		{
			result = num;
		}
		return result;
	}

	private static void IHIDEOFKNCA(FEJNIKEFGAD NOCBJMBGHPK, int IMBDBDFDNLH)
	{
		HBDELHIJMML[(uint)NOCBJMBGHPK] = IMBDBDFDNLH;
		Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
	}

	public static void OIBJIHEODFH()
	{
		if (!PlayerPrefs.HasKey("facilitySetting_eAllQualityVale"))
		{
			MDAJHMOKBBG mDAJHMOKBBG = CFLAJGNEBHD.DOAKJGDNHGF(OPAIOHOAACK.CommandCenter);
			if (mDAJHMOKBBG != MDAJHMOKBBG.UserDefined)
			{
				OFGPPPAGNHA((int)mDAJHMOKBBG);
				MFMMLCGFOJB();
				MJJPFPHICKM = (int)mDAJHMOKBBG;
				HIKIJHBDEBB = 0;
			}
			return;
		}
		if (PlayerPrefs.HasKey("facilitySetting_eFPSValue"))
		{
			JHLLFFMEEAA = PlayerPrefs.GetInt("facilitySetting_eFPSValue");
		}
		else
		{
			JHLLFFMEEAA = 0;
			JHLLFFMEEAA = 1;
		}
		if (PlayerPrefs.HasKey("facilitySetting_eRenderQualityValue"))
		{
			POJKAANGHOA = PlayerPrefs.GetInt("facilitySetting_eRenderQualityValue");
		}
		else
		{
			POJKAANGHOA = 0;
		}
		if (PlayerPrefs.HasKey("facilitySetting_eShadowValue"))
		{
			HHGJECGMJNH = PlayerPrefs.GetInt("facilitySetting_eShadowValue");
		}
		if (PlayerPrefs.HasKey("facilitySetting_ePostprocessingValue"))
		{
			MPPAGKFMHBN = PlayerPrefs.GetInt("facilitySetting_ePostprocessingValue");
		}
		if (PlayerPrefs.HasKey("facilitySetting_eEffectValue"))
		{
			KLHHMEGAGHN = PlayerPrefs.GetInt("facilitySetting_eEffectValue");
		}
		if (PlayerPrefs.HasKey("facilitySetting_eBloomValue"))
		{
			FOICAJBKGLO = PlayerPrefs.GetInt("facilitySetting_eBloomValue");
		}
		if (PlayerPrefs.HasKey("facilitySetting_eVSyncValue"))
		{
			HIKIJHBDEBB = PlayerPrefs.GetInt("facilitySetting_eVSyncValue");
		}
		if (PlayerPrefs.HasKey("facilitySetting_eAntiAliasingValue"))
		{
			GLDIHAJJGLH = PlayerPrefs.GetInt("facilitySetting_eAntiAliasingValue");
		}
		else
		{
			EEFNOHPPDDG();
		}
		if (PlayerPrefs.HasKey("facilitySetting_eOutlineValue"))
		{
			DBEDDCBLEMP = PlayerPrefs.GetInt("facilitySetting_eOutlineValue");
		}
		if (PlayerPrefs.HasKey("facilitySetting_eRenderScale"))
		{
			BGKALMEMHPN = PlayerPrefs.GetInt("facilitySetting_eRenderScale");
		}
		if (!OIAGLJAHGAJ(18u))
		{
			if (!OIAGLJAHGAJ(1u))
			{
				OCMEOIBBIEC(1u, POJKAANGHOA);
			}
			if (!OIAGLJAHGAJ(2u))
			{
				OCMEOIBBIEC(2u, BGKALMEMHPN);
			}
			if (!OIAGLJAHGAJ(3u))
			{
				OCMEOIBBIEC(3u, HHGJECGMJNH);
			}
			if (!OIAGLJAHGAJ(4u))
			{
				OCMEOIBBIEC(4u, MPPAGKFMHBN);
			}
			if (!OIAGLJAHGAJ(5u))
			{
				OCMEOIBBIEC(5u, KLHHMEGAGHN);
			}
			if (!OIAGLJAHGAJ(6u))
			{
				OCMEOIBBIEC(6u, JHLLFFMEEAA);
			}
			if (!OIAGLJAHGAJ(7u))
			{
				OCMEOIBBIEC(7u, FOICAJBKGLO);
			}
			if (!OIAGLJAHGAJ(8u))
			{
				OCMEOIBBIEC(8u, GLDIHAJJGLH);
			}
			if (!OIAGLJAHGAJ(9u))
			{
				OCMEOIBBIEC(9u, DBEDDCBLEMP);
			}
			if (!OIAGLJAHGAJ(10u))
			{
				OCMEOIBBIEC(10u, HIKIJHBDEBB);
			}
			int iMBDBDFDNLH = MJJPFPHICKM + 1;
			OCMEOIBBIEC(18u, iMBDBDFDNLH);
		}
	}

	public static void KGKMOPIGDNL()
	{
		FOHPIPFKGBP(IGECGDACECE);
	}

	public static void NJBDOELPGLG()
	{
		if (!GameSettingConfig.CheckHasAttribute("facilitySetting_eMasterBusVolumeValue"))
		{
			IJBCNLAHKKD = DNBBEOMEMJI;
		}
		else
		{
			IJBCNLAHKKD = GameSettingConfig.GetFloat("facilitySetting_eMasterBusVolumeValue");
		}
		if (!GameSettingConfig.CheckHasAttribute("facilitySetting_eVolumeValue"))
		{
			BEKFODABDDP = EHDJONAHHCD;
		}
		else
		{
			BEKFODABDDP = GameSettingConfig.GetFloat("facilitySetting_eVolumeValue");
		}
		if (!GameSettingConfig.CheckHasAttribute("facilitySetting_eBGMVolumeValue"))
		{
			LFAJGENDKND = LOHNAPAKFDF;
		}
		else
		{
			PLEGAMLHBFI = GameSettingConfig.GetFloat("facilitySetting_eBGMVolumeValue");
		}
		if (!GameSettingConfig.CheckHasAttribute("facilitySetting_eVoiceValue"))
		{
			BFGNNBJIFNA = HDOCGOACKJI;
		}
		else
		{
			CADDDGNAKEF = GameSettingConfig.GetFloat("facilitySetting_eVoiceValue");
		}
		if (!GameSettingConfig.CheckHasAttribute("facilitySetting_eMovieVolumeValue"))
		{
			OHMCGEGGBBE = MILMFJPNHFM;
		}
		else
		{
			float num = KCCLIJGLKCL;
			if (LKPKEOCIFAI.HJEOEEHIBHG != null)
			{
				num = (float)LKPKEOCIFAI.HJEOEEHIBHG.HJDPMBACFCE;
			}
			OHMCGEGGBBE = GameSettingConfig.GetFloat("facilitySetting_eMovieVolumeValue") / num;
		}
		if (!Application.isFocused && !PCAKKGEOIDP)
		{
			CriWareAudioController.MFBBADDFPPF(AIHNDAKLADB: true);
			return;
		}
		CriWareAudioController.FKPJBMEECKE(IJBCNLAHKKD);
		CriWareAudioController.DAFGJFLFHLM(BEKFODABDDP);
		CriWareAudioController.DCPFMGHBIND(PLEGAMLHBFI);
		CriWareAudioController.BACFCADKHIF(CADDDGNAKEF);
		CriWareAudioController.ICLAOFGNGHK(OHMCGEGGBBE);
	}

	public static bool OIAGLJAHGAJ(uint DHLHHABHHHN)
	{
		return PGCDLFJOLEL.DJBIKILEOPP($"GameCommonSetting{DHLHHABHHHN}");
	}

	public static void CNDEFMEFMFB()
	{
		CPHPHDBECNH = PlayerPrefs.GetString(FHOBKLKNBDM + "eLastCacheTime", string.Empty);
		if (DHGPGLOPAKF())
		{
			MIMJCDFOPFH();
			PlayerPrefs.DeleteKey(FHOBKLKNBDM + "ePlayUltraRoles");
		}
		PHHDLLABAFF();
	}

	public static void ILMFFJFLHIB(uint MGCHOMNCHKJ)
	{
		if (DHHLFBJDMGG != 2)
		{
			return;
		}
		foreach (uint item in IFMOJFEPGOF)
		{
			if (item == MGCHOMNCHKJ)
			{
				return;
			}
		}
		FLCABICDLFA.Append(MGCHOMNCHKJ.ToString());
		FLCABICDLFA.Append(':');
		IFMOJFEPGOF.Add(MGCHOMNCHKJ);
		EOKAEHOHFFO = FLCABICDLFA.ToString();
	}

	public static float IENLNMPEHBI(PIHHLFFNOCK PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case PIHHLFFNOCK.BattleSound:
		case PIHHLFFNOCK.Sound:
		case PIHHLFFNOCK.BGEffect:
		case PIHHLFFNOCK.StreamingSound:
		case PIHHLFFNOCK.BattleNoSpeedUp:
			if (GameSettingConfig.CheckHasAttribute("facilitySetting_eVolumeValue"))
			{
				return GameSettingConfig.GetFloat("facilitySetting_eVolumeValue");
			}
			break;
		case PIHHLFFNOCK.BGMSound:
			if (GameSettingConfig.CheckHasAttribute("facilitySetting_eBGMVolumeValue"))
			{
				return GameSettingConfig.GetFloat("facilitySetting_eBGMVolumeValue");
			}
			break;
		case PIHHLFFNOCK.Voice:
			if (GameSettingConfig.CheckHasAttribute("facilitySetting_eVoiceValue"))
			{
				return GameSettingConfig.GetFloat("facilitySetting_eVoiceValue");
			}
			break;
		default:
			LoggerHelper.Error("Invalid audio type:" + PAPJDGEPNMB);
			break;
		}
		return 1f;
	}

	public static void OFGPPPAGNHA(int IMBDBDFDNLH)
	{
		POJKAANGHOA = IMBDBDFDNLH;
		HHGJECGMJNH = IMBDBDFDNLH;
		MPPAGKFMHBN = IMBDBDFDNLH;
		if (IMBDBDFDNLH == 0 || IMBDBDFDNLH == 1)
		{
			FOICAJBKGLO = 0;
			HIKIJHBDEBB = 0;
		}
		else
		{
			FOICAJBKGLO = 1;
			HIKIJHBDEBB = 1;
		}
		KLHHMEGAGHN = IMBDBDFDNLH;
		DBEDDCBLEMP = 3;
		BGKALMEMHPN = IMBDBDFDNLH;
	}

	private static DateTime MAJOOKKLLED()
	{
		DateTime result = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(11L);
		if (dataById == null)
		{
			Debug.LogError("时间配置获取异常");
			return result;
		}
		string[] array = dataById.JAEAJPOPOIN.Split(':');
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		if (result.Hour < num && (result.Minute < num2 || num2 == 0))
		{
			result = result.AddDays(-1.0);
		}
		return result;
	}

	private static void PHHDLLABAFF()
	{
		string text = PlayerPrefs.GetString(FHOBKLKNBDM + "ePlayUltraRoles", string.Empty);
		FLCABICDLFA.Clear();
		FLCABICDLFA.Append(text);
		string[] array = text.Split(':');
		IFMOJFEPGOF.Clear();
		if (array == null)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(text2))
			{
				int item = int.Parse(text2);
				IFMOJFEPGOF.Add((uint)item);
			}
		}
	}

	public static float DJOCEAILIGL(JEIFNAKHAIM GDOKHMHOCKH)
	{
		if (LKPKEOCIFAI.CAHFMCNKGKL == null)
		{
			return 1f;
		}
		return (float)LKPKEOCIFAI.CAHFMCNKGKL.LHMMJJPLNGM[(int)GDOKHMHOCKH];
	}

	private static bool DHGPGLOPAKF()
	{
		string gHKCNCJPCJC = GHKCNCJPCJC;
		if (MFOJJCADFLK.FNGCCMMKDEK(gHKCNCJPCJC))
		{
			return true;
		}
		string text = MAJOOKKLLED().ToString("yyyyMMdd");
		if (gHKCNCJPCJC.Length != text.Length)
		{
			Debug.LogError("时间配置异常 " + gHKCNCJPCJC + "  " + text);
		}
		return string.Compare(text, gHKCNCJPCJC) > 0;
	}

	public static void OCMEOIBBIEC(uint DHLHHABHHHN, float IMBDBDFDNLH)
	{
		EGEBICHCFIF eGEBICHCFIF = DFAGEAKKMCP(DHLHHABHHHN);
		if (eGEBICHCFIF == null)
		{
			return;
		}
		if (eGEBICHCFIF.DFALODJPFCH == 2)
		{
			OCMEOIBBIEC(DHLHHABHHHN, Mathf.RoundToInt(IMBDBDFDNLH));
			return;
		}
		string mDODOCLDJJO = $"GameCommonSetting{DHLHHABHHHN}";
		if (!PGCDLFJOLEL.DJBIKILEOPP(mDODOCLDJJO) || !(Math.Abs(PGCDLFJOLEL.EMNDFIBKDBE(mDODOCLDJJO, (float)eGEBICHCFIF.EMOKBDNACKN) - IMBDBDFDNLH) < 0.01f))
		{
			PGCDLFJOLEL.MGHDDJJGMBG(mDODOCLDJJO, IMBDBDFDNLH);
			Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, DHLHHABHHHN);
		}
	}

	public DOIAAKIFOEE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void HCPEEIPKOAN(uint CMIJCFHPPEM)
	{
		if (NBHHCCFPKNE != 2)
		{
			return;
		}
		foreach (uint item in OEGPMJIMJKH)
		{
			if (item == CMIJCFHPPEM)
			{
				return;
			}
		}
		NHGJPKPIFOP.Append(CMIJCFHPPEM.ToString());
		NHGJPKPIFOP.Append(':');
		OEGPMJIMJKH.Add(CMIJCFHPPEM);
		PlayerPrefs.SetString(FHOBKLKNBDM + FEJNIKEFGAD.eSupportSkillCutsceneType, NHGJPKPIFOP.ToString());
	}

	public static bool MCJGKDMHHNJ(uint MGCHOMNCHKJ)
	{
		switch (IFCJGICLDKA)
		{
		case 0:
			return true;
		case 1:
			return false;
		case 2:
			foreach (uint item in DFLANJPJIJM)
			{
				if (item == MGCHOMNCHKJ)
				{
					return false;
				}
			}
			return true;
		default:
			return true;
		}
	}

	public static bool HGEDHNGPIBG(uint MGCHOMNCHKJ)
	{
		switch (DHHLFBJDMGG)
		{
		case 0:
			return true;
		case 1:
			return false;
		case 2:
			foreach (uint item in IFMOJFEPGOF)
			{
				if (item == MGCHOMNCHKJ)
				{
					return false;
				}
			}
			return true;
		default:
			return true;
		}
	}

	private static void EEFNOHPPDDG()
	{
		MDAJHMOKBBG mDAJHMOKBBG = CFLAJGNEBHD.DOAKJGDNHGF(OPAIOHOAACK.CommandCenter);
		if (mDAJHMOKBBG == MDAJHMOKBBG.High || mDAJHMOKBBG == MDAJHMOKBBG.Super)
		{
			GLDIHAJJGLH = 2;
		}
	}

	private static void FOHPIPFKGBP(int IMBDBDFDNLH)
	{
		if (Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN == null || Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN.Count == 0)
		{
			return;
		}
		switch (IMBDBDFDNLH)
		{
		case -1:
			Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN.get_Item(0);
			Singleton<MBHDLHCPHHN>.Instance.LMJHCOPDAFK();
			break;
		case 0:
		{
			List<Resolution> list = Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN;
			int width = list.get_Item(0).width;
			int height = list.get_Item(0).height;
			_ = list.get_Item(0).width;
			_ = list.get_Item(0).height;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).width > width)
				{
					width = list.get_Item(i).width;
					height = list.get_Item(i).height;
				}
				if (list.get_Item(i).width == width && list.get_Item(i).height > height)
				{
					width = list.get_Item(i).width;
					height = list.get_Item(i).height;
				}
			}
			Singleton<MBHDLHCPHHN>.Instance.JDOOOPHOOOC(width, height, FullScreenMode.FullScreenWindow);
			break;
		}
		default:
		{
			if (IMBDBDFDNLH > Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN.Count)
			{
				IMBDBDFDNLH = Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN.Count;
			}
			Resolution resolution = Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN.get_Item(IMBDBDFDNLH - 1);
			Singleton<MBHDLHCPHHN>.Instance.JDOOOPHOOOC(resolution.width, resolution.height, FullScreenMode.Windowed);
			break;
		}
		}
	}

	public static EGEBICHCFIF DFAGEAKKMCP(uint DHLHHABHHHN)
	{
		ILELDPJPMIE dataById = LKPKEOCIFAI.GBHIJLCIBHO.GetDataById(DHLHHABHHHN);
		if (dataById == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			EGEBICHCFIF dataById2 = LKPKEOCIFAI.BLPJNIFDJOE.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.FOMFAONJJPG.Count == 0 || dataById2.FOMFAONJJPG.Contains((uint)GameRoot.Instance.AdapterPlatform))
			{
				return dataById2;
			}
		}
		return null;
	}

	public static void OCMEOIBBIEC(uint DHLHHABHHHN, int IMBDBDFDNLH)
	{
		EGEBICHCFIF eGEBICHCFIF = DFAGEAKKMCP(DHLHHABHHHN);
		if (eGEBICHCFIF != null)
		{
			string mDODOCLDJJO = $"GameCommonSetting{DHLHHABHHHN}";
			if (!PGCDLFJOLEL.DJBIKILEOPP(mDODOCLDJJO) || PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO, eGEBICHCFIF.EMOKBDNACKN) != IMBDBDFDNLH)
			{
				PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, IMBDBDFDNLH);
				Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, DHLHHABHHHN);
			}
		}
	}

	private static int BDIIAKKDLLD(FEJNIKEFGAD NOCBJMBGHPK, int ILCDJPJKMIA = 0)
	{
		if (HBDELHIJMML.TryGetValue((uint)NOCBJMBGHPK, out var value))
		{
			return value;
		}
		return ILCDJPJKMIA;
	}

	private static void MIMJCDFOPFH()
	{
		CPHPHDBECNH = MAJOOKKLLED().ToString("yyyyMMdd");
	}

	public static void JNAEIACLFFA(MapField<uint, int> LLBPJOLAABK)
	{
		HBDELHIJMML = LLBPJOLAABK;
	}

	public static void PNDJPOMEHFP(IPJEBGDPLAL FHHHHHIMABG, bool NMBFAHLNFFF)
	{
		MIPGMOJKKFA.HAGPMOOPKPH hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.None;
		switch (FHHHHHIMABG)
		{
		case IPJEBGDPLAL.NormalStage:
		case IPJEBGDPLAL.EventStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.StoryBattle;
			break;
		case IPJEBGDPLAL.ExpStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DeepSearch;
			break;
		case IPJEBGDPLAL.WeaponExpStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.ArmamentAnalysis;
			break;
		case IPJEBGDPLAL.DailyStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DecisionArchitecture;
			break;
		case IPJEBGDPLAL.WeaponModStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.TargetedResearch;
			break;
		case IPJEBGDPLAL.CashStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.StandardHomology;
			break;
		case IPJEBGDPLAL.DifficultStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.MentalSurvey;
			break;
		case IPJEBGDPLAL.GuildDailyStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.GroupDailyTask;
			break;
		case IPJEBGDPLAL.GuildOutpostStage:
		case IPJEBGDPLAL.GuildBossStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.GroupSmokeFrontline;
			break;
		case IPJEBGDPLAL.DarkzoneStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DarkzoneStage;
			break;
		case IPJEBGDPLAL.DarkzoneEthnicStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DarkzoneEthnicStage;
			break;
		case IPJEBGDPLAL.RogueStage:
		case IPJEBGDPLAL.RougeStageV2:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.RogueStage;
			break;
		case IPJEBGDPLAL.MythicHardStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.MythicHardStage;
			break;
		case IPJEBGDPLAL.NrtpvpStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.NrtpvpStage;
			break;
		}
		if (hAGPMOOPKPH != MIPGMOJKKFA.HAGPMOOPKPH.None)
		{
			if (!NMBFAHLNFFF)
			{
				MIPGMOJKKFA.NEHGGOACPEE(MIPGMOJKKFA.HAGPMOOPKPH.All, NMBFAHLNFFF: false);
			}
			MIPGMOJKKFA.NEHGGOACPEE(hAGPMOOPKPH, NMBFAHLNFFF);
		}
	}

	public static void KBPGKHCOKII()
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();
		FHOBKLKNBDM = "dev" + "_" + text;
		PNBJBJPHJOC = PlayerPrefs.GetInt(FHOBKLKNBDM + "eAimCloseUp", 1) == 1;
		KHDFLLJPEFN = PlayerPrefs.GetInt(FHOBKLKNBDM + "eCameraTest", 0) == 1;
		BNDFCFKDLHG = PlayerPrefs.GetInt(FHOBKLKNBDM + "eCameraRotateBtn", 1) == 1;
		AMPOBADPODP = PlayerPrefs.GetInt(FHOBKLKNBDM + "eCameraRotateBtnMode", 1) == 1;
		PJPPBEMAMON = PlayerPrefs.GetInt(FHOBKLKNBDM + "eNewOperateMode", 0) == 1;
		KIMKDLCAMMK = PlayerPrefs.GetInt(FHOBKLKNBDM + "eSplitScreenMode", 0) == 1;
		FCLBEGOAOPM = PlayerPrefs.GetInt(FHOBKLKNBDM + "ChangeBattleSpeed", 1);
		LBEADNHFGAP = PlayerPrefs.GetInt(FHOBKLKNBDM + "eShowSkillSimple", 0) == 1;
		AJMJMLOJEIL = (JEIFNAKHAIM)FCLBEGOAOPM;
		NJBDOELPGLG();
		HPLMDIJLJMP();
	}

	public static bool GNCOLGJOLCJ()
	{
		try
		{
			HJLKILHKHLP hJLKILHKHLP = DMAIBPDOCDD.BNNAOFANOEO;
			if (hJLKILHKHLP != null && hJLKILHKHLP.HOEMBIBGEPF == NODFEJPDEFA.DzEthnic && (IFONOONFFFM.EHFJNHLJKBN() || IFONOONFFFM.HHCNFDKCMID()))
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
		return false;
	}

	public static bool APICMIJIKKB(uint MGCHOMNCHKJ)
	{
		switch (NBHHCCFPKNE)
		{
		case 0:
			return true;
		case 1:
			return false;
		case 2:
			foreach (uint item in OEGPMJIMJKH)
			{
				if (item == MGCHOMNCHKJ)
				{
					return false;
				}
			}
			return true;
		default:
			return true;
		}
	}

	public static void MFMMLCGFOJB()
	{
		Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL();
	}

	public static void NKGOEALDPON()
	{
		string text = PlayerPrefs.GetString(FHOBKLKNBDM + FEJNIKEFGAD.eSupportSkillCutsceneType, string.Empty);
		NHGJPKPIFOP.Clear();
		NHGJPKPIFOP.Append(text);
		string[] array = text.Split(':');
		OEGPMJIMJKH.Clear();
		if (array == null)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(text2))
			{
				int item = int.Parse(text2);
				OEGPMJIMJKH.Add((uint)item);
			}
		}
	}

	public static bool OAALJNIPHJH(IPJEBGDPLAL FHHHHHIMABG)
	{
		MIPGMOJKKFA.HAGPMOOPKPH hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.None;
		switch (FHHHHHIMABG)
		{
		case IPJEBGDPLAL.NormalStage:
		case IPJEBGDPLAL.EventStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.StoryBattle;
			break;
		case IPJEBGDPLAL.ExpStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DeepSearch;
			break;
		case IPJEBGDPLAL.WeaponExpStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.ArmamentAnalysis;
			break;
		case IPJEBGDPLAL.DailyStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DecisionArchitecture;
			break;
		case IPJEBGDPLAL.WeaponModStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.TargetedResearch;
			break;
		case IPJEBGDPLAL.CashStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.StandardHomology;
			break;
		case IPJEBGDPLAL.DifficultStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.MentalSurvey;
			break;
		case IPJEBGDPLAL.GuildDailyStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.GroupDailyTask;
			break;
		case IPJEBGDPLAL.GuildOutpostStage:
		case IPJEBGDPLAL.GuildBossStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.GroupSmokeFrontline;
			break;
		case IPJEBGDPLAL.DarkzoneStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DarkzoneStage;
			break;
		case IPJEBGDPLAL.DarkzoneEthnicStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.DarkzoneEthnicStage;
			break;
		case IPJEBGDPLAL.RogueStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.RogueStage;
			break;
		case IPJEBGDPLAL.RougeStageV2:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.RogueStage;
			break;
		case IPJEBGDPLAL.MythicHardStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.MythicHardStage;
			break;
		case IPJEBGDPLAL.NrtpvpStage:
			hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.NrtpvpStage;
			break;
		}
		if (hAGPMOOPKPH == MIPGMOJKKFA.HAGPMOOPKPH.None)
		{
			return false;
		}
		if (!MIPGMOJKKFA.MJDJJDKKKCH(hAGPMOOPKPH))
		{
			return MIPGMOJKKFA.MJDJJDKKKCH(MIPGMOJKKFA.HAGPMOOPKPH.All);
		}
		return true;
	}

	public static void CDOEENKJAPJ()
	{
		CPHPHDBECNH = PlayerPrefs.GetString(FHOBKLKNBDM + FEJNIKEFGAD.eLastCacheTime, string.Empty);
		if (DHGPGLOPAKF())
		{
			MIMJCDFOPFH();
			PlayerPrefs.DeleteKey(FHOBKLKNBDM + FEJNIKEFGAD.ePlayUltraRoles);
			PlayerPrefs.DeleteKey(FHOBKLKNBDM + FEJNIKEFGAD.eSpecialPerformType);
			PlayerPrefs.DeleteKey(FHOBKLKNBDM + FEJNIKEFGAD.eSupportSkillCutsceneType);
		}
		PHHDLLABAFF();
		GNPIIBCPNHE();
		NKGOEALDPON();
	}
}

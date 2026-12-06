using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using LobbyEventManager;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ENFOKJHHGFG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, EMNLCOAIBBB
{
	public enum CGKNKBHCPAC
	{
		Map,
		Flower
	}

	public enum PAECPFAIEIM
	{
		None,
		CoreLobbyEvent,
		ImportantEvent,
		NormalEvent,
		RandomEvent,
		Party,
		Party_Dialog,
		Party_Level,
		Party_ItemInteract,
		Amowish
	}

	public enum LALPEMHMLND
	{
		EdgeCollection,
		ProportionalScaling
	}

	public class CMOPCCNJBPL
	{
		public CGKNKBHCPAC MCJOGNDFKOK;

		public bool GAJAMKHBHAG;

		public CMOPCCNJBPL(CGKNKBHCPAC NLOAMDMHFHF)
		{
			MCJOGNDFKOK = NLOAMDMHFHF;
		}
	}

	[CompilerGenerated]
	private sealed class JCJCOIMDFHA
	{
		public KKLGAPENKIC roomBtn;

		public ENFOKJHHGFG _003C_003E4__this;

		internal void IOGPKAMPEHF()
		{
			_003C_003E4__this.LIHFLMGHJDF(roomBtn);
		}

		public JCJCOIMDFHA()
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
	}

	[CompilerGenerated]
	private sealed class AIKMKCDFMNC
	{
		public uint roomID;

		public KKLGAPENKIC roomBtn;

		public JEFBKHBIEML item;

		public ENFOKJHHGFG _003C_003E4__this;

		internal void PKEEJMFLBJB()
		{
			_003C_003E4__this.HFHAOIGKLOI(roomID);
			_003C_003E4__this.LIHFLMGHJDF(roomBtn);
		}

		public AIKMKCDFMNC()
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

		internal bool IFIKJHGFAHD(EHICFAOCJFK i)
		{
			if (i.FGGOFDJBDKM == item.FGGOFDJBDKM)
			{
				return i.FODBJDFHHJC();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class GBOFJKPGDDM
	{
		public uint roomId;

		internal bool KADCEGMBLFK(JEFBKHBIEML i)
		{
			return i.FGGOFDJBDKM == roomId;
		}

		public GBOFJKPGDDM()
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
	}

	private Transform GFOKPGLOAJG;

	public static LALPEMHMLND BNCPNMPMIDK = LALPEMHMLND.EdgeCollection;

	public static Vector2 HKNBPMLFEKJ = new Vector2(-564f, 605f);

	public static Vector2 MIKIMLCJPEL = new Vector2(217f, -250f);

	public static Vector2 PGCNOMFJJNJ = new Vector2(-10f, -122f);

	public static Vector2 CCCAOPFBLBI = new Vector2(-15f, -60f);

	public static Vector3 NPGDOMIJOED = new Vector3(-31.75138f, 0f, -47.69605f);

	public static Vector2 DMOBJNELPJH = new Vector2(-190.3f, 57.5f);

	public static float LGAJJLJHLEE = 10.58f;

	public static float CCMJNPNFOCJ = 1f;

	public static Vector2 BNNCFBFMJMM = Vector2.zero;

	private CGKNKBHCPAC MCJOGNDFKOK;

	private Dictionary<uint, CoreLobbyEvent> CHMPOEKMPIH = new Dictionary<uint, CoreLobbyEvent>();

	private Dictionary<uint, List<ImportantLobbyEvent>> KKDDOCKLEIA = new Dictionary<uint, List<ImportantLobbyEvent>>();

	private Dictionary<uint, List<NormalLobbyEvent>> FFKELGILBEG = new Dictionary<uint, List<NormalLobbyEvent>>();

	private Dictionary<uint, List<RandomLobbyEvent>> CKGADDPIMAI = new Dictionary<uint, List<RandomLobbyEvent>>();

	private Dictionary<uint, List<KGMCKCGNLHH>> JJKJOPNFFIN = new Dictionary<uint, List<KGMCKCGNLHH>>();

	private Dictionary<uint, List<EKFEIILACBC>> DMDPMOMPDML = new Dictionary<uint, List<EKFEIILACBC>>();

	private Dictionary<uint, KKLGAPENKIC> MGLKLKGICIG = new Dictionary<uint, KKLGAPENKIC>();

	private List<JEFBKHBIEML> FEDBABJNKMJ = new List<JEFBKHBIEML>();

	private uint PJDGEBHLIOE;

	private List<CEIHBOAMGLJ> JNGDFLPOIBL = new List<CEIHBOAMGLJ>();

	private List<IPPECBNHDCD> DBPELPOEKNC = new List<IPPECBNHDCD>();

	private List<EHICFAOCJFK> NFFECPEALHN = new List<EHICFAOCJFK>();

	private HLEDGJEDGMN HANFNINNKIG;

	private List<HLEDGJEDGMN> DDBONMBGOCE = new List<HLEDGJEDGMN>();

	private bool FDBNGEODLLN;

	private bool EHGHMOEEBPK;

	private List<RaycastResult> MJMMPFPONPF = new List<RaycastResult>();

	private ENHIIOPICBI MGMPDPBKDJC;

	private ENHIIOPICBI HGILIBJPEFD;

	private IdToIndexMapper LCILFDGEIKC;

	private Vector3 JEKAELJGJFH;

	private float GPONJPDEOPI = 1f;

	private float AGFODEIINCN;

	private bool KBMGBICLOJA;

	private uint DIOHMJPHFFB;

	private bool FIFIIKDMOAF;

	private List<JCAFPCICGLM> NOMKEGBFEAK = new List<JCAFPCICGLM>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private Text BJNFMPMMGFN;

	private Text INCLHLPNFDD;

	private GFButton GCIHBMAJFOE;

	private GFButton GMODDJCFCLJ;

	private GFButton JOOEGAKCKFM;

	private GFButton NMKJDKKMDEC;

	private GFButton HKKCLJBJBHG;

	private GFButton GBKJOKCBADL;

	private GFButton HJCPCNJJGGI;

	private GFButton DNEHAPAGJPE;

	private GFButton MEINNPALLAK;

	private GFButton DODANKLOPFJ;

	private Button MFOACPGPPMN;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button GFKEMMAIALJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private RectTransform PPJLLJAAKJN;

	private RectTransform LAJMPDNBNJG;

	private RectTransform MKOKLKBGLMO;

	private RectTransform GAFIOMFDJGE;

	private RectTransform CNHCKJEALJP;

	private ScrollListChild NHGGPLEGIML;

	private ScrollListChild NIDJIJNOIPP;

	private ScrollListChild CAFFIOHFFFE;

	private ScrollListChild LEOOMALNAJN;

	private ScrollListChild JFGGBFOILOL;

	private ScrollListChild DAIGIKFHFGD;

	private ScrollListChild PNLACEAANMC;

	private ScrollListChild GPEDGBIDAEP;

	private ScrollListChild KGHEHEIPCPG;

	private ScrollListChild IFNLFBFMMAD;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private Slider OONEBGHJFBO;

	private RectTransform JIIHPLDMGNN;

	private RectTransform OGEPIICFHPN;

	private RectTransform EDOGGLLBNCF;

	private RectTransform OHKMBHIGNEL;

	private RectTransform CMGOPFPGHKK;

	private RectTransform NABIOOAJDKJ;

	private Animator DAPGPEIAPDN;

	private RectTransform MLHJLFNBBIB;

	private ScrollRect GHHNLJEMAAB;

	private GFButton HBJCGPILAAA;

	private GFButton DFLJGADBECJ;

	private Animator IGPHHGJIFMD;

	private ScrollRect AIHMAFDJJCA;

	private RectTransform HFGHFMJGDEH;

	private RectTransform FHHMAJELLIJ;

	private RectTransform DEJDFGHNNBK;

	private Image AFFBMHCJANN;

	private Image POIOCKGGKFD;

	private RectTransform JMMCJKHCBOO;

	private GFButton JDIKDCFGDNG;

	private GFButton NBHFFDHBAPK;

	private RectTransform GCPLADGDLCI;

	private RectTransform KFJKHKMGNPD;

	private RectTransform LKNLJNCNAJF;

	private RectTransform PEPDIHDDDNH;

	private ScrollListChild FMEKKJDDCFP;

	private Button BAKEEGKEIHD;

	private GFButton HPDFOBPBDLK;

	private RectTransform NGDHONJOAAM;

	private GFButton NJHKNKKKPGD;

	private GFButton NPBJFBGLMEI;

	private GFButton KDEGGFAPHGP;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OONEBGHJFBO.onValueChanged.RemoveListener(PJAJDMHKDDN);
		BNNCFBFMJMM = JIIHPLDMGNN.localPosition;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN).onClick = DPPLMCHMJPC;
		ButtonEventTriggerListener.GMBACJEEACH(GBKJOKCBADL).onClick = OOEMOJEGMDF;
		ButtonEventTriggerListener.GMBACJEEACH(GFKEMMAIALJ).onClick = FDJHCFINIOL;
		ButtonEventTriggerListener.GMBACJEEACH(MEINNPALLAK).onClick = MJPAFFIBBCO;
		ButtonEventTriggerListener.GMBACJEEACH(DODANKLOPFJ).onClick = KPHALPGMHAH;
		ButtonEventTriggerListener.GMBACJEEACH(HPDFOBPBDLK).onClick = KOONPHLJPDH;
		ButtonEventTriggerListener.GMBACJEEACH(BAKEEGKEIHD).onClick = OBJIIDCMJGC;
		LCILFDGEIKC = GHHNLJEMAAB.gameObject.GGIKAPJFCNL<IdToIndexMapper>();
		BJOKFLCBFGL();
		HFGHFMJGDEH.localPosition = BNNCFBFMJMM;
		OONEBGHJFBO.onValueChanged.AddListener(PJAJDMHKDDN);
		OONEBGHJFBO.minValue = 1f;
		OONEBGHJFBO.maxValue = (float)LKPKEOCIFAI.IHMIGPPBMCB.LAHOJCAKPLB * 0.01f;
		float num = ((MCJOGNDFKOK == CGKNKBHCPAC.Flower) ? OONEBGHJFBO.minValue : CCMJNPNFOCJ);
		OONEBGHJFBO.value = num;
		PJAJDMHKDDN(num);
		if (LKPKEOCIFAI.IHMIGPPBMCB.BHNADOIIKJP.Count >= 2)
		{
			HKNBPMLFEKJ = new Vector2((float)LKPKEOCIFAI.IHMIGPPBMCB.BHNADOIIKJP[0], (float)LKPKEOCIFAI.IHMIGPPBMCB.BHNADOIIKJP[1]);
		}
		else
		{
			LoggerHelper.Error("LobbyConfigData.LobbyMapUirangeX数据配置错误");
		}
		if (LKPKEOCIFAI.IHMIGPPBMCB.EKAEPMJGJMF.Count >= 2)
		{
			MIKIMLCJPEL = new Vector2((float)LKPKEOCIFAI.IHMIGPPBMCB.EKAEPMJGJMF[0], (float)LKPKEOCIFAI.IHMIGPPBMCB.EKAEPMJGJMF[1]);
		}
		else
		{
			LoggerHelper.Error("LobbyConfigData.LobbyMapUirangeY数据配置错误");
		}
		if (LKPKEOCIFAI.IHMIGPPBMCB.ELJNKKJAEPM.Count >= 2)
		{
			PGCNOMFJJNJ = new Vector2((float)LKPKEOCIFAI.IHMIGPPBMCB.ELJNKKJAEPM[0], (float)LKPKEOCIFAI.IHMIGPPBMCB.ELJNKKJAEPM[1]);
		}
		else
		{
			LoggerHelper.Error("LobbyConfigData.LobbyMapWorldrangeX数据配置错误");
		}
		if (LKPKEOCIFAI.IHMIGPPBMCB.FCMLDIKFDFD.Count >= 2)
		{
			CCCAOPFBLBI = new Vector2((float)LKPKEOCIFAI.IHMIGPPBMCB.FCMLDIKFDFD[0], (float)LKPKEOCIFAI.IHMIGPPBMCB.FCMLDIKFDFD[1]);
		}
		else
		{
			LoggerHelper.Error("LobbyConfigData.LobbyMapWorldrangeY数据配置错误");
		}
		MKFMPMFFOLA.KJKHOEOBEPE(JLDANEKNAAH: false);
		OGEPIICFHPN.KJKHOEOBEPE(JLDANEKNAAH: false);
		OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: false);
		AKPPJGGLKDI(LNNJAJPDCIK: false);
		GFOKPGLOAJG = GPEDGBIDAEP.GHHMGPGKEBD();
		HANFNINNKIG = new HLEDGJEDGMN(PNLACEAANMC.GHHMGPGKEBD());
		HANFNINNKIG.AGDCHPFNJDO(this, GFOKPGLOAJG, EDOGGLLBNCF);
		FHHMAJELLIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		DEJDFGHNNBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		JIIHPLDMGNN.gameObject.GGIKAPJFCNL<GF2EmptyRaycast>();
		DEPOGENIGCK();
		LBOIDKEBHDI();
		KFBLPALNKCA();
		HDFMGJFEGBN();
		foreach (EHICFAOCJFK item in NFFECPEALHN)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(item.FGGOFDJBDKM);
			if (dataById != null && (dataById.BOEKBKKKMDD || Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(dataById.FDKMFJFIDEI)))
			{
				if (item.FODBJDFHHJC())
				{
					HLEDGJEDGMN hLEDGJEDGMN = new HLEDGJEDGMN(PNLACEAANMC.GHHMGPGKEBD());
					hLEDGJEDGMN.OACAMGBIFNI(this, item.IIOABMACGMK, EDOGGLLBNCF);
					DDBONMBGOCE.Add(hLEDGJEDGMN);
				}
				else if (item.MBGBDDJIKJC())
				{
					HLEDGJEDGMN hLEDGJEDGMN2 = new HLEDGJEDGMN(PNLACEAANMC.GHHMGPGKEBD());
					hLEDGJEDGMN2.FNHOIPPPNIL(this, item.IIOABMACGMK, EDOGGLLBNCF);
					DDBONMBGOCE.Add(hLEDGJEDGMN2);
				}
			}
		}
		MFOACPGPPMN.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTran_RedPoint").KJKHOEOBEPE(JLDANEKNAAH: false);
		if (MCJOGNDFKOK == CGKNKBHCPAC.Map)
		{
			HFHAOIGKLOI(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, MILNEOCOHGN: false);
		}
		else
		{
			HFHAOIGKLOI(101u, MILNEOCOHGN: false);
		}
		List<HLEDGJEDGMN> list = new List<HLEDGJEDGMN>(DDBONMBGOCE);
		list.Add(HANFNINNKIG);
		list.Sort((HLEDGJEDGMN a, HLEDGJEDGMN b) => a.BMKMDADLLKC.CompareTo(b.BMKMDADLLKC));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			list.get_Item(num2).IIOABMACGMK.SetAsLastSibling();
		}
		if (MCJOGNDFKOK == CGKNKBHCPAC.Map && Singleton<AccountNetCmdHandler>.Instance.LLJAKFJDHIL())
		{
			Singleton<AccountNetCmdHandler>.Instance.BIANPDOCGFK();
		}
		LKNLJNCNAJF.KJKHOEOBEPE(MCJOGNDFKOK == CGKNKBHCPAC.Map);
		PEPDIHDDDNH.KJKHOEOBEPE(MCJOGNDFKOK == CGKNKBHCPAC.Map);
		GCPLADGDLCI.KJKHOEOBEPE(MCJOGNDFKOK == CGKNKBHCPAC.Map);
		KFJKHKMGNPD.KJKHOEOBEPE(MCJOGNDFKOK == CGKNKBHCPAC.Flower);
		FMEKKJDDCFP.KJKHOEOBEPE(MCJOGNDFKOK == CGKNKBHCPAC.Flower);
		MFOACPGPPMN.KJKHOEOBEPE(MCJOGNDFKOK == CGKNKBHCPAC.Map);
		if (MCJOGNDFKOK == CGKNKBHCPAC.Flower)
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(803174);
			HDNAFBDIKKJ();
			FIFIIKDMOAF = Singleton<ELCLECKEIGP>.Instance.AKMIDBHGPDA();
			if (FIFIIKDMOAF)
			{
				DIOHMJPHFFB = LKPKEOCIFAI.AJNEACNDGFF.LOOPJBFBEEC;
			}
			else
			{
				DIOHMJPHFFB = Singleton<ELCLECKEIGP>.Instance.DEPJCCGLNBD();
			}
			EIPJLGJNGGJ();
		}
		else
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(801101);
		}
	}

	public bool MEBKBCKGLDG(uint FGGOFDJBDKM)
	{
		bool result = false;
		foreach (EHICFAOCJFK item in NFFECPEALHN)
		{
			if (item.FGGOFDJBDKM == FGGOFDJBDKM && item.HIIEBPJCGFN())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static Vector3 CDJLIEIAHHN(Vector3 NCAEKIIMOEL)
	{
		if (BNCPNMPMIDK == LALPEMHMLND.EdgeCollection)
		{
			float z = NCAEKIIMOEL.z;
			float x = NCAEKIIMOEL.x;
			float x2 = Mathf.Lerp(HKNBPMLFEKJ.x, HKNBPMLFEKJ.y, Mathf.InverseLerp(PGCNOMFJJNJ.x, PGCNOMFJJNJ.y, z));
			float y = Mathf.Lerp(MIKIMLCJPEL.x, MIKIMLCJPEL.y, Mathf.InverseLerp(CCCAOPFBLBI.x, CCCAOPFBLBI.y, x));
			return new Vector3(x2, y, 0f);
		}
		if (BNCPNMPMIDK == LALPEMHMLND.ProportionalScaling)
		{
			float num = NCAEKIIMOEL.x - NPGDOMIJOED.x;
			float num2 = NCAEKIIMOEL.z - NPGDOMIJOED.z;
			float x3 = DMOBJNELPJH.x - num2 * LGAJJLJHLEE;
			float y2 = DMOBJNELPJH.y + num * LGAJJLJHLEE;
			return new Vector3(x3, y2, 0f);
		}
		return Vector3.zero;
	}

	private void OBJIIDCMJGC(GameObject PJIBLJBPEAO)
	{
		int num = (FIFIIKDMOAF ? (-1) : ((int)DIOHMJPHFFB));
		if (Singleton<ELCLECKEIGP>.Instance.EBGIBAEJOHI() == num)
		{
			OBBAHOMKLNP();
			return;
		}
		Singleton<ELCLECKEIGP>.Instance.NKDHDJPLIOP(num, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				PDOCNHDPILG.MEHAAEBGLAJ(810072);
				OBBAHOMKLNP();
			}
		});
	}

	private uint PNODIOKNJHG()
	{
		uint num = (uint)((OONEBGHJFBO.value - OONEBGHJFBO.minValue) / (OONEBGHJFBO.maxValue - OONEBGHJFBO.minValue) * 100f);
		ILDCJLNHCAE dataById = LKPKEOCIFAI.FAEAHMCBIED.GetDataById(1L);
		if (num >= dataById.AOMMLGOGGDM[0] && num <= dataById.AOMMLGOGGDM[1])
		{
			return 1u;
		}
		ILDCJLNHCAE dataById2 = LKPKEOCIFAI.FAEAHMCBIED.GetDataById(2L);
		if (num >= dataById2.AOMMLGOGGDM[0] && num <= dataById2.AOMMLGOGGDM[1])
		{
			return 2u;
		}
		ILDCJLNHCAE dataById3 = LKPKEOCIFAI.FAEAHMCBIED.GetDataById(3L);
		if (num >= dataById3.AOMMLGOGGDM[0])
		{
			_ = dataById3.AOMMLGOGGDM[1];
			return 3u;
		}
		return 3u;
	}

	private void JDEDELPDAAF(uint FGGOFDJBDKM)
	{
		GBOFJKPGDDM CS_0024_003C_003E8__locals2 = new GBOFJKPGDDM();
		CS_0024_003C_003E8__locals2.roomId = FGGOFDJBDKM;
		JEFBKHBIEML jEFBKHBIEML = FEDBABJNKMJ.Find((JEFBKHBIEML i) => i.FGGOFDJBDKM == CS_0024_003C_003E8__locals2.roomId);
		if (jEFBKHBIEML != null)
		{
			RectTransform mLHJLFNBBIB = MLHJLFNBBIB;
			RectTransform jMMCJKHCBOO = JMMCJKHCBOO;
			RectTransform oIAPNLFMIFI = jEFBKHBIEML.IIOABMACGMK.AJCPPGBMDJO();
			KBEBLHEANKM.HLHBEMKMDEC(mLHJLFNBBIB, jMMCJKHCBOO, oIAPNLFMIFI);
		}
	}

	public void ADLAJLJCGCF(Transform FIGAFLKPCJA, bool MILNEOCOHGN = true)
	{
		AIHMAFDJJCA.StopMovement();
		float num = NABIOOAJDKJ.rect.width * 0.5f;
		Vector3 vector = EDOGGLLBNCF.InverseTransformPoint(FIGAFLKPCJA.position);
		vector += new Vector3(MILNEOCOHGN ? num : 0f, 0f, 0f);
		Vector3 gJJFBIJAIKD = HFGHFMJGDEH.localPosition - vector;
		JEKAELJGJFH = NLFFAMACKFA(gJJFBIJAIKD);
		AGFODEIINCN = 0f;
		KBMGBICLOJA = true;
	}

	private void BMJDNIMFELC()
	{
		if (!FDBNGEODLLN)
		{
			return;
		}
		ENHIIOPICBI eNHIIOPICBI = null;
		ENHIIOPICBI eNHIIOPICBI2 = null;
		foreach (JEFBKHBIEML item in FEDBABJNKMJ)
		{
			foreach (ENHIIOPICBI item2 in item.NMOADHFIAON)
			{
				Vector3 position = item2.GBBNPFMNKMC.TransformPoint(new Vector3(0f, item2.GBBNPFMNKMC.rect.height * 0.5f, 0f));
				Vector3 position2 = item2.GBBNPFMNKMC.TransformPoint(new Vector3(0f, (0f - item2.GBBNPFMNKMC.rect.height) * 0.5f, 0f));
				Vector3 vector = MLHJLFNBBIB.InverseTransformPoint(position);
				if (MLHJLFNBBIB.InverseTransformPoint(position2).y > 0f)
				{
					if (eNHIIOPICBI == null)
					{
						eNHIIOPICBI = item2;
					}
					else if (item2.FJLCJIEGCKC < eNHIIOPICBI.FJLCJIEGCKC)
					{
						eNHIIOPICBI = item2;
					}
				}
				else if (vector.y < 0f - MLHJLFNBBIB.rect.height)
				{
					if (eNHIIOPICBI2 == null)
					{
						eNHIIOPICBI2 = item2;
					}
					else if (item2.FJLCJIEGCKC < eNHIIOPICBI2.FJLCJIEGCKC)
					{
						eNHIIOPICBI2 = item2;
					}
				}
			}
		}
		if (eNHIIOPICBI != MGMPDPBKDJC)
		{
			if (eNHIIOPICBI != null)
			{
				FHHMAJELLIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				AFFBMHCJANN.sprite = IKAHLLCBEIK(eNHIIOPICBI.FJLCJIEGCKC);
			}
			else
			{
				FHHMAJELLIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (eNHIIOPICBI2 != HGILIBJPEFD)
		{
			if (eNHIIOPICBI2 != null)
			{
				DEJDFGHNNBK.KJKHOEOBEPE(JLDANEKNAAH: true);
				POIOCKGGKFD.sprite = IKAHLLCBEIK(eNHIIOPICBI2.FJLCJIEGCKC);
			}
			else
			{
				DEJDFGHNNBK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		MGMPDPBKDJC = eNHIIOPICBI;
		HGILIBJPEFD = eNHIIOPICBI2;
	}

	public static void BJOKFLCBFGL()
	{
		CCMJNPNFOCJ = 2f;
		BNNCFBFMJMM = Vector2.zero;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (ODAJMLNMOBF())
		{
			MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(803164), null, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void OOEMOJEGMDF(GameObject PJIBLJBPEAO)
	{
		if (!EHGHMOEEBPK)
		{
			KLCGBLIKIEP();
		}
		else
		{
			OBEFAPIDOOG();
		}
	}

	private void OBEFAPIDOOG()
	{
		IGPHHGJIFMD.SetTrigger("FadeOut");
		MFOACPGPPMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (FDBNGEODLLN)
		{
			PKJPDMDKDFI();
			FDBNGEODLLN = false;
		}
		else if (EHGHMOEEBPK)
		{
			AKPPJGGLKDI(LNNJAJPDCIK: false);
			EHGHMOEEBPK = false;
		}
	}

	private void PKJPDMDKDFI()
	{
		if (PJDGEBHLIOE != 0)
		{
			if (MGLKLKGICIG.TryGetValue(PJDGEBHLIOE, out var value))
			{
				value.FJCCPJJAOPL(JDEDCFLNBML: false);
			}
			PJDGEBHLIOE = 0u;
		}
	}

	private Vector3 NLFFAMACKFA(Vector3 GJJFBIJAIKD)
	{
		RectTransform hFGHFMJGDEH = HFGHFMJGDEH;
		RectTransform rectTransform = AIHMAFDJJCA.viewport ?? JIIHPLDMGNN;
		Vector2 vector = new Vector2(hFGHFMJGDEH.rect.width * hFGHFMJGDEH.localScale.x, hFGHFMJGDEH.rect.height * hFGHFMJGDEH.localScale.y);
		Vector2 size = rectTransform.rect.size;
		Vector2 vector2 = (size - vector) * 0.5f;
		Vector2 vector3 = (vector - size) * 0.5f;
		Vector3 result = GJJFBIJAIKD;
		result.x = Mathf.Clamp(GJJFBIJAIKD.x, vector2.x, vector3.x);
		result.y = Mathf.Clamp(GJJFBIJAIKD.y, vector2.y, vector3.y);
		return result;
	}

	private void KOONPHLJPDH(GameObject PJIBLJBPEAO)
	{
		FIFIIKDMOAF = !FIFIIKDMOAF;
		EIPJLGJNGGJ();
	}

	private void POJGGIDGLEH(uint GLMHFKJLMDP, BaseLobbyEvent LHHJMBJIDEL)
	{
		CEIHBOAMGLJ cEIHBOAMGLJ = new CEIHBOAMGLJ(IFNLFBFMMAD.GHHMGPGKEBD());
		cEIHBOAMGLJ.PKBKGFGNFBL(GLMHFKJLMDP);
		cEIHBOAMGLJ.FBDPGDOINDK(LHHJMBJIDEL);
		JNGDFLPOIBL.Add(cEIHBOAMGLJ);
	}

	private void DEPOGENIGCK()
	{
		LKPKEOCIFAI.OLHJHPEHMHP.ForcePreLoadAll();
		foreach (GEEKPBFKGGO item in from i in LKPKEOCIFAI.OLHJHPEHMHP.GetList()
			orderby i.AHBFDGMKLCL
			select i)
		{
			if ((item.AHBFDGMKLCL != 13 || Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100066) == 1) && (item.AHBFDGMKLCL != 15 || HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothes)))
			{
				new DPJCAMOOOIO(FAALMOIFKAC.GHHMGPGKEBD()).PKBKGFGNFBL(item);
			}
		}
	}

	[CompilerGenerated]
	private void AMMLJEOBGCN(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			PDOCNHDPILG.MEHAAEBGLAJ(810072);
			OBBAHOMKLNP();
		}
	}

	private void LBOIDKEBHDI()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
		{
			CoreLobbyEvent triggeredCoreEvent = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KAALFCONENL.TriggeredCoreEvent;
			if (triggeredCoreEvent != null && triggeredCoreEvent.LJDPGCCCLGJ())
			{
				CHMPOEKMPIH.Add(triggeredCoreEvent.EventRoomId, triggeredCoreEvent);
			}
			List<ImportantLobbyEvent> triggeredImportantEvents = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KAALFCONENL.TriggeredImportantEvents;
			if (triggeredImportantEvents != null)
			{
				foreach (ImportantLobbyEvent item in triggeredImportantEvents)
				{
					if (item.LJDPGCCCLGJ())
					{
						if (!KKDDOCKLEIA.ContainsKey(item.EventRoomId))
						{
							KKDDOCKLEIA.Add(item.EventRoomId, new List<ImportantLobbyEvent>());
						}
						KKDDOCKLEIA.get_Item(item.EventRoomId).Add(item);
					}
				}
			}
			List<NormalLobbyEvent> triggeredNormalEvents = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KAALFCONENL.TriggeredNormalEvents;
			if (triggeredNormalEvents != null)
			{
				foreach (NormalLobbyEvent item2 in triggeredNormalEvents)
				{
					if (item2.LJDPGCCCLGJ())
					{
						if (!FFKELGILBEG.ContainsKey(item2.EventRoomId))
						{
							FFKELGILBEG.Add(item2.EventRoomId, new List<NormalLobbyEvent>());
						}
						FFKELGILBEG.get_Item(item2.EventRoomId).Add(item2);
					}
				}
			}
			List<RandomLobbyEvent> triggeredRandomEvents = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KAALFCONENL.TriggeredRandomEvents;
			if (triggeredRandomEvents != null)
			{
				foreach (RandomLobbyEvent item3 in triggeredRandomEvents)
				{
					if (item3.LJDPGCCCLGJ())
					{
						if (!CKGADDPIMAI.ContainsKey(item3.EventRoomId))
						{
							CKGADDPIMAI.Add(item3.EventRoomId, new List<RandomLobbyEvent>());
						}
						CKGADDPIMAI.get_Item(item3.EventRoomId).Add(item3);
					}
				}
			}
			LKPKEOCIFAI.DPGMMJLMJDK.ForcePreLoadAll();
			{
				foreach (EKFEIILACBC item4 in LKPKEOCIFAI.DPGMMJLMJDK.GetList())
				{
					if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
					{
						AOCNCHBALPK aOCNCHBALPK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.GOIMCNGCGPJ;
						if (aOCNCHBALPK == null || aOCNCHBALPK.LFCEIDHJLBJ == null || aOCNCHBALPK.LFCEIDHJLBJ.JNBLNFNJDMC.IndexOf(item4.JDPLBAMGNAN) < 0)
						{
							continue;
						}
					}
					uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					if (num >= item4.ACFFDNHHDGH && num <= item4.GINCOJIAGKC)
					{
						if (!DMDPMOMPDML.ContainsKey(item4.DFIEAENAOEP))
						{
							DMDPMOMPDML.Add(item4.DFIEAENAOEP, new List<EKFEIILACBC>());
						}
						DMDPMOMPDML.get_Item(item4.DFIEAENAOEP).Add(item4);
					}
				}
				return;
			}
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Party && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.AmoParty)
		{
			return;
		}
		List<KGMCKCGNLHH> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.KBCNPIGHKIF;
		if (list == null)
		{
			return;
		}
		foreach (KGMCKCGNLHH item5 in list)
		{
			if (item5.CNLMPCFIHMD.MEOBLINMHAE != 1 && !item5.ANCLLGMIGPE())
			{
				uint key = item5.CNLMPCFIHMD.FDDMBOMMIPI;
				if (!JJKJOPNFFIN.ContainsKey(item5.CNLMPCFIHMD.FDDMBOMMIPI))
				{
					JJKJOPNFFIN.Add(key, new List<KGMCKCGNLHH>());
				}
				JJKJOPNFFIN.get_Item(key).Add(item5);
			}
		}
	}

	private void OENJIIEOOHA()
	{
		if (GFOKPGLOAJG != null)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
			if (transform != null)
			{
				GFOKPGLOAJG.localPosition = CDJLIEIAHHN(transform.position);
				GFOKPGLOAJG.localEulerAngles = new Vector3(0f, 0f, 0f - transform.eulerAngles.y + 45f);
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void DPPLMCHMJPC(GameObject PJIBLJBPEAO)
	{
		if (!FDBNGEODLLN)
		{
			OILJLHLAJEM();
		}
		else
		{
			OBEFAPIDOOG();
		}
	}

	private void BHLOIOLHBEM(float NFAKDAMLPFE, Vector2 HBNPAMGDNCB)
	{
		float x = HFGHFMJGDEH.localScale.x;
		Vector3 localPosition = HFGHFMJGDEH.localPosition;
		NFAKDAMLPFE = Mathf.Clamp(NFAKDAMLPFE, OONEBGHJFBO.minValue, OONEBGHJFBO.maxValue);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(JIIHPLDMGNN, HBNPAMGDNCB, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint))
		{
			Vector3 vector = (Vector2)HFGHFMJGDEH.InverseTransformPoint(JIIHPLDMGNN.TransformPoint(localPoint)) * (x - NFAKDAMLPFE);
			Vector3 gJJFBIJAIKD = localPosition + vector;
			HFGHFMJGDEH.localScale = new Vector3(NFAKDAMLPFE, NFAKDAMLPFE, 1f);
			HFGHFMJGDEH.localPosition = NLFFAMACKFA(gJJFBIJAIKD);
			OONEBGHJFBO.value = NFAKDAMLPFE;
		}
	}

	private void OFICOALINCL()
	{
		if (KBMGBICLOJA)
		{
			AGFODEIINCN += Time.deltaTime;
			if (AGFODEIINCN >= GPONJPDEOPI)
			{
				HFGHFMJGDEH.localPosition = JEKAELJGJFH;
				KBMGBICLOJA = false;
			}
			else
			{
				float t = Mathf.SmoothStep(0f, 1f, AGFODEIINCN / GPONJPDEOPI);
				HFGHFMJGDEH.localPosition = Vector3.Lerp(HFGHFMJGDEH.localPosition, JEKAELJGJFH, t);
			}
		}
	}

	private void EIMGFOLAKDJ(JCAFPCICGLM OIAPNLFMIFI)
	{
		if (FIFIIKDMOAF)
		{
			FIFIIKDMOAF = false;
		}
		uint dIOHMJPHFFB = OIAPNLFMIFI.PGLMLJODELL.PKIOIDKPECP;
		DIOHMJPHFFB = dIOHMJPHFFB;
		EIPJLGJNGGJ();
	}

	private void HDNAFBDIKKJ()
	{
		LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
		foreach (LEHLFIHMDPK item in LKPKEOCIFAI.AKFPNKIJMND.GetList())
		{
			if (item.JIIPDDKNOML == 2 && LobbyHelper.DKMMAMJLFPG(item.PKIOIDKPECP))
			{
				JCAFPCICGLM jCAFPCICGLM = new JCAFPCICGLM(FMEKKJDDCFP.GHHMGPGKEBD());
				jCAFPCICGLM.PKBKGFGNFBL(item, EIMGFOLAKDJ);
				NOMKEGBFEAK.Add(jCAFPCICGLM);
			}
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void MJPAFFIBBCO(GameObject PJIBLJBPEAO)
	{
		float num = (float)LKPKEOCIFAI.IHMIGPPBMCB.CNNKMEOKONP;
		OONEBGHJFBO.value += num;
	}

	private void HFHAOIGKLOI(uint FGGOFDJBDKM, bool MILNEOCOHGN = true)
	{
		if (MGLKLKGICIG.TryGetValue(FGGOFDJBDKM, out var value))
		{
			ADLAJLJCGCF(value.IIOABMACGMK.transform, MILNEOCOHGN);
		}
	}

	private float BMKPGEAKGHJ()
	{
		return OONEBGHJFBO.value;
	}

	private void FFLIBHAMBGE()
	{
		uint item = PNODIOKNJHG();
		bool jLDANEKNAAH = LKPKEOCIFAI.DKGJPAHIJMN.GetDataById(1L).EGDAAMPIGMA.Contains(item);
		GFOKPGLOAJG.KJKHOEOBEPE(jLDANEKNAAH);
		bool iDJOLHPECMD = LKPKEOCIFAI.DKGJPAHIJMN.GetDataById(2L).EGDAAMPIGMA.Contains(item);
		foreach (IPPECBNHDCD item2 in DBPELPOEKNC)
		{
			item2.AGHHMENBCAK(iDJOLHPECMD);
		}
		bool iDJOLHPECMD2 = LKPKEOCIFAI.DKGJPAHIJMN.GetDataById(3L).EGDAAMPIGMA.Contains(item);
		foreach (CEIHBOAMGLJ item3 in JNGDFLPOIBL)
		{
			item3.AGHHMENBCAK(iDJOLHPECMD2);
		}
		bool iDJOLHPECMD3 = LKPKEOCIFAI.DKGJPAHIJMN.GetDataById(4L).EGDAAMPIGMA.Contains(item);
		bool jMIBAFKJDJF = LKPKEOCIFAI.DKGJPAHIJMN.GetDataById(5L).EGDAAMPIGMA.Contains(item);
		foreach (EHICFAOCJFK item4 in NFFECPEALHN)
		{
			item4.AGHHMENBCAK(iDJOLHPECMD3);
			item4.GJNEAEODGIF(jMIBAFKJDJF);
		}
		bool jMIBAFKJDJF2 = LKPKEOCIFAI.DKGJPAHIJMN.GetDataById(6L).EGDAAMPIGMA.Contains(item);
		foreach (KeyValuePair<uint, KKLGAPENKIC> item5 in MGLKLKGICIG)
		{
			item5.Value.GJNEAEODGIF(jMIBAFKJDJF2);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.AHPCCILCBIB();
	}

	private void HDFMGJFEGBN()
	{
		int num = 0;
		foreach (KeyValuePair<uint, KKLGAPENKIC> item in ((IEnumerable<KeyValuePair<uint, KKLGAPENKIC>>)MGLKLKGICIG.OrderByDescending((KeyValuePair<uint, KKLGAPENKIC> kv) => kv.Value.OGDBPGALMEE.BOEKBKKKMDD || Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(kv.Key)).ThenBy((Func<KeyValuePair<uint, KKLGAPENKIC>, uint>)((KeyValuePair<uint, KKLGAPENKIC> kv) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}))).ToDictionary((Func<KeyValuePair<uint, KKLGAPENKIC>, uint>)((KeyValuePair<uint, KKLGAPENKIC> kv) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}), (Func<KeyValuePair<uint, KKLGAPENKIC>, KKLGAPENKIC>)((KeyValuePair<uint, KKLGAPENKIC> kv) => kv.Value)))
		{
			AIKMKCDFMNC CS_0024_003C_003E8__locals31 = new AIKMKCDFMNC();
			CS_0024_003C_003E8__locals31._003C_003E4__this = this;
			CS_0024_003C_003E8__locals31.roomID = item.Key;
			CS_0024_003C_003E8__locals31.roomBtn = item.Value;
			if (!LobbyHelper.AJNNEDLFFAO(CS_0024_003C_003E8__locals31.roomID))
			{
				continue;
			}
			bool flag = item.Value.OGDBPGALMEE.BOEKBKKKMDD || Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(CS_0024_003C_003E8__locals31.roomID);
			CS_0024_003C_003E8__locals31.item = new JEFBKHBIEML(EMDFAECEFCL.GHHMGPGKEBD());
			FEDBABJNKMJ.Add(CS_0024_003C_003E8__locals31.item);
			CS_0024_003C_003E8__locals31.item.PKBKGFGNFBL(this, CS_0024_003C_003E8__locals31.roomID, item.Value.OGDBPGALMEE, () =>
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.HFHAOIGKLOI(CS_0024_003C_003E8__locals31.roomID);
				CS_0024_003C_003E8__locals31._003C_003E4__this.LIHFLMGHJDF(CS_0024_003C_003E8__locals31.roomBtn);
			});
			if (flag)
			{
				List<uint> list = new List<uint>();
				SortedDictionary<uint, BIEKJCNGBCH> sortedDictionary = Singleton<FHBNACNALEO>.Instance.IKIPJCFHEJH(CS_0024_003C_003E8__locals31.roomID);
				if (sortedDictionary != null)
				{
					foreach (KeyValuePair<uint, BIEKJCNGBCH> item2 in sortedDictionary)
					{
						BIEKJCNGBCH value = item2.Value;
						if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal || !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.AGGJONELHOE(value.EOICOPLMKAL.OMPKIALFHKL))
						{
							list.Add(value.EOICOPLMKAL.OMPKIALFHKL);
						}
					}
				}
				CS_0024_003C_003E8__locals31.item.CDANDDCACOC(list);
				CS_0024_003C_003E8__locals31.item.IBAHCJNPFPO(CHMPOEKMPIH.ContainsKey(CS_0024_003C_003E8__locals31.roomID) ? CHMPOEKMPIH.get_Item(CS_0024_003C_003E8__locals31.roomID) : null, KKDDOCKLEIA.ContainsKey(CS_0024_003C_003E8__locals31.roomID) ? KKDDOCKLEIA.get_Item(CS_0024_003C_003E8__locals31.roomID) : null, FFKELGILBEG.ContainsKey(CS_0024_003C_003E8__locals31.roomID) ? FFKELGILBEG.get_Item(CS_0024_003C_003E8__locals31.roomID) : null, CKGADDPIMAI.ContainsKey(CS_0024_003C_003E8__locals31.roomID) ? CKGADDPIMAI.get_Item(CS_0024_003C_003E8__locals31.roomID) : null, JJKJOPNFFIN.ContainsKey(CS_0024_003C_003E8__locals31.roomID) ? JJKJOPNFFIN.get_Item(CS_0024_003C_003E8__locals31.roomID) : null);
				CS_0024_003C_003E8__locals31.item.DIPOFAPBGKP(NFFECPEALHN.Where((EHICFAOCJFK i) => i.FGGOFDJBDKM == CS_0024_003C_003E8__locals31.item.FGGOFDJBDKM && i.FODBJDFHHJC()).ToList());
			}
			CS_0024_003C_003E8__locals31.item.ADMLIFEFMLA(!flag);
			LCILFDGEIKC.FKFAJOLPNKL(CS_0024_003C_003E8__locals31.roomID, num, CS_0024_003C_003E8__locals31.item.IIOABMACGMK.gameObject);
			num++;
		}
		OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: true);
		LayoutRebuilder.ForceRebuildLayoutImmediate(JMMCJKHCBOO);
		OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public static Sprite IKAHLLCBEIK(PAECPFAIEIM FJLCJIEGCKC)
	{
		bool flag = false;
		uint num = 0u;
		switch (FJLCJIEGCKC)
		{
		case PAECPFAIEIM.CoreLobbyEvent:
			num = 501u;
			break;
		case PAECPFAIEIM.ImportantEvent:
			num = 502u;
			break;
		case PAECPFAIEIM.NormalEvent:
			num = 503u;
			break;
		case PAECPFAIEIM.RandomEvent:
			num = 504u;
			break;
		case PAECPFAIEIM.Party:
			num = 511u;
			flag = true;
			break;
		case PAECPFAIEIM.Party_Dialog:
			num = 511u;
			flag = true;
			break;
		case PAECPFAIEIM.Party_Level:
			num = 512u;
			flag = true;
			break;
		case PAECPFAIEIM.Party_ItemInteract:
			num = 513u;
			flag = true;
			break;
		case PAECPFAIEIM.Amowish:
			num = 521u;
			flag = true;
			break;
		}
		if (num == 0)
		{
			return null;
		}
		string text = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num).GKGCJCCEELN;
		if (flag && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.AmoParty)
		{
			INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
			if (iNFPEFNEJMB != null)
			{
				text = string.Format(text, iNFPEFNEJMB.NAHEPDAHGII.DJHKCIMONGH);
			}
		}
		return APCFNMEIDEM.PLFANNNABBO(text);
	}

	private void AKPPJGGLKDI(bool LNNJAJPDCIK)
	{
		DAPGPEIAPDN.SetBool("BtnSpeedSwitch", LNNJAJPDCIK);
	}

	private void FDJHCFINIOL(GameObject PJIBLJBPEAO)
	{
		OBEFAPIDOOG();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		INCLHLPNFDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_3");
		GCIHBMAJFOE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GameRoom");
		GMODDJCFCLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PublicRoom");
		JOOEGAKCKFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeaponRoom");
		NMKJDKKMDEC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_UAVRoom");
		HKKCLJBJBHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Balcony");
		GBKJOKCBADL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Mark");
		HJCPCNJJGGI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Layer1");
		DNEHAPAGJPE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Layer2");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Increase");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reduce");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GFKEMMAIALJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpRightClose");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		PPJLLJAAKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_2");
		LAJMPDNBNJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_3");
		MKOKLKBGLMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_4");
		GAFIOMFDJGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_5");
		CNHCKJEALJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_6");
		NHGGPLEGIML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpName");
		NIDJIJNOIPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpName_1");
		CAFFIOHFFFE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpName_2");
		LEOOMALNAJN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpName_3");
		JFGGBFOILOL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpName_4");
		DAIGIKFHFGD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Furniture");
		PNLACEAANMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Direction");
		GPEDGBIDAEP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Player");
		KGHEHEIPCPG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Event");
		IFNLFBFMMAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Avatar");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		JIIHPLDMGNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMapInfo");
		OGEPIICFHPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLayer");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		CMGOPFPGHKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MarkList");
		NABIOOAJDKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EventList");
		DAPGPEIAPDN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Mark");
		MLHJLFNBBIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EventViewport");
		GHHNLJEMAAB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpEventList");
		HBJCGPILAAA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Corridor1");
		DFLJGADBECJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeaponCorridor");
		IGPHHGJIFMD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpRight");
		AIHMAFDJJCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpMapInfo");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		FHHMAJELLIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EventDirection1");
		DEJDFGHNNBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EventDirection2");
		AFFBMHCJANN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EventIcon1");
		POIOCKGGKFD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EventIcon2");
		JMMCJKHCBOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content_1");
		JDIKDCFGDNG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DressingRoom");
		NBHFFDHBAPK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FinessCenter");
		GCPLADGDLCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnMark");
		KFJKHKMGNPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Flower");
		LKNLJNCNAJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMark");
		PEPDIHDDDNH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Direction");
		FMEKKJDDCFP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Flower");
		BAKEEGKEIHD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_FlowerConfirm");
		HPDFOBPBDLK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FlowerSet");
		NGDHONJOAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		NJHKNKKKPGD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BathRoom");
		NPBJFBGLMEI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cabin");
		KDEGGFAPHGP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("Btn_EcoParkCorridor");
	}

	private void CLHFKGPJAGO(uint FGGOFDJBDKM)
	{
		if (FGGOFDJBDKM == 0)
		{
			foreach (JCAFPCICGLM item in NOMKEGBFEAK)
			{
				item.OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
			return;
		}
		foreach (JCAFPCICGLM item2 in NOMKEGBFEAK)
		{
			bool aEGBDPPNNHC = item2.PGLMLJODELL.PKIOIDKPECP == FGGOFDJBDKM;
			item2.OCJHPGDFPFE(aEGBDPPNNHC);
		}
	}

	private void KLCGBLIKIEP()
	{
		FDBNGEODLLN = false;
		EHGHMOEEBPK = true;
		OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: true);
		CMGOPFPGHKK.KJKHOEOBEPE(JLDANEKNAAH: true);
		NABIOOAJDKJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		MFOACPGPPMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		AKPPJGGLKDI(LNNJAJPDCIK: true);
		PKJPDMDKDFI();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OILJLHLAJEM()
	{
		FDBNGEODLLN = true;
		EHGHMOEEBPK = false;
		OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: true);
		CMGOPFPGHKK.KJKHOEOBEPE(JLDANEKNAAH: false);
		NABIOOAJDKJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		MFOACPGPPMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		AKPPJGGLKDI(LNNJAJPDCIK: false);
		foreach (JEFBKHBIEML item in FEDBABJNKMJ)
		{
			item.NKKEJDKGIKJ(PJDGEBHLIOE == item.FGGOFDJBDKM);
		}
		HFHAOIGKLOI(PJDGEBHLIOE);
		JDEDELPDAAF(PJDGEBHLIOE);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnOpenMinMapRightPanel, this, null);
	}

	private void EIPJLGJNGGJ()
	{
		NGDHONJOAAM.KJKHOEOBEPE(FIFIIKDMOAF);
		if (FIFIIKDMOAF)
		{
			CLHFKGPJAGO(0u);
		}
		else
		{
			CLHFKGPJAGO(DIOHMJPHFFB);
		}
	}

	private void PJAJDMHKDDN(float IMBDBDFDNLH)
	{
		CCMJNPNFOCJ = IMBDBDFDNLH;
		HFGHFMJGDEH.localScale = new Vector3(IMBDBDFDNLH, IMBDBDFDNLH, 1f);
	}

	private void KPHALPGMHAH(GameObject PJIBLJBPEAO)
	{
		float num = (float)LKPKEOCIFAI.IHMIGPPBMCB.CNNKMEOKONP;
		OONEBGHJFBO.value -= num;
	}

	private bool ODAJMLNMOBF()
	{
		if (MCJOGNDFKOK == CGKNKBHCPAC.Map)
		{
			return false;
		}
		int num = (FIFIIKDMOAF ? (-1) : ((int)DIOHMJPHFFB));
		return Singleton<ELCLECKEIGP>.Instance.EBGIBAEJOHI() != num;
	}

	private void CBJEOLOAAKJ()
	{
		if (EventSystem.current != null)
		{
			PointerEventData eventData = new PointerEventData(EventSystem.current)
			{
				position = GFInput.mousePosition
			};
			EventSystem.current.RaycastAll(eventData, MJMMPFPONPF);
			if (MJMMPFPONPF.Count > 0 && (MJMMPFPONPF.get_Item(0).gameObject == JIIHPLDMGNN.gameObject || MJMMPFPONPF.get_Item(0).gameObject.transform.IsChildOf(JIIHPLDMGNN)))
			{
				float num = (float)LKPKEOCIFAI.IHMIGPPBMCB.CNNKMEOKONP;
				if (Input.GetAxis("Mouse ScrollWheel") < 0f)
				{
					float nFAKDAMLPFE = OONEBGHJFBO.value - num;
					BHLOIOLHBEM(nFAKDAMLPFE, GFInput.mousePosition);
				}
				else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
				{
					float nFAKDAMLPFE2 = OONEBGHJFBO.value + num;
					BHLOIOLHBEM(nFAKDAMLPFE2, GFInput.mousePosition);
				}
			}
		}
		AIHMAFDJJCA.enabled = GFInput.touchCount <= 1;
		if (GFInput.touchCount >= 2)
		{
			Touch touch = GFInput.GetTouch(0);
			Touch touch2 = GFInput.GetTouch(1);
			Vector2 vector = touch.position - touch.deltaPosition;
			Vector2 vector2 = touch2.position - touch2.deltaPosition;
			float magnitude = (vector - vector2).magnitude;
			float magnitude2 = (touch.position - touch2.position).magnitude;
			float num2 = magnitude - magnitude2;
			if (Mathf.Abs(num2) > 0.1f)
			{
				float nFAKDAMLPFE3 = OONEBGHJFBO.value - num2 * 0.005f;
				Vector2 hBNPAMGDNCB = (touch.position + touch2.position) / 2f;
				BHLOIOLHBEM(nFAKDAMLPFE3, hBNPAMGDNCB);
			}
		}
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < FEDBABJNKMJ.Count)
		{
			JDEDELPDAAF(FEDBABJNKMJ.get_Item(JFDBEBMJNEE).FGGOFDJBDKM);
		}
	}

	public ENFOKJHHGFG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is CMOPCCNJBPL cMOPCCNJBPL)
		{
			MCJOGNDFKOK = cMOPCCNJBPL.MCJOGNDFKOK;
		}
	}

	[CompilerGenerated]
	private void EHNDNHJKINH(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void AKENDMIOHMB()
	{
		float num = BMKPGEAKGHJ();
		Vector3 localScale = new Vector3(1f / num, 1f / num, 1f);
		GFOKPGLOAJG.transform.localScale = localScale;
		foreach (CEIHBOAMGLJ item in JNGDFLPOIBL)
		{
			item.IIOABMACGMK.transform.localScale = localScale;
		}
		foreach (IPPECBNHDCD item2 in DBPELPOEKNC)
		{
			item2.IIOABMACGMK.transform.localScale = localScale;
		}
		foreach (EHICFAOCJFK item3 in NFFECPEALHN)
		{
			item3.IIOABMACGMK.transform.localScale = localScale;
		}
		HANFNINNKIG.IIOABMACGMK.transform.localScale = localScale;
		foreach (HLEDGJEDGMN item4 in DDBONMBGOCE)
		{
			item4.IIOABMACGMK.transform.localScale = localScale;
		}
	}

	private void LIHFLMGHJDF(KKLGAPENKIC ILBHDFODPJI)
	{
		PJDGEBHLIOE = ILBHDFODPJI.FGGOFDJBDKM;
		foreach (KeyValuePair<uint, KKLGAPENKIC> item in MGLKLKGICIG)
		{
			if (item.Value == ILBHDFODPJI)
			{
				item.Value.FJCCPJJAOPL(JDEDCFLNBML: true);
			}
			else
			{
				item.Value.FJCCPJJAOPL(JDEDCFLNBML: false);
			}
		}
		OILJLHLAJEM();
	}

	private void KFBLPALNKCA()
	{
		(Transform, uint)[] array = new (Transform, uint)[12]
		{
			(GMODDJCFCLJ.transform, 101u),
			(GCIHBMAJFOE.transform, 102u),
			(HKKCLJBJBHG.transform, 103u),
			(JOOEGAKCKFM.transform, 104u),
			(NMKJDKKMDEC.transform, 105u),
			(NBHFFDHBAPK.transform, 106u),
			(JDIKDCFGDNG.transform, 107u),
			(NJHKNKKKPGD.transform, 108u),
			(NPBJFBGLMEI.transform, 109u),
			(KDEGGFAPHGP.transform, 110u),
			(HBJCGPILAAA.transform, 201u),
			(DFLJGADBECJ.transform, 202u)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(Transform, uint) tuple = array[i];
			Transform item = tuple.Item1;
			uint item2 = tuple.Item2;
			JCJCOIMDFHA CS_0024_003C_003E8__locals7 = new JCJCOIMDFHA();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.roomBtn = new KKLGAPENKIC(item);
			CS_0024_003C_003E8__locals7.roomBtn.PKBKGFGNFBL(item2, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.LIHFLMGHJDF(CS_0024_003C_003E8__locals7.roomBtn);
			});
			if (MCJOGNDFKOK == CGKNKBHCPAC.Flower)
			{
				CS_0024_003C_003E8__locals7.roomBtn.HDAMEHKPKIH(DOPNDNCHIAB: false);
			}
			MGLKLKGICIG.Add(item2, CS_0024_003C_003E8__locals7.roomBtn);
			SortedDictionary<uint, BIEKJCNGBCH> sortedDictionary = Singleton<FHBNACNALEO>.Instance.IKIPJCFHEJH(item2);
			if (sortedDictionary != null)
			{
				int num = 0;
				foreach (KeyValuePair<uint, BIEKJCNGBCH> item3 in sortedDictionary)
				{
					BIEKJCNGBCH value = item3.Value;
					if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal || !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.AGGJONELHOE(value.EOICOPLMKAL.OMPKIALFHKL))
					{
						CEIHBOAMGLJ cEIHBOAMGLJ = new CEIHBOAMGLJ(IFNLFBFMMAD.GHHMGPGKEBD());
						cEIHBOAMGLJ.PKBKGFGNFBL(value.EOICOPLMKAL.OMPKIALFHKL);
						cEIHBOAMGLJ.FBDPGDOINDK(item2, value, num, sortedDictionary.Count);
						JNGDFLPOIBL.Add(cEIHBOAMGLJ);
						num++;
					}
				}
			}
			if (CHMPOEKMPIH.TryGetValue(item2, out var value2))
			{
				IPPECBNHDCD iPPECBNHDCD = new IPPECBNHDCD(KGHEHEIPCPG.GHHMGPGKEBD());
				iPPECBNHDCD.PKBKGFGNFBL(value2, PAECPFAIEIM.CoreLobbyEvent);
				DBPELPOEKNC.Add(iPPECBNHDCD);
				HLEDGJEDGMN hLEDGJEDGMN = new HLEDGJEDGMN(PNLACEAANMC.GHHMGPGKEBD());
				hLEDGJEDGMN.OOPBFHBFKGP(this, iPPECBNHDCD, EDOGGLLBNCF, NADKBGPEAKL: false);
				DDBONMBGOCE.Add(hLEDGJEDGMN);
			}
			if (KKDDOCKLEIA.TryGetValue(item2, out var value3))
			{
				foreach (ImportantLobbyEvent item4 in value3)
				{
					IPPECBNHDCD iPPECBNHDCD2 = new IPPECBNHDCD(KGHEHEIPCPG.GHHMGPGKEBD());
					iPPECBNHDCD2.PKBKGFGNFBL(item4, PAECPFAIEIM.ImportantEvent);
					DBPELPOEKNC.Add(iPPECBNHDCD2);
				}
			}
			if (FFKELGILBEG.TryGetValue(item2, out var value4))
			{
				foreach (NormalLobbyEvent item5 in value4)
				{
					IPPECBNHDCD iPPECBNHDCD3 = new IPPECBNHDCD(KGHEHEIPCPG.GHHMGPGKEBD());
					iPPECBNHDCD3.PKBKGFGNFBL(item5, PAECPFAIEIM.NormalEvent);
					DBPELPOEKNC.Add(iPPECBNHDCD3);
				}
			}
			if (CKGADDPIMAI.TryGetValue(item2, out var value5))
			{
				foreach (RandomLobbyEvent item6 in value5)
				{
					IPPECBNHDCD iPPECBNHDCD4 = new IPPECBNHDCD(KGHEHEIPCPG.GHHMGPGKEBD());
					iPPECBNHDCD4.PKBKGFGNFBL(item6, PAECPFAIEIM.RandomEvent);
					DBPELPOEKNC.Add(iPPECBNHDCD4);
				}
			}
			if (DMDPMOMPDML.TryGetValue(item2, out var value6))
			{
				foreach (EKFEIILACBC item7 in value6)
				{
					AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(item7.JDPLBAMGNAN);
					if (dataById != null && dataById.CDAKKNPHNLP)
					{
						EHICFAOCJFK eHICFAOCJFK = new EHICFAOCJFK(DAIGIKFHFGD.GHHMGPGKEBD());
						eHICFAOCJFK.PKBKGFGNFBL(item7);
						NFFECPEALHN.Add(eHICFAOCJFK);
					}
				}
			}
			if (JJKJOPNFFIN.TryGetValue(item2, out var value7))
			{
				foreach (KGMCKCGNLHH item8 in value7)
				{
					IPPECBNHDCD iPPECBNHDCD5 = new IPPECBNHDCD(KGHEHEIPCPG.GHHMGPGKEBD());
					iPPECBNHDCD5.PKBKGFGNFBL(item8);
					DBPELPOEKNC.Add(iPPECBNHDCD5);
					HLEDGJEDGMN hLEDGJEDGMN2 = new HLEDGJEDGMN(PNLACEAANMC.GHHMGPGKEBD());
					hLEDGJEDGMN2.OOPBFHBFKGP(this, iPPECBNHDCD5, EDOGGLLBNCF, NADKBGPEAKL: true);
					DDBONMBGOCE.Add(hLEDGJEDGMN2);
				}
			}
			AGAHMDALJKE dataById2 = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(item2);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (uint item9 in dataById2.HGDCIDANMCL)
			{
				AGHCPJJAOJM aGHCPJJAOJM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.PHLKPDDFKFH(item2, item9);
				if (aGHCPJJAOJM != null)
				{
					EHICFAOCJFK eHICFAOCJFK2 = new EHICFAOCJFK(DAIGIKFHFGD.GHHMGPGKEBD());
					LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item9);
					eHICFAOCJFK2.PKBKGFGNFBL(dataById2.EIOGAFCGGAF, dataById3, aGHCPJJAOJM);
					NFFECPEALHN.Add(eHICFAOCJFK2);
				}
			}
		}
		foreach (uint item10 in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.MAFINMMFNBI())
		{
			FKMNILKEKEL dataById4 = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(item10);
			if (dataById4 == null)
			{
				continue;
			}
			bool flag = false;
			AGHCPJJAOJM aGHCPJJAOJM2 = null;
			foreach (uint item11 in dataById4.FIPEMHKGJEO)
			{
				AGHCPJJAOJM dataById5 = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(item11);
				if (dataById5 != null && (item11 != 612 || Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMayling)) && dataById5.CDAKKNPHNLP)
				{
					flag = true;
					aGHCPJJAOJM2 = dataById5;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
			{
				continue;
			}
			foreach (uint item12 in dataById4.NCAGOAPHEGC)
			{
				INDMBFPAEKH dataById6 = LKPKEOCIFAI.LFOLBPCKLGE.GetDataById(item12);
				if (dataById6 != null && (aGHCPJJAOJM2.ELICMKOKKFL != 623 || dataById6.DFIEAENAOEP == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId))
				{
					EHICFAOCJFK eHICFAOCJFK3 = new EHICFAOCJFK(DAIGIKFHFGD.GHHMGPGKEBD());
					eHICFAOCJFK3.PKBKGFGNFBL(dataById4, dataById6, aGHCPJJAOJM2);
					NFFECPEALHN.Add(eHICFAOCJFK3);
				}
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		OENJIIEOOHA();
		CBJEOLOAAKJ();
		FFLIBHAMBGE();
		BMJDNIMFELC();
		AKENDMIOHMB();
		OFICOALINCL();
		if (OHKMBHIGNEL.gameObject.activeSelf)
		{
			AnimatorStateInfo currentAnimatorStateInfo = IGPHHGJIFMD.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName("Ani_LobbyMapPanel_Right_FadeOut") && currentAnimatorStateInfo.normalizedTime >= 0.95f)
			{
				OHKMBHIGNEL.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		HANFNINNKIG.Update();
		foreach (HLEDGJEDGMN item in DDBONMBGOCE)
		{
			item.Update();
		}
		foreach (IPPECBNHDCD item2 in DBPELPOEKNC)
		{
			item2.Update();
		}
		foreach (CEIHBOAMGLJ item3 in JNGDFLPOIBL)
		{
			item3.Update();
		}
	}
}

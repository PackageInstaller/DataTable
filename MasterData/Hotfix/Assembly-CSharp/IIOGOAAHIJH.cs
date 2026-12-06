using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IIOGOAAHIJH : IMHOCDOPHBO
{
	public const string BFPGEKLDNAF = "darkSceneName";

	public const string BIAOIDPHHEJ = "darkSceneShowMap";

	public const string DOAOMBOMOLD = "darkScenePlayer";

	public const string JIGKANIGENA = "preloadMonsterPoint";

	public const string CPKBMFHBEJM = "dzParam";

	private NIEHMIMBDMB KKDGEKHLAMJ;

	private IHAJHKNEJLN MFOOIPPJDOM = new IHAJHKNEJLN();

	private const float NBCFNBNDEJP = 89f;

	private KIIOOBLCJML MLPJIJEMCBH;

	public JNNPMKLMAEM FBDFDFLEMGI;

	private int LEIODANPHIJ;

	private GameObject BNGMMLBOIOK;

	private GameObject MMGKNBAOKEO;

	private GameObject IAMFIMKNFHI;

	[CompilerGenerated]
	private PEDGCHGFPEJ AOKOAOALHOA__BackingField;

	private DarkGameRoot NAIAEDNMGCG;

	private Scene PKMBCPEFLOL;

	private Scene BBGECCKDJGN;

	private bool HHGDCAMDHPO;

	private Dictionary<GameObject, bool> KDICNIPJCIK = new Dictionary<GameObject, bool>();

	[CompilerGenerated]
	private PKEIDBJMCGH FPDGMNDEGBN__BackingField;

	private Camera IDIFDAKBCOE;

	public override long JFMDIEFNDGG => KPLPHLOODND.DPFHLILKJED;

	public PEDGCHGFPEJ GFBJDEKKDBF
	{
		[CompilerGenerated]
		get
		{
			return AOKOAOALHOA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AOKOAOALHOA__BackingField = value;
		}
	}

	public PKEIDBJMCGH JAJMEIBNDNP
	{
		[CompilerGenerated]
		get
		{
			return FPDGMNDEGBN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FPDGMNDEGBN__BackingField = value;
		}
	}

	public void EMFDBFLFKKA(PEDGCHGFPEJ FGFDEEDIBAO)
	{
		GFBJDEKKDBF = FGFDEEDIBAO;
		NMOGIDBJLGC = FGFDEEDIBAO;
		JPAPDACHEFJ = FGFDEEDIBAO.PLIAKPIMEOB;
		Singleton<HPBJMNKEBKL>.Instance.CIHNNFLNKFJ(FGFDEEDIBAO);
	}

	protected override void IFEOEGOLKAI()
	{
		base.IFEOEGOLKAI();
		DMAIBPDOCDD.CNEGNMJOJDI.LJKIFBAJAEG();
	}

	public void CKPLAPNHCJK()
	{
		LEIODANPHIJ = 4;
		JDBOEGLHBBG.IMEHFOJFKKB.GOOEOHILBAO();
	}

	private void LLPEKMCICAJ(bool NMBFAHLNFFF)
	{
		if (MMGKNBAOKEO == null)
		{
			MMGKNBAOKEO = GameObject.Find("_LightSetting");
		}
		MMGKNBAOKEO?.SetActive(NMBFAHLNFFF);
		if (IAMFIMKNFHI == null)
		{
			IAMFIMKNFHI = GameObject.Find("_PostEffect");
		}
		IAMFIMKNFHI?.SetActive(NMBFAHLNFFF);
	}

	public override void EGKKOMFFJDB(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
		DMAIBPDOCDD.KCLEKBILEDC.EGKKOMFFJDB(BBMNEBPFMPL);
		DMAIBPDOCDD.HGKNDCMBABN.EGKKOMFFJDB(BBMNEBPFMPL);
	}

	public void MHHAIEKFFEC(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			SceneManager.SetActiveScene(BBGECCKDJGN);
			foreach (KeyValuePair<GameObject, bool> item in KDICNIPJCIK)
			{
				item.Key.SetActive(item.Value);
			}
		}
		else
		{
			foreach (KeyValuePair<GameObject, bool> item2 in KDICNIPJCIK)
			{
				item2.Key.SetActive(NMBFAHLNFFF);
			}
		}
		if (IDIFDAKBCOE != null)
		{
			IDIFDAKBCOE.enabled = NMBFAHLNFFF;
		}
	}

	public void FHEEGHOOAEH(IIOGOAAHIJH KMKEGIIBOND)
	{
		BBGECCKDJGN = SceneManager.GetSceneByName(KMKEGIIBOND.DMLAAAJAFLL.IGCJFEMAFAG.Substring(0, KMKEGIIBOND.DMLAAAJAFLL.IGCJFEMAFAG.Length - 6));
		GameObject[] rootGameObjects = BBGECCKDJGN.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_PostEffect":
				KDICNIPJCIK.Add(gameObject, gameObject.activeSelf);
				break;
			case "_LightSetting":
			{
				GameObject gameObject3 = gameObject.transform.Find("main_light")?.gameObject;
				if (!(gameObject3 == null))
				{
					KDICNIPJCIK.Add(gameObject3, gameObject3.activeSelf);
				}
				break;
			}
			case "_LevelNode(Clone)":
			{
				GameObject gameObject2 = gameObject.transform.Find("_Camera/MainCamera")?.gameObject;
				if (!(gameObject2 == null))
				{
					IDIFDAKBCOE = gameObject2.GetComponent<Camera>();
				}
				break;
			}
			}
		}
	}

	public override void IKNFNDBELAF()
	{
		GFBJDEKKDBF?.PPBPGJPKPJB();
	}

	protected override void MHEEICBDOEE()
	{
		OPAIOHOAACK oPAIOHOAACK = Singleton<FBMILMFLJFI>.Instance.FMHJDJFDLAA;
		ICGIBJMKKJL.JDBICMFCDPD("离开暗区场景 下一个场景是 = {0}", oPAIOHOAACK);
		if (oPAIOHOAACK != OPAIOHOAACK.DarkSpace)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110049u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000054u, null);
			DMAIBPDOCDD.DBHMFICPLEC?.OBPADEFFOAM();
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
		if (JAJMEIBNDNP.NGDIOGHPBAM)
		{
			Singleton<ADBOKEOJBJO>.Instance.HHDHEEPJKHB();
		}
		Singleton<IDIKFEAIMIJ>.Instance.KMIIKDAHFJB();
		Singleton<MHKKEJFMAOI>.Instance.HDPNBBAJCMG();
		Singleton<DMAIBPDOCDD>.Instance.FLAHBBABOCM();
		Singleton<KOLEMNJJNGK>.Instance.HHDHEEPJKHB();
		if ((bool)NAIAEDNMGCG)
		{
			NAIAEDNMGCG.DGOEOCCBPME();
			Object.Destroy(NAIAEDNMGCG.gameObject);
			NAIAEDNMGCG = null;
		}
		base.MHEEICBDOEE();
		base.CAJEPGAMAHD();
		MLPJIJEMCBH?.GCOIBHGFMOC();
		MLPJIJEMCBH = null;
		FBDFDFLEMGI?.GCOIBHGFMOC();
		FBDFDFLEMGI = null;
		MMGKNBAOKEO = null;
		IAMFIMKNFHI = null;
		Singleton<KACKDCBAFGE>.Instance.DGOEOCCBPME();
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)DKMPBDOFJNA.PGLIFEADPLM;
		if (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 21)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110046u, null);
			DMAIBPDOCDD.HGKNDCMBABN.OGOCLLGKOKB();
		}
		DMAIBPDOCDD.KCLEKBILEDC.BBFCNOCJFFF(mCCHHLJGDBF);
		DMAIBPDOCDD.HGKNDCMBABN.BBFCNOCJFFF(mCCHHLJGDBF);
	}

	public void DAAAHOFFMEL(bool KGLHBNLBMMA)
	{
		if (BNGMMLBOIOK != null)
		{
			BNGMMLBOIOK.SetActive(KGLHBNLBMMA);
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		DMAIBPDOCDD.DBHMFICPLEC?.IIKAEOHBFFD();
		ILNFNOGCAIG(DOPNDNCHIAB: true);
		JAJMEIBNDNP = (PKEIDBJMCGH)DMLAAAJAFLL.JOKJKBCBJAG("dzParam");
		NAIAEDNMGCG = DarkGameRoot.AKCFOOCEAOC();
		Singleton<DMAIBPDOCDD>.Instance.LLIEJAPGPHD();
		if (JAJMEIBNDNP.NGDIOGHPBAM)
		{
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.IsHaveDzCar);
		}
		if (JAJMEIBNDNP.HGBBGCEMIAB)
		{
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.DzMapChange);
		}
		GBDDENNDLIH dAKLEAABHML = (GBDDENNDLIH)DMLAAAJAFLL.JOKJKBCBJAG("darkScenePlayer");
		DMAIBPDOCDD.BPPADJBBEHI.HGNNBPMIBAL(dAKLEAABHML);
		KKDGEKHLAMJ = new NIEHMIMBDMB(JAJMEIBNDNP);
		LEIODANPHIJ = 0;
		MFOOIPPJDOM.GGMBBFPLMHH();
		MFOOIPPJDOM.ENHGKCMCIEN(new EGNPDJBHIMP(DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.CGCMCJJEKCB()));
		MFOOIPPJDOM.ENHGKCMCIEN(new IEBKHKMDJHI());
		MFOOIPPJDOM.ENHGKCMCIEN(MLPJIJEMCBH = new KIIOOBLCJML());
		if (Singleton<NAPNGFEDADM>.Instance.NPIHFANDIDC(OABCBKACBDC.ActivityDarkzone, Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI) != 0)
		{
			MFOOIPPJDOM.ENHGKCMCIEN(FBDFDFLEMGI = new JNNPMKLMAEM());
		}
		MFOOIPPJDOM.ENHGKCMCIEN(new AHDGCJFCMKD(FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF, FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ));
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
	}

	public override int CNPBKPOBKKB()
	{
		switch (LEIODANPHIJ)
		{
		case 0:
			if (KKDGEKHLAMJ.EJDNGDNKGOK())
			{
				LEIODANPHIJ = 1;
				BNGMMLBOIOK = GameObject.Find("_ArtNode");
			}
			return Mathf.RoundToInt(KKDGEKHLAMJ.KFEPOFHDMJA * 79f);
		case 1:
			if (!MFOOIPPJDOM.JGOAMKLHFLC())
			{
				MFOOIPPJDOM.MFPFJJGGMOL();
				LEIODANPHIJ = 2;
			}
			return Mathf.RoundToInt(89f);
		case 2:
			if (MFOOIPPJDOM.ONLPMPFPNBC())
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000021u, null);
				Singleton<DMAIBPDOCDD>.Instance.DPAMAIONCAB();
				LEIODANPHIJ = 3;
			}
			return Mathf.RoundToInt(89f);
		case 3:
			return 99;
		case 4:
			return 100;
		default:
			return 100;
		}
	}

	private void ILNFNOGCAIG(bool DOPNDNCHIAB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		base.DHEEPDDFIEI(KGLHBNLBMMA);
		MHHAIEKFFEC(NMBFAHLNFFF: true);
		FBDFDFLEMGI?.KLBILGKHGMO(NMBFAHLNFFF: false);
		FBDFDFLEMGI?.DCEEFKOOPPB();
	}

	public void HPADCELJDOF(bool NMBFAHLNFFF, long FDJILAAJAHE = 0L)
	{
		MLPJIJEMCBH?.JAOJKHFHAMD(NMBFAHLNFFF);
		if (NMBFAHLNFFF)
		{
			LLPEKMCICAJ(NMBFAHLNFFF: false);
			PKMBCPEFLOL = SceneManager.GetActiveScene();
			MLPJIJEMCBH?.ECOOLLNHIGP(FDJILAAJAHE);
		}
		else
		{
			SceneManager.SetActiveScene(PKMBCPEFLOL);
			LLPEKMCICAJ(NMBFAHLNFFF: true);
		}
		MLPJIJEMCBH?.NPKLPPAPLIH(NMBFAHLNFFF);
	}
}

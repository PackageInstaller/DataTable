using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov;
using GF2.Message;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JDLIKLIDHNC : IMHOCDOPHBO
{
	public const string KAJHKPEAHEO = "darKovSceneName";

	public const string LIEOLJLFLLN = "darKovScenePlayer";

	public const string JIGKANIGENA = "preloadMonsterPoint";

	public const string HAPNNBJGIEH = "darKovParam";

	private JNNKNONBJFO KJOLLPMMFJC;

	private IHAJHKNEJLN MFOOIPPJDOM = new IHAJHKNEJLN();

	private const float AKKOALMBLBK = 89f;

	private int LEIODANPHIJ;

	private GameObject BNGMMLBOIOK;

	private GameObject MMGKNBAOKEO;

	private GameObject IAMFIMKNFHI;

	private DarKovGameRoot NAIAEDNMGCG;

	private Scene PKMBCPEFLOL;

	private Scene BBGECCKDJGN;

	private bool HHGDCAMDHPO;

	private NJEKICIHNIN CKFAHBIFKLN;

	private Dictionary<GameObject, bool> KDICNIPJCIK = new Dictionary<GameObject, bool>();

	[CompilerGenerated]
	private BPEAMOHJAAJ DPLOKNODPLA__BackingField;

	private Camera IDIFDAKBCOE;

	private Camera JHGAPNFAFEP;

	private int PKNLEOHEGKL;

	private CameraClearFlags EDHAJHAMPBB;

	private Color KMPGHFMEPOK;

	public override long JFMDIEFNDGG => KPLPHLOODND.NCCBBNMMBMI;

	public NJEKICIHNIN AHPGGMFIFNM => CKFAHBIFKLN;

	public BPEAMOHJAAJ FCPKPJJDJLD
	{
		[CompilerGenerated]
		get
		{
			return DPLOKNODPLA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPLOKNODPLA__BackingField = value;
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

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		DMAIBPDOCDD.MHCICDPBNPD?.CCAMHONPADN();
		ILNFNOGCAIG(DOPNDNCHIAB: true);
		FCPKPJJDJLD = (BPEAMOHJAAJ)DMLAAAJAFLL.JOKJKBCBJAG("darKovParam");
		NAIAEDNMGCG = DarKovGameRoot.HOEEPKCNHPM();
		Singleton<DMAIBPDOCDD>.Instance.CJOAMFMJELC();
		JDBOEGLHBBG.IMEHFOJFKKB.BMLKDAKOGAB(FCPKPJJDJLD.DMMMCJNEBOB);
		int cCFNJIAIHMB = LBKIEKEGODH.OLMEJPNJNKM();
		DMAIBPDOCDD.EEHCBCKHNHE.JAPADEDAAAJ(cCFNJIAIHMB);
		if (false)
		{
			KJOLLPMMFJC = new ELCACGELBKM(FCPKPJJDJLD);
		}
		else
		{
			KJOLLPMMFJC = new JCLDFOIHLNL(FCPKPJJDJLD);
		}
		LEIODANPHIJ = 0;
		MFOOIPPJDOM.GGMBBFPLMHH();
		CKFAHBIFKLN = new NJEKICIHNIN();
		MFOOIPPJDOM.ENHGKCMCIEN(new GFFGONFMIOI(CKFAHBIFKLN));
		MFOOIPPJDOM.ENHGKCMCIEN(new GPFEGCEIFPN(CKFAHBIFKLN));
		MFOOIPPJDOM.ENHGKCMCIEN(new NLINCHBFEAC(CKFAHBIFKLN));
		MFOOIPPJDOM.ENHGKCMCIEN(new KLEAKCOPHNP(CKFAHBIFKLN));
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
	}

	public bool PPMACMCKKHI()
	{
		if (JHGAPNFAFEP != null)
		{
			return true;
		}
		if (LEIODANPHIJ == 4)
		{
			return false;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			return false;
		}
		JHGAPNFAFEP = main;
		PKNLEOHEGKL = main.cullingMask;
		EDHAJHAMPBB = main.clearFlags;
		KMPGHFMEPOK = main.backgroundColor;
		main.cullingMask = 0;
		main.clearFlags = CameraClearFlags.Color;
		main.backgroundColor = Color.black;
		return true;
	}

	private void GECHIMANCNK()
	{
		if (CKFAHBIFKLN != null)
		{
			CKFAHBIFKLN.GLJIJAIFLOE();
			if (LEIODANPHIJ == 4)
			{
				CKFAHBIFKLN.GHDBAKPHINH();
			}
			CKFAHBIFKLN.AFFAJOLIKBD();
		}
	}

	public override int CNPBKPOBKKB()
	{
		GECHIMANCNK();
		if (DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD?.GKPEALKAGGN ?? false)
		{
			return 100;
		}
		switch (LEIODANPHIJ)
		{
		case 0:
			if (KJOLLPMMFJC.EJDNGDNKGOK())
			{
				LEIODANPHIJ = 1;
				BNGMMLBOIOK = GameObject.Find("_ArtNode");
			}
			return Mathf.RoundToInt(KJOLLPMMFJC.KFEPOFHDMJA * 79f);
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
				LEIODANPHIJ = 3;
				CHBCNNPCEDO.HOBPOADFJMG("preload-tasks-done", string.Empty);
				Singleton<MessageSystemEx>.Instance.SendMessage(1010001u, null);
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

	private void ANBCMNOCONI()
	{
		if (JHGAPNFAFEP != null)
		{
			JHGAPNFAFEP.cullingMask = PKNLEOHEGKL;
			JHGAPNFAFEP.clearFlags = EDHAJHAMPBB;
			JHGAPNFAFEP.backgroundColor = KMPGHFMEPOK;
		}
		JHGAPNFAFEP = null;
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		base.DHEEPDDFIEI(KGLHBNLBMMA);
		MHHAIEKFFEC(NMBFAHLNFFF: true);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		GECHIMANCNK();
	}

	protected override void MHEEICBDOEE()
	{
		if (FCPKPJJDJLD != null)
		{
			JDBOEGLHBBG.IMEHFOJFKKB.MJLCMDNLPHB(FCPKPJJDJLD.DMMMCJNEBOB);
		}
		OPAIOHOAACK oPAIOHOAACK = Singleton<FBMILMFLJFI>.Instance.FMHJDJFDLAA;
		ICGIBJMKKJL.JDBICMFCDPD("离开DarKov场景 下一个场景是 = {0}", oPAIOHOAACK);
		if (oPAIOHOAACK != OPAIOHOAACK.DarKov)
		{
			DMAIBPDOCDD.MHCICDPBNPD?.GINALHJMHKE();
			DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.PKFFCBNEOKB();
			Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ForceStopDarKov, null, null);
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
		CKFAHBIFKLN?.NIJCKENBIHJ();
		CKFAHBIFKLN = null;
		Singleton<DMAIBPDOCDD>.Instance.ODNDNEEJIFH();
		ANBCMNOCONI();
		Singleton<KOLEMNJJNGK>.Instance.HHDHEEPJKHB();
		if ((bool)NAIAEDNMGCG)
		{
			NAIAEDNMGCG.DGOEOCCBPME();
			Object.Destroy(NAIAEDNMGCG.gameObject);
			NAIAEDNMGCG = null;
		}
		base.MHEEICBDOEE();
		base.CAJEPGAMAHD();
		MMGKNBAOKEO = null;
		IAMFIMKNFHI = null;
		Singleton<KACKDCBAFGE>.Instance.DGOEOCCBPME();
	}

	public void MHHAIEKFFEC(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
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

	public void CKPLAPNHCJK()
	{
		if (LEIODANPHIJ != 4)
		{
			DMAIBPDOCDD.NCNAIGCOEIB.HGNNBPMIBAL(DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.CPKBPLNJJAK);
			Singleton<DMAIBPDOCDD>.Instance.JLDNOFOEEAP();
			NAIAEDNMGCG?.MJIPANABHIM();
			CKFAHBIFKLN?.DJDFIBLMIEN();
			LEIODANPHIJ = 4;
			CHBCNNPCEDO.HOBPOADFJMG("loading-screen-closed", string.Empty);
			LHIDDAGLILD.KOEBHNEGABE(DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL);
		}
	}

	public void DAAAHOFFMEL(bool KGLHBNLBMMA)
	{
		if (BNGMMLBOIOK != null)
		{
			BNGMMLBOIOK.SetActive(KGLHBNLBMMA);
		}
	}

	public override void EGKKOMFFJDB(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK?.BLMJNLLLNMN?.MAJIBFHNFPA?.ICHMNGAFFHK();
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = ((KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)DKMPBDOFJNA.PGLIFEADPLM).LLODOHKONNJ.NHKPCEKHMKG;
		_ = 21;
	}
}

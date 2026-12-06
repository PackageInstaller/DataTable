using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FIDEKIAFMFJ : IMHOCDOPHBO
{
	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private GameObject MKNEBOECPAG;

	private GameObject LKIBLGCHIHI;

	private GameObject AGGIOJCLEFO;

	private GameObject ILFIECNHDCJ;

	private Image OFCGONAHHGK;

	public SerializedLightProbes MEELODAOFLK;

	private Dictionary<uint, GameObject> KFDFBOMHHIG = new Dictionary<uint, GameObject>();

	private Dictionary<uint, uint> BGAFMHMIDML = new Dictionary<uint, uint>();

	private Dictionary<string, Sprite> LBMOLMGIBKE = new Dictionary<string, Sprite>();

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	public Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFFFFNJLBNO__BackingField = value;
		}
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		FANDOJJEJKF fANDOJJEJKF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FANDOJJEJKF>(LODPNJFOIBN.UITpsShootLevelListPanel);
		if (fANDOJJEJKF != null)
		{
			fANDOJJEJKF.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
			fANDOJJEJKF.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void GDHELNDHACN()
	{
		foreach (KeyValuePair<uint, GameObject> item in KFDFBOMHHIG)
		{
			item.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		MKNEBOECPAG?.SetActive(JLDANEKNAAH);
		LKIBLGCHIHI?.SetActive(JLDANEKNAAH);
		AGGIOJCLEFO?.SetActive(JLDANEKNAAH);
		ILFIECNHDCJ?.SetActive(JLDANEKNAAH);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
	}

	public void AEJBAHMAKIE(uint OMJCEEJEJHF, uint BCEEDJAILPI, string HPPNKKHPJKE)
	{
		GameObject gameObject = Singleton<FBMILMFLJFI>.Instance.PBEGCNEAAEB().EOLOBJNILEN();
		if (!KFDFBOMHHIG.ContainsKey(OMJCEEJEJHF))
		{
			GameObject gameObject2 = Singleton<MHAMHHNKGJL>.Instance.OLCAIJACNBB(OMJCEEJEJHF, BCEEDJAILPI);
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.MDCAEBBOIKK();
			BEMGCGEFLBP dataById = LKPKEOCIFAI.KCOFINJGOFI.GetDataById(OMJCEEJEJHF);
			if (dataById != null)
			{
				gameObject2.transform.position = new Vector3((float)dataById.BEOAKDKGIMN[0], (float)dataById.BEOAKDKGIMN[1], (float)dataById.BEOAKDKGIMN[2]);
			}
			Animator component = gameObject2.GetComponent<Animator>();
			if (!HPPNKKHPJKE.EndsWith(".controller"))
			{
				HPPNKKHPJKE += ".controller";
			}
			RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(HPPNKKHPJKE);
			if (runtimeAnimatorController != null)
			{
				component.runtimeAnimatorController = runtimeAnimatorController;
			}
			KFDFBOMHHIG.Add(OMJCEEJEJHF, gameObject2);
		}
		else if (!BGAFMHMIDML.ContainsKey(OMJCEEJEJHF) || BGAFMHMIDML.get_Item(OMJCEEJEJHF) != BCEEDJAILPI)
		{
			GameObject gameObject3 = KFDFBOMHHIG.get_Item(OMJCEEJEJHF);
			if (Singleton<GLMEJIBLAKL>.Instance.NLMNDOAKOCN(gameObject3, out var JFAPFGPBLIB))
			{
				Singleton<GLMEJIBLAKL>.Instance.MHKGEBCFAKA(JFAPFGPBLIB);
			}
			HIEJIPNLGIL dataById2 = LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(BCEEDJAILPI);
			if (dataById2 != null)
			{
				HGMCBKNLAEM bIHKLBCJIJH = ((dataById2.IJANCPEJPBA == 0) ? new HGMCBKNLAEM(dataById2.FGMDAFAMOFP) : new HGMCBKNLAEM(dataById2.FGMDAFAMOFP, null, null, HOLJOACHMPG: true, dataById2.IJANCPEJPBA));
				Singleton<GLMEJIBLAKL>.Instance.LBKJEONKPPA(bIHKLBCJIJH, gameObject3);
			}
		}
		foreach (KeyValuePair<uint, GameObject> item in KFDFBOMHHIG)
		{
			item.Value.KJKHOEOBEPE(item.Key == OMJCEEJEJHF);
		}
		BGAFMHMIDML.set_Item(OMJCEEJEJHF, BCEEDJAILPI);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		foreach (KeyValuePair<uint, GameObject> item in KFDFBOMHHIG)
		{
			Singleton<GLMEJIBLAKL>.Instance.GENJAPLEAPK(item.Value);
		}
		foreach (KeyValuePair<string, Sprite> item2 in LBMOLMGIBKE)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2.Value);
		}
		KFDFBOMHHIG.Clear();
		BGAFMHMIDML.Clear();
		LBMOLMGIBKE.Clear();
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		Scene activeScene = SceneManager.GetActiveScene();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		GAIJCGKOOKH.GetRootGameObjects(CPIOEAILMLD);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		SceneManager.SetActiveScene(activeScene);
		foreach (GameObject item in CPIOEAILMLD)
		{
			switch (item.name)
			{
			case "_ArtNode":
				MKNEBOECPAG = item;
				OFCGONAHHGK = item.transform.Find("3DCanvas/Bg").GetComponent<Image>();
				MEELODAOFLK = MKNEBOECPAG.GetComponent<SerializedLightProbes>();
				if (null != MEELODAOFLK)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
				break;
			case "_LightSetting":
				LKIBLGCHIHI = item;
				break;
			case "Camera":
				AGGIOJCLEFO = item;
				break;
			case "RolePoint":
				ILFIECNHDCJ = item;
				break;
			}
		}
		NFPCBJLKFBL = true;
		DHEEPDDFIEI(KGLHBNLBMMA: false);
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
	}

	public GameObject EOLOBJNILEN()
	{
		return ILFIECNHDCJ;
	}

	public void JIPEOGLNGFO(string AIAFJJENNMK)
	{
		if (!AIAFJJENNMK.EndsWith(".png"))
		{
			AIAFJJENNMK += ".png";
		}
		Sprite sprite;
		if (LBMOLMGIBKE.TryGetValue(AIAFJJENNMK, out var value))
		{
			sprite = value;
		}
		else
		{
			sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(AIAFJJENNMK);
			LBMOLMGIBKE.Add(AIAFJJENNMK, sprite);
		}
		OFCGONAHHGK.sprite = sprite;
	}

	public override void EAFKOLJEMLL()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < ((long[])/*Error near IL_0004: Stack underflow*/)[(object)null])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ < -1)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Invalid metadata token*/;
	}
}

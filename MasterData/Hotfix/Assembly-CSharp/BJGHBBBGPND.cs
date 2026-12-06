using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BJGHBBBGPND : IMHOCDOPHBO
{
	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private List<GameObject> LMGKLJGJGIC = new List<GameObject>();

	public SerializedLightProbes MEELODAOFLK;

	private PlanarReflectionsRenderer MIOCELNABFM;

	private PlanarReflectionsCaster HDJCJLCBEBJ;

	private Dictionary<uint, List<GameObject>> KFDFBOMHHIG = new Dictionary<uint, List<GameObject>>();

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

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
	}

	public void AEJBAHMAKIE(uint LABCFFDIPMO)
	{
		if (!KFDFBOMHHIG.ContainsKey(LABCFFDIPMO))
		{
			GameObject gameObject = Singleton<LAKHDDIDGLI>.Instance.IDKPBBHIFJM(LABCFFDIPMO);
			ANNJDADDKMH dataById = LKPKEOCIFAI.KIFGLCLNHPN.GetDataById(LABCFFDIPMO);
			if (dataById != null)
			{
				PFGEECIGOMK dataById2 = LKPKEOCIFAI.ODMFBACCLND.GetDataById(dataById.LLCBOJAONAO);
				if (dataById2 != null)
				{
					if (dataById2.PPONCKNBFIM.Count >= 3)
					{
						gameObject.transform.position = new Vector3((float)dataById2.PPONCKNBFIM[0], (float)dataById2.PPONCKNBFIM[1], (float)dataById2.PPONCKNBFIM[2]);
					}
					gameObject.transform.eulerAngles = new Vector3(0f, (float)dataById2.KFGNCMFAFDE, 0f);
				}
			}
			GameObject gameObject2 = Singleton<LAKHDDIDGLI>.Instance.MGHBIHNFAHG(LABCFFDIPMO, IJEPFFNGJLP: false);
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.MDCAEBBOIKK();
			KFDFBOMHHIG.Add(LABCFFDIPMO, new List<GameObject> { gameObject, gameObject2 });
		}
		foreach (KeyValuePair<uint, List<GameObject>> item in KFDFBOMHHIG)
		{
			foreach (GameObject item2 in item.Value)
			{
				item2.KJKHOEOBEPE(item.Key == LABCFFDIPMO);
				if (item.Key == LABCFFDIPMO)
				{
					Animator component = item2.GetComponent<Animator>();
					if (component != null)
					{
						component.SetTrigger("Show");
					}
				}
			}
		}
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		foreach (GameObject item in LMGKLJGJGIC)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH);
		}
	}

	public override void OGOCLLGKOKB()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		foreach (KeyValuePair<uint, List<GameObject>> item in KFDFBOMHHIG)
		{
			foreach (GameObject item2 in item.Value)
			{
				Singleton<LAKHDDIDGLI>.Instance.DEKAKHNOCNA(item2);
			}
		}
		KFDFBOMHHIG.Clear();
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

	public void GDHELNDHACN()
	{
		foreach (KeyValuePair<uint, List<GameObject>> item in KFDFBOMHHIG)
		{
			foreach (GameObject item2 in item.Value)
			{
				item2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		Scene activeScene = SceneManager.GetActiveScene();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		GAIJCGKOOKH.GetRootGameObjects(CPIOEAILMLD);
		foreach (GameObject item in CPIOEAILMLD)
		{
			if (item.activeSelf)
			{
				LMGKLJGJGIC.Add(item);
			}
		}
		foreach (GameObject item2 in CPIOEAILMLD)
		{
			string name2 = item2.name;
			if (!(name2 == "_ArtNode"))
			{
				if (name2 == "ReflectionPlane")
				{
					MIOCELNABFM = item2.GetComponent<PlanarReflectionsRenderer>();
					HDJCJLCBEBJ = item2.GetComponent<PlanarReflectionsCaster>();
					if (MIOCELNABFM != null)
					{
						MIOCELNABFM.enabled = true;
					}
					if (HDJCJLCBEBJ != null)
					{
						HDJCJLCBEBJ.enabled = true;
					}
				}
			}
			else
			{
				MEELODAOFLK = item2.GetComponent<SerializedLightProbes>();
				if (null != MEELODAOFLK)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
			}
		}
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		SceneManager.SetActiveScene(activeScene);
		NFPCBJLKFBL = true;
		DHEEPDDFIEI(KGLHBNLBMMA: false);
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
	}
}

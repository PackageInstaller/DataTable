using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class DIBMBKPGCBG : IMHOCDOPHBO
{
	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private GameObject MKNEBOECPAG;

	private GameObject LKIBLGCHIHI;

	private GameObject BNGOJALLNDC;

	private GameObject AGGIOJCLEFO;

	private PlayableDirector PNHOJDIPEBI;

	private const float DHGGEMOLBEF = 60f;

	[CompilerGenerated]
	private SerializedLightProbes JCBBLDAGNGL__BackingField;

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

	public SerializedLightProbes MEELODAOFLK
	{
		[CompilerGenerated]
		get
		{
			return JCBBLDAGNGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCBBLDAGNGL__BackingField = value;
		}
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
			case "_LightSetting":
			{
				LKIBLGCHIHI = item;
				GameObject gameObject = LKIBLGCHIHI.transform.Find("main_light").gameObject;
				Singleton<IMKEPHDNLPG>.Instance.JCFOLEHMBND(gameObject);
				break;
			}
			case "_ArtNode":
				MKNEBOECPAG = item;
				MEELODAOFLK = MKNEBOECPAG.GetComponent<SerializedLightProbes>();
				if (null != MEELODAOFLK)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
				break;
			case "Recreation_Deck_Mayling_1":
				BNGOJALLNDC = item;
				PNHOJDIPEBI = BNGOJALLNDC.GetComponent<PlayableDirector>();
				if (PNHOJDIPEBI != null)
				{
					PNHOJDIPEBI.stopped += CPGOGPOGALA;
					PNHOJDIPEBI.gameObject.SetActive(value: true);
				}
				break;
			case "Camera":
				AGGIOJCLEFO = item;
				break;
			}
		}
		NFPCBJLKFBL = true;
		DHEEPDDFIEI(KGLHBNLBMMA: false);
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		MKNEBOECPAG?.SetActive(JLDANEKNAAH);
		LKIBLGCHIHI?.SetActive(JLDANEKNAAH);
		BNGOJALLNDC?.SetActive(JLDANEKNAAH);
		AGGIOJCLEFO?.SetActive(JLDANEKNAAH);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	private void CPGOGPOGALA(PlayableDirector NIBDODPCLLB)
	{
		PNHOJDIPEBI.initialTime = 7.0;
		PNHOJDIPEBI.Play();
	}

	private double AHLDLPGGFFA()
	{
		return PNHOJDIPEBI.time * 60.0;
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

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		if (NFPCBJLKFBL.Equals(KGLHBNLBMMA))
		{
			if (KGLHBNLBMMA)
			{
				SceneManager.SetActiveScene(GAIJCGKOOKH);
			}
			return;
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			if (Singleton<KDIGPPGIGGG>.Instance.LJFAKILHIGN)
			{
				CPGOGPOGALA(null);
			}
		}
		else if (AHLDLPGGFFA() >= 270.0)
		{
			Singleton<KDIGPPGIGGG>.Instance.LJFAKILHIGN = true;
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
	}
}

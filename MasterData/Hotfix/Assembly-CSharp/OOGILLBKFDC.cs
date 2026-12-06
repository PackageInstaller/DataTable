using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OOGILLBKFDC : IMHOCDOPHBO
{
	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private int KDEGLMCLHJP;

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
		if (NFPCBJLKFBL.Equals(KGLHBNLBMMA))
		{
			if (KGLHBNLBMMA)
			{
				SceneManager.SetActiveScene(GAIJCGKOOKH);
			}
			return;
		}
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (null != gameObject)
			{
				gameObject.SetActive(KGLHBNLBMMA);
			}
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		LKBIJJBKMIJ(KGLHBNLBMMA);
	}

	public void MHHAIEKFFEC(bool HAMJCPFIONN)
	{
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (null != gameObject)
			{
				gameObject.SetActive(HAMJCPFIONN);
			}
		}
		NFPCBJLKFBL = HAMJCPFIONN;
		if (HAMJCPFIONN)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
	}

	private void LKBIJJBKMIJ(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA)
		{
			Singleton<LMAIIFAKIDH>.Instance.LAHKBEHPBPH();
			if (null != MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB)
			{
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.HDHBPLBCFEH();
			}
		}
		else if (null != MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.GCOIBHGFMOC();
		}
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.ActivityKittyCafeLoadFinish, null, null);
	}

	private void MIMENKCENHP()
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB?.CNPBKPOBKKB();
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB?.GCOIBHGFMOC();
	}

	protected override void GDFIIIIBNKO()
	{
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		GAIJCGKOOKH.GetRootGameObjects(CPIOEAILMLD);
		Scene activeScene = SceneManager.GetActiveScene();
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		new GameObject("[ActivityKittyCafeHelper]").AddComponent<ActivityKittyCafeHelper>();
		SceneManager.SetActiveScene(activeScene);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name2 = gameObject.name;
			if (!(name2 == "Camera"))
			{
				if (name2 == "Scene")
				{
				}
				continue;
			}
			ActivityKittyCafeCameraHelper component = gameObject.GetComponent<ActivityKittyCafeCameraHelper>();
			if (null != component)
			{
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.HCGCMGHDEKK(component);
			}
			ActivityKittyCafeModelHelper component2 = gameObject.GetComponent<ActivityKittyCafeModelHelper>();
			if (null != component2)
			{
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.EEABLDAGAPA(component2);
			}
		}
		NFPCBJLKFBL = true;
		FCHGPGONDMM(KGLHBNLBMMA: false);
	}

	public override int CNPBKPOBKKB()
	{
		switch (KDEGLMCLHJP)
		{
		case 0:
			MIMENKCENHP();
			KDEGLMCLHJP++;
			return 30;
		case 1:
			KDEGLMCLHJP++;
			return 50;
		case 2:
			return 100;
		default:
			KDEGLMCLHJP = 0;
			return base.CNPBKPOBKKB();
		}
	}
}

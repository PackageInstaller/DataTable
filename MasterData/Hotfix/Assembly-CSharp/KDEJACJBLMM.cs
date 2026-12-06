using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KDEJACJBLMM : IMHOCDOPHBO
{
	private Scene CHAHACCAPNG;

	private GameObject MKNEBOECPAG;

	private GameObject LKIBLGCHIHI;

	[CompilerGenerated]
	private SerializedLightProbes JCBBLDAGNGL__BackingField;

	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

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

	public KDEJACJBLMM()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		CHAHACCAPNG = SceneManager.GetSceneByName(name);
		SceneManager.SetActiveScene(CHAHACCAPNG);
		new GameObject("[WeaponShowRoomHelper]").AddComponent<WeaponShowRoomHelper>();
		GameObject[] rootGameObjects = CHAHACCAPNG.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name2 = gameObject.name;
			if (!(name2 == "_LightSetting"))
			{
				if (name2 == "_ArtNode")
				{
					MKNEBOECPAG = gameObject;
					MEELODAOFLK = MKNEBOECPAG.GetComponent<SerializedLightProbes>();
					if (null != MEELODAOFLK)
					{
						MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
					}
					MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.JLKCLNKNGPK(MKNEBOECPAG);
					MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.EDOPBEOOPNE.JLKCLNKNGPK(MKNEBOECPAG);
				}
			}
			else
			{
				LKIBLGCHIHI = gameObject;
			}
		}
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.EDOPBEOOPNE.PKMCADKMLAF(WeaponShowRoomCameraManager.MJANEJMEDFA.Preview);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		if (NFPCBJLKFBL.Equals(KGLHBNLBMMA))
		{
			return;
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(CHAHACCAPNG);
		}
		GameObject[] rootGameObjects = CHAHACCAPNG.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (null != gameObject)
			{
				gameObject.SetActive(KGLHBNLBMMA);
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	protected override void FAGHHFMMNLH()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0002: ldarg 2 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}

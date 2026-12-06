using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using DefaultNamespace;
using Lobby.World;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MNPNAOBCNKD : IMHOCDOPHBO
{
	public bool NFPCBJLKFBL;

	private int FKBMLHACCDD;

	public Scene GAIJCGKOOKH;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private GameObject MKNEBOECPAG;

	private SerializedLightProbes MEELODAOFLK;

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		NFPCBJLKFBL = KGLHBNLBMMA;
		KFLIDJDIOIC(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			MonoSingleton<LobbyGachaManager>.IMEHFOJFKKB.PDNJDHNIIGA();
		}
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		foreach (GameObject item in CPIOEAILMLD)
		{
			item.SetActive(JLDANEKNAAH);
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		GAIJCGKOOKH.GetRootGameObjects(CPIOEAILMLD);
		foreach (GameObject item in CPIOEAILMLD)
		{
			string name2 = item.name;
			if (name2 == "_ArtNode")
			{
				MKNEBOECPAG = item;
				MEELODAOFLK = MKNEBOECPAG.GetComponent<SerializedLightProbes>();
				if (MEELODAOFLK != null)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
			}
		}
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object a) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE2*/;
		});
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
}

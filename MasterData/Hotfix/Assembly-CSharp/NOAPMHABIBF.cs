using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UI._3DModel.CollectionRoom;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NOAPMHABIBF : IMHOCDOPHBO
{
	public bool NFPCBJLKFBL;

	public Scene GAIJCGKOOKH;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private void KFLIDJDIOIC(bool JLDANEKNAAH)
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
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		if (null == MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB)
		{
			return;
		}
		foreach (GameObject item in CPIOEAILMLD)
		{
			if (!(item.name != "HandmadeCanvas"))
			{
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomCameraManager.GNPGOFGBLLO(item);
				break;
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.CPKIJNDICPK();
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
}

using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UI._3DModel.FurnitureShowScene;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class IBCGBDKBJGM : IMHOCDOPHBO
{
	private Scene FMAMFPHPAAF;

	private DepthOfField NMDLEDMEEMD;

	private Volume MJOAENIOJFG;

	private GameObject BHJCALBCCCF;

	private GameObject KBCODEKPALH;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	public DepthOfField CNJOFLLGABE
	{
		get
		{
			if (NMDLEDMEEMD == null)
			{
				if (MJOAENIOJFG == null)
				{
					MJOAENIOJFG = GameObject.Find("_LightSetting/_PostEffect").GetComponent<Volume>();
				}
				VolumeProfile profile = MJOAENIOJFG.profile;
				if (!profile.TryGet<DepthOfField>(out NMDLEDMEEMD))
				{
					NMDLEDMEEMD = profile.Add<DepthOfField>();
				}
			}
			return NMDLEDMEEMD;
		}
	}

	public void OPJDGFCNKOK()
	{
		BHJCALBCCCF.KJKHOEOBEPE(JLDANEKNAAH: false);
		KBCODEKPALH.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		FMAMFPHPAAF = SceneManager.GetSceneByName(name);
		FMAMFPHPAAF.GetRootGameObjects(CPIOEAILMLD);
		SceneManager.SetActiveScene(FMAMFPHPAAF);
		foreach (GameObject item in CPIOEAILMLD)
		{
			if (item.name == "Furniture")
			{
				BHJCALBCCCF = item;
			}
			if (item.name == "Handmade")
			{
				KBCODEKPALH = item;
			}
		}
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.KHPGGEOAGDI(this);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		KFLIDJDIOIC(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(FMAMFPHPAAF);
		}
	}

	protected override void MHEEICBDOEE()
	{
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.FurnitureShowObjManager.KAPNICAHNCG();
		base.MHEEICBDOEE();
	}

	public void AGJEECCHOJB()
	{
		BHJCALBCCCF.KJKHOEOBEPE(JLDANEKNAAH: true);
		KBCODEKPALH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		foreach (GameObject item in CPIOEAILMLD)
		{
			item.SetActive(JLDANEKNAAH);
		}
	}
}

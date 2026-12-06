using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace SkillTimeline;

[RequireComponent(typeof(PlayableDirector))]
public class SkillModelCameraOcclusion : MonoBehaviour
{
	[Tooltip("Timeline开始时为全越肩模式时，配置模型会参与相机碰撞并按角色方式虚化。")]
	public List<GameObject> Models = new List<GameObject>();

	private bool IIHFLBHKDJE;

	private CameraOcclusion LNOPEDILCFG;

	private CameraOcclusion FDJBDOCJLEM
	{
		get
		{
			if (LNOPEDILCFG == null)
			{
				Camera main = Camera.main;
				if (main != null)
				{
					LNOPEDILCFG = main.GetComponent<CameraOcclusion>();
				}
			}
			return LNOPEDILCFG;
		}
	}

	private void IOODNCJFFFN()
	{
		if (!IIHFLBHKDJE)
		{
			HBADCEFODGB();
			IIHFLBHKDJE = true;
		}
	}

	private void HBADCEFODGB()
	{
		if (!(FDJBDOCJLEM != null) || !FDJBDOCJLEM.NGNOJHBPLJD || Models == null)
		{
			return;
		}
		foreach (GameObject model in Models)
		{
			if (model != null)
			{
				FDJBDOCJLEM.GFGACIHGOAP(model);
			}
		}
	}

	private void GNCHLMIOCBK()
	{
		if (!(FDJBDOCJLEM != null) || Models == null)
		{
			return;
		}
		foreach (GameObject model in Models)
		{
			if (model != null)
			{
				FDJBDOCJLEM.OOKBHLIAGPK(model);
			}
		}
	}

	private void OnDisable()
	{
		if (IIHFLBHKDJE)
		{
			GNCHLMIOCBK();
		}
		IIHFLBHKDJE = false;
		LNOPEDILCFG = null;
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			IOODNCJFFFN();
		}
	}
}

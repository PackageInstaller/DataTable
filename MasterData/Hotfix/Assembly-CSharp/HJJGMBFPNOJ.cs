using System.Collections.Generic;
using CommonFrameWork;
using Framework.Model;
using GF2.Cutscene;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

public class HJJGMBFPNOJ : PlayableBehaviour
{
	public int NHGCACJKGEC;

	public List<InstantiateEffectsInfo> GOCDFGIIOJO;

	private readonly List<GameObject> FCLILNFKNDG = new List<GameObject>();

	private bool PFJJHPBDKLG;

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (PFJJHPBDKLG)
		{
			return;
		}
		PFJJHPBDKLG = true;
		if (!(Singleton<HAMNFKMOPPG>.Instance.MHEANADOCDM(NHGCACJKGEC) is MNLCOEFAPKJ mNLCOEFAPKJ))
		{
			return;
		}
		BOJFGPGNBNC bOJFGPGNBNC = mNLCOEFAPKJ.JILALONNJLE as BOJFGPGNBNC;
		ModelLgpBehaviour modelLgpBehaviour = bOJFGPGNBNC?.APHJFHFCLKM;
		if (modelLgpBehaviour == null)
		{
			LoggerHelper.Error($"没有找到ActorId:{NHGCACJKGEC}的ModelLgpBehaviour！");
		}
		else
		{
			if (GOCDFGIIOJO == null)
			{
				return;
			}
			foreach (InstantiateEffectsInfo item in GOCDFGIIOJO)
			{
				if (item == null)
				{
					continue;
				}
				PIMILFHPNJI bindLgp = item.BindLgp;
				Transform transform = null;
				if (!MFOJJCADFLK.FNGCCMMKDEK(item.Path))
				{
					transform = bOJFGPGNBNC.FJLJHJKBIBM(item.Path);
					if (transform == null)
					{
						LoggerHelper.Error(item.Path + "路径未找到!");
						break;
					}
				}
				else
				{
					transform = modelLgpBehaviour.EDMBEPIGOKE(bindLgp);
					if (transform == null)
					{
						LoggerHelper.Error(string.Concat(bindLgp, "点位未找到!"));
						break;
					}
				}
				foreach (GameObject prefab in item.Prefabs)
				{
					if (!(prefab == null))
					{
						GameObject gameObject = Object.Instantiate(prefab, transform);
						gameObject.SetActive(value: true);
						FCLILNFKNDG.Add(gameObject);
					}
				}
			}
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.effectivePlayState == PlayState.Playing)
		{
			return;
		}
		foreach (GameObject item in FCLILNFKNDG)
		{
			Object.Destroy(item);
		}
		FCLILNFKNDG.Clear();
		base.OnBehaviourPause(GJIMKFDJNAL, CBJNHMPKKCN);
	}

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
	}
}

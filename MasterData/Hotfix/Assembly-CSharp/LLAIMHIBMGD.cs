using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public static class LLAIMHIBMGD
{
	private static Dictionary<ParticleSystem, bool> OJMEGJPMPHN = new Dictionary<ParticleSystem, bool>();

	private static void AMMFBGPOFEF(Scene NKLOIHCAJOG)
	{
		GameObject[] rootGameObjects = NKLOIHCAJOG.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			ParticleSystem[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				if (OJMEGJPMPHN.TryGetValue(particleSystem, out var value) && !value)
				{
					particleSystem.Play();
				}
			}
		}
		OJMEGJPMPHN.Clear();
	}

	private static void CNDLFJHJNIM(Scene NKLOIHCAJOG)
	{
		GameObject[] rootGameObjects = NKLOIHCAJOG.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			PlayableDirector[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<PlayableDirector>(includeInactive: true);
			foreach (PlayableDirector playableDirector in componentsInChildren)
			{
				if (playableDirector.playableGraph.IsValid())
				{
					playableDirector.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
				}
			}
		}
	}

	private static void NDFEHJPFGNA(Scene NKLOIHCAJOG)
	{
		GameObject[] rootGameObjects = NKLOIHCAJOG.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			Animator[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<Animator>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].speed = 1f;
			}
		}
	}

	public static void EFNEEOJBCEP(Scene NKLOIHCAJOG)
	{
		OPPJLBACPBO(NKLOIHCAJOG);
		NMPDNIHDCLF(NKLOIHCAJOG);
		CNLOFNKMBFJ(NKLOIHCAJOG);
	}

	public static void GOKKALAPJJJ(Transform IIHMKDNGOAA, bool NMBFAHLNFFF)
	{
		PlayableDirector[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<PlayableDirector>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = NMBFAHLNFFF;
		}
	}

	private static void NMPDNIHDCLF(Scene NKLOIHCAJOG)
	{
		GameObject[] rootGameObjects = NKLOIHCAJOG.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			PlayableDirector[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<PlayableDirector>(includeInactive: true);
			foreach (PlayableDirector playableDirector in componentsInChildren)
			{
				if (playableDirector.playableGraph.IsValid())
				{
					playableDirector.playableGraph.GetRootPlayable(0).SetSpeed(0.0);
				}
			}
		}
	}

	private static void CNLOFNKMBFJ(Scene NKLOIHCAJOG)
	{
		OJMEGJPMPHN.Clear();
		GameObject[] rootGameObjects = NKLOIHCAJOG.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			ParticleSystem[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				OJMEGJPMPHN.set_Item(particleSystem, particleSystem.isStopped || particleSystem.isPaused || !particleSystem.isEmitting);
				particleSystem.Pause();
			}
		}
	}

	public static void AGNLGPGKGHI(Scene NKLOIHCAJOG)
	{
		NDFEHJPFGNA(NKLOIHCAJOG);
		CNDLFJHJNIM(NKLOIHCAJOG);
		AMMFBGPOFEF(NKLOIHCAJOG);
	}

	public static List<Transform> ONLCDHGBEAI(Transform NMMILDIJDLE, string AHEIGFLMOBP)
	{
		List<Transform> list = new List<Transform>();
		foreach (Transform item in NMMILDIJDLE)
		{
			if (item.name == AHEIGFLMOBP)
			{
				list.Add(item);
			}
			List<Transform> list2 = ONLCDHGBEAI(item, AHEIGFLMOBP);
			if (list2.Count > 0)
			{
				list.AddRange(list2);
			}
		}
		return list;
	}

	private static void OPPJLBACPBO(Scene NKLOIHCAJOG)
	{
		GameObject[] rootGameObjects = NKLOIHCAJOG.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			Animator[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<Animator>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].speed = 0f;
			}
		}
	}
}

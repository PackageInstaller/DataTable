using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class TimelineSyncController : MonoBehaviour
{
	[Serializable]
	private class Info
	{
		public enum RootType
		{
			Attacker,
			Hitter,
			SceneObj
		}

		public RootType rootType;

		public GameObject root;

		public List<GameObject> childList = new List<GameObject>();
	}

	[SerializeField]
	private List<Info> m_infoList = new List<Info>();

	public void StartSync()
	{
		foreach (Info info in m_infoList)
		{
			SyncByInfo(info);
		}
	}

	private void SyncByInfo(Info p1)
	{
		if (p1.rootType == Info.RootType.SceneObj)
		{
			SyncByInfoOfSceneObj(p1);
		}
	}

	private void SyncByInfoOfSceneObj(Info p1)
	{
		GameObject sceneObj = Singleton<BattleSceneManager>.Instance.GetSceneObj(p1.root.name);
		if (!(sceneObj == null))
		{
			SyncRoot(p1, sceneObj);
		}
	}

	private void SyncRoot(Info p1, GameObject p2)
	{
		GameObject root = p1.root;
		if (root == null)
		{
			return;
		}
		foreach (GameObject child in p1.childList)
		{
			if (child == null || child == root)
			{
				continue;
			}
			string childPath = GetChildPath(root, child);
			if (!string.IsNullOrEmpty(childPath))
			{
				Transform transform = p2.transform.Find(childPath);
				if (!(transform == null))
				{
					child.SetActiveSafely(transform.gameObject.activeSelf);
				}
			}
		}
	}

	private string GetChildPath(GameObject p1, GameObject p2)
	{
		Transform transform = p1.transform;
		Transform parent = p2.transform;
		string text = parent.name;
		bool flag = false;
		while (true)
		{
			parent = parent.parent;
			if (parent == transform)
			{
				flag = true;
				break;
			}
			if (parent == null)
			{
				break;
			}
			text = $"{parent.name}/{text}";
		}
		if (flag)
		{
			return text;
		}
		return string.Empty;
	}
}

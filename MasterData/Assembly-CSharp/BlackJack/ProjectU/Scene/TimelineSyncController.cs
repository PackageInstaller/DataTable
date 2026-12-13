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

	private void SyncByInfo(Info _1)
	{
		if (_1.rootType == Info.RootType.SceneObj)
		{
			SyncByInfoOfSceneObj(_1);
		}
	}

	private void SyncByInfoOfSceneObj(Info _1)
	{
		GameObject sceneObj = Singleton<BattleSceneManager>.Instance.GetSceneObj(_1.root.name);
		if (!(sceneObj == null))
		{
			SyncRoot(_1, sceneObj);
		}
	}

	private void SyncRoot(Info _1, GameObject _1)
	{
		GameObject root = _1.root;
		if (root == null)
		{
			return;
		}
		foreach (GameObject child in _1.childList)
		{
			if (child == null || child == root)
			{
				continue;
			}
			string childPath = GetChildPath(root, child);
			if (!string.IsNullOrEmpty(childPath))
			{
				Transform transform = _1.transform.Find(childPath);
				if (!(transform == null))
				{
					child.SetActiveSafely(transform.gameObject.activeSelf);
				}
			}
		}
	}

	private string GetChildPath(GameObject _1, GameObject _1)
	{
		Transform transform = _1.transform;
		Transform parent = _1.transform;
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

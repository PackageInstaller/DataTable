using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionSingleSceneController : PrefabControllerBase
{
	public UnitySceneLayer m_sceneLayer;

	public List<GameObject> m_sceneObjList = new List<GameObject>();

	public Transform m_monsterGroup1;

	public Transform m_monsterGroup2;

	private BattleSceneOverlay m_sceneOverlay;

	public void Init(UnitySceneLayer p1)
	{
		m_sceneLayer = p1;
		foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.name.Equals("Character"))
			{
				m_monsterGroup1 = unitySceneRootObj.transform.Find("P1");
				m_monsterGroup2 = unitySceneRootObj.transform.Find("P2");
			}
			BattleSceneOverlay componentInChildren = unitySceneRootObj.GetComponentInChildren<BattleSceneOverlay>(includeInactive: true);
			if ((bool)componentInChildren)
			{
				m_sceneOverlay = componentInChildren;
			}
		}
	}

	public void UpdateInfo(List<int> p1)
	{
		int count = p1.Count;
		ClearSceneActor();
		if (p1.Count == 0)
		{
			return;
		}
		if (m_monsterGroup1 == null || m_monsterGroup2 == null)
		{
			Debug.LogError(" in OldRegionSingleSceneController, p1 or p2 is is null !");
			return;
		}
		Transform transform = ((count == 1) ? m_monsterGroup1 : m_monsterGroup2);
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			GameObject gameObject = AddMonsterActor(p1.get_Item(i), child);
			if (gameObject != null)
			{
				m_sceneObjList.Add(gameObject);
			}
		}
		if ((bool)m_sceneOverlay)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}

	private GameObject AddMonsterActor(int p1, Transform p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		int characterShowId = configDataCharacterInfo.CharacterShowId;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(characterShowId);
		string charSimpleResourcePath = GetCharSimpleResourcePath(configDataCharacterShowInfo.ResPath);
		GameObject gameObject = Singleton<LoaderManager>.Instance.GetResource(charSimpleResourcePath) as GameObject;
		if (gameObject == null)
		{
			Debug.LogError($"加载资源失败 ResPath: [{charSimpleResourcePath}], charId: [{p1}]");
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		gameObject2.SetParent(p2.gameObject);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localRotation = Quaternion.Euler(Vector3.zero);
		gameObject2.transform.localScale = Vector3.one;
		return gameObject2;
	}

	public string GetCharSimpleResourcePath(string p1)
	{
		return p1.Split('.')[0] + "_D.prefab";
	}

	public void ClearSceneActor()
	{
		if (m_sceneObjList.Count > 0)
		{
			foreach (GameObject sceneObj in m_sceneObjList)
			{
				Object.Destroy(sceneObj);
			}
		}
		m_sceneObjList.Clear();
	}
}

using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionTeamceneController : PrefabControllerBase
{
	private UnitySceneLayer m_sceneLayer;

	private BattleSceneOverlay m_sceneOverlay;

	private ConfigDataOldRegionLevelInfo m_oldRegionLevelInfo;

	private NormalSceneActor m_sceneActor;

	private const string CharacterRootName = "Chatacter";

	private readonly List<NormalSceneActor> m_actors = new List<NormalSceneActor>();

	private Camera m_camera;

	private NewCharacterManager m_newCharacterManager;

	public void Init(UnitySceneLayer p1, ConfigDataOldRegionLevelInfo p2)
	{
		m_sceneLayer = p1;
		m_oldRegionLevelInfo = p2;
		m_camera = base.gameObject.GetComponentInChildren<Camera>();
		if (m_camera != null)
		{
			m_newCharacterManager = new NewCharacterManager();
			m_newCharacterManager.Init(null, m_camera);
		}
		List<GameObject> unitySceneRootObjs = m_sceneLayer.UnitySceneRootObjs;
		string text = ((m_oldRegionLevelInfo != null) ? m_oldRegionLevelInfo.TeamMonsterPos : null);
		GameObject gameObject = null;
		foreach (GameObject item2 in unitySceneRootObjs)
		{
			BattleSceneOverlay componentInChildren = item2.GetComponentInChildren<BattleSceneOverlay>(includeInactive: true);
			if (componentInChildren != null)
			{
				m_sceneOverlay = componentInChildren;
			}
			if (!string.IsNullOrEmpty("Chatacter"))
			{
				GameObject gameObject2 = GameObjectUtility.FindChildGameObject(item2, "Chatacter");
				if (gameObject2 != null)
				{
					gameObject = gameObject2;
				}
			}
		}
		if (!(gameObject != null) || m_oldRegionLevelInfo == null || m_oldRegionLevelInfo.ModelShowMonsters.Count <= 0 || text == null || text == null)
		{
			return;
		}
		string[] array = text.Split('|');
		for (int i = 0; i < m_oldRegionLevelInfo.ModelShowMonsters.Count && i < array.Length; i++)
		{
			GameObject gameObject3 = GameObjectUtility.FindChildGameObject(gameObject, array[i]);
			int num = m_oldRegionLevelInfo.ModelShowMonsters.get_Item(i);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num);
			if (gameObject3 != null)
			{
				NormalSceneActor item = AddActor(configDataCharacterShowInfo.OwnerCharId, num, 0, gameObject3.transform);
				m_actors.Add(item);
			}
		}
	}

	public void ClearSceneActor()
	{
		foreach (NormalSceneActor actor in m_actors)
		{
			actor.UnInitialize();
			SceneActorUtility.DespawnTransform(actor.transform);
		}
		m_actors.Clear();
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.RemoveAll();
		}
	}

	private NormalSceneActor AddActor(int p1, int p2, int p3, Transform p4)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(p1, p3, p2, p4);
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.AddActor(p1, normalSceneActor);
		}
		return normalSceneActor;
	}

	public void UpdateSceneOverlay()
	{
		if ((bool)m_sceneOverlay)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}

	private void Update()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}
}

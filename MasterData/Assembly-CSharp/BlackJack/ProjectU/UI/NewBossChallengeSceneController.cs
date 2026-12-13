using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeSceneController : PrefabControllerBase
{
	public UnitySceneLayer m_sceneLayer;

	public GameObject m_charGroup;

	public List<NormalSceneActor> m_sceneObjList = new List<NormalSceneActor>();

	public Transform m_monsterGroup1;

	private BattleSceneOverlay m_sceneOverlay;

	public GameObject m_charParent;

	public List<GameObject> m_environment = new List<GameObject>();

	private Camera m_camera;

	private NewCharacterManager m_newCharacterManager;

	public void Init(UnitySceneLayer _1)
	{
		m_sceneLayer = _1;
		m_environment.Clear();
		m_camera = gameObject.GetComponentInChildren<Camera>();
		if (m_camera != null)
		{
			m_newCharacterManager = new NewCharacterManager();
			m_newCharacterManager.Init(null, m_camera);
		}
		foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.name.Equals("Root"))
			{
				foreach (GameObject child in unitySceneRootObj.GetChildren())
				{
					if (child.name.Equals("Character"))
					{
						m_charGroup = child;
					}
				}
			}
			else if (unitySceneRootObj.name.ToLower().StartsWith("Enviornment"))
			{
				m_environment.Add(unitySceneRootObj);
			}
			BattleSceneOverlay componentInChildren = unitySceneRootObj.GetComponentInChildren<BattleSceneOverlay>(includeInactive: true);
			if ((bool)componentInChildren)
			{
				m_sceneOverlay = componentInChildren;
			}
		}
	}

	public void UpdateInfo(ConfigDataBossChallengeExLevelInfo _1)
	{
		if (m_sceneOverlay != null)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
		ClearSceneActor();
		if (m_charParent == null)
		{
			ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1.EntryId);
			m_charParent = UIUtility.FindChildGameObject(m_charGroup, configDataBossChallengeExEntryInfo.BgSignImageStr);
		}
		if (m_charParent == null)
		{
			Debug.LogError("in NewBossChallengeSceneController, get charParent error !!!");
			return;
		}
		if (_1.ShowMonsterId > 0)
		{
			NormalSceneActor item = AddActor(_1.ShowMonsterId, 0, 0, m_charParent.transform);
			m_sceneObjList.Add(item);
		}
		UpdateEnvironment(_1);
	}

	private void UpdateEnvironment(ConfigDataBossChallengeExLevelInfo _1)
	{
		if (string.IsNullOrEmpty(_1.Environment))
		{
			m_environment.ForEach((GameObject gameObject) =>
			{
				bool flag = gameObject.name.ToLower().Equals(_1.Environment);
				gameObject.SetActiveSafely(flag);
			});
		}
	}

	private NormalSceneActor AddActor(int _1, int _1, int _1, Transform _1)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, _1, _1, _1);
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.transform.localScale = Vector3.one;
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.AddActor(_1, normalSceneActor);
		}
		return normalSceneActor;
	}

	public void ClearSceneActor()
	{
		if (m_sceneObjList.Count > 0)
		{
			foreach (NormalSceneActor sceneObj in m_sceneObjList)
			{
				sceneObj.UnInitialize();
				SceneActorUtility.DespawnTransform(sceneObj.transform);
			}
		}
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.RemoveAll();
		}
		m_sceneObjList.Clear();
	}

	private void Update()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}
}

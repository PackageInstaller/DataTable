using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaLiBaiSceneController : UIControllerBase
{
	public enum ENCamera
	{
		ALL,
		Level,
		Stage
	}

	public GameObject m_levelTimelineParent;

	public GameObject m_stagelineParent;

	public GameObject m_navAgentGroup;

	public List<GameObject> m_navAgentNPCRoots = new List<GameObject>();

	public Dictionary<string, GameObject> m_levelNPCRoots = new Dictionary<string, GameObject>();

	public CinemachineBrain m_cameraBrain;

	private List<CustomFlexibleCamera> m_campCameras = new List<CustomFlexibleCamera>();

	private RewindTimelineController m_levelTimelineController;

	private RewindTimelineController m_stagelineController;

	public override void Clear()
	{
		base.Clear();
		m_levelTimelineController.ResetMuteAsset();
		m_stagelineController.ResetMuteAsset();
	}

	public void InitLayer(UnitySceneLayer p1)
	{
		if (null != m_levelTimelineParent)
		{
			return;
		}
		GameObject gameObject = p1.UnitySceneRootObjs.Find((GameObject gameObject4) => string.Equals(gameObject4.name, "MainCamera", StringComparison.OrdinalIgnoreCase));
		if (null != gameObject)
		{
			m_cameraBrain = gameObject.GetComponent<CinemachineBrain>();
		}
		m_levelTimelineParent = p1.UnitySceneRootObjs.Find((GameObject gameObject4) => string.Equals(gameObject4.name, "LiBai_Timeline01_Prefab", StringComparison.OrdinalIgnoreCase));
		m_stagelineParent = p1.UnitySceneRootObjs.Find((GameObject gameObject4) => string.Equals(gameObject4.name, "LiBai_Timeline02_Prefab", StringComparison.OrdinalIgnoreCase));
		m_navAgentGroup = p1.UnitySceneRootObjs.Find((GameObject gameObject4) => string.Equals(gameObject4.name, "NavAIGroup", StringComparison.OrdinalIgnoreCase));
		GameObject gameObject2 = p1.UnitySceneRootObjs.Find((GameObject gameObject4) => string.Equals(gameObject4.name, "CampConfig", StringComparison.OrdinalIgnoreCase));
		m_levelNPCRoots.Clear();
		if (null != gameObject2)
		{
			for (int num = 0; num < gameObject2.transform.childCount; num++)
			{
				GameObject gameObject3 = gameObject2.transform.GetChild(num).gameObject;
				m_levelNPCRoots.set_Item(gameObject3.name, gameObject3);
			}
		}
		Transform transform = p1.UnitySceneRootObjs.Find((GameObject gameObject4) => string.Equals(gameObject4.name, "NavAIGroup", StringComparison.OrdinalIgnoreCase))?.transform.Find("NPCRoot");
		m_navAgentNPCRoots.Clear();
		if (null != transform)
		{
			for (int num2 = 0; num2 < transform.childCount; num2++)
			{
				GameObject item = transform.GetChild(num2).gameObject;
				m_navAgentNPCRoots.Add(item);
			}
		}
		m_levelTimelineController = RewindTimelineController.CreateController(m_levelTimelineParent.transform);
		m_stagelineController = RewindTimelineController.CreateController(m_stagelineParent.transform);
		m_levelTimelineController.InitTimelineController("BackTimeGroup", "LogicGroup");
		m_stagelineController.InitTimelineController("", "LogicGroup");
		m_campCameras.Clear();
		for (int num3 = 0; num3 < m_stagelineParent.transform.childCount; num3++)
		{
			CampCameraSetting component = m_stagelineParent.transform.GetChild(num3).GetComponent<CampCameraSetting>();
			if (null != component)
			{
				CustomFlexibleCamera item2 = new CustomFlexibleCamera(component.gameObject, p2: false);
				m_campCameras.Add(item2);
			}
		}
		CinemachineVirtualCamera[] componentsInChildren = m_levelTimelineParent.transform.GetComponentsInChildren<CinemachineVirtualCamera>(includeInactive: true);
		if (componentsInChildren != null)
		{
			CinemachineVirtualCamera[] array = componentsInChildren;
			for (int num4 = 0; num4 < array.Length; num4++)
			{
				CustomFlexibleCamera item3 = new CustomFlexibleCamera(array[num4].gameObject, p2: true);
				m_campCameras.Add(item3);
			}
		}
	}

	public IEnumerator UpdateNPCS(List<string> p1, Dictionary<string, List<int>> p2)
	{
		if (p2 == null)
		{
			yield break;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			string key = p1.get_Item(i);
			GameObject gameObject = (m_levelNPCRoots.ContainsKey(key) ? m_levelNPCRoots.get_Item(key) : null);
			List<int> list = (p2.ContainsKey(key) ? p2.get_Item(key) : null);
			if (null == gameObject || list == null || list.Count < 1)
			{
				continue;
			}
			if (gameObject.transform.childCount > 0)
			{
				for (int num = gameObject.transform.childCount - 1; num >= 0; num--)
				{
					UnityEngine.Object.DestroyImmediate(gameObject.transform.GetChild(num));
				}
			}
			CreateCharPrefab(list.get_Item(0), gameObject.transform);
			yield return null;
		}
		yield return null;
		yield return null;
		string key2 = ((m_navAgentNPCRoots.Count > 0) ? m_navAgentNPCRoots.get_Item(0).transform.parent.name : "NPCRoot");
		List<int> navNPCIds = (p2.ContainsKey(key2) ? p2.get_Item(key2) : null);
		if (navNPCIds == null || navNPCIds.Count <= 0)
		{
			yield break;
		}
		for (int i = 0; i < navNPCIds.Count && i < m_navAgentNPCRoots.Count; i++)
		{
			int p3 = navNPCIds.get_Item(i);
			GameObject gameObject2 = m_navAgentNPCRoots.get_Item(i);
			gameObject2.SetActiveSafely(p2: true);
			if (gameObject2.transform.childCount == 0)
			{
				CreateCharPrefab(p3, gameObject2.transform);
			}
			UnRealSeaLiBaiNavgentAI component = gameObject2.GetComponent<UnRealSeaLiBaiNavgentAI>();
			if (null != component)
			{
				component.SetUpNavAgent();
			}
			yield return null;
		}
	}

	public void SetTimelineToScene(int p1, UnRealSeaLiBaiTMSceneState p2, ENCamera p3 = ENCamera.ALL)
	{
		m_stagelineController.gameObject.SetActive(p3 != ENCamera.Level);
		if (p3 != ENCamera.Stage)
		{
			string timelineClipNameByState = GetTimelineClipNameByState(m_levelTimelineController, p1, p2);
			m_levelTimelineController.SetTimelineToLogicClipIndex(p1, timelineClipNameByState);
		}
		if (p3 != ENCamera.Level)
		{
			string timelineClipNameByState2 = GetTimelineClipNameByState(m_stagelineController, p1, p2);
			m_stagelineController.SetTimelineToLogicClipIndex(p1, timelineClipNameByState2);
		}
	}

	public bool PlayTimelineBetweenScene(int p1, UnRealSeaLiBaiTMSceneState p2, int p3, UnRealSeaLiBaiTMSceneState p4, Action p5)
	{
		string timelineClipNameByState = GetTimelineClipNameByState(m_levelTimelineController, p1, p2);
		string timelineClipNameByState2 = GetTimelineClipNameByState(m_levelTimelineController, p3, p4);
		GetTimelineClipNameByState(m_stagelineController, p3, p4);
		m_stagelineController.gameObject.SetActive(value: false);
		bool flag = m_levelTimelineController.PlayTimelineBetweenClip(p1, timelineClipNameByState, p3, timelineClipNameByState2, () =>
		{
			m_navAgentGroup.SetActiveSafely(p2: true);
			p5?.Invoke();
		});
		m_navAgentGroup.SetActiveSafely(!flag);
		return flag;
	}

	private string GetTimelineClipNameByState(RewindTimelineController p1, int p2, UnRealSeaLiBaiTMSceneState p3)
	{
		string p4 = ((p3 == UnRealSeaLiBaiTMSceneState.Any || p3 == UnRealSeaLiBaiTMSceneState.Complete) ? "light" : "idle");
		TimelineClip logicClipByIndex = p1.GetLogicClipByIndex(p2, p4);
		if (logicClipByIndex != null)
		{
			return logicClipByIndex.displayName;
		}
		logicClipByIndex = p1.GetLogicClipByIndex(p2, "idle");
		if (logicClipByIndex == null)
		{
			return "error";
		}
		return logicClipByIndex.displayName;
	}

	private void Update()
	{
		foreach (CustomFlexibleCamera campCamera in m_campCameras)
		{
			if (null != m_cameraBrain && m_cameraBrain.ActiveVirtualCamera != null && m_cameraBrain.ActiveVirtualCamera.VirtualCameraGameObject == campCamera.VirtualCameraObj)
			{
				campCamera.Tick(Time.deltaTime);
				break;
			}
		}
	}

	private void ResetCamera()
	{
		foreach (CustomFlexibleCamera campCamera in m_campCameras)
		{
			campCamera.Reset();
		}
	}

	private void CreateCharPrefab(int p1, Transform p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		ConfigDataLiBaiCharRes configDataLiBaiCharRes = ConfigDataLoader.Instance.GetConfigDataLiBaiCharRes(p1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((configDataCharacterInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId));
		string text;
		if (configDataLiBaiCharRes != null)
		{
			text = configDataLiBaiCharRes.ModelResPath;
		}
		else
		{
			text = ((configDataCharacterShowInfo != null) ? configDataCharacterShowInfo.ResPath : string.Empty);
		}
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError($"NPC ID {p1} not found ResourcePath.");
			return;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(text);
		if (asset == null)
		{
			Debug.LogError($"Prefab not found at path{text}");
			return;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		gameObject.name = gameObject.name.Replace("(Clone)", "");
		gameObject.transform.SetParent(p2, worldPositionStays: false);
		gameObject.gameObject.SetActive(value: true);
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.gameObject.transform.localPosition = Vector3.zero;
	}
}

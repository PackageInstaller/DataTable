using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStorySceneController : MonoBehaviour
{
	private int m_settingId;

	private int m_selectMapPointId;

	private UnitySceneLayer m_sceneLayer;

	private List<CTriditionalStyleStorySceneLevelItemController> m_levelItemList = new List<CTriditionalStyleStorySceneLevelItemController>();

	private Camera m_camera;

	private GameObject m_mainCameraRoot;

	private GameObject m_challengeEntryHudRoot;

	private GameObject m_timeLineRoot;

	private Dictionary<int, GameObject> m_hoverFxDic = new Dictionary<int, GameObject>();

	private Dictionary<string, GameObject> m_sceneFxDic = new Dictionary<string, GameObject>();

	private Dictionary<int, GameObject> m_selectFxDic = new Dictionary<int, GameObject>();

	private Dictionary<int, GameObject> m_cameraObjDic = new Dictionary<int, GameObject>();

	public event Action EventOnBgClick;

	public void SetSceneLayer(UnitySceneLayer p1, int p2)
	{
		m_settingId = p2;
		m_sceneLayer = p1;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		Dictionary<string, List<int>> dictionary4 = new Dictionary<string, List<int>>();
		ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p2);
		foreach (ConfigDataUnrealSeaCTriditionalStyleMapPointInfo value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaCTriditionalStyleMapPointInfo().Values)
		{
			if (value.DummyName != string.Empty && !dictionary.ContainsKey(value.DummyName))
			{
				dictionary.Add(value.DummyName, value.ID);
			}
			if (value.SelectFxName != string.Empty && !dictionary2.ContainsKey(value.SelectFxName))
			{
				dictionary2.Add(value.SelectFxName, value.ID);
			}
			if (value.AttentionFxName != string.Empty && !dictionary3.ContainsKey(value.AttentionFxName))
			{
				dictionary3.Add(value.AttentionFxName, value.ID);
			}
			if (value.CameraPointName != string.Empty)
			{
				if (dictionary4.ContainsKey(value.CameraPointName))
				{
					dictionary4.get_Item(value.CameraPointName).Add(value.ID);
					continue;
				}
				dictionary4.set_Item(value.CameraPointName, new List<int>());
				dictionary4.get_Item(value.CameraPointName).Add(value.ID);
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ConfigDataUnrealSeaCTriditionalStyleMapFxInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaCTriditionalStyleMapFxInfo().Values)
		{
			if (value2.SettingId == p2 && !hashSet.Contains(value2.Name))
			{
				hashSet.Add(value2.Name);
			}
		}
		m_levelItemList.Clear();
		m_hoverFxDic.Clear();
		m_sceneFxDic.Clear();
		m_selectFxDic.Clear();
		m_cameraObjDic.Clear();
		foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.transform.name == "CampConfig")
			{
				foreach (GameObject child in unitySceneRootObj.GetChildren())
				{
					if (dictionary.ContainsKey(child.transform.name))
					{
						CTriditionalStyleStorySceneLevelItemController orAddComponent = child.GetOrAddComponent<CTriditionalStyleStorySceneLevelItemController>();
						orAddComponent.Init(dictionary.get_Item(child.transform.name));
						m_levelItemList.Add(orAddComponent);
					}
					if (child.transform.name == "ChallengeEntry")
					{
						m_challengeEntryHudRoot = child.transform.Find("HudRoot").gameObject;
					}
				}
			}
			if (unitySceneRootObj.GetComponent<Camera>() != null)
			{
				m_camera = unitySceneRootObj.GetComponent<Camera>();
			}
			if (unitySceneRootObj.transform.name == "CampMapCinemachineCamera")
			{
				m_mainCameraRoot = unitySceneRootObj;
			}
			if (unitySceneRootObj.transform.name == "TimelineRoot")
			{
				m_timeLineRoot = unitySceneRootObj;
				foreach (GameObject child2 in unitySceneRootObj.GetChildren())
				{
					if (dictionary4.ContainsKey(child2.transform.name))
					{
						foreach (int item in dictionary4.get_Item(child2.transform.name))
						{
							if (!m_cameraObjDic.ContainsKey(item))
							{
								m_cameraObjDic.Add(item, child2);
							}
						}
					}
					child2.SetActiveSafely(p2: false);
				}
			}
			if (!(unitySceneRootObj.transform.name == "FX"))
			{
				continue;
			}
			foreach (GameObject child3 in unitySceneRootObj.GetChildren())
			{
				if (dictionary2.ContainsKey(child3.transform.name) && !m_hoverFxDic.ContainsKey(dictionary2.get_Item(child3.transform.name)))
				{
					m_hoverFxDic.Add(dictionary2.get_Item(child3.transform.name), child3);
				}
				if (dictionary3.ContainsKey(child3.transform.name) && !m_selectFxDic.ContainsKey(dictionary3.get_Item(child3.transform.name)))
				{
					m_selectFxDic.Add(dictionary3.get_Item(child3.transform.name), child3);
				}
				if (hashSet.Contains(child3.transform.name) && !m_sceneFxDic.ContainsKey(child3.transform.name))
				{
					m_sceneFxDic.Add(child3.transform.name, child3);
				}
				child3.SetActiveSafely(p2: false);
			}
		}
	}

	private void Update()
	{
		if (!(m_camera != null))
		{
			return;
		}
		int layerMask = 1 << LayerMask.NameToLayer("3DUI");
		if (Input.GetMouseButtonDown(0))
		{
			if (EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			if (Physics.Raycast(m_camera.ScreenPointToRay(Input.mousePosition), out var hitInfo, float.MaxValue, layerMask))
			{
				if (!hitInfo.collider.CompareTag("Player"))
				{
					OnBgClick();
				}
			}
			else
			{
				OnBgClick();
			}
		}
		if (m_selectMapPointId != 0)
		{
			return;
		}
		if (Physics.Raycast(m_camera.ScreenPointToRay(Input.mousePosition), out var hitInfo2, float.MaxValue, layerMask))
		{
			if (hitInfo2.collider.CompareTag("Player"))
			{
				foreach (CTriditionalStyleStorySceneLevelItemController levelItem in m_levelItemList)
				{
					if (levelItem.Collider == hitInfo2.collider)
					{
						HandleHover(levelItem.MapPointId);
						break;
					}
				}
				return;
			}
			HandleHover(0);
		}
		else
		{
			HandleHover(0);
		}
	}

	private void HandleHover(int p1)
	{
		foreach (int key in m_hoverFxDic.Keys)
		{
			m_hoverFxDic.get_Item(key).SetActiveSafely(p1 == key);
		}
	}

	public void UpdateSceneFx()
	{
		Dictionary<GameObject, bool> dictionary = new Dictionary<GameObject, bool>();
		foreach (ConfigDataUnrealSeaCTriditionalStyleMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaCTriditionalStyleMapFxInfo().Values)
		{
			if (value.SettingId != m_settingId || value.Type != 0)
			{
				continue;
			}
			int p = 0;
			if (m_sceneFxDic.ContainsKey(value.Name))
			{
				GameObject key = m_sceneFxDic.get_Item(value.Name);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.set_Item(key, false);
				}
				dictionary.get_Item(key) |= GameStaticVar.gamePlayer._0024cQD(value.ShowCond, out p) && (value.HideCond == null || value.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024cQD(value.HideCond, out p));
			}
		}
		foreach (GameObject key2 in dictionary.Keys)
		{
			key2.SetActiveSafely(dictionary.get_Item(key2));
		}
	}

	public void SwitchScene(int p1)
	{
		StopAllCoroutines();
		int selectMapPointId = m_selectMapPointId;
		m_selectMapPointId = p1;
		ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement configDataUnrealSeaCTriditionalStyleLevelUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(p1);
		if (configDataUnrealSeaCTriditionalStyleLevelUIComplement != null)
		{
			ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleMapPointInfo(configDataUnrealSeaCTriditionalStyleLevelUIComplement.MapPointId);
		}
		if (p1 != 0)
		{
			HandleHover(0);
		}
		foreach (ConfigDataUnrealSeaCTriditionalStyleMapPointInfo value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaCTriditionalStyleMapPointInfo().Values)
		{
			if (m_selectFxDic.ContainsKey(value.ID))
			{
				m_selectFxDic.get_Item(value.ID).SetActiveSafely(value.ID == p1);
			}
		}
		if (selectMapPointId != 0 && m_selectMapPointId != 0)
		{
			if (m_cameraObjDic.get_Item(selectMapPointId) != m_cameraObjDic.get_Item(m_selectMapPointId))
			{
				float blendTime = GetBlendTime();
				SetCameraActive(0);
				StartCoroutine(SetCameraActiveAfterTime(blendTime, m_selectMapPointId));
			}
		}
		else
		{
			SetCameraActive(m_selectMapPointId);
		}
	}

	private float GetBlendTime()
	{
		CinemachineBrain component = m_camera.GetComponent<CinemachineBrain>();
		if (!(component != null))
		{
			return 1f;
		}
		if (!(component.m_CustomBlends != null) || component.m_CustomBlends.m_CustomBlends.Length == 0)
		{
			return component.m_DefaultBlend.m_Time;
		}
		return component.m_CustomBlends.m_CustomBlends[0].m_Blend.m_Time;
	}

	private IEnumerator SetCameraActiveAfterTime(float p1, int p2)
	{
		float time = 0f;
		while (p1 > time)
		{
			time += Time.deltaTime;
			yield return null;
		}
		SetCameraActive(p2);
	}

	private void SetCameraActive(int p1)
	{
		Dictionary<GameObject, bool> dictionary = new Dictionary<GameObject, bool>();
		foreach (KeyValuePair<int, GameObject> item in m_cameraObjDic)
		{
			if (!dictionary.ContainsKey(item.Value))
			{
				dictionary.set_Item(item.Value, false);
			}
			dictionary.get_Item(item.Value) |= item.Key == p1;
		}
		foreach (GameObject key in dictionary.Keys)
		{
			key.SetActiveSafely(dictionary.get_Item(key));
		}
		m_mainCameraRoot.SetActiveSafely(p1 == 0);
	}

	public Dictionary<int, GameObject> GetLevelRootDic()
	{
		Dictionary<int, GameObject> dictionary = new Dictionary<int, GameObject>();
		foreach (CTriditionalStyleStorySceneLevelItemController levelItem in m_levelItemList)
		{
			dictionary.Add(levelItem.MapPointId, levelItem.HudRoot);
		}
		return dictionary;
	}

	public GameObject GetCharacterRoot(int p1)
	{
		foreach (CTriditionalStyleStorySceneLevelItemController levelItem in m_levelItemList)
		{
			if (levelItem.MapPointId == p1)
			{
				return levelItem.CharacterRoot;
			}
		}
		return null;
	}

	public Dictionary<string, GameObject> GetEventRootDic()
	{
		Dictionary<string, GameObject> dictionary = new Dictionary<string, GameObject>();
		foreach (CTriditionalStyleStorySceneLevelItemController levelItem in m_levelItemList)
		{
			if (levelItem.EventRoot != null)
			{
				dictionary.Add(levelItem.gameObject.transform.name, levelItem.EventRoot);
			}
		}
		return dictionary;
	}

	public Camera GetCamera()
	{
		return m_camera;
	}

	public GameObject GetChallengeEntryHudRoot()
	{
		return m_challengeEntryHudRoot;
	}

	private void OnBgClick()
	{
		if (EventOnBgClick != null)
		{
			EventOnBgClick();
		}
	}
}

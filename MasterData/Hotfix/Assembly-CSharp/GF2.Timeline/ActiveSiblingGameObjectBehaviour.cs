using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace GF2.Timeline;

[Serializable]
public class ActiveSiblingGameObjectBehaviour : PlayableBehaviour
{
	public List<ActivePathData> ActivePathDataList;

	private Dictionary<GameObject, (bool, bool)> m_ActivePathStates;

	private string m_ScenePath;

	public GameObject DEBPINEDNJL(string IGCJFEMAFAG, string BKMKLPILHGN)
	{
		Scene sceneByName = SceneManager.GetSceneByName(IGCJFEMAFAG);
		if (!sceneByName.IsValid() || !sceneByName.isLoaded)
		{
			return null;
		}
		GameObject[] rootGameObjects = sceneByName.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			Transform transform = IGFEKBGEJDP(gameObject.transform, BKMKLPILHGN);
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		if (m_ActivePathStates == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, (bool, bool)> activePathState in m_ActivePathStates)
		{
			activePathState.Key.KJKHOEOBEPE(activePathState.Value.Item1);
		}
		m_ActivePathStates.Clear();
		m_ActivePathStates = null;
		m_ScenePath = null;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (m_ActivePathStates == null)
		{
			LoggerHelper.Error("激活Timeline同级节点 路径未找到");
			return;
		}
		foreach (KeyValuePair<GameObject, (bool, bool)> activePathState in m_ActivePathStates)
		{
			activePathState.Key.KJKHOEOBEPE(activePathState.Value.Item2);
		}
	}

	public override void OnGraphStart(Playable GJIMKFDJNAL)
	{
		string text = IPLBBEFEDIP.CJFACLOEAON();
		string[] array = KIIOOBLCJML.DAHFGBJIGNM.Split('/');
		string text2 = array[array.Length - 1].Replace(".unity", "");
		m_ScenePath = text2 + text;
		if (m_ActivePathStates != null)
		{
			return;
		}
		m_ActivePathStates = new Dictionary<GameObject, (bool, bool)>();
		foreach (ActivePathData activePathData in ActivePathDataList)
		{
			GameObject gameObject = DEBPINEDNJL(m_ScenePath, activePathData.Path);
			if (!gameObject)
			{
				LoggerHelper.Error("[美术Bug] 激活Timeline同级节点 路径未找到: " + activePathData.Path);
			}
			else if (!m_ActivePathStates.ContainsKey(gameObject))
			{
				m_ActivePathStates.set_Item(gameObject, (gameObject.activeSelf, activePathData.Active));
			}
		}
	}

	private Transform IGFEKBGEJDP(Transform IIHMKDNGOAA, string LJOKKHADJFE)
	{
		string[] array = LJOKKHADJFE.Split('/');
		Transform transform = IIHMKDNGOAA;
		if (array.Length == 0 || transform.name != array[0])
		{
			return null;
		}
		for (int i = 1; i < array.Length; i++)
		{
			string text = array[i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < transform.childCount; j++)
			{
				Transform child = transform.GetChild(j);
				if (child != null && child.name == text)
				{
					transform = child;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return null;
			}
		}
		return transform;
	}
}

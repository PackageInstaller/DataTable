using System.Collections.Generic;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene;

public class HLODRender
{
	private class HLODRenderObjectData
	{
		public int sceneId;

		public GameObject gameObject;

		public HLODInfo prefabInfo;
	}

	private class HLODInfo
	{
		public int layer;
	}

	private GameObject m_parent;

	private Dictionary<string, HLODRenderObjectData> m_hlodObjectDatas = new Dictionary<string, HLODRenderObjectData>();

	private Dictionary<string, List<GameObject>> m_hlodObjectsPool = new Dictionary<string, List<GameObject>>();

	private int m_currentLayer = -1;

	public void Initialize()
	{
		if (m_parent == null)
		{
			m_parent = new GameObject("[HLODs]");
			m_parent.transform.SetParent(UniversalRenderPipeline.rootNode);
			m_parent.transform.localPosition = Vector3.zero;
			m_parent.transform.rotation = Quaternion.identity;
			m_parent.transform.localScale = Vector3.one;
		}
		m_currentLayer = -1;
	}

	public void Clear()
	{
		foreach (KeyValuePair<string, HLODRenderObjectData> hlodObjectData in m_hlodObjectDatas)
		{
			if (hlodObjectData.Value.gameObject != null)
			{
				Object.Destroy(hlodObjectData.Value.gameObject);
			}
		}
		m_hlodObjectDatas.Clear();
		foreach (KeyValuePair<string, List<GameObject>> item in m_hlodObjectsPool)
		{
			foreach (GameObject item2 in item.Value)
			{
				Object.Destroy(item2);
			}
			item.Value.Clear();
		}
		m_hlodObjectsPool.Clear();
	}

	public void Register(string hlodName, GameObject prefab)
	{
		if (!m_hlodObjectDatas.ContainsKey(hlodName))
		{
			HLODRenderObjectData hLODRenderObjectData = new HLODRenderObjectData();
			HLODInfo hLODInfo = new HLODInfo();
			hLODInfo.layer = 0;
			hLODRenderObjectData.prefabInfo = hLODInfo;
			hLODRenderObjectData.gameObject = GetGameObject(hlodName, prefab);
			hLODRenderObjectData.gameObject.layer = ((m_currentLayer != -1) ? m_currentLayer : 0);
			m_hlodObjectDatas.Add(hlodName, hLODRenderObjectData);
			if (m_currentLayer != -1)
			{
				hLODRenderObjectData.gameObject.layer = m_currentLayer;
			}
			else
			{
				hLODRenderObjectData.gameObject.layer = hLODInfo.layer;
			}
			hLODRenderObjectData.gameObject.transform.localPosition = Vector3.zero;
		}
		else
		{
			Debug.LogError("PrefabRender Register failed offset: [" + hlodName + "]");
		}
	}

	public void UnRegister(string hlodName)
	{
		if (m_hlodObjectDatas.TryGetValue(hlodName, out var value))
		{
			FreeGameObject(hlodName, value.gameObject);
			m_hlodObjectDatas.Remove(hlodName);
		}
		else
		{
			Debug.LogError("PrefabRender Unregister failed offset:" + hlodName);
		}
	}

	private GameObject GetGameObject(string hlodName, GameObject sourcePrefab)
	{
		if (m_hlodObjectsPool.TryGetValue(hlodName, out var value) && value.Count > 0)
		{
			GameObject gameObject = value.get_Item(value.Count - 1);
			gameObject.SetActive(value: true);
			value.RemoveAt(value.Count - 1);
			return gameObject;
		}
		GameObject gameObject2 = Object.Instantiate(sourcePrefab);
		gameObject2.transform.SetParent(m_parent.transform);
		return gameObject2;
	}

	private void FreeGameObject(string hlodName, GameObject gameObject)
	{
		if (!m_hlodObjectsPool.TryGetValue(hlodName, out var value))
		{
			value = new List<GameObject>();
			m_hlodObjectsPool.Add(hlodName, value);
		}
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
			value.Add(gameObject);
		}
	}

	public void SetLayer(int _targetLayer)
	{
		m_currentLayer = _targetLayer;
		foreach (HLODRenderObjectData value in m_hlodObjectDatas.Values)
		{
			if (value != null && (bool)value.gameObject)
			{
				value.gameObject.SetLayerWithChildren(_targetLayer);
			}
		}
	}

	public void ResetLayer()
	{
		m_currentLayer = -1;
		foreach (HLODRenderObjectData value in m_hlodObjectDatas.Values)
		{
			value.gameObject.SetLayerWithChildren(value.prefabInfo.layer);
		}
	}
}

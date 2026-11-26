using System;
using System.Collections.Generic;
using Lens.Framework.Tools.Stats;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightRender
{
	public class LightData
	{
		public int lightID;

		public Light light;

		public GameObject prefab;

		public int groupId;

		public int layer;

		public void Clear()
		{
			if ((bool)prefab)
			{
				prefab.SetActive(value: false);
			}
			else if ((bool)light)
			{
				light.enabled = false;
			}
		}
	}

	private GameObject m_parent;

	private Dictionary<int, LightData> m_dics = new Dictionary<int, LightData>(100);

	private Dictionary<int, Dictionary<int, LightData>> m_groups = new Dictionary<int, Dictionary<int, LightData>>(20);

	private List<LightData> m_lightDataPool = new List<LightData>();

	private Dictionary<int, LightData> m_lightPrefabPool = new Dictionary<int, LightData>();

	public static Action<float, Light> UpdateLight;

	private int m_currentLayer = -1;

	private int m_characterLayer = LayerMask.GetMask("Character");

	private event Action<int, Dictionary<int, LightData>> m_updateHandler;

	public void Initialize(int count)
	{
		if (m_parent == null)
		{
			m_parent = new GameObject("[Lights]");
			m_parent.transform.SetParent(UniversalRenderPipeline.rootNode);
			m_parent.transform.localPosition = Vector3.zero;
			m_parent.transform.rotation = Quaternion.identity;
			m_parent.transform.localScale = Vector3.one;
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject = new GameObject(i.ToString());
				LightData lightData = new LightData
				{
					light = gameObject.AddComponent<Light>()
				};
				gameObject.transform.SetParent(m_parent.transform);
				lightData.light.enabled = false;
				m_lightDataPool.Add(lightData);
			}
		}
		m_currentLayer = -1;
	}

	public bool UpdateCurrentLights()
	{
		if (m_updateHandler != null)
		{
			foreach (KeyValuePair<int, Dictionary<int, LightData>> group in m_groups)
			{
				m_updateHandler(group.Key, group.Value);
			}
			return true;
		}
		return false;
	}

	public Dictionary<int, Dictionary<int, LightData>> RegisterUpateHandler(Action<int, Dictionary<int, LightData>> callback)
	{
		m_updateHandler += callback;
		UpdateCurrentLights();
		return m_groups;
	}

	public void UnRegisterUpdateHandler(Action<int, Dictionary<int, LightData>> callback)
	{
		m_updateHandler -= callback;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, LightData> dic in m_dics)
		{
			FreeGroupToPool(dic.Key, dic.Value);
		}
		foreach (KeyValuePair<int, Dictionary<int, LightData>> group in m_groups)
		{
			m_updateHandler?.Invoke(group.Key, null);
		}
		m_groups.Clear();
		m_dics.Clear();
		m_lightPrefabPool.Clear();
	}

	public void SetLayer(int targetLayer)
	{
		m_currentLayer = targetLayer;
		foreach (KeyValuePair<int, LightData> dic in m_dics)
		{
			dic.Value.light.gameObject.layer = targetLayer;
		}
	}

	public void ResetLayer()
	{
		m_currentLayer = -1;
		foreach (KeyValuePair<int, LightData> dic in m_dics)
		{
			dic.Value.light.gameObject.layer = dic.Value.layer;
		}
	}

	public void InitLight(LightData lightData, LightInfo lightInfo)
	{
		if (lightData.prefab != null)
		{
			lightData.prefab.SetActive(value: true);
			lightData.prefab.transform.localPosition = lightInfo.position.ToVector3();
			lightData.prefab.transform.eulerAngles = lightInfo.eulerAngles.ToVector3();
			lightData.prefab.transform.localScale = lightInfo.lossyScale.ToVector3();
			if (m_currentLayer != -1)
			{
				lightData.prefab.layer = m_currentLayer;
			}
			else
			{
				lightData.prefab.layer = lightInfo.layer;
			}
			return;
		}
		lightData.light.enabled = true;
		lightData.light.transform.localPosition = lightInfo.position.ToVector3();
		lightData.light.transform.eulerAngles = lightInfo.eulerAngles.ToVector3();
		lightData.light.transform.localScale = lightInfo.lossyScale.ToVector3();
		lightData.light.type = lightInfo.type;
		lightData.light.range = lightInfo.range;
		lightData.light.color = lightInfo.color;
		lightData.light.intensity = lightInfo.intensity;
		lightData.light.shadows = lightInfo.shadows;
		lightData.light.spotAngle = lightInfo.spotAngle;
		lightData.light.innerSpotAngle = lightInfo.innerSpotAngle;
		if (lightInfo.cullingMask != 0)
		{
			lightData.light.cullingMask = lightInfo.cullingMask;
		}
		else
		{
			lightData.light.cullingMask &= ~m_characterLayer;
		}
		lightData.light.shadowStrength = lightInfo.shadowStrength;
		lightData.light.shadowResolution = lightInfo.shadowResolution;
		if (m_currentLayer != -1)
		{
			lightData.light.gameObject.layer = m_currentLayer;
		}
		else
		{
			lightData.light.gameObject.layer = lightInfo.layer;
		}
	}

	public void Register(int lid, LightInfo lof, GameObject prefab)
	{
		if (m_dics.TryGetValue(lid, out var value))
		{
			value.lightID = lid;
			value.groupId = lof.lightGroupId;
			value.layer = lof.layer;
			InitLight(value, lof);
		}
		else
		{
			value = GetLightData(lid, lof, prefab);
			value.lightID = lid;
			value.groupId = lof.lightGroupId;
			value.layer = lof.layer;
			InitLight(value, lof);
			m_dics.Add(lid, value);
			if (m_groups.TryGetValue(lof.lightGroupId, out var value2))
			{
				value2.Add(lid, value);
			}
			else
			{
				value2 = new Dictionary<int, LightData>(20);
				value2.Add(lid, value);
				m_groups.Add(lof.lightGroupId, value2);
				m_updateHandler?.Invoke(lof.lightGroupId, value2);
			}
		}
		if (value.light.intensity > 0f)
		{
			StatsManager.LightCount++;
		}
	}

	public void UnRegister(int lid)
	{
		if (m_dics.TryGetValue(lid, out var value))
		{
			m_groups.get_Item(value.groupId).Remove(lid);
			if (value.light.intensity > 0f)
			{
				StatsManager.LightCount--;
			}
			value.Clear();
			FreeGroupToPool(lid, value);
			m_dics.Remove(lid);
		}
	}

	public void Validate(HashSet<int> _objs, List<string> logs)
	{
		foreach (KeyValuePair<int, LightData> dic in m_dics)
		{
			if (!_objs.Contains(dic.Key))
			{
				string text = $"有没卸载的灯光:{dic.Key}";
				logs.Add(text);
				Debug.LogError(text);
			}
		}
		foreach (int _obj in _objs)
		{
			if (!m_dics.ContainsKey(_obj))
			{
				string text2 = $"有没加载的灯光:{_obj}";
				logs.Add(text2);
				Debug.LogError(text2);
			}
		}
	}

	private LightData GetLightData(int lid, LightInfo lof, GameObject prefab)
	{
		if (lof.prefabName != null && lof.prefabName != "")
		{
			if (m_lightPrefabPool.Count > 0 && m_lightPrefabPool.ContainsKey(lid))
			{
				LightData result = m_lightPrefabPool.get_Item(lid);
				m_lightPrefabPool.Remove(lid);
				return result;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
			gameObject.transform.SetParent(m_parent.transform);
			LightData result2 = new LightData
			{
				prefab = gameObject,
				light = gameObject.GetComponentInChildren<Light>()
			};
			gameObject.SetActive(value: false);
			return result2;
		}
		if (m_lightDataPool.Count > 0)
		{
			LightData result3 = m_lightDataPool.get_Item(m_lightDataPool.Count - 1);
			m_lightDataPool.RemoveAt(m_lightDataPool.Count - 1);
			return result3;
		}
		GameObject gameObject2 = new GameObject();
		gameObject2.transform.SetParent(m_parent.transform);
		LightData lightData = new LightData();
		lightData.light = gameObject2.AddComponent<Light>();
		lightData.light.enabled = false;
		return lightData;
	}

	private void FreeGroupToPool(int lid, LightData group)
	{
		group.Clear();
		if (group.prefab == null)
		{
			m_lightDataPool.Add(group);
		}
		else
		{
			m_lightPrefabPool.Add(lid, group);
		}
	}
}

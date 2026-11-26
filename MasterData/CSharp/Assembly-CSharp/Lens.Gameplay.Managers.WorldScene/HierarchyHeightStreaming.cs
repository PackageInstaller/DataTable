using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene;

public class HierarchyHeightStreaming
{
	public const string PREFAB_NAME_PREFIX = "hl_{0}";

	private string _sceneName;

	private string _platformName;

	private WrapData<ScriptableObject> _hierarchyHeightParamWrap;

	private HierarchyHeightMapParam _hierarchyHeightParam;

	private GameObject m_HeightLimitGo;

	private GameObject m_Root;

	private Dictionary<int, WrapData<ScriptableObject>> _hierarchyHeightWraps_loading = new Dictionary<int, WrapData<ScriptableObject>>();

	private Dictionary<int, WrapData<ScriptableObject>> _hierarchyHeightWraps_loaded = new Dictionary<int, WrapData<ScriptableObject>>();

	private Dictionary<int, HierarchyHeightMap> _hierarchyHeightMaps = new Dictionary<int, HierarchyHeightMap>();

	private HierarchyHeightMap _currentHHM;

	public static bool openLog;

	public static bool show5x5;

	private Ray m_Ray;

	private RaycastHit m_raycastHit;

	private int m_WaterLayer;

	private int m_GroundLayer;

	private int m_HeightLimitLayerMask;

	private bool paramLoaded;

	private Vector3[] quadHeights = new Vector3[25];

	private float frameInterval;

	public void Initialize(string sceneName, string platformName)
	{
		_sceneName = sceneName;
		_platformName = platformName;
		string text = "Scene/Common/ast_hierarchyHeightParams.asset";
		if (AzurAssets.CheckLocationValid(text))
		{
			_hierarchyHeightParamWrap = WorldSource.GetScriptObject(text, EPriority.Configs);
			_hierarchyHeightParamWrap.AddRef();
		}
		if (null != m_HeightLimitGo)
		{
			Object.Destroy(m_HeightLimitGo);
			m_HeightLimitGo = null;
		}
		if (m_Root == null)
		{
			m_Root = new GameObject("[HeightLimit]");
			m_Root.transform.SetParent(UniversalRenderPipeline.rootNode);
		}
		string text2 = "Scene/HeightLimit/" + "hl_{0}".SafeFormat(sceneName) + ".prefab";
		if (AzurAssets.CheckLocationValid(text2))
		{
			m_HeightLimitGo = PrefabManager.Instance.Instantiate(text2, EAssetOperationModule.World);
			if (null != m_HeightLimitGo)
			{
				m_HeightLimitGo.transform.SetParent(m_Root.transform);
				m_HeightLimitGo.SetLayerWithChildren(17);
				m_HeightLimitGo.SetActive(value: true);
			}
		}
		SetDefaultLayer();
	}

	public void SetDefaultLayer()
	{
		m_WaterLayer = 16;
		m_GroundLayer = 4609;
		m_HeightLimitLayerMask = 131072;
	}

	public bool HaveHeightInfoFile()
	{
		if (!Macro.OPEN_OLD_HEIGHT_MAP_MODE)
		{
			return true;
		}
		if (_hierarchyHeightParam == null)
		{
			return false;
		}
		return _hierarchyHeightParam.mapNames.Contains(_sceneName);
	}

	public void Update(Vector3 tracePosition)
	{
		if (!Macro.OPEN_OLD_HEIGHT_MAP_MODE || _hierarchyHeightParamWrap == null || _hierarchyHeightParamWrap.IsNull())
		{
			return;
		}
		if (_hierarchyHeightParam == null)
		{
			_hierarchyHeightParam = _hierarchyHeightParamWrap.GetValue<HierarchyHeightMapParam>();
		}
		if (_hierarchyHeightParam == null)
		{
			return;
		}
		foreach (KeyValuePair<int, HierarchyHeightMap> hierarchyHeightMap in _hierarchyHeightMaps)
		{
			hierarchyHeightMap.Value.active = false;
		}
		(int, int[]) tuple = _hierarchyHeightParam.TryGetAreaId(_sceneName, tracePosition);
		int[] item = tuple.Item2;
		for (int i = 0; i < item.Length; i++)
		{
			int num = item[i];
			if (num == -1)
			{
				break;
			}
			if (_hierarchyHeightWraps_loading.ContainsKey(num) || _hierarchyHeightWraps_loaded.ContainsKey(num))
			{
				if (_hierarchyHeightMaps.TryGetValue(num, out var value))
				{
					value.active = true;
				}
				continue;
			}
			WrapData<ScriptableObject> scriptObject = WorldSource.GetScriptObject("Scene/Common/" + _sceneName + "/ast_" + num + ".asset", EPriority.BeforeLoaded);
			scriptObject.AddRef();
			_hierarchyHeightWraps_loading.Add(num, scriptObject);
		}
		foreach (KeyValuePair<int, WrapData<ScriptableObject>> item2 in _hierarchyHeightWraps_loading)
		{
			if (!item2.Value.IsNull())
			{
				_hierarchyHeightWraps_loaded.Add(item2.Key, item2.Value);
				HierarchyHeightMap value2 = item2.Value.GetValue<HierarchyHeightMap>();
				value2.active = true;
				_hierarchyHeightMaps.Add(item2.Key, value2);
			}
		}
		foreach (KeyValuePair<int, WrapData<ScriptableObject>> item3 in _hierarchyHeightWraps_loaded)
		{
			_hierarchyHeightWraps_loading.Remove(item3.Key);
		}
		for (int j = 0; j < _hierarchyHeightMaps.Count; j++)
		{
			KeyValuePair<int, HierarchyHeightMap> keyValuePair = _hierarchyHeightMaps.ElementAt(j);
			if (!keyValuePair.Value.active)
			{
				_hierarchyHeightWraps_loaded.get_Item(keyValuePair.Key).RemoveRef();
				_hierarchyHeightWraps_loaded.Remove(keyValuePair.Key);
				_hierarchyHeightMaps.set_Item(keyValuePair.Key, (HierarchyHeightMap)null);
				_hierarchyHeightMaps.Remove(keyValuePair.Key);
				j--;
			}
		}
		if (!_hierarchyHeightMaps.TryGetValue(tuple.Item1, out _currentHHM))
		{
			return;
		}
		if (show5x5)
		{
			_currentHHM.GetPositionNearQuadCellHeight(tracePosition, ref quadHeights);
		}
		frameInterval++;
		if (frameInterval >= 5f && openLog)
		{
			_currentHHM.GetPositionCellHeight(tracePosition, out var _, out var _);
			string text = "Load HierarchyHeightMap ID: ";
			item = tuple.Item2;
			foreach (int num2 in item)
			{
				text = text + "  " + num2;
			}
			frameInterval = 0f;
		}
	}

	public static bool RayIntersectsRectangle(Vector3 rayOrigin, Vector3 rayDirection, Vector3 rectangleCenter, float rectangleLength, float rectangleWidth, Vector3 rectangleNormal, out Vector3 intersectionPoint)
	{
		intersectionPoint = Vector3.zero;
		Vector3 normalized = new Vector3(rectangleNormal.x, 0f, rectangleNormal.z).normalized;
		float num = Vector3.Dot(normalized, rayDirection);
		if (Mathf.Abs(num) < 0.0001f)
		{
			return false;
		}
		float num2 = Vector3.Dot(normalized, rectangleCenter - rayOrigin) / num;
		if (num2 < 0f)
		{
			return false;
		}
		intersectionPoint = rayOrigin + num2 * rayDirection;
		Vector3 lhs = intersectionPoint - rectangleCenter;
		Vector3 vector = new Vector3(rectangleLength * 0.5f, 0f, 0f);
		Vector3 vector2 = new Vector3(0f, 0f, rectangleWidth * 0.5f);
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.forward, normalized);
		vector = quaternion * vector;
		vector2 = quaternion * vector2;
		float f = Vector3.Dot(lhs, vector) / Vector3.Dot(vector, vector);
		float f2 = Vector3.Dot(lhs, vector2) / Vector3.Dot(vector2, vector2);
		if (Mathf.Abs(f) <= 1f && Mathf.Abs(f2) <= 1f)
		{
			return true;
		}
		return false;
	}

	public Vector3[] GetQuadHeights()
	{
		return quadHeights;
	}

	private bool GetRayByPos(Vector3 relativePosition, int layerMask, Vector3 direct, out RaycastHit hit, int maxDistance = 1000, float y_offset = 0.5f, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		relativePosition.y += y_offset;
		m_Ray.origin = relativePosition;
		m_Ray.direction = direct;
		if (Physics.Raycast(m_Ray, out hit, maxDistance, layerMask, triggerInteraction))
		{
			return true;
		}
		hit = default;
		return false;
	}

	public void GetPositionCellHeight(Vector3 position, out float height, out float waterDepth, out Vector3 normal, float wyOffset = 1f)
	{
		height = float.MinValue;
		waterDepth = float.MinValue;
		normal = Vector3.up;
		if (GetRayByPos(position, m_GroundLayer, Vector3.down, out m_raycastHit, 1000, 0f))
		{
			height = m_raycastHit.point.y;
		}
		if (GetRayByPos(position, m_WaterLayer, Vector3.down, out m_raycastHit, 1000, wyOffset, QueryTriggerInteraction.UseGlobal))
		{
			waterDepth = m_raycastHit.point.y - height;
			normal = m_raycastHit.normal;
		}
	}

	public float GetAltitudeLimit(Vector3 position)
	{
		float num = float.MinValue;
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (null != data)
		{
			num = data.defaultHeightLimit;
			int num2 = TDGameTable.QueryInt(ConstType.ALL_MAP_DEFAULT_HEIGHT_LIMIT, 3000);
			if (num == 0f)
			{
				num = num2;
			}
		}
		bool flag = false;
		if (null != m_HeightLimitGo)
		{
			Vector3 relativePosition = position;
			relativePosition.y = 700f;
			if (GetRayByPos(relativePosition, m_HeightLimitLayerMask, Vector3.down, out var hit, 1000, 0f))
			{
				num = hit.point.y;
				flag = true;
			}
		}
		if (!flag)
		{
			float height = float.MinValue;
			float waterDepth = float.MinValue;
			GetPositionCellHeight(position, out height, out waterDepth, out var _);
			float num3 = height;
			if (waterDepth > 0f && waterDepth < 1.5f)
			{
				num3 += waterDepth;
			}
			int num4 = TDGameTable.QueryInt(ConstType.ALL_MAP_DEFAULT_HEIGHT_LIMIT_TERRAIN_OFFSET, 100);
			num = Mathf.Min(num, num3 + (float)num4);
		}
		return num;
	}

	public float GetPositionHeightIgnoreWaterDepth(Vector3 position)
	{
		if (Macro.OPEN_OLD_HEIGHT_MAP_MODE)
		{
			if (_hierarchyHeightParam == null)
			{
				return float.MinValue;
			}
			int key = _hierarchyHeightParam.TryGetPositionAreaId(_sceneName, position);
			if (_hierarchyHeightMaps.TryGetValue(key, out var value))
			{
				return value.GetPositionCellHeightIgnoreWater(position);
			}
			return float.MinValue;
		}
		float result = float.MinValue;
		if (GetRayByPos(position, m_GroundLayer, Vector3.down, out m_raycastHit))
		{
			result = m_raycastHit.point.y;
		}
		return result;
	}

	public void Clear()
	{
		if (_hierarchyHeightWraps_loaded != null)
		{
			foreach (KeyValuePair<int, WrapData<ScriptableObject>> item in _hierarchyHeightWraps_loaded)
			{
				item.Value.RemoveRef();
			}
			_hierarchyHeightWraps_loaded.Clear();
		}
		if (_hierarchyHeightWraps_loading != null)
		{
			foreach (KeyValuePair<int, WrapData<ScriptableObject>> item2 in _hierarchyHeightWraps_loading)
			{
				item2.Value.RemoveRef();
			}
			_hierarchyHeightWraps_loading.Clear();
		}
		_hierarchyHeightMaps.Clear();
		if (_hierarchyHeightParamWrap != null)
		{
			_hierarchyHeightParamWrap.RemoveRef();
			_hierarchyHeightParamWrap = null;
		}
		_hierarchyHeightParam = null;
		_currentHHM = null;
		paramLoaded = false;
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Gameplay.World.Tools;
using UnityEngine;
using UnityEngine.Splines;

namespace Gameplay.Tools.RailEditor;

[ExecuteAlways]
[AddComponentMenu("Rail Editor/RailEditorLineGroup")]
public class RailEditorLineGroup : MonoBehaviour, ISerializationCallbackReceiver
{
	private List<RailEditorLine> m_Rails = new List<RailEditorLine>();

	private string configPath = string.Empty;

	private string editorConfigPath = string.Empty;

	private RailConfig runtimeConfigAsset;

	private RailEditorConfig runtimeEditorConfigAsset;

	[NonSerialized]
	private RailConfig m_LoadedConfigAsset;

	[NonSerialized]
	private RailEditorConfig m_LoadedEditorConfigAsset;

	private int m_ID;

	private bool m_IsRelatedTRS;

	private string m_Description = string.Empty;

	private string m_EffectPath = string.Empty;

	[SerializeField]
	private GameObject previewObject;

	public bool IsPreviewing { get; set; }

	public bool IsRelatedTRS
	{
		get
		{
			return m_IsRelatedTRS;
		}
		set
		{
			m_IsRelatedTRS = value;
		}
	}

	public string groupConfigPath
	{
		get
		{
			return configPath;
		}
		set
		{
			configPath = value;
		}
	}

	[HideInInspector]
	public string EffectPath
	{
		get
		{
			return m_EffectPath;
		}
		set
		{
			m_EffectPath = value;
		}
	}

	public int ID
	{
		get
		{
			return m_ID;
		}
		set
		{
			m_ID = value;
		}
	}

	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			m_Description = value;
		}
	}

	public string groupEditorConfigPath
	{
		get
		{
			return editorConfigPath;
		}
		set
		{
			editorConfigPath = value;
		}
	}

	public KnotLinkCollection KnotLinkCollection { get; }

	private string buttonLabel
	{
		get
		{
			if (!IsPreviewing)
			{
				return "使用玩家预览";
			}
			return "预览中";
		}
	}

	private string goButtonLabel
	{
		get
		{
			if (!IsPreviewing)
			{
				return "使用单独物体预览";
			}
			return "预览中";
		}
	}

	public List<RailEditorLine> GetRails()
	{
		return m_Rails;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	private void Awake()
	{
	}

	public void ParseData(RailGroup config)
	{
		if (config.isRelatedTRS)
		{
			transform.SetLocalPositionAndRotation(config.position, config.rotation);
		}
		else
		{
			transform.SetPositionAndRotation(config.position, config.rotation);
		}
		transform.localScale = config.scale;
		m_ID = config.ID;
		m_IsRelatedTRS = config.isRelatedTRS;
		m_Description = config.description;
		m_EffectPath = config.effectPath;
		m_Rails.Clear();
		GenerateRails(config.rails);
	}

	public void GenerateRails(List<Rail> rails)
	{
		transform.ClearChildren();
		foreach (Rail rail in rails)
		{
			RailEditorLine railEditorLine = transform.CreateChild(rail.ID.ToString()).AddComponent(typeof(RailEditorLine)) as RailEditorLine;
			railEditorLine.ParseData(rail);
			m_Rails.Add(railEditorLine);
		}
	}

	private void ApplyEditorData(RailGroupEditorData editorData)
	{
		if (editorData == null || editorData.rails == null)
		{
			return;
		}
		for (int i = 0; i < editorData.rails.Count; i++)
		{
			RailEditorData railEditorData = editorData.rails.get_Item(i);
			Transform transform = base.transform.Find(railEditorData.ID.ToString());
			if (!(transform == null))
			{
				RailEditorLine component = transform.GetComponent<RailEditorLine>();
				if (!(component == null))
				{
					component.ApplyEditorData(railEditorData);
				}
			}
		}
	}

	private void OnDisable()
	{
	}

	private void OnEnable()
	{
	}

	private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modificationType)
	{
	}

	private void AddControlPoint(int splineIndex, int knotIndex)
	{
	}

	private void RemoveControlPoint(int splineIndex, int knotIndex)
	{
	}

	private void OnSplineModified(Spline spline)
	{
		ShouldSkipSplineCallbacks();
	}

	private void OnContainerSplineSetModified(SplineContainer container, int spline)
	{
		if (!ShouldSkipSplineCallbacks())
		{
			Debug.LogError($"OnContainerSplineSetModified,SplineContainer {container}, spline {spline}");
		}
	}

	private static bool ShouldSkipSplineCallbacks()
	{
		return false;
	}

	public void Save()
	{
		SaveToRuntimeConfigAsset();
	}

	private bool DataValidationCheck(RailGroup generatedData)
	{
		if (generatedData.rails.Count == 0)
		{
			MJLog.LogError("轨道组数据中至少包含一条轨道", ELogModule.Asset);
			return false;
		}
		bool result = true;
		for (int i = 0; i < generatedData.rails.Count; i++)
		{
			Rail rail = generatedData.rails.get_Item(i);
			if (rail.controlPoints.Count < 2)
			{
				MJLog.LogError("ID为{0}，index为{1}的轨道控制点数量小于2，无效数据", rail.ID, i, ELogModule.Asset);
				result = false;
				continue;
			}
			HashSet<int> hashSet = new HashSet<int>();
			HashSet<Vector3Int> hashSet2 = new HashSet<Vector3Int>();
			for (int j = 0; j < rail.controlPoints.Count; j++)
			{
				ControlPoint controlPoint = rail.controlPoints.get_Item(j);
				if (!hashSet.Add(controlPoint.ID))
				{
					MJLog.LogError("ID为{0}，index为{1}的轨道存在重复控制点ID：{2}", rail.ID, i, controlPoint.ID, ELogModule.Asset);
					result = false;
				}
				Vector3 relatedPosition = controlPoint.relatedPosition;
				Vector3Int item = new Vector3Int(Mathf.RoundToInt(relatedPosition.x / 0.0001f), Mathf.RoundToInt(relatedPosition.y / 0.0001f), Mathf.RoundToInt(relatedPosition.z / 0.0001f));
				if (!hashSet2.Add(item))
				{
					MJLog.LogError("ID为{0}，index为{1}的轨道存在重复控制点位置(≈{2})：{3}，controlPointIndex={4}，controlPointID={5}", rail.ID, i, 0.0001f, relatedPosition, j, controlPoint.ID, ELogModule.Asset);
					result = false;
				}
			}
		}
		return result;
	}

	private RailGroup BuildRailGroupFromScene()
	{
		RailGroup railGroup = new RailGroup
		{
			ID = m_ID,
			position = base.transform.localPosition,
			rotation = base.transform.localRotation,
			scale = base.transform.localScale,
			isRelatedTRS = m_IsRelatedTRS,
			description = m_Description,
			effectPath = m_EffectPath,
			rails = new List<Rail>()
		};
		int num = 0;
		foreach (Transform item in base.transform)
		{
			RailEditorLine component = item.GetComponent<RailEditorLine>();
			if (component == null)
			{
				continue;
			}
			Rail rail = new Rail
			{
				ID = component.id,
				relatedPosition = item.localPosition,
				relatedRotation = item.localRotation,
				relatedScale = item.localScale,
				speed = component.speed,
				mainRailId = component.mainRailId,
				radius = component.radius,
				description = component.description,
				effectPath = component.effectPath,
				mark = component.mark,
				isClosed = component.isClosed,
				controlPoints = new List<ControlPoint>()
			};
			RailSplineContainer component2 = item.GetComponent<RailSplineContainer>();
			Spline spline = ((component2 != null) ? component2.Spline : null);
			if (spline != null && spline.Count > 0)
			{
				for (int i = 0; i < spline.Count; i++)
				{
					BezierKnot bezierKnot = spline.get_Item(i);
					RailEditorControlPoints railEditorControlPoints = item.Find(i.ToString())?.GetComponent<RailEditorControlPoints>();
					if (railEditorControlPoints == null)
					{
						MJLog.LogError("ID为{0}，index为{1}的轨道控制点配置缺失，controlPointIndex={2}", rail.ID, i, i, ELogModule.Asset);
						break;
					}
					rail.controlPoints.Add(new ControlPoint
					{
						ID = i,
						relatedPosition = bezierKnot.Position,
						relatedRotation = bezierKnot.Rotation,
						relatedScale = Vector3.one,
						tangentIn = bezierKnot.TangentIn,
						tangentOut = bezierKnot.TangentOut,
						speed = railEditorControlPoints.speed,
						radius = railEditorControlPoints.radius,
						mainControlPointId = railEditorControlPoints.mainControlPointId,
						bindData = BuildBindData((item.Find(i.ToString()) != null) ? item.Find(i.ToString()).GetComponent<RailEditorControlPoints>() : null)
					});
				}
			}
			railGroup.rails.Add(rail);
			num++;
		}
		return railGroup;
	}

	private RailGroupEditorData BuildRailGroupEditorDataFromScene()
	{
		RailGroupEditorData railGroupEditorData = new RailGroupEditorData
		{
			ID = m_ID,
			rails = new List<RailEditorData>()
		};
		foreach (Transform item in base.transform)
		{
			RailEditorLine component = item.GetComponent<RailEditorLine>();
			if (component == null)
			{
				continue;
			}
			RailEditorData railEditorData = new RailEditorData
			{
				ID = component.id,
				description = component.description,
				effectPath = component.effectPath,
				mark = component.mark,
				showAssistLine = component.showAssistLine,
				showGenerateObjects = component.showGenerateObjects,
				objectConfigs = component.GetObjectConfigs(),
				playableDisplayConfigs = component.GetRailPlayableDisplayConfigs(),
				controlPoints = new List<ControlPointEditorData>()
			};
			RailSplineContainer component2 = item.GetComponent<RailSplineContainer>();
			Spline spline = ((component2 != null) ? component2.Spline : null);
			if (spline != null && spline.Count > 0)
			{
				for (int i = 0; i < spline.Count; i++)
				{
					if (!(item.Find(i.ToString()) == null))
					{
						railEditorData.controlPoints.Add(new ControlPointEditorData
						{
							ID = i,
							bindData = new List<RailBindEditorData>()
						});
					}
				}
			}
			railGroupEditorData.rails.Add(railEditorData);
		}
		return railGroupEditorData;
	}

	private static List<RailBindData> BuildBindData(RailEditorControlPoints cpComp)
	{
		List<RailBindData> list = new List<RailBindData>();
		if (cpComp == null || cpComp.Configs == null)
		{
			return list;
		}
		foreach (RailConfigBase config in cpComp.Configs)
		{
			if (config != null)
			{
				list.Add(new RailBindData
				{
					tag = string.Empty,
					config = CloneConfig(config)
				});
			}
		}
		return list;
	}

	private static RailConfigBase CloneConfig(RailConfigBase src)
	{
		if (src == null)
		{
			return null;
		}
		RailConfigBase railConfigBase = (RailConfigBase)Activator.CreateInstance(src.GetType());
		JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(src), railConfigBase);
		return railConfigBase;
	}

	private static int TryParseInt(string s, int fallback)
	{
		if (!int.TryParse(s, out var result))
		{
			return fallback;
		}
		return result;
	}

	public void Load()
	{
		LoadFromRuntimeConfigAsset();
	}

	public void TeleportToStartPoint()
	{
		RailLineGroupPathTracker orAddComponent = gameObject.GetOrAddComponent<RailLineGroupPathTracker>();
		orAddComponent.RailGroup = this;
		orAddComponent.TeleportToStartPoint();
	}

	public void PlayerPreview()
	{
		if (IsPreviewing)
		{
			StopPreview();
			return;
		}
		RailLineGroupPathTracker component = GetComponent<RailLineGroupPathTracker>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
		RailLineGroupPathTracker railLineGroupPathTracker = gameObject.AddComponent<RailLineGroupPathTracker>();
		railLineGroupPathTracker.RailGroup = this;
		railLineGroupPathTracker.Target = null;
		railLineGroupPathTracker.StartPlayerPreview();
		IsPreviewing = railLineGroupPathTracker.IsPreviewing;
	}

	public void GameObjectPreview()
	{
		if (IsPreviewing)
		{
			StopPreview();
			return;
		}
		if (previewObject == null)
		{
			Debug.LogWarning("Preview 需要指定 previewObject", this);
			return;
		}
		RailLineGroupPathTracker component = GetComponent<RailLineGroupPathTracker>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
		RailLineGroupPathTracker railLineGroupPathTracker = gameObject.AddComponent<RailLineGroupPathTracker>();
		railLineGroupPathTracker.RailGroup = this;
		railLineGroupPathTracker.Target = previewObject.transform;
		railLineGroupPathTracker.StartPreview();
		IsPreviewing = railLineGroupPathTracker.IsPreviewing;
	}

	public void StopPreview()
	{
		RailLineGroupPathTracker component = GetComponent<RailLineGroupPathTracker>();
		if (component != null)
		{
			component.StopPreview();
			IsPreviewing = false;
		}
	}

	public bool SaveToRuntimeConfigAsset()
	{
		RailGroup railGroup = BuildRailGroupFromScene();
		if (!DataValidationCheck(railGroup))
		{
			return false;
		}
		RailConfig railConfig = ResolveRuntimeConfigAsset();
		if (railConfig == null)
		{
			Debug.LogError("Runtime Save 失败：未指定可写入的 RailConfig 资源。", this);
			return false;
		}
		railConfig.railGroups = railGroup;
		m_LoadedConfigAsset = railConfig;
		RailEditorConfig railEditorConfig = ResolveRuntimeEditorConfigAsset();
		if (railEditorConfig != null)
		{
			RailGroupEditorData railGroups = BuildRailGroupEditorDataFromScene();
			railEditorConfig.railGroups = railGroups;
			m_LoadedEditorConfigAsset = railEditorConfig;
		}
		return true;
	}

	public bool LoadFromRuntimeConfigAsset()
	{
		RailConfig railConfig = ResolveRuntimeConfigAsset();
		if (railConfig == null)
		{
			Debug.LogError("Runtime Load 失败：未指定可读取的 RailConfig 资源。", this);
			return false;
		}
		ClearChildrenForLoad();
		ParseData(railConfig.railGroups);
		m_LoadedConfigAsset = railConfig;
		RailEditorConfig railEditorConfig = ResolveRuntimeEditorConfigAsset();
		if (railEditorConfig != null)
		{
			ApplyEditorData(railEditorConfig.railGroups);
			m_LoadedEditorConfigAsset = railEditorConfig;
		}
		return true;
	}

	private RailConfig ResolveRuntimeConfigAsset()
	{
		if (!(m_LoadedConfigAsset != null))
		{
			return runtimeConfigAsset;
		}
		return m_LoadedConfigAsset;
	}

	private RailEditorConfig ResolveRuntimeEditorConfigAsset()
	{
		if (!(m_LoadedEditorConfigAsset != null))
		{
			return runtimeEditorConfigAsset;
		}
		return m_LoadedEditorConfigAsset;
	}

	private void ClearChildrenForLoad()
	{
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Transform child = transform.GetChild(num);
			if (child != null)
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
	}

	public void AppendCopiedRail(RailEditorLine sourceLine)
	{
		if (!(sourceLine == null))
		{
			Rail rail = BuildRailDataFromLine(sourceLine);
			rail.ID = m_Rails.Count;
			InsertRail(rail);
			RailEditorLine railEditorLine = ((m_Rails.Count > 0) ? m_Rails.get_Item(m_Rails.Count - 1) : null);
			if (!(railEditorLine == null))
			{
				RailEditorData railEditorData = BuildEditorDataFromLine(sourceLine);
				railEditorData.ID = railEditorLine.id;
				railEditorLine.ApplyEditorData(railEditorData);
			}
		}
	}

	private Rail BuildRailDataFromLine(RailEditorLine line)
	{
		Transform transform = line.transform;
		Rail rail = new Rail
		{
			ID = line.id,
			relatedPosition = transform.localPosition,
			relatedRotation = transform.localRotation,
			relatedScale = transform.localScale,
			speed = line.speed,
			mainRailId = line.mainRailId,
			radius = line.radius,
			description = line.description,
			effectPath = line.effectPath,
			mark = line.mark,
			isClosed = line.isClosed,
			controlPoints = new List<ControlPoint>()
		};
		Spline spline = transform.GetComponent<RailSplineContainer>()?.Spline;
		if (spline != null && spline.Count > 0)
		{
			for (int i = 0; i < spline.Count; i++)
			{
				BezierKnot bezierKnot = spline.get_Item(i);
				RailEditorControlPoints railEditorControlPoints = transform.Find(i.ToString())?.GetComponent<RailEditorControlPoints>();
				if (!(railEditorControlPoints == null))
				{
					rail.controlPoints.Add(new ControlPoint
					{
						ID = i,
						relatedPosition = bezierKnot.Position,
						relatedRotation = bezierKnot.Rotation,
						relatedScale = Vector3.one,
						tangentIn = bezierKnot.TangentIn,
						tangentOut = bezierKnot.TangentOut,
						speed = railEditorControlPoints.speed,
						radius = railEditorControlPoints.radius,
						mainControlPointId = railEditorControlPoints.mainControlPointId,
						bindData = BuildBindData(railEditorControlPoints)
					});
				}
			}
		}
		return rail;
	}

	private RailEditorData BuildEditorDataFromLine(RailEditorLine line)
	{
		RailEditorData railEditorData = new RailEditorData
		{
			ID = line.id,
			description = line.description,
			effectPath = line.effectPath,
			mark = line.mark,
			showAssistLine = line.showAssistLine,
			showGenerateObjects = line.showGenerateObjects,
			objectConfigs = new List<RailGeneratedObjectConfig>(),
			controlPoints = new List<ControlPointEditorData>(),
			lineConfigs = new List<RailLineEditorConfigBase>(),
			playableDisplayConfigs = new List<RailPlayableDisplayConfig>()
		};
		foreach (RailGeneratedObjectConfig objectConfig in line.GetObjectConfigs())
		{
			if (objectConfig != null)
			{
				RailGeneratedObjectConfig railGeneratedObjectConfig = new RailGeneratedObjectConfig();
				JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(objectConfig), railGeneratedObjectConfig);
				railEditorData.objectConfigs.Add(railGeneratedObjectConfig);
			}
		}
		foreach (RailPlayableDisplayConfig railPlayableDisplayConfig2 in line.GetRailPlayableDisplayConfigs())
		{
			if (railPlayableDisplayConfig2 != null)
			{
				RailPlayableDisplayConfig railPlayableDisplayConfig = new RailPlayableDisplayConfig();
				JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(railPlayableDisplayConfig2), railPlayableDisplayConfig);
				railEditorData.playableDisplayConfigs.Add(railPlayableDisplayConfig);
			}
		}
		return railEditorData;
	}

	public void InsertRail(Rail railConfig)
	{
		List<(RailEditorLine, int)> list = new List<(RailEditorLine, int)>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!(child == null))
			{
				RailEditorLine component = child.GetComponent<RailEditorLine>();
				if (!(component == null) && int.TryParse(child.name, out var result))
				{
					list.Add((component, result));
				}
			}
		}
		list.Sort(((RailEditorLine line, int id) a, (RailEditorLine line, int id) b) => a.id.CompareTo(b.id));
		if (list.Count == 0)
		{
			RailGroup railGroup = RailConfig.CreateDefaultRailGroup();
			m_Rails.Clear();
			GenerateRails(railGroup.rails);
			return;
		}
		if (railConfig == null)
		{
			railConfig = RailConfig.CreateDefaultRailGroup().rails.get_Item(0);
		}
		int num = Mathf.Clamp(railConfig.ID, 0, list.Count);
		GameObject gameObject = transform.CreateChild("__new__rail__");
		gameObject.gameObject.AddComponent<RailEditorLine>().ParseData(railConfig);
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			var (railEditorLine, num3) = list.get_Item(num2);
			if (!(railEditorLine == null) && num3 >= num)
			{
				int siblingIndex = num3 + 1;
				railEditorLine.gameObject.name = siblingIndex.ToString();
				railEditorLine.transform.SetSiblingIndex(siblingIndex);
			}
		}
		gameObject.gameObject.name = num.ToString();
		gameObject.transform.SetSiblingIndex(num);
		m_Rails.Clear();
		List<(RailEditorLine, int)> list2 = new List<(RailEditorLine, int)>();
		for (int num4 = 0; num4 < transform.childCount; num4++)
		{
			Transform child2 = transform.GetChild(num4);
			if (!(child2 == null))
			{
				RailEditorLine component2 = child2.GetComponent<RailEditorLine>();
				if (!(component2 == null) && int.TryParse(child2.name, out var result2))
				{
					list2.Add((component2, result2));
				}
			}
		}
		list2.Sort(((RailEditorLine line, int id) a, (RailEditorLine line, int id) b) => a.id.CompareTo(b.id));
		foreach (var item2 in list2)
		{
			RailEditorLine item = item2.Item1;
			m_Rails.Add(item);
		}
	}

	public void DeleteRails(List<RailEditorLine> railsToDelete)
	{
		if (railsToDelete == null || railsToDelete.Count == 0)
		{
			return;
		}
		HashSet<RailEditorLine> hashSet = new HashSet<RailEditorLine>();
		foreach (RailEditorLine item2 in railsToDelete)
		{
			if (!(item2 == null) && !(item2.transform == null) && !(item2.transform.parent != transform))
			{
				hashSet.Add(item2);
			}
		}
		if (hashSet.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (RailEditorLine item3 in hashSet)
		{
			if (item3 != null && int.TryParse(item3.gameObject.name, out var result))
			{
				list.Add(result);
			}
		}
		list.Sort();
		for (int num = list.Count - 1; num > 0; num--)
		{
			if (list.get_Item(num) == list.get_Item(num - 1))
			{
				list.RemoveAt(num);
			}
		}
		foreach (RailEditorLine item4 in hashSet)
		{
			if (item4 != null)
			{
				UnityEngine.Object.Destroy(item4.gameObject);
			}
		}
		List<(RailEditorLine, int, int)> list2 = new List<(RailEditorLine, int, int)>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child == null)
			{
				continue;
			}
			RailEditorLine component = child.GetComponent<RailEditorLine>();
			if (!(component == null) && int.TryParse(child.name, out var result2))
			{
				int num2 = CountDeletedLessThan(list, result2);
				int num3 = result2 - num2;
				if (num3 != result2)
				{
					list2.Add((component, result2, num3));
				}
			}
		}
		foreach (var item5 in list2)
		{
			item5.Item1.gameObject.name = $"__tmp__{item5.Item1.gameObject.GetInstanceID()}";
		}
		list2.Sort(((RailEditorLine line, int oldId, int newId) a, (RailEditorLine line, int oldId, int newId) b) => a.newId.CompareTo(b.newId));
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			var (railEditorLine, _, siblingIndex) = list2.get_Item(num4);
			if (!(railEditorLine == null))
			{
				railEditorLine.gameObject.name = siblingIndex.ToString();
				railEditorLine.transform.SetSiblingIndex(siblingIndex);
			}
		}
		m_Rails.Clear();
		List<(RailEditorLine, int)> list3 = new List<(RailEditorLine, int)>();
		for (int num5 = 0; num5 < transform.childCount; num5++)
		{
			Transform child2 = transform.GetChild(num5);
			if (!(child2 == null))
			{
				RailEditorLine component2 = child2.GetComponent<RailEditorLine>();
				if (!(component2 == null) && int.TryParse(child2.name, out var result3))
				{
					list3.Add((component2, result3));
				}
			}
		}
		list3.Sort(((RailEditorLine line, int id) a, (RailEditorLine line, int id) b) => a.id.CompareTo(b.id));
		foreach (var item6 in list3)
		{
			RailEditorLine item = item6.Item1;
			m_Rails.Add(item);
		}
	}

	private static int CountDeletedLessThan(List<int> sortedDeletedIds, int value)
	{
		if (sortedDeletedIds == null || sortedDeletedIds.Count == 0)
		{
			return 0;
		}
		int num = sortedDeletedIds.BinarySearch(value);
		if (num < 0)
		{
			return ~num;
		}
		return num;
	}
}

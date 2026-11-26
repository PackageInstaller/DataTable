using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[DisallowMultipleComponent]
public class MultiPlatformPrefabConfig : MonoBehaviour, IPrefabController
{
	public enum ENodeOwnershipScope
	{
		Outside,
		CurrentRoot,
		CurrentContent,
		SubPrefabRoot,
		SubPrefabInner
	}

	[Tooltip("当前选中的平台（编辑器预览 & 序列化使用")]
	public EPlatform currentPlatform = EPlatform.Standalone;

	[Tooltip("平台 -> 该平台下的节点参数快照（全量快照，不做差分）。")]
	public PlatformSnapshot[] platformSnapshots = new PlatformSnapshot[1]
	{
		new PlatformSnapshot
		{
			platformName = EPlatform.Mobile
		}
	};

	[Tooltip("节点在哪些平台下生效（未生效的平台下为隐藏/inactive）。未配置的节点默认全平台生效。")]
	public List<NodePlatformRule> nodePlatformRules = new List<NodePlatformRule>();

	[NonSerialized]
	private readonly Dictionary<Transform, NodePlatformRule> m_nodePlatformRuleCache = new Dictionary<Transform, NodePlatformRule>();

	[NonSerialized]
	private bool m_isNodePlatformRuleDirty = true;

	[NonSerialized]
	private bool m_isApplied;

	private static readonly HashSet<Type> s_rootApplyWhitelist = new HashSet<Type>
	{
		typeof(AnimationData),
		typeof(AnimatorData)
	};

	private static readonly string[] s_rootApplyWhitelistDisplayNames = new string[2] { "Animation", "Animator" };

	private static List<ICaptureData> extendedList = new List<ICaptureData>();

	[SerializeField]
	private bool m_isNewData;

	public static readonly ICaptureDataFactory[] s_captureDataFactories = new ICaptureDataFactory[26]
	{
		new CaptureDataFactory<CanvasGroup, CanvasGroupData>(),
		new CaptureDataFactory<LayoutElement, LayoutElementData>(),
		new CaptureDataFactory<Image, ImageData>(),
		new CaptureDataFactory<Text, TextData>(),
		new CaptureDataFactory<Button, ButtonData>(),
		new CaptureDataFactory<LButton, LButtonData>(),
		new CaptureDataFactory<Toggle, ToggleData>(),
		new CaptureDataFactory<Slider, SliderData>(),
		new CaptureDataFactory<Scrollbar, ScrollbarData>(),
		new CaptureDataFactory<InputField, InputFieldData>(),
		new CaptureDataFactory<Dropdown, DropdownData>(),
		new CaptureDataFactory<ScrollRect, ScrollRectData>(),
		new CaptureDataFactory<Mask, MaskData>(),
		new CaptureDataFactory<LGridView, LGridViewData>(),
		new CaptureDataFactory<CanvasScaler, CanvasScalerData>(),
		new CaptureDataFactory<GridLayoutGroup, GridLayoutGroupData>(),
		new CaptureDataFactory<HorizontalOrVerticalLayoutGroup, HorizontalOrVerticalLayoutGroupData>(),
		new CaptureDataFactory<LTableView, LTableViewData>(),
		new CaptureDataFactory<RectMask2D, RectMask2DData>(),
		new CaptureDataFactory<LTextMeshProUGUI, LTextMeshProUGUIData>(),
		new CaptureDataFactory<Animation, AnimationData>(),
		new CaptureDataFactory<Animator, AnimatorData>(),
		new CaptureDataFactory<LineRenderer, LineRendererData>(),
		new CaptureDataFactory<LArcLayoutGroup, LArcLayoutGroupData>(),
		new CaptureDataFactory<LUIGradient, LUIGradientData>(),
		new CaptureDataFactory<LFullScreenScaleFitter, LFullScreenScaleFitterData>()
	};

	public bool IsNewData => m_isNewData;

	private void Awake()
	{
		ExternalManager.AddEvent(EExternalEventType.RefreshMultiPlatform, RuntimeApply);
		TryApplyRuntimePlatform();
	}

	public void EnsureRuntimeApplied()
	{
		RuntimeApply(null);
	}

	public void TryApplyRuntimePlatform()
	{
		RuntimeApply(null);
	}

	private void OnDestroy()
	{
		ExternalManager.RemoveEvent(EExternalEventType.RefreshMultiPlatform, RuntimeApply);
	}

	private void RuntimeApply(BaseEventArgs args)
	{
		if (!m_isApplied)
		{
			EPlatform platform = ResolveRuntimePlatformName();
			Apply(platform);
			m_isApplied = true;
		}
	}

	public EPlatform ResolveRuntimePlatformName()
	{
		return MultiPlatformMgr.platform;
	}

	public PlatformSnapshot GetSnapshot(EPlatform platform)
	{
		PlatformSnapshot[] array = platformSnapshots;
		foreach (PlatformSnapshot platformSnapshot in array)
		{
			if (platformSnapshot.platformName == platform)
			{
				return platformSnapshot;
			}
		}
		return null;
	}

	public PlatformSnapshot GetOrCreateSnapshot(EPlatform platform)
	{
		PlatformSnapshot platformSnapshot = GetSnapshot(platform);
		if (platformSnapshot == null)
		{
			PlatformSnapshot[] array = new PlatformSnapshot[platformSnapshots.Length + 1];
			Array.Copy(platformSnapshots, array, platformSnapshots.Length);
			platformSnapshot = new PlatformSnapshot
			{
				platformName = platform
			};
			array[^1] = platformSnapshot;
			platformSnapshots = array;
		}
		return platformSnapshot;
	}

	public void Capture(EPlatform platform)
	{
		PlatformSnapshot orCreateSnapshot = GetOrCreateSnapshot(platform);
		List<NodeSnapshot> list = new List<NodeSnapshot>();
		foreach (Transform item in TransformUtility.EnumerateHierarchy(transform))
		{
			NodeSnapshot nodeSnapshot = CaptureNode(item);
			NodeSnapshot nodeSnapshot2 = orCreateSnapshot.Find(item);
			if (nodeSnapshot2 != null)
			{
				nodeSnapshot2.CopyFrom(nodeSnapshot);
				nodeSnapshot = nodeSnapshot2;
			}
			SyncMissingExtendedDataToOtherSnapshots(platform, item, nodeSnapshot);
			list.Add(nodeSnapshot);
		}
		orCreateSnapshot.nodes = list;
		orCreateSnapshot.isDirty = true;
	}

	private void SyncMissingExtendedDataToOtherSnapshots(EPlatform sourcePlatform, Transform target, NodeSnapshot sourceNode)
	{
		if (sourceNode?.extendedData == null || sourceNode.extendedData.Length == 0)
		{
			return;
		}
		PlatformSnapshot[] array = platformSnapshots;
		foreach (PlatformSnapshot platformSnapshot in array)
		{
			if (platformSnapshot != null && platformSnapshot.platformName != sourcePlatform)
			{
				NodeSnapshot nodeSnapshot = platformSnapshot.Find(target);
				if (nodeSnapshot != null && TryMergeMissingExtendedData(nodeSnapshot, sourceNode.extendedData))
				{
					platformSnapshot.isDirty = true;
				}
			}
		}
	}

	private static bool TryMergeMissingExtendedData(NodeSnapshot targetNode, ICaptureData[] sourceExtendedData)
	{
		if (targetNode == null || sourceExtendedData == null || sourceExtendedData.Length == 0)
		{
			return false;
		}
		bool flag = false;
		List<ICaptureData> list = null;
		foreach (ICaptureData captureData in sourceExtendedData)
		{
			if (captureData == null)
			{
				continue;
			}
			Type type = captureData.GetType();
			if (IsCapturableDataType(type) && targetNode.GetExtended(type) == null)
			{
				if (list == null)
				{
					list = new List<ICaptureData>(targetNode.extendedData ?? Array.Empty<ICaptureData>());
				}
				list.Add(ReflectionCopyUtility.CopyObject(captureData, null, 7));
				flag = true;
			}
		}
		if (flag && list != null)
		{
			targetNode.extendedData = list.ToArray();
		}
		return flag;
	}

	public void Apply(EPlatform platform)
	{
		ApplyNodeActivation(platform);
		PlatformSnapshot snapshot = GetSnapshot(platform);
		if (snapshot == null)
		{
			UnityEngine.Debug.LogWarning($"[MultiPlatform] 平台 '{platform}' 没有快照，跳过应用。");
			return;
		}
		Transform root = transform;
		foreach (NodeSnapshot node in snapshot.nodes)
		{
			Transform root2 = node.root;
			if (root2 == null)
			{
				continue;
			}
			try
			{
				if (ShouldApplyTransformSnapshotToNode(root, root2))
				{
					if (node.rectTransform != null && root2 is RectTransform component)
					{
						node.rectTransform.ApplyTo(component);
					}
					else if (node.transform != null)
					{
						node.transform.ApplyTo(root2);
					}
				}
			}
			catch (Exception)
			{
				UnityEngine.Debug.LogError("[MultiPlatform] prefab transform " + transform.name + ", apply fail");
			}
			try
			{
				ICaptureData[] extendedData = node.extendedData;
				foreach (ICaptureData captureData in extendedData)
				{
					if (ShouldApplyExtendedDataToNode(root, root2, captureData))
					{
						captureData.TryApplyTo(root2);
					}
				}
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[MultiPlatform] prefab {transform.name}, apply fail: {arg}");
			}
		}
	}

	private static bool IsCapturableDataType(Type dataType)
	{
		return CaptureDataTypeSet.IsCapturable(s_captureDataFactories, dataType);
	}

	public bool IsRootApplyWhitelistedType(Type dataType)
	{
		if (dataType != null)
		{
			return s_rootApplyWhitelist.Contains(dataType);
		}
		return false;
	}

	public string GetRootApplyWhitelistDisplayText()
	{
		return string.Join(" / ", s_rootApplyWhitelistDisplayNames);
	}

	public bool IsCurrentConfigRoot(Transform node)
	{
		if (node != null)
		{
			return node == transform;
		}
		return false;
	}

	public bool ContainsNodeInCurrentConfig(Transform node)
	{
		return GetNodeOwnershipScope(node) != ENodeOwnershipScope.Outside;
	}

	public bool IsSubPrefabRoot(Transform node)
	{
		if (node == null || node == transform)
		{
			return false;
		}
		return node.GetComponent<MultiPlatformPrefabConfig>() != null;
	}

	public bool IsSubPrefabInnerNode(Transform node)
	{
		if (node == null)
		{
			return false;
		}
		return TransformUtility.IsInSubPrefab(transform, node);
	}

	public ENodeOwnershipScope GetNodeOwnershipScope(Transform node)
	{
		if (node == null)
		{
			return ENodeOwnershipScope.Outside;
		}
		if (node == transform)
		{
			return ENodeOwnershipScope.CurrentRoot;
		}
		if (!node.IsChildOf(transform))
		{
			return ENodeOwnershipScope.Outside;
		}
		if (IsSubPrefabRoot(node))
		{
			return ENodeOwnershipScope.SubPrefabRoot;
		}
		if (IsSubPrefabInnerNode(node))
		{
			return ENodeOwnershipScope.SubPrefabInner;
		}
		return ENodeOwnershipScope.CurrentContent;
	}

	public bool CanEditNodePlatformRule(Transform node)
	{
		ENodeOwnershipScope nodeOwnershipScope = GetNodeOwnershipScope(node);
		if (nodeOwnershipScope != ENodeOwnershipScope.CurrentContent)
		{
			return nodeOwnershipScope == ENodeOwnershipScope.SubPrefabRoot;
		}
		return true;
	}

	public bool CanEvaluateNodeDiff(Transform node)
	{
		return GetNodeOwnershipScope(node) switch
		{
			ENodeOwnershipScope.CurrentRoot => true, 
			ENodeOwnershipScope.CurrentContent => true, 
			ENodeOwnershipScope.SubPrefabRoot => true, 
			_ => false, 
		};
	}

	public bool IsNodeIgnoredByCurrentConfig(Transform node)
	{
		return GetNodeOwnershipScope(node) == ENodeOwnershipScope.SubPrefabInner;
	}

	private bool ShouldApplyTransformSnapshotToNode(Transform root, Transform node)
	{
		if (GetNodeOwnershipScope(node) != ENodeOwnershipScope.CurrentContent)
		{
			return GetNodeOwnershipScope(node) == ENodeOwnershipScope.SubPrefabRoot;
		}
		return true;
	}

	private bool ShouldApplyExtendedDataToNode(Transform root, Transform node, ICaptureData data)
	{
		if (node == null || data == null)
		{
			return false;
		}
		Type type = data.GetType();
		if (!IsCapturableDataType(type))
		{
			return false;
		}
		bool flag = IsRootApplyWhitelistedType(type);
		return GetNodeOwnershipScope(node) switch
		{
			ENodeOwnershipScope.CurrentRoot => flag, 
			ENodeOwnershipScope.SubPrefabRoot => !flag, 
			ENodeOwnershipScope.CurrentContent => true, 
			_ => false, 
		};
	}

	public bool HasDiff(EPlatform platform, Transform node, EPlatform referencePlatform = EPlatform.Mobile)
	{
		PlatformSnapshot snapshot = GetSnapshot(platform);
		if (snapshot == null)
		{
			return false;
		}
		NodeSnapshot nodeSnapshot = snapshot.Find(node);
		if (nodeSnapshot == null)
		{
			return false;
		}
		PlatformSnapshot snapshot2 = GetSnapshot(referencePlatform);
		if (snapshot2 == null)
		{
			return false;
		}
		NodeSnapshot nodeSnapshot2 = snapshot2.Find(node);
		if (nodeSnapshot2 == null)
		{
			return true;
		}
		return !NodeSnapshot.Equals(nodeSnapshot2, nodeSnapshot, s_captureDataFactories);
	}

	public bool IsNodeHasDiff(Transform node, EPlatform platform)
	{
		foreach (EPlatform value in Enum.GetValues(typeof(EPlatform)))
		{
			if (platform != value && HasDiff(platform, node, value))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsNodeHasAnyDiff(Transform node)
	{
		foreach (EPlatform value in Enum.GetValues(typeof(EPlatform)))
		{
			foreach (EPlatform value2 in Enum.GetValues(typeof(EPlatform)))
			{
				if (value != value2 && HasDiff(value, node, value2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int SyncCommonNodesToAllSnapshots(bool forceNotUndo = false)
	{
		if (platformSnapshots == null || platformSnapshots.Length == 0)
		{
			return 0;
		}
		List<Transform> list = new List<Transform>();
		foreach (NodeSnapshot node in platformSnapshots[0].nodes)
		{
			bool flag = true;
			Transform root = node.root;
			for (int i = 1; i < platformSnapshots.Length; i++)
			{
				NodeSnapshot b = platformSnapshots[i].Find(root);
				if (!NodeSnapshot.Equals(node, b, s_captureDataFactories))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(root);
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (Transform item in list)
		{
			if (item == null)
			{
				continue;
			}
			NodeSnapshot nodeSnapshot = CaptureNode(item);
			NodeSnapshot b2 = platformSnapshots[0].Find(item);
			if (NodeSnapshot.Equals(nodeSnapshot, b2, s_captureDataFactories))
			{
				continue;
			}
			PlatformSnapshot[] array = platformSnapshots;
			for (int j = 0; j < array.Length; j++)
			{
				NodeSnapshot nodeSnapshot2 = array[j].Find(item);
				if (nodeSnapshot2 != null)
				{
					nodeSnapshot2.CopyFrom(nodeSnapshot);
					num++;
				}
			}
		}
		return num;
	}

	public NodePlatformRule GetNodePlatformRule(Transform node)
	{
		if (node == null)
		{
			return null;
		}
		RefreshNodePlatformRuleCache();
		m_nodePlatformRuleCache.TryGetValue(node, out var value);
		return value;
	}

	public int GetNodePlatformMask(Transform node)
	{
		return GetNodePlatformRule(node)?.activePlatformsMask ?? MultiPlatformNodeRuleUtility.DefaultMask;
	}

	public bool HasCustomNodePlatformRule(Transform node)
	{
		return GetNodePlatformRule(node) != null;
	}

	public bool IsNodeEnabledInPlatform(Transform node, EPlatform platform)
	{
		return MultiPlatformNodeRuleUtility.ContainsPlatform(GetNodePlatformMask(node), platform);
	}

	public void SetNodePlatformMask(Transform node, int activePlatformsMask)
	{
		if (node == null)
		{
			return;
		}
		activePlatformsMask = MultiPlatformNodeRuleUtility.SanitizeMask(activePlatformsMask);
		RefreshNodePlatformRuleCache();
		NodePlatformRule value2;
		if (activePlatformsMask == MultiPlatformNodeRuleUtility.DefaultMask)
		{
			if (m_nodePlatformRuleCache.TryGetValue(node, out var value))
			{
				nodePlatformRules.Remove(value);
				m_isNodePlatformRuleDirty = true;
			}
		}
		else if (!m_nodePlatformRuleCache.TryGetValue(node, out value2) || value2 == null)
		{
			value2 = new NodePlatformRule
			{
				root = node,
				activePlatformsMask = activePlatformsMask
			};
			nodePlatformRules.Add(value2);
			m_isNodePlatformRuleDirty = true;
		}
		else
		{
			value2.activePlatformsMask = activePlatformsMask;
		}
	}

	public void RefreshNodePlatformRuleCache()
	{
		if (!m_isNodePlatformRuleDirty)
		{
			return;
		}
		m_nodePlatformRuleCache.Clear();
		if (nodePlatformRules == null)
		{
			m_isNodePlatformRuleDirty = false;
			return;
		}
		for (int num = nodePlatformRules.Count - 1; num >= 0; num--)
		{
			NodePlatformRule nodePlatformRule = nodePlatformRules.get_Item(num);
			if (nodePlatformRule == null || nodePlatformRule.root == null)
			{
				nodePlatformRules.RemoveAt(num);
			}
			else
			{
				nodePlatformRule.activePlatformsMask = MultiPlatformNodeRuleUtility.SanitizeMask(nodePlatformRule.activePlatformsMask);
				m_nodePlatformRuleCache.set_Item(nodePlatformRule.root, nodePlatformRule);
			}
		}
		m_isNodePlatformRuleDirty = false;
	}

	private void ApplyNodeActivation(EPlatform platform)
	{
		RefreshNodePlatformRuleCache();
		foreach (NodePlatformRule nodePlatformRule in nodePlatformRules)
		{
			if (nodePlatformRule == null)
			{
				continue;
			}
			Transform root = nodePlatformRule.root;
			if (!(root == null) && !(root == transform))
			{
				bool flag = MultiPlatformNodeRuleUtility.ContainsPlatform(nodePlatformRule.activePlatformsMask, platform);
				if (root.gameObject.activeSelf != flag)
				{
					root.gameObject.SetActive(flag);
				}
			}
		}
	}

	private NodeSnapshot CaptureNode(Transform t)
	{
		NodeSnapshot nodeSnapshot = new NodeSnapshot();
		nodeSnapshot.root = t;
		nodeSnapshot.rectTransform = new RectTransformData();
		nodeSnapshot.transform = new TransformData();
		if (ShouldCaptureTransformSnapshotOnNode(t))
		{
			if (t is RectTransform component)
			{
				nodeSnapshot.rectTransform.Capture(component);
			}
			else
			{
				nodeSnapshot.transform.Capture(t);
			}
		}
		extendedList.Clear();
		ICaptureDataFactory[] array = s_captureDataFactories;
		for (int i = 0; i < array.Length; i++)
		{
			ICaptureData captureData = array[i].TryCapture(t);
			CaptureFieldBlockList.Block(typeof(MultiPlatformPrefabConfig), captureData);
			if (captureData != null && ShouldCaptureExtendedDataOnNode(t, captureData))
			{
				extendedList.Add(captureData);
			}
		}
		nodeSnapshot.extendedData = extendedList.ToArray();
		return nodeSnapshot;
	}

	private bool ShouldCaptureTransformSnapshotOnNode(Transform node)
	{
		return GetNodeOwnershipScope(node) switch
		{
			ENodeOwnershipScope.CurrentContent => true, 
			ENodeOwnershipScope.SubPrefabRoot => true, 
			_ => false, 
		};
	}

	private bool ShouldCaptureExtendedDataOnNode(Transform node, ICaptureData data)
	{
		if (node == null || data == null)
		{
			return false;
		}
		bool flag = IsRootApplyWhitelistedType(data.GetType());
		return GetNodeOwnershipScope(node) switch
		{
			ENodeOwnershipScope.CurrentRoot => flag, 
			ENodeOwnershipScope.SubPrefabRoot => !flag, 
			ENodeOwnershipScope.CurrentContent => true, 
			_ => false, 
		};
	}

	[Conditional("UNITY_EDITOR")]
	public void MoveAndClearOldData()
	{
		if (m_isNewData)
		{
			return;
		}
		int num = 0;
		PlatformSnapshot[] array = platformSnapshots;
		for (int i = 0; i < array.Length; i++)
		{
			foreach (NodeSnapshot node in array[i].nodes)
			{
				num += MoveToExtendData(node);
			}
		}
		UnityEngine.Debug.LogWarning($"刷新 UI 快照数据：{num}");
		m_isNewData = true;
	}

	public int MoveToExtendData(NodeSnapshot node)
	{
		extendedList.Clear();
		if (extendedList.Count > 0)
		{
			node.extendedData = extendedList.ToArray();
		}
		return extendedList.Count;
	}

	public void FromExtend(Transform t, NodeSnapshot node)
	{
	}

	public void ApplyExtend(Transform t, NodeSnapshot node)
	{
	}
}

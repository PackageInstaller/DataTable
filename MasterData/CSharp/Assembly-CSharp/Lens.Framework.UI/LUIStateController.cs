using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LUIStateController")]
[DisallowMultipleComponent]
public class LUIStateController : MonoBehaviour, IPrefabController
{
	[Serializable]
	public class UIStateDesc
	{
		public string stateName;

		public List<GameObject> showGameObjects = new List<GameObject>();

		public List<UIStateColorDesc> colorDescList = new List<UIStateColorDesc>();
	}

	[Serializable]
	public class UIStateColorDesc
	{
		public Color targetColor;

		public GameObject targetGameObject;

		[NonSerialized]
		public List<Graphic> targetGraphicList = new List<Graphic>();
	}

	public static readonly ICaptureDataFactory[] s_captureDataFactories = new ICaptureDataFactory[27]
	{
		new GameObjectDataFactory(),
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

	[HideInInspector]
	public List<UIStateSnapshot> stateList = new List<UIStateSnapshot>();

	[HideInInspector]
	public UIStateSnapshot defaultState;

	[SerializeField]
	[HideInInspector]
	private List<Transform> m_selectedNodes = new List<Transform>();

	[SerializeField]
	[HideInInspector]
	private bool m_isNewData;

	[NonSerialized]
	private UIStateSnapshot m_currentSnapshot;

	public List<UIStateDesc> stateDescList;

	private UIStateDesc m_currentStateDesc;

	private bool m_isGathered;

	private List<GameObject> m_showObjList = new List<GameObject>();

	public bool IsNewData => m_isNewData;

	public UIStateSnapshot CurrentState => m_currentSnapshot;

	protected void SetToUIStateNew(string stateName)
	{
		UIStateSnapshot stateSnapshot = GetStateSnapshot(stateName);
		if (stateSnapshot == null)
		{
			MJLog.LogError("[LUIStateControllerNew] State '{0}' not found on {1}", stateName, gameObject.name);
		}
		else if (stateSnapshot != m_currentSnapshot)
		{
			m_currentSnapshot = stateSnapshot;
			ApplySnapshot(stateSnapshot);
		}
	}

	public UIStateSnapshot GetStateSnapshot(string stateName)
	{
		for (int i = 0; i < stateList.Count; i++)
		{
			if (stateList.get_Item(i).stateName == stateName)
			{
				return stateList.get_Item(i);
			}
		}
		return null;
	}

	public string GetCurrentStateName()
	{
		return m_currentSnapshot?.stateName;
	}

	public bool IsNodeSelected(Transform node)
	{
		if (node != null)
		{
			return m_selectedNodes.Contains(node);
		}
		return false;
	}

	public void SetNodeSelected(Transform node, bool selected)
	{
		m_selectedNodes.RemoveAll((Transform x) => x == null);
		if (node == null)
		{
			return;
		}
		if (selected)
		{
			if (!m_selectedNodes.Contains(node))
			{
				m_selectedNodes.Add(node);
			}
			if (defaultState != null)
			{
				CaptureNode(defaultState, node, add: true);
			}
			return;
		}
		m_selectedNodes.Remove(node);
		foreach (UIStateSnapshot state in stateList)
		{
			CaptureNode(state, node, add: false);
		}
		if (defaultState != null)
		{
			CaptureNode(defaultState, node, add: false);
		}
	}

	public void SetChildrenSelected(Transform node, bool selected)
	{
		if (!(node == null))
		{
			for (int i = 0; i < node.childCount; i++)
			{
				SetNodeSelected(node.GetChild(i), selected);
			}
		}
	}

	public void CaptureSelectedNodes(string stateName)
	{
		UIStateSnapshot stateSnapshot = GetStateSnapshot(stateName);
		if (stateSnapshot == null)
		{
			return;
		}
		stateSnapshot.MarkDirty();
		for (int num = m_selectedNodes.Count - 1; num >= 0; num--)
		{
			Transform transform = m_selectedNodes.get_Item(num);
			if (transform == null)
			{
				m_selectedNodes.RemoveAt(num);
			}
			else
			{
				CaptureNode(stateSnapshot, transform, add: true);
			}
		}
	}

	public int SyncCurrentStateToAll()
	{
		if (stateList.Count < 1)
		{
			return 0;
		}
		int num = 0;
		foreach (Transform selectedNode in m_selectedNodes)
		{
			if (selectedNode == null)
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			NodeSnapshot nodeSnapshot = null;
			foreach (UIStateSnapshot state in stateList)
			{
				NodeSnapshot nodeSnapshot2 = state.Find(selectedNode);
				if (nodeSnapshot2 != null)
				{
					if (!flag2)
					{
						flag2 = true;
						nodeSnapshot = nodeSnapshot2;
					}
					else if (!NodeSnapshot.Equals(nodeSnapshot, nodeSnapshot2, s_captureDataFactories))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				continue;
			}
			NodeSnapshot nodeSnapshot3 = CaptureNodeEntry(selectedNode);
			if (flag2 && NodeSnapshot.Equals(nodeSnapshot3, nodeSnapshot, s_captureDataFactories))
			{
				continue;
			}
			foreach (UIStateSnapshot state2 in stateList)
			{
				NodeSnapshot nodeSnapshot4 = state2.Find(selectedNode);
				if (nodeSnapshot4 != null)
				{
					nodeSnapshot4.CopyFrom(nodeSnapshot3);
				}
				else
				{
					UIStateSnapshot uIStateSnapshot = state2;
					if (uIStateSnapshot.nodeEntries == null)
					{
						uIStateSnapshot.nodeEntries = new List<NodeSnapshot>();
					}
					state2.nodeEntries.Add(nodeSnapshot3);
					state2.MarkDirty();
				}
				num++;
			}
			if (defaultState == null)
			{
				continue;
			}
			NodeSnapshot nodeSnapshot5 = defaultState.Find(selectedNode);
			if (nodeSnapshot5 != null)
			{
				nodeSnapshot5.CopyFrom(nodeSnapshot3);
			}
			else
			{
				UIStateSnapshot uIStateSnapshot = defaultState;
				if (uIStateSnapshot.nodeEntries == null)
				{
					uIStateSnapshot.nodeEntries = new List<NodeSnapshot>();
				}
				defaultState.nodeEntries.Add(nodeSnapshot3);
				defaultState.MarkDirty();
			}
			num++;
		}
		return num;
	}

	public void ClearCurrentState()
	{
		m_currentSnapshot = null;
	}

	public void ForceSetCurrentState(UIStateSnapshot state)
	{
		m_currentSnapshot = state;
	}

	public void CaptureDefaultState()
	{
		if (defaultState == null)
		{
			defaultState = new UIStateSnapshot
			{
				stateName = "__default__"
			};
		}
		List<NodeSnapshot> list = new List<NodeSnapshot>();
		for (int num = m_selectedNodes.Count - 1; num >= 0; num--)
		{
			Transform transform = m_selectedNodes.get_Item(num);
			if (transform == null)
			{
				m_selectedNodes.RemoveAt(num);
			}
			else
			{
				NodeSnapshot nodeSnapshot = CaptureNodeEntry(transform);
				NodeSnapshot nodeSnapshot2 = defaultState.Find(transform);
				if (nodeSnapshot2 != null)
				{
					nodeSnapshot2.CopyFrom(nodeSnapshot);
					nodeSnapshot = nodeSnapshot2;
				}
				list.Add(nodeSnapshot);
			}
		}
		defaultState.nodeEntries = list;
		defaultState.MarkDirty();
	}

	public void EnsureDefaultState()
	{
		if (defaultState == null)
		{
			CaptureDefaultState();
		}
	}

	public void ChangeStatus(int index)
	{
		if (index >= 0 && index < stateList.Count)
		{
			Apply(stateList.get_Item(index).stateName);
		}
	}

	public void Bind(BindDataComponent bind)
	{
	}

	public void Capture(string stateName)
	{
		UIStateSnapshot orCreateSnapshot = GetOrCreateSnapshot(stateName);
		List<NodeSnapshot> list = new List<NodeSnapshot>();
		foreach (Transform allTransform in GetAllTransforms(transform))
		{
			NodeSnapshot nodeSnapshot = CaptureNodeEntry(allTransform);
			NodeSnapshot nodeSnapshot2 = orCreateSnapshot.Find(allTransform);
			if (nodeSnapshot2 != null)
			{
				nodeSnapshot2.CopyFrom(nodeSnapshot);
				nodeSnapshot = nodeSnapshot2;
			}
			list.Add(nodeSnapshot);
		}
		orCreateSnapshot.nodeEntries = list;
		orCreateSnapshot.MarkDirty();
	}

	public void CaptureNode(UIStateSnapshot snapshot, Transform t, bool add, ICaptureDataFactory[] factories = null)
	{
		if (snapshot == null)
		{
			return;
		}
		snapshot.MarkDirty();
		if (add)
		{
			NodeSnapshot nodeSnapshot = CaptureNodeEntry(t, factories);
			NodeSnapshot nodeSnapshot2 = snapshot.Find(t);
			if (nodeSnapshot2 != null)
			{
				nodeSnapshot2.CopyFrom(nodeSnapshot);
			}
			else
			{
				if (snapshot.nodeEntries == null)
				{
					snapshot.nodeEntries = new List<NodeSnapshot>();
				}
				snapshot.nodeEntries.Add(nodeSnapshot);
			}
		}
		else
		{
			foreach (NodeSnapshot nodeEntry in snapshot.nodeEntries)
			{
				if (!(nodeEntry.root != t))
				{
					snapshot.nodeEntries.Remove(nodeEntry);
					break;
				}
			}
		}
		snapshot.MarkDirty();
	}

	public void Apply(string stateName)
	{
		UIStateSnapshot stateSnapshot = GetStateSnapshot(stateName);
		if (stateSnapshot != null)
		{
			m_currentSnapshot = stateSnapshot;
			ApplySnapshot(stateSnapshot);
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void MoveAndClearOldData()
	{
		if (IsNewData)
		{
			return;
		}
		int num = 0;
		stateList.Clear();
		m_selectedNodes.Clear();
		List<GameObject> list = new List<GameObject>();
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		HashSet<Transform> hashSet2 = new HashSet<Transform>();
		foreach (UIStateDesc stateDesc in stateDescList)
		{
			foreach (GameObject showGameObject in stateDesc.showGameObjects)
			{
				if (showGameObject != null && hashSet.Add(showGameObject))
				{
					list.Add(showGameObject);
				}
				if (showGameObject != null)
				{
					hashSet2.Add(showGameObject.transform);
				}
			}
			foreach (UIStateColorDesc colorDesc in stateDesc.colorDescList)
			{
				if (colorDesc.targetGameObject != null)
				{
					hashSet2.Add(colorDesc.targetGameObject.transform);
				}
			}
		}
		foreach (UIStateDesc stateDesc2 in stateDescList)
		{
			UIStateSnapshot orCreateSnapshot = GetOrCreateSnapshot(stateDesc2.stateName);
			HashSet<GameObject> hashSet3 = new HashSet<GameObject>();
			foreach (GameObject showGameObject2 in stateDesc2.showGameObjects)
			{
				if (showGameObject2 != null)
				{
					hashSet3.Add(showGameObject2);
				}
			}
			foreach (Transform item in hashSet2)
			{
				CaptureNode(orCreateSnapshot, item, add: true);
			}
			foreach (GameObject item2 in list)
			{
				GameObjectData gameObjectData = orCreateSnapshot.Find(item2.transform)?.GetExtended<GameObjectData>();
				if (gameObjectData != null)
				{
					gameObjectData.activeSelf = hashSet3.Contains(item2);
					num++;
				}
			}
			foreach (UIStateColorDesc colorDesc2 in stateDesc2.colorDescList)
			{
				if (colorDesc2.targetGameObject == null)
				{
					continue;
				}
				Transform target = colorDesc2.targetGameObject.transform;
				NodeSnapshot nodeSnapshot = orCreateSnapshot.Find(target);
				if (nodeSnapshot != null)
				{
					TextData extended = nodeSnapshot.GetExtended<TextData>();
					if (extended != null)
					{
						extended.color = colorDesc2.targetColor;
					}
					LTextMeshProUGUIData extended2 = nodeSnapshot.GetExtended<LTextMeshProUGUIData>();
					if (extended2 != null)
					{
						extended2.color = colorDesc2.targetColor;
					}
					ImageData extended3 = nodeSnapshot.GetExtended<ImageData>();
					if (extended3 != null)
					{
						extended3.color = colorDesc2.targetColor;
					}
				}
			}
		}
		m_selectedNodes.AddRange(hashSet2);
		CaptureDefaultState();
		stateDescList = null;
		m_showObjList = null;
		m_currentStateDesc = null;
		m_isNewData = true;
	}

	private UIStateSnapshot GetOrCreateSnapshot(string stateName)
	{
		UIStateSnapshot uIStateSnapshot = GetStateSnapshot(stateName);
		if (uIStateSnapshot == null)
		{
			uIStateSnapshot = new UIStateSnapshot
			{
				stateName = stateName
			};
			stateList.Add(uIStateSnapshot);
		}
		return uIStateSnapshot;
	}

	private NodeSnapshot CaptureNodeEntry(Transform t, ICaptureDataFactory[] factories = null)
	{
		NodeSnapshot nodeSnapshot = new NodeSnapshot
		{
			root = t,
			transform = new TransformData(),
			rectTransform = new RectTransformData()
		};
		if (t is RectTransform component)
		{
			nodeSnapshot.rectTransform.Capture(component);
		}
		else
		{
			nodeSnapshot.transform.Capture(t);
		}
		List<ICaptureData> list = new List<ICaptureData>();
		ICaptureDataFactory[] array = factories ?? s_captureDataFactories;
		for (int i = 0; i < array.Length; i++)
		{
			ICaptureData captureData = array[i].TryCapture(t);
			CaptureFieldBlockList.Block(typeof(LUIStateController), captureData);
			if (captureData != null)
			{
				list.Add(captureData);
			}
		}
		nodeSnapshot.extendedData = list.ToArray();
		return nodeSnapshot;
	}

	private void ApplySnapshot(UIStateSnapshot snapshot)
	{
		foreach (NodeSnapshot nodeEntry in snapshot.nodeEntries)
		{
			Transform root = nodeEntry.root;
			if (root == null || !IsNodeSelected(root))
			{
				continue;
			}
			if (nodeEntry.rectTransform != null && root is RectTransform component)
			{
				nodeEntry.rectTransform.ApplyTo(component);
			}
			else if (nodeEntry.transform != null)
			{
				nodeEntry.transform.ApplyTo(root);
			}
			if (nodeEntry.extendedData == null)
			{
				continue;
			}
			ICaptureData[] extendedData = nodeEntry.extendedData;
			foreach (ICaptureData captureData in extendedData)
			{
				if (CaptureDataTypeSet.IsCapturable(s_captureDataFactories, captureData))
				{
					captureData.TryApplyTo(root);
				}
			}
		}
	}

	private static List<Transform> GetAllTransforms(Transform root)
	{
		List<Transform> result = new List<Transform>();
		CollectTransforms(root, result);
		return result;
	}

	private static void CollectTransforms(Transform parent, List<Transform> result)
	{
		if (!parent.GetComponent<LUIStateController>())
		{
			result.Add(parent);
			for (int i = 0; i < parent.childCount; i++)
			{
				CollectTransforms(parent.GetChild(i), result);
			}
		}
	}

	public void SetToUIState(string stateName)
	{
		if (IsNewData)
		{
			SetToUIStateNew(stateName);
			return;
		}
		UIStateDesc uIStateDesc = GetUIStateDesc(stateName);
		if (uIStateDesc == null)
		{
			MJLog.LogError("UIStateController: Can't find state {0}", stateName);
		}
		else if (uIStateDesc != m_currentStateDesc)
		{
			GatherAll();
			m_currentStateDesc = uIStateDesc;
			RefreshShowObj();
			RefreshGraphics();
		}
	}

	public UIStateDesc GetUIStateDesc(string stateName)
	{
		for (int i = 0; i < stateDescList.Count; i++)
		{
			if (stateDescList.get_Item(i).stateName == stateName)
			{
				return stateDescList.get_Item(i);
			}
		}
		return null;
	}

	public UIStateDesc GetCurrentUIStateDesc()
	{
		return m_currentStateDesc;
	}

	public void ReGatherAll()
	{
		m_isGathered = false;
		GatherAll();
	}

	private void GatherAll()
	{
		if (!m_isGathered)
		{
			m_isGathered = true;
			GatherShowObj();
			GatherGraphics();
		}
	}

	private void GatherShowObj()
	{
		m_showObjList.Clear();
		foreach (UIStateDesc stateDesc in stateDescList)
		{
			foreach (GameObject showGameObject in stateDesc.showGameObjects)
			{
				if ((bool)showGameObject)
				{
					m_showObjList.Add(showGameObject);
				}
			}
		}
	}

	private void GatherGraphics()
	{
		foreach (UIStateDesc stateDesc in stateDescList)
		{
			foreach (UIStateColorDesc colorDesc in stateDesc.colorDescList)
			{
				colorDesc.targetGraphicList.Clear();
				if ((bool)colorDesc.targetGameObject)
				{
					colorDesc.targetGraphicList.AddRange(colorDesc.targetGameObject.GetComponents<Graphic>());
				}
			}
		}
	}

	private void RefreshShowObj()
	{
		foreach (GameObject showObj in m_showObjList)
		{
			bool flag = m_currentStateDesc.showGameObjects.Contains(showObj);
			if (flag != showObj.activeSelf)
			{
				showObj.SetActive(flag);
			}
		}
	}

	private void RefreshGraphics()
	{
		foreach (UIStateColorDesc colorDesc in m_currentStateDesc.colorDescList)
		{
			foreach (Graphic targetGraphic in colorDesc.targetGraphicList)
			{
				targetGraphic.color = colorDesc.targetColor;
			}
		}
	}
}

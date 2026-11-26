using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LTableView")]
[ExecuteAlways]
public class LTableView : LScrollRect, IUnbindable
{
	public enum CurveMode
	{
		None,
		CutMullRom
	}

	[SerializeField]
	private CurveMode m_CurveMode;

	[SerializeField]
	private RectTransform[] m_controlPoints;

	private RectTransform controlPointRoot;

	private List<Vector3> m_points;

	[SerializeField]
	private int m_segmentsPerSegment = 2000;

	[SerializeField]
	private bool m_showCurveLine;

	[SerializeField]
	[Tooltip("是否启用基于位置的缩放效果")]
	private bool m_EnableScaleEffect;

	[SerializeField]
	[Tooltip("缩放曲线：X=距离(0=中心,1=边缘),Y=缩放")]
	private AnimationCurve m_ScaleCurve = new AnimationCurve(new Keyframe(0f, 1.2f), new Keyframe(1f, 0.8f));

	[SerializeField]
	[Tooltip("是否让中心的cell通过Canvas.sortingOrder显示在最上层（需要 cell 预制体根节点挂 Canvas+GraphicRaycaster）")]
	private bool m_BringCenterCellToFront;

	[SerializeField]
	[Tooltip("中心 cell 的 sortingOrder")]
	private int m_CenterCellSortingOrder = 1;

	[SerializeField]
	[Tooltip("其它 cell 的 sortingOrder")]
	private int m_NormalCellSortingOrder;

	public GetSizeForCellDelegate getCellSizeDelegate;

	public GetCellReuseIdentifierDelegate getCellReuseIdentifierDelegate;

	[SerializeField]
	private RectOffset m_Padding = new RectOffset();

	[SerializeField]
	private bool m_ControlChildWidth;

	[SerializeField]
	private bool m_ControlChildHeight;

	[SerializeField]
	private bool m_ChildForceExpandWidth;

	[SerializeField]
	private bool m_ChildForceExpandHeight;

	[SerializeField]
	private float m_CellSpacing;

	[SerializeField]
	private LTableViewCell[] m_TableViewCells;

	[SerializeField]
	[Min(0f)]
	private int m_EditorPreviewCount = 1;

	[SerializeField]
	[Tooltip("滑动窗口起始吸附到第几个cell索引")]
	public int m_StartSnapOffsetIndex;

	[SerializeField]
	[Tooltip("滑动窗口结束吸附到第几个cell索引(这里应该是n+1，如果最后一个那就是0)")]
	public int m_EndSnapOffsetIndex;

	[SerializeField]
	[Tooltip("吸附到目标索引的时间")]
	private float m_WindowSnapAutoDuration = 0.2f;

	[SerializeField]
	[Tooltip("测试滑动效果")]
	private int m_DebugSnapIndex;

	[SerializeField]
	[Tooltip("滑动到目标索引的时间")]
	private float m_DebugSnapDuration = 0.2f;

	[SerializeField]
	[Tooltip("应用无限列表（收尾相连）")]
	private bool m_EnableLoop;

	private Dictionary<string, LTableViewCell> m_TableViewCellMap;

	[SerializeField]
	private int m_ConstraintCount = 1;

	public LuaTable luaTable;

	private List<int> m_animatingItemList = new List<int>();

	private Action m_CellOnUsedAnimated;

	private string m_DefaultReuseIdentifier;

	private LuaFunction cacheFuncGetItemClsByMapId;

	private LuaFunction cahceGetCellSize;

	private LuaFunction cacheGetIdentify;

	private Dictionary<int, LuaFunction> dicCellName2ToBind = new Dictionary<int, LuaFunction>();

	private Dictionary<int, LuaFunction> dicCellName2UnBind = new Dictionary<int, LuaFunction>();

	protected override RectOffset padding => m_Padding;

	public float cellSpacing
	{
		get
		{
			return m_CellSpacing;
		}
		set
		{
			m_CellSpacing = value;
		}
	}

	public LTableViewCell[] TableViewCellList => m_TableViewCells;

	public bool EnableScaleEffect
	{
		get
		{
			return m_EnableScaleEffect;
		}
		set
		{
			if (m_EnableScaleEffect != value)
			{
				m_EnableScaleEffect = value;
				if (!value)
				{
					ResetCellsScale();
				}
			}
		}
	}

	protected override float contentSpacing => m_CellSpacing;

	protected override void Update()
	{
		if (m_NeedReload)
		{
			InternalRefreshCells(isReload: true, m_ReloadParam_Offset, m_ReloadParam_FillViewRect, m_ReloadParam_Reverse);
			m_NeedReload = false;
			m_NeedRefresh = false;
			curveDirty = true;
		}
		else if (m_NeedRefresh)
		{
			InternalRefreshCells(isReload: false);
			m_NeedReload = false;
			m_NeedRefresh = false;
			curveDirty = true;
		}
	}

	protected override void LateUpdate()
	{
		Vector2 vector = velocity;
		base.LateUpdate();
		if (ShouldRefreshLegacyScaleEffect())
		{
			RefreshCellsScale();
		}
		if (m_CurveMode == CurveMode.CutMullRom && (vector != Vector2.zero || curveDirty))
		{
			curveDirty = false;
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			for (int i = 0; i < m_usingCells.Count; i++)
			{
				RefreshCellPosInCurve(m_usingCells.get_Item(i));
			}
		}
		Vector2 vector2 = CalculateOffset(Vector2.zero);
		if (!m_Dragging && (vector2 != Vector2.zero || velocity != Vector2.zero))
		{
			DealWithSnapWindow();
		}
	}

	protected virtual bool ShouldRefreshLegacyScaleEffect()
	{
		return m_EnableScaleEffect;
	}

	private void ResetCellsScale()
	{
		for (int i = 0; i < m_usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = m_usingCells.get_Item(i);
			if (!(lTableViewCell == null))
			{
				lTableViewCell.transform.localScale = Vector3.one;
			}
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		if (IsActiveDragPointer(eventData))
		{
			if (m_CurveMode == CurveMode.CutMullRom && (m_controlPoints == null || m_controlPoints.Length < 4))
			{
				MJLog.LogError("CutMullRom曲线至少需要四个控制点");
				return;
			}
			base.OnDrag(eventData);
			curveDirty = true;
		}
	}

	public override void OnScroll(PointerEventData eventData)
	{
		if (m_CurveMode == CurveMode.CutMullRom && (m_controlPoints == null || m_controlPoints.Length < 4))
		{
			MJLog.LogError("CutMullRom曲线至少需要四个控制点");
			return;
		}
		base.OnScroll(eventData);
		curveDirty = true;
	}

	private void InitCutCutMullRomRom()
	{
		if (controlPointRoot == null && m_controlPoints != null && m_controlPoints.Length >= 4 && m_controlPoints[0] != null)
		{
			controlPointRoot = m_controlPoints[0].parent as RectTransform;
			int num = (m_controlPoints.Length - 3) * m_segmentsPerSegment;
			for (int i = 0; i < num; i++)
			{
				float t = (float)i / (float)num;
				Vector3 cutMullRomPoint = GetCutMullRomPoint(t);
				m_points.Add(cutMullRomPoint);
			}
		}
	}

	private void RefreshCellPosInCurve(LTableViewCell cell)
	{
		InitCutCutMullRomRom();
		if (!(controlPointRoot == null))
		{
			Transform child = cell.transform.GetChild(0);
			Vector3 localPosition = child.localPosition;
			if (GetCurvePoint(cell.transform.position, out var localPos))
			{
				Vector3 position = controlPointRoot.TransformPoint(localPos);
				child.localPosition = new Vector2(cell.transform.InverseTransformPoint(position).x, localPosition.y);
			}
		}
	}

	protected bool GetCurvePoint(Vector3 worldPos, out Vector3 localPos)
	{
		localPos = Vector3.zero;
		if (controlPointRoot == null)
		{
			return false;
		}
		localPos = controlPointRoot.InverseTransformPoint(worldPos);
		float y = localPos.y;
		for (int i = 0; i < m_points.Count - 1; i++)
		{
			if (m_points.get_Item(i).y <= y && m_points.get_Item(i + 1).y >= y)
			{
				Vector3 a = m_points.get_Item(i);
				Vector3 b = m_points.get_Item(i + 1);
				localPos.x = Vector3.Lerp(a, b, (y - a.y) / (b.y - a.y)).x;
				return true;
			}
		}
		return false;
	}

	public Vector3 GetCutMullRomPoint(float t)
	{
		t = Mathf.Clamp01(t);
		int num = Mathf.Min(Mathf.FloorToInt(t * (float)(m_controlPoints.Length - 3)), m_controlPoints.Length - 4);
		float num2 = t * (float)(m_controlPoints.Length - 3) - (float)num;
		int num3 = num;
		int num4 = num + 1;
		int num5 = num + 2;
		int num6 = num + 3;
		Vector3 localPosition = m_controlPoints[num3].localPosition;
		Vector3 localPosition2 = m_controlPoints[num4].localPosition;
		Vector3 localPosition3 = m_controlPoints[num5].localPosition;
		Vector3 localPosition4 = m_controlPoints[num6].localPosition;
		return 0.5f * ((-localPosition + 3f * localPosition2 - 3f * localPosition3 + localPosition4) * Mathf.Pow(num2, 3f) + (2f * localPosition - 5f * localPosition2 + 4f * localPosition3 - localPosition4) * Mathf.Pow(num2, 2f) + (-localPosition + localPosition3) * num2 + 2f * localPosition2);
	}

	private void RefreshCellsScale()
	{
		if (m_usingCells.Count == 0 || viewport == null || content == null)
		{
			return;
		}
		bool flag = direction == Direction.Horizontal;
		float num = (flag ? viewport.rect.width : viewport.rect.height);
		if (num <= 0f)
		{
			return;
		}
		Vector3 position = viewport.TransformPoint(viewport.rect.center);
		Vector3 vector = content.InverseTransformPoint(position);
		float num2 = (flag ? vector.x : vector.y);
		int closestIdx = -1;
		float num3 = float.MaxValue;
		for (int i = 0; i < m_usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = m_usingCells.get_Item(i);
			if (lTableViewCell == null)
			{
				continue;
			}
			RectTransform rectTransform = lTableViewCell.transform as RectTransform;
			if (!(rectTransform == null))
			{
				Vector3 position2 = rectTransform.TransformPoint(rectTransform.rect.center);
				Vector3 vector2 = content.InverseTransformPoint(position2);
				float num4 = Mathf.Abs((flag ? vector2.x : vector2.y) - num2);
				float time = Mathf.Clamp01(num4 / num);
				float num5 = m_ScaleCurve.Evaluate(time);
				rectTransform.localScale = new Vector3(num5, num5, 1f);
				if (num4 < num3)
				{
					num3 = num4;
					closestIdx = i;
				}
			}
		}
		if (m_BringCenterCellToFront)
		{
			RefreshCellSortingOrder(closestIdx);
		}
	}

	private void RefreshCellSortingOrder(int closestIdx)
	{
		for (int i = 0; i < m_usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = m_usingCells.get_Item(i);
			if (!(lTableViewCell == null))
			{
				Canvas componentInChildren = lTableViewCell.GetComponentInChildren<Canvas>();
				if (!(componentInChildren == null))
				{
					componentInChildren.overrideSorting = true;
					componentInChildren.sortingOrder = ((i == closestIdx) ? m_CenterCellSortingOrder : m_NormalCellSortingOrder);
				}
			}
		}
	}

	private void ResetTableView()
	{
		Mask componentInChildren = base.transform.GetComponentInChildren<Mask>();
		if (componentInChildren == null)
		{
			return;
		}
		RectTransform component = componentInChildren.transform.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.sizeDelta = Vector2.zero;
		component.pivot = Vector2.up;
		viewport = component;
		ContentSizeFitter componentInChildren2 = base.transform.GetComponentInChildren<ContentSizeFitter>();
		if (!(componentInChildren2 == null))
		{
			Transform transform = componentInChildren2.transform;
			while (transform.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(transform.GetChild(0).gameObject);
			}
			RectTransform component2 = transform.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0f, 0.5f);
			component2.anchorMax = new Vector2(0f, 0.5f);
			component2.sizeDelta = new Vector2(200f, 200f);
			component2.pivot = new Vector2(0f, 0.5f);
			content = component2;
			Scrollbar componentInChildren3 = base.transform.GetComponentInChildren<Scrollbar>();
			if (!(componentInChildren3 == null))
			{
				Direction direction = Direction.Horizontal;
				direction = ((componentInChildren3.direction != Scrollbar.Direction.LeftToRight && componentInChildren3.direction != Scrollbar.Direction.RightToLeft) ? Direction.Vertical : Direction.Horizontal);
				scrollbar = componentInChildren3.GetComponent<LScrollbar>();
				base.direction = direction;
				scrollbarVisibility = ScrollbarVisibility.Permanent;
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_TableViewCellMap = new Dictionary<string, LTableViewCell>();
		LTableViewCell[] tableViewCells = m_TableViewCells;
		foreach (LTableViewCell lTableViewCell in tableViewCells)
		{
			if (m_TableViewCellMap.ContainsKey(lTableViewCell.reuseIdentifier))
			{
				Debug.LogError("多个CellPrefab reuseIdentifier重复，请检查CellPrefab reuseIdentifier设置");
			}
			else
			{
				m_TableViewCellMap.Add(lTableViewCell.reuseIdentifier, lTableViewCell);
			}
		}
		if (m_TableViewCells.Length != 0)
		{
			m_DefaultReuseIdentifier = m_TableViewCells[0].reuseIdentifier;
		}
		m_points = new List<Vector3>();
		m_points.Clear();
		getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Combine(getCellSizeDelegate, new GetSizeForCellDelegate(getCellSize));
	}

	protected override void OnDestroy()
	{
		getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Remove(getCellSizeDelegate, new GetSizeForCellDelegate(getCellSize));
		ClearBindings();
		base.OnDestroy();
	}

	protected override float GetSize(LTableViewCell item)
	{
		return GetCellLayoutSize(item) * content.localScale.get_Item((int)direction);
	}

	protected float GetCellLayoutSize(LTableViewCell item)
	{
		float num = contentSpacing;
		if (getCellSizeDelegate != null)
		{
			return num + getCellSizeDelegate(this, item);
		}
		return num + item.GetSize(this).get_Item((int)direction);
	}

	private void InitInEditor()
	{
		if (m_TableViewCellMap != null)
		{
			return;
		}
		m_TableViewCellMap = new Dictionary<string, LTableViewCell>();
		LTableViewCell[] tableViewCells = m_TableViewCells;
		foreach (LTableViewCell lTableViewCell in tableViewCells)
		{
			if (m_TableViewCellMap.ContainsKey(lTableViewCell.reuseIdentifier))
			{
				Debug.LogError("多个CellPrefab reuseIdentifier重复，请检查CellPrefab reuseIdentifier设置");
			}
			else
			{
				m_TableViewCellMap.Add(lTableViewCell.reuseIdentifier, lTableViewCell);
			}
		}
		if (m_TableViewCells.Length != 0)
		{
			m_DefaultReuseIdentifier = m_TableViewCells[0].reuseIdentifier;
		}
	}

	protected override LTableViewCell InstantiateNextItem(int itemIdx, bool isStart)
	{
		LTableViewCell lTableViewCell = null;
		string defaultReuseIdentifier = m_DefaultReuseIdentifier;
		defaultReuseIdentifier = ((getCellReuseIdentifierDelegate == null) ? getCellReuseIdentifier(itemIdx) : getCellReuseIdentifierDelegate(itemIdx));
		if (string.IsNullOrEmpty(defaultReuseIdentifier))
		{
			defaultReuseIdentifier = m_DefaultReuseIdentifier;
		}
		lTableViewCell = GetReusableCell(defaultReuseIdentifier);
		if (lTableViewCell == null)
		{
			if (!m_TableViewCellMap.TryGetValue(defaultReuseIdentifier, out var value))
			{
				Debug.LogError("找不到对应的Cell,请检查reuseIdentifier设置是否正确或者CellPrefab是否存在");
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(value.gameObject, content, worldPositionStays: false);
			lTableViewCell = gameObject.GetComponent<LTableViewCell>();
			CacheItemState(gameObject);
			lTableViewCell.gameObject.hideFlags = HideFlags.DontSave;
			cellOnInstantiateDelegate?.Invoke(lTableViewCell);
		}
		else
		{
			lTableViewCell.transform.SetAsLastSibling();
		}
		OnUseItem(lTableViewCell, isStart, itemIdx);
		RestoreItemState(lTableViewCell.gameObject);
		lTableViewCell.SetData(this, itemIdx);
		CellOnUse(lTableViewCell, isStart, m_DuringRefreshing && m_RefreshingTypeIsReload);
		cellOnUseDelegate?.Invoke(lTableViewCell, isStart, m_DuringRefreshing && m_RefreshingTypeIsReload);
		onCellUse.Invoke(lTableViewCell.id);
		if (m_CurveMode == CurveMode.CutMullRom)
		{
			UniTask.Void(async () =>
			{
				for (int i = 0; i < m_usingCells.Count; i++)
				{
					RefreshCellPosInCurve(m_usingCells.get_Item(i));
				}
			});
		}
		return lTableViewCell;
	}

	public override void CheckLayout()
	{
		if (content == null)
		{
			return;
		}
		HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = content.GetComponent<HorizontalOrVerticalLayoutGroup>();
		if (horizontalOrVerticalLayoutGroup != null && ((direction == Direction.Vertical && horizontalOrVerticalLayoutGroup is HorizontalLayoutGroup) || (direction == Direction.Horizontal && horizontalOrVerticalLayoutGroup is VerticalLayoutGroup)))
		{
			UnityEngine.Object.DestroyImmediate(horizontalOrVerticalLayoutGroup);
			horizontalOrVerticalLayoutGroup = null;
		}
		ContentSizeFitter contentSizeFitter = content.GetComponent<ContentSizeFitter>();
		if (contentSizeFitter == null)
		{
			contentSizeFitter = content.gameObject.AddComponent<ContentSizeFitter>();
		}
		if (direction == Direction.Vertical)
		{
			if (horizontalOrVerticalLayoutGroup == null)
			{
				horizontalOrVerticalLayoutGroup = content.gameObject.AddComponent<VerticalLayoutGroup>();
				horizontalOrVerticalLayoutGroup.childAlignment = TextAnchor.UpperCenter;
			}
			contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		}
		if (direction == Direction.Horizontal)
		{
			if (horizontalOrVerticalLayoutGroup == null)
			{
				horizontalOrVerticalLayoutGroup = content.gameObject.AddComponent<HorizontalLayoutGroup>();
				horizontalOrVerticalLayoutGroup.childAlignment = TextAnchor.MiddleLeft;
			}
			contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
		}
		HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup2 = horizontalOrVerticalLayoutGroup;
		bool childControlWidth = (horizontalOrVerticalLayoutGroup.childControlHeight = false);
		horizontalOrVerticalLayoutGroup2.childControlWidth = childControlWidth;
		HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup3 = horizontalOrVerticalLayoutGroup;
		childControlWidth = (horizontalOrVerticalLayoutGroup.childForceExpandWidth = false);
		horizontalOrVerticalLayoutGroup3.childForceExpandHeight = childControlWidth;
		horizontalOrVerticalLayoutGroup.spacing = m_CellSpacing;
		horizontalOrVerticalLayoutGroup.padding = m_Padding;
		horizontalOrVerticalLayoutGroup.childControlHeight = m_ControlChildHeight;
		horizontalOrVerticalLayoutGroup.childControlWidth = m_ControlChildWidth;
		horizontalOrVerticalLayoutGroup.childForceExpandWidth = m_ChildForceExpandWidth;
		horizontalOrVerticalLayoutGroup.childForceExpandHeight = m_ChildForceExpandHeight;
	}

	protected override int CalcRetainNum()
	{
		return -1;
	}

	protected override float GetExtraFillSize()
	{
		return 0f;
	}

	protected override bool IsLoopingEnabled()
	{
		if (m_EnableLoop)
		{
			return totalCount > 0;
		}
		return false;
	}

	protected override int AdjustSnapTargetIndex(int index)
	{
		int num = Mathf.Max(0, m_StartSnapOffsetIndex);
		int num2 = Mathf.Max(0, m_EndSnapOffsetIndex);
		if (num == 0 && num2 == 0)
		{
			return index;
		}
		if (reverseDirection)
		{
			if (totalCount <= 0)
			{
				return index;
			}
			int max = totalCount - 1 - num;
			int min = ((num2 > 0) ? (totalCount - 1 - num2) : 0);
			return Mathf.Clamp(index, min, max);
		}
		int max2 = ((num2 <= 0) ? totalCount : num2);
		return Mathf.Clamp(index, num, max2);
	}

	private int GetLoopRealId(int id)
	{
		if (!m_EnableLoop || totalCount <= 0)
		{
			return id;
		}
		return Mod(id, totalCount);
	}

	private static int Mod(int value, int mod)
	{
		int num = value % mod;
		if (num >= 0)
		{
			return num;
		}
		return num + mod;
	}

	public void ApplyLoopSettings(bool reload = true)
	{
		if (reload && Application.isPlaying)
		{
			ReloadData(m_ReloadParam_Offset, fillViewRect: true, refreshImmediately: true);
		}
	}

	public void SetLoopDataCount(int dataCount, bool reload = true)
	{
		totalCount = Mathf.Max(0, dataCount);
		ApplyLoopSettings(reload);
	}

	protected override void CellOnUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		base.CellOnUse(cell, isStart, isReload);
		UIBinding component = cell.gameObject.GetComponent<UIBinding>();
		if (luaTable != null)
		{
			int loopRealId = GetLoopRealId(cell.id);
			if (!dicCellName2ToBind.TryGetValue(loopRealId, out var value))
			{
				value = luaTable.Get<LuaFunction>("toBind");
				dicCellName2ToBind.set_Item(loopRealId, value);
			}
			value.Action(luaTable, loopRealId + 1, component);
		}
		m_animatingItemList.Add(cell.id);
		if (m_CellOnUsedAnimated == null)
		{
			m_CellOnUsedAnimated = CellOnUsedAnimated;
		}
		cell.Used(m_animatingItemList.Count, m_ConstraintCount, isStart, m_CellOnUsedAnimated);
	}

	private void CellOnUsedAnimated()
	{
		if (m_animatingItemList.Count > 0)
		{
			m_animatingItemList.RemoveAt(0);
		}
	}

	protected override void CellOnUnuse(LTableViewCell cell)
	{
		base.CellOnUnuse(cell);
		UIBinding component = cell.gameObject.GetComponent<UIBinding>();
		if (luaTable != null)
		{
			int loopRealId = GetLoopRealId(cell.id);
			if (cacheFuncGetItemClsByMapId == null)
			{
				cacheFuncGetItemClsByMapId = luaTable.Get<LuaFunction>("getItemClsByMapId");
			}
			if (!dicCellName2UnBind.TryGetValue(loopRealId, out var value))
			{
				value = luaTable.Get<LuaFunction>("unBind");
				dicCellName2UnBind.set_Item(loopRealId, value);
			}
			value.Action(luaTable, loopRealId + 1, component);
			m_animatingItemList.Remove(cell.id);
		}
	}

	private string getCellReuseIdentifier(int id)
	{
		int loopRealId = GetLoopRealId(id);
		if (luaTable != null)
		{
			if (cacheGetIdentify == null)
			{
				cacheGetIdentify = luaTable.Get<LuaFunction>("getIdentify");
			}
			return cacheGetIdentify.Func<LuaTable, int, string>(luaTable, loopRealId + 1);
		}
		if (m_TableViewCells.Length > loopRealId && loopRealId >= 0)
		{
			return m_TableViewCells[loopRealId].reuseIdentifier;
		}
		return string.Empty;
	}

	private float getCellSize(LScrollRect tableView, LTableViewCell cell)
	{
		if (cahceGetCellSize == null)
		{
			cahceGetCellSize = luaTable?.Get<LuaFunction>("getCellSize");
		}
		if (cahceGetCellSize != null)
		{
			int loopRealId = GetLoopRealId(cell.id);
			float num = cahceGetCellSize.Func<LuaTable, int, float>(luaTable, loopRealId + 1);
			if (num > 0f)
			{
				return num;
			}
			float num2 = 0f;
			if (cell.GetLayoutElementPreferredWidth() == -1f && cell.GetLayoutElementPreferredHeight() == -1f)
			{
				return cell.GetRealSize(tableView).get_Item((int)tableView.direction);
			}
			return cell.GetMinSize(tableView).get_Item((int)tableView.direction);
		}
		if ((tableView.direction == Direction.Horizontal && cell.GetLayoutElementPreferredWidth() <= 0f) || (tableView.direction == Direction.Vertical && cell.GetLayoutElementPreferredHeight() <= 0f))
		{
			return cell.GetRealSize(tableView).get_Item((int)tableView.direction);
		}
		return cell.GetSize(tableView).get_Item((int)tableView.direction);
	}

	public override LuaTable GetItemById(int id)
	{
		if (luaTable == null)
		{
			return null;
		}
		if (cacheFuncGetItemClsByMapId == null)
		{
			cacheFuncGetItemClsByMapId = luaTable.Get<LuaFunction>("getItemClsByMapId");
		}
		int loopRealId = GetLoopRealId(id);
		return cacheFuncGetItemClsByMapId.Func<LuaTable, int, LuaTable>(luaTable, loopRealId + 1);
	}

	public void EditorSnapToIndex()
	{
		if (Application.isPlaying)
		{
			float speed = GetSnapLerp();
			ScrollToCell(m_DebugSnapIndex, speed);
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		if (IsActiveDragPointer(eventData))
		{
			base.OnEndDrag(eventData);
			DealWithSnapWindow();
		}
	}

	public void DealWithSnapWindow()
	{
		if (!snap && (m_StartSnapOffsetIndex > 0 || m_EndSnapOffsetIndex > 0) && IsViewOutofWindow(out var adjustedIndex, out var isSnapStartIndex))
		{
			StopMovement();
			float speed = GetSnapLerp();
			if (m_WindowSnapAutoDuration > 0f)
			{
				float estimatedTravelToIndex = GetEstimatedTravelToIndex(adjustedIndex, isSnapStartIndex);
				speed = Mathf.Max(1f, estimatedTravelToIndex / m_WindowSnapAutoDuration);
			}
			if (isSnapStartIndex)
			{
				ScrollToCell(adjustedIndex, speed);
			}
			else
			{
				ScrollToCell(adjustedIndex, speed, SnapAlign.End);
			}
		}
	}

	private bool IsViewOutofWindow(out int adjustedIndex, out bool isSnapStartIndex)
	{
		isSnapStartIndex = true;
		int snapIndex = GetSnapIndex();
		int snapIndex2 = GetSnapIndex(findFarthest: true);
		int num = AdjustSnapTargetIndex(snapIndex);
		int num2 = AdjustSnapTargetIndex(snapIndex2);
		if (m_StartSnapOffsetIndex > 0 && num > snapIndex)
		{
			adjustedIndex = num;
			return true;
		}
		if (m_EndSnapOffsetIndex > 0 && num2 < snapIndex2)
		{
			adjustedIndex = num2;
			isSnapStartIndex = false;
			return true;
		}
		adjustedIndex = snapIndex;
		return false;
	}

	private float GetEstimatedTravelToIndex(int targetIndex, bool isSnapStartIndex)
	{
		SnapAlign snapAlign = ((!isSnapStartIndex) ? SnapAlign.End : SnapAlign.Start);
		if (TryGetOffsetToAlignIndex(targetIndex, snapAlign, out var offset))
		{
			return Mathf.Abs(offset);
		}
		float sizeWithoutCell = GetSizeWithoutCell();
		if (sizeWithoutCell > 0f)
		{
			int num = (isSnapStartIndex ? GetSnapIndex() : GetSnapIndex(findFarthest: true));
			int num2 = Mathf.Abs(targetIndex - num);
			return Mathf.Max(viewRect.rect.size.get_Item((int)direction), (float)num2 * sizeWithoutCell);
		}
		return viewRect.rect.size.get_Item((int)direction);
	}

	public void ClearBindings()
	{
		foreach (KeyValuePair<int, LuaFunction> item in dicCellName2ToBind)
		{
			item.Value.Dispose();
		}
		foreach (KeyValuePair<int, LuaFunction> item2 in dicCellName2UnBind)
		{
			item2.Value.Dispose();
		}
		dicCellName2ToBind.Clear();
		dicCellName2UnBind.Clear();
		cacheFuncGetItemClsByMapId?.Dispose();
		cahceGetCellSize?.Dispose();
		cacheGetIdentify?.Dispose();
		cacheFuncGetItemClsByMapId = null;
		cahceGetCellSize = null;
		cacheGetIdentify = null;
		luaTable?.Dispose();
		luaTable = null;
	}
}

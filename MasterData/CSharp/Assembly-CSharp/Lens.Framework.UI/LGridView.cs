using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Perf;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.UI;

public class LGridView : LScrollRect, IUnbindable
{
	[SerializeField]
	private LTableViewCell m_Prefab;

	[SerializeField]
	private RectOffset m_Padding = new RectOffset();

	[SerializeField]
	public string CsModuleName;

	[SerializeField]
	private Vector2 m_GridSpacing;

	[SerializeField]
	private int m_ConstraintCount = 1;

	[SerializeField]
	private GridLayoutGroup.Constraint m_Constraint;

	[SerializeField]
	private ContentSizeFitter.FitMode m_HorizontalFit = ContentSizeFitter.FitMode.PreferredSize;

	[SerializeField]
	private ContentSizeFitter.FitMode m_VerticalFit = ContentSizeFitter.FitMode.PreferredSize;

	[SerializeField]
	private bool m_isUseStaticCells;

	private bool m_StaticCellsInitialized;

	private GridLayoutGroup m_GridLayout;

	[SerializeField]
	private GridLayoutGroup.Corner m_StartCorner;

	[SerializeField]
	private TextAnchor m_ChildAlignment;

	private LuaFunction cacheFuncGetItemClsByMapId;

	private LuaFunction cacheFuncToBind;

	private LuaFunction cacheFuncUnBind;

	public LuaTable luaTable;

	private List<int> m_animatingItemList = new List<int>();

	private Action m_CellOnUsedAnimated;

	[Header("缓存清理配置")]
	[SerializeField]
	[Tooltip("是否需要清理缓存")]
	private bool m_needClearCache = true;

	[SerializeField]
	[Tooltip("缓存的最大节点数量 (隐藏+显示)")]
	protected int m_cacheMaxCount;

	[SerializeField]
	[Tooltip("节点隐藏后多久尝试清理（秒）")]
	private float m_cleanupDelay = 60f;

	private GameObject ignoreNode;

	private int m_CleanupCountdownTimerId;

	protected override RectOffset padding => m_Padding;

	public GameObject prefab => m_Prefab.gameObject;

	public RectOffset Padding
	{
		get
		{
			return m_Padding;
		}
		set
		{
			m_Padding = value;
		}
	}

	protected override float contentSpacing => m_GridSpacing.get_Item((int)direction);

	public override int contentConstraintCount
	{
		get
		{
			if (m_Constraint != GridLayoutGroup.Constraint.Flexible)
			{
				return m_ConstraintCount;
			}
			if (content == null)
			{
				return m_ConstraintCount;
			}
			if (m_GridLayout == null || m_GridLayout.transform != content)
			{
				m_GridLayout = content.GetComponent<GridLayoutGroup>();
			}
			if (m_GridLayout == null)
			{
				return m_ConstraintCount;
			}
			int num = ((direction != Direction.Vertical) ? 1 : 0);
			float num2 = content.rect.size.get_Item(num);
			if (num2 <= 0f)
			{
				return m_ConstraintCount;
			}
			float num3 = m_GridLayout.spacing.get_Item(num);
			float num4 = m_GridLayout.cellSize.get_Item(num) + num3;
			if (num4 <= 0f)
			{
				return m_ConstraintCount;
			}
			int num5 = ((num == 0) ? m_GridLayout.padding.horizontal : m_GridLayout.padding.vertical);
			return Mathf.Max(1, Mathf.FloorToInt((num2 - (float)num5 + num3 + 0.001f) / num4));
		}
	}

	public int gridContentConstraint
	{
		get
		{
			return m_ConstraintCount;
		}
		set
		{
			m_ConstraintCount = value;
		}
	}

	public Vector2 gridGridSpacing
	{
		get
		{
			return m_GridSpacing;
		}
		set
		{
			m_GridSpacing = value;
		}
	}

	public int NavigationNum { get; set; }

	public override bool CanScrollForward
	{
		get
		{
			if (NavigationNum == 0 || NavigationNum > totalCount)
			{
				return base.CanScrollForward;
			}
			int num = Mathf.CeilToInt((float)NavigationNum / (float)m_ConstraintCount);
			int num2 = Mathf.Min(itemTypeEnd, NavigationNum);
			if (!disableScroll && NavigationNum > 0)
			{
				return GetLineIndex(num2 - 1) < num - 1;
			}
			return false;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_cacheMaxCount = GetCacheMaxCount();
		if (m_needClearCache && !MemoryCachePolicy.cleanupListCache)
		{
			m_needClearCache = false;
		}
	}

	public override void CheckLayout()
	{
		if (content == null)
		{
			return;
		}
		GridLayoutGroup gridLayoutGroup = content.GetComponent<GridLayoutGroup>();
		if (gridLayoutGroup == null)
		{
			gridLayoutGroup = content.gameObject.AddComponent<GridLayoutGroup>();
		}
		if (direction == Direction.Vertical)
		{
			gridLayoutGroup.constraint = m_Constraint;
			gridLayoutGroup.startAxis = GridLayoutGroup.Axis.Horizontal;
		}
		if (direction == Direction.Horizontal)
		{
			gridLayoutGroup.constraint = m_Constraint;
			gridLayoutGroup.startAxis = GridLayoutGroup.Axis.Vertical;
		}
		m_GridLayout = gridLayoutGroup;
		gridLayoutGroup.childAlignment = m_ChildAlignment;
		if (m_Prefab != null)
		{
			gridLayoutGroup.cellSize = m_Prefab.GetSize(this);
		}
		gridLayoutGroup.spacing = m_GridSpacing;
		if (m_Constraint != GridLayoutGroup.Constraint.Flexible)
		{
			gridLayoutGroup.constraintCount = m_ConstraintCount;
		}
		gridLayoutGroup.padding = m_Padding;
		gridLayoutGroup.hideFlags = HideFlags.DontSaveInEditor;
		gridLayoutGroup.startCorner = m_StartCorner;
		ContentSizeFitter contentSizeFitter = content.GetComponent<ContentSizeFitter>();
		if (contentSizeFitter == null)
		{
			contentSizeFitter = content.gameObject.AddComponent<ContentSizeFitter>();
		}
		contentSizeFitter.horizontalFit = m_HorizontalFit;
		contentSizeFitter.verticalFit = m_VerticalFit;
		if (m_isUseStaticCells && Application.isPlaying && !m_StaticCellsInitialized)
		{
			m_StaticCellsInitialized = true;
			for (int i = 0; i < content.childCount; i++)
			{
				GameObject obj = content.GetChild(i).gameObject;
				CacheItemState(obj);
				ApplyHide(obj);
			}
		}
		else if (m_isUseStaticCells && !Application.isPlaying && EffectiveHideMode == HideMode.Scale)
		{
			for (int j = 0; j < content.childCount; j++)
			{
				GameObject gameObject = content.GetChild(j).gameObject;
				CacheItemState(gameObject);
				gameObject.transform.localScale = m_hiddenScale;
			}
		}
	}

	protected override float GetSize(LTableViewCell item)
	{
		float num = contentSpacing;
		int index = (int)direction;
		return (num + m_Prefab.GetSize(this).get_Item(index)) * content.localScale.get_Item(index);
	}

	protected override float GetSizeWithoutCell()
	{
		float num = contentSpacing;
		int index = (int)direction;
		return num + m_Prefab.GetSize(this).get_Item(index);
	}

	protected override int CalcRetainNum()
	{
		return -1;
	}

	protected override LTableViewCell InstantiateNextItem(int itemIdx, bool isStart)
	{
		LTableViewCell lTableViewCell = GetReusableCell(m_Prefab.reuseIdentifier);
		if (lTableViewCell == null)
		{
			if (itemIdx < content.childCount && m_isUseStaticCells)
			{
				GameObject gameObject = content.GetChild(0).gameObject;
				lTableViewCell = gameObject.GetComponent<LTableViewCell>();
				RestoreItemState(gameObject);
			}
			else
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(m_Prefab.gameObject, content, worldPositionStays: false);
				lTableViewCell = gameObject2.GetComponent<LTableViewCell>();
				CacheItemState(gameObject2);
				cellOnInstantiateDelegate?.Invoke(lTableViewCell);
			}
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
		return lTableViewCell;
	}

	protected override void CellOnUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		base.CellOnUse(cell, isStart, isReload);
		UIBinding component = cell.gameObject.GetComponent<UIBinding>();
		if (luaTable != null)
		{
			if (cacheFuncToBind == null)
			{
				cacheFuncToBind = luaTable.Get<LuaFunction>("toBind");
			}
			cacheFuncToBind.Action(luaTable, cell.id + 1, component);
			m_animatingItemList.Add(cell.id);
			if (m_CellOnUsedAnimated == null)
			{
				m_CellOnUsedAnimated = CellOnUsedAnimated;
			}
			cell.Used(m_animatingItemList.Count, contentConstraintCount, isStart, m_CellOnUsedAnimated);
		}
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
			if (cacheFuncUnBind == null)
			{
				cacheFuncUnBind = luaTable.Get<LuaFunction>("unBind");
			}
			m_animatingItemList.Remove(cell.id);
			cacheFuncUnBind.Action(luaTable, cell.id + 1, component);
		}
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
		return cacheFuncGetItemClsByMapId.Func<LuaTable, int, LuaTable>(luaTable, id + 1);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ClearBindings();
		TimerMgr.instance.Stop(m_CleanupCountdownTimerId);
		m_CleanupCountdownTimerId = 0;
	}

	public void ClearBindings()
	{
		cacheFuncGetItemClsByMapId?.Dispose();
		cacheFuncToBind?.Dispose();
		cacheFuncUnBind?.Dispose();
		cacheFuncGetItemClsByMapId = null;
		cacheFuncToBind = null;
		cacheFuncUnBind = null;
		luaTable?.Dispose();
		luaTable = null;
	}

	protected override void UnUseItemCall()
	{
		base.UnUseItemCall();
		TriggerCleanupCheck();
	}

	private void TriggerCleanupCheck()
	{
		if (m_needClearCache && m_cacheMaxCount != 0)
		{
			TimerMgr.instance.Stop(m_CleanupCountdownTimerId);
			m_CleanupCountdownTimerId = TimerMgr.instance.Once((float d) =>
			{
				TryCleanupHiddenNodes();
			}, m_cleanupDelay);
		}
	}

	private void TryCleanupHiddenNodes()
	{
		if (this == null || transform == null)
		{
			return;
		}
		foreach (LinkedList<LTableViewCell> value in m_reusableCells.Values)
		{
			int num = value.Count - m_cacheMaxCount;
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					GameObject obj = value.First.Value.gameObject;
					value.RemoveFirst();
					ReleaseItemState(obj);
					UnityEngine.Object.Destroy(obj);
				}
			}
		}
	}

	protected int GetCacheMaxCount()
	{
		if (m_cacheMaxCount > 0)
		{
			return m_cacheMaxCount;
		}
		GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			if (component.constraint == GridLayoutGroup.Constraint.FixedColumnCount || component.constraint == GridLayoutGroup.Constraint.FixedRowCount)
			{
				return component.constraintCount;
			}
			return 0;
		}
		return 1;
	}
}

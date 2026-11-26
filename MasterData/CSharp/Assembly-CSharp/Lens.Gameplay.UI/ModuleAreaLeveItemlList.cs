using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

public class ModuleAreaLeveItemlList : UIModule, IUpdateSystem
{
	private enum InteractState
	{
		Idle,
		Hiding,
		Settling,
		Showing
	}

	protected const string LOOP_LIST_VIEW = "loopListView";

	protected const string ANIM = "anim";

	protected LoopListView2 m_loopListView;

	protected Animation m_anim;

	private const string DROP_INFO = "anim_PetArea_drop_info";

	private const string RELEASE_INFO = "anim_PetArea_release_info";

	private const string DROP_CIRCLE = "anim_PetArea_drop_circle";

	private const string RELEASE_CIRCLE = "anim_PetArea_release_circle";

	private const string SFX_NAME = "Play_SFX_System_UI_General_Click";

	private const float SNAP_EPSILON = 0.5f;

	private const float INERTIA_SNAP_SPEED = 120f;

	private InteractState m_state;

	private float m_phaseTime;

	private float m_phaseDuration;

	private int m_selectLevel;

	private int m_targetLevel;

	private int m_areaType;

	private int m_circleLevel = -1;

	private int m_version;

	private bool m_running;

	private bool m_suspended;

	private bool m_closing;

	private bool m_refreshing;

	private bool m_hasExplicitTarget;

	private bool m_snapRequested;

	private int m_stableFrames;

	private int m_stationaryFrames;

	private PointerEventData m_dragEvent;

	private Vector2 m_lastPosition;

	private readonly List<CellAreaLevelItemUIOptions> m_levelOptions = new List<CellAreaLevelItemUIOptions>();

	private readonly Dictionary<int, int> m_levelIndices = new Dictionary<int, int>();

	private TableComponent<CellAreaLevelItem> m_tableLevelItems;

	public Action<int> OnClickSelectCallBack;

	public Action OnBeginDragAction;

	public Action OnEndDragAction;

	private bool CanInteract
	{
		get
		{
			if (m_running && !m_suspended && !m_closing)
			{
				return m_levelIndices.Count > 0;
			}
			return false;
		}
	}

	public bool IsSelectionStable
	{
		get
		{
			if (CanInteract && !m_loopListView.IsDraging && (m_state == InteractState.Idle || m_state == InteractState.Showing))
			{
				return IsCentered(m_selectLevel);
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_loopListView = bind.GetComponent<LoopListView2>("loopListView");
		m_anim = bind.GetComponent<Animation>("anim");
	}

	public override void Created()
	{
		m_tableLevelItems = AddComponent<TableComponent<CellAreaLevelItem>>();
		LoopListViewInitParam loopListViewInitParam = LoopListViewInitParam.CopyDefaultInitParam();
		loopListViewInitParam.mSmoothDumpRate = 0.15f;
		loopListViewInitParam.mSnapFinishThreshold = 0.1f;
		loopListViewInitParam.mSnapVecThreshold = 120f;
		loopListViewInitParam.mItemDefaultWithPaddingSize = 0f;
		m_loopListView.InitListView(loopListViewInitParam);
		m_loopListView.SupportScrollBar = true;
		m_loopListView.OnAddHandle = OnAddCellHandler;
		LoopListView2 loopListView = m_loopListView;
		loopListView.mOnBeginDragActionWithData = (Action<PointerEventData>)Delegate.Combine(loopListView.mOnBeginDragActionWithData, new Action<PointerEventData>(OnBeginDragIng));
		LoopListView2 loopListView2 = m_loopListView;
		loopListView2.mOnEndDragActionWithData = (Action<PointerEventData>)Delegate.Combine(loopListView2.mOnEndDragActionWithData, new Action<PointerEventData>(OnEndDragIng));
		ConfigureInfoAnimation("anim_PetArea_drop_info");
		ConfigureInfoAnimation("anim_PetArea_release_info");
	}

	private void ConfigureInfoAnimation(string clipName)
	{
		AnimationState animationState = m_anim.get_Item(clipName);
		animationState.layer = 1;
		animationState.wrapMode = WrapMode.Once;
	}

	private void OnAddCellHandler(int index, LoopListViewItem2 item)
	{
		if (index >= 0 && index < m_levelOptions.Count)
		{
			CellAreaLevelItem cellAreaLevelItem = m_tableLevelItems.Spawn(item.gameObject, index);
			cellAreaLevelItem.SetOptions(m_levelOptions.get_Item(index));
			cellAreaLevelItem.OnClickItem = OnClickLevelItem;
			RestoreCellPose(cellAreaLevelItem);
		}
	}

	private void RestoreCellPose(CellAreaLevelItem cell)
	{
		int level = cell.GetLevel();
		if (level > 0)
		{
			if (level != m_circleLevel)
			{
				cell.SetCirclePose("anim_PetArea_drop_circle", float.MaxValue, continuePlaying: false);
			}
			else if (m_state == InteractState.Hiding)
			{
				cell.SetCirclePose("anim_PetArea_drop_circle", m_phaseTime, continuePlaying: true);
			}
			else if (m_state == InteractState.Showing)
			{
				cell.SetCirclePose("anim_PetArea_release_circle", m_phaseTime, continuePlaying: true);
			}
			else
			{
				cell.SetCirclePose("anim_PetArea_release_circle", float.MaxValue, continuePlaying: false);
			}
		}
	}

	private void RestoreShownCellPoses()
	{
		foreach (LoopListViewItem2 item in m_loopListView.ItemList)
		{
			RestoreCellPose(m_tableLevelItems.GetCellByObject(item.gameObject));
		}
	}

	private void OnClickLevelItem(int level)
	{
		if (CanInteract)
		{
			SetSelect(level);
		}
	}

	public void SetSelect(int level)
	{
		if (m_running && !m_closing && m_levelIndices.ContainsKey(level) && (!m_hasExplicitTarget || m_targetLevel != level) && (m_hasExplicitTarget || (m_state != InteractState.Idle && m_state != InteractState.Showing) || m_selectLevel != level || m_loopListView.IsDraging || !IsCentered(level)))
		{
			m_targetLevel = level;
			m_hasExplicitTarget = true;
			m_snapRequested = false;
			m_stableFrames = 0;
			m_version++;
			if (!m_suspended)
			{
				BeginTransition();
				RequestSnap();
			}
		}
	}

	private void BeginTransition()
	{
		if (m_state != InteractState.Hiding && m_state != InteractState.Settling)
		{
			m_state = InteractState.Hiding;
			m_phaseTime = 0f;
			m_phaseDuration = m_anim.GetClip("anim_PetArea_drop_info").length;
			PlayInfoAnimation("anim_PetArea_drop_info");
			RestoreShownCellPoses();
		}
	}

	private void OnBeginDragIng(PointerEventData eventData)
	{
		m_dragEvent = eventData;
		if (CanInteract)
		{
			m_version++;
			m_hasExplicitTarget = false;
			m_snapRequested = false;
			m_stableFrames = 0;
			BeginTransition();
			OnBeginDragAction?.Invoke();
		}
	}

	private void OnEndDragIng(PointerEventData eventData)
	{
		m_dragEvent = null;
		if (CanInteract)
		{
			m_stableFrames = 0;
			m_snapRequested = false;
			TryLockInertiaTarget();
			RequestSnap();
			OnEndDragAction?.Invoke();
		}
	}

	private void TryLockInertiaTarget()
	{
		if (!m_hasExplicitTarget && !m_loopListView.IsDraging && !(Mathf.Abs(m_loopListView.ScrollRect.velocity.x) > 120f))
		{
			int nearestLevel = GetNearestLevel();
			if (m_levelIndices.ContainsKey(nearestLevel))
			{
				m_targetLevel = nearestLevel;
				m_hasExplicitTarget = true;
				m_snapRequested = false;
				m_loopListView.ScrollRect.StopMovement();
			}
		}
	}

	private void RequestSnap()
	{
		if (!m_loopListView.IsDraging && m_hasExplicitTarget && !m_snapRequested)
		{
			m_snapRequested = true;
			m_loopListView.SetSnapTargetItemIndex(m_levelIndices.get_Item(m_targetLevel), 6800f);
		}
	}

	private float GetCenterDistance(LoopListViewItem2 item)
	{
		RectTransform cachedRectTransform = item.CachedRectTransform;
		RectTransform viewPortTrans = m_loopListView.ViewPortTrans;
		return viewPortTrans.InverseTransformPoint(cachedRectTransform.TransformPoint(cachedRectTransform.rect.center)).x - viewPortTrans.rect.center.x;
	}

	private bool IsCentered(int level)
	{
		if (!m_levelIndices.TryGetValue(level, out var value))
		{
			return false;
		}
		LoopListViewItem2 shownItemByItemIndex = m_loopListView.GetShownItemByItemIndex(value);
		if (shownItemByItemIndex != null)
		{
			return Mathf.Abs(GetCenterDistance(shownItemByItemIndex)) <= 0.5f;
		}
		return false;
	}

	private int GetNearestLevel()
	{
		float num = float.MaxValue;
		int result = m_selectLevel;
		foreach (LoopListViewItem2 item in m_loopListView.ItemList)
		{
			int itemIndex = item.ItemIndex;
			if (itemIndex >= 0 && itemIndex < m_levelOptions.Count && !m_levelOptions.get_Item(itemIndex).isEmpty)
			{
				float num2 = Mathf.Abs(GetCenterDistance(item));
				if (num2 < num)
				{
					num = num2;
					result = m_levelOptions.get_Item(itemIndex).level;
				}
			}
		}
		return result;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CanInteract || m_refreshing)
		{
			return;
		}
		Vector2 anchoredPosition = m_loopListView.ContainerTrans.anchoredPosition;
		bool flag = !m_loopListView.IsDraging && (anchoredPosition - m_lastPosition).sqrMagnitude <= 0.0001f && m_loopListView.ScrollRect.velocity.sqrMagnitude <= 1f;
		m_lastPosition = anchoredPosition;
		m_stationaryFrames = (flag ? (m_stationaryFrames + 1) : 0);
		if ((m_state == InteractState.Idle || m_state == InteractState.Showing) && (m_loopListView.IsDraging || !IsCentered(m_selectLevel)))
		{
			m_version++;
			m_hasExplicitTarget = false;
			m_snapRequested = false;
			BeginTransition();
		}
		m_phaseTime += deltaTime;
		if (m_state == InteractState.Showing)
		{
			if (m_phaseTime >= m_phaseDuration)
			{
				m_state = InteractState.Idle;
				SampleInfoAnimation("anim_PetArea_release_info");
				RestoreShownCellPoses();
			}
		}
		else
		{
			if (m_state == InteractState.Idle)
			{
				return;
			}
			if (m_state == InteractState.Hiding && m_phaseTime >= m_phaseDuration)
			{
				m_state = InteractState.Settling;
				m_circleLevel = -1;
				SampleInfoAnimation("anim_PetArea_drop_info");
				RestoreShownCellPoses();
			}
			if (m_loopListView.IsDraging)
			{
				m_stableFrames = 0;
				return;
			}
			TryLockInertiaTarget();
			if (m_hasExplicitTarget && m_snapRequested && m_stationaryFrames >= 2 && !IsCentered(m_targetLevel))
			{
				m_snapRequested = false;
			}
			RequestSnap();
			if (!m_hasExplicitTarget)
			{
				int nearestLevel = GetNearestLevel();
				if (!m_levelIndices.ContainsKey(nearestLevel))
				{
					return;
				}
				if (flag && !IsCentered(nearestLevel))
				{
					m_loopListView.SetSnapTargetItemIndex(m_levelIndices.get_Item(nearestLevel), 6800f);
					m_stableFrames = 0;
					return;
				}
				m_targetLevel = nearestLevel;
			}
			m_stableFrames = ((flag && IsCentered(m_targetLevel)) ? (m_stableFrames + 1) : 0);
			if (m_state == InteractState.Settling && m_stableFrames >= 2)
			{
				CommitSelection();
			}
		}
	}

	private void CommitSelection()
	{
		int version = m_version;
		m_selectLevel = m_targetLevel;
		m_hasExplicitTarget = false;
		m_snapRequested = false;
		m_circleLevel = m_selectLevel;
		m_state = InteractState.Showing;
		m_phaseTime = 0f;
		m_phaseDuration = Mathf.Max(m_anim.GetClip("anim_PetArea_release_info").length, GetCircleDuration());
		RefreshCellSelectState();
		OnClickSelectCallBack?.Invoke(m_selectLevel);
		if (version == m_version && CanInteract && m_state == InteractState.Showing)
		{
			PlayInfoAnimation("anim_PetArea_release_info");
			RestoreShownCellPoses();
		}
	}

	private float GetCircleDuration()
	{
		LoopListViewItem2 shownItemByItemIndex = m_loopListView.GetShownItemByItemIndex(m_levelIndices.get_Item(m_selectLevel));
		if (!(shownItemByItemIndex == null))
		{
			return m_tableLevelItems.GetCellByObject(shownItemByItemIndex.gameObject).GetCircleDuration("anim_PetArea_release_circle");
		}
		return 0f;
	}

	private void PlayInfoAnimation(string clipName)
	{
		m_anim.Stop("anim_PetArea_drop_info");
		m_anim.Stop("anim_PetArea_release_info");
		m_anim.get_Item(clipName).time = 0f;
		m_anim.Play(clipName, PlayMode.StopSameLayer);
	}

	private void SampleInfoAnimation(string clipName)
	{
		m_anim.Stop("anim_PetArea_drop_info");
		m_anim.Stop("anim_PetArea_release_info");
		AnimationClip clip = m_anim.GetClip(clipName);
		clip.SampleAnimation(m_anim.gameObject, clip.length);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_suspended && !m_closing)
		{
			m_suspended = false;
			m_lastPosition = m_loopListView.ContainerTrans.anchoredPosition;
			m_stableFrames = 0;
			if (m_hasExplicitTarget || !IsCentered(m_selectLevel))
			{
				m_state = InteractState.Settling;
				m_circleLevel = -1;
				SampleInfoAnimation("anim_PetArea_drop_info");
				m_snapRequested = false;
				RequestSnap();
			}
			else
			{
				m_state = InteractState.Idle;
				m_circleLevel = m_selectLevel;
				SampleInfoAnimation("anim_PetArea_release_info");
			}
			RestoreShownCellPoses();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		SuspendInteraction();
	}

	private void SuspendInteraction()
	{
		m_version++;
		m_suspended = true;
		m_snapRequested = false;
		m_stableFrames = 0;
		PointerEventData eventData = m_dragEvent ?? new PointerEventData(EventSystem.current);
		m_loopListView.ScrollRect.OnEndDrag(eventData);
		m_loopListView.OnEndDrag(eventData);
		m_loopListView.ScrollRect.StopMovement();
		m_stationaryFrames = 0;
		m_anim.Stop("anim_PetArea_drop_info");
		m_anim.Stop("anim_PetArea_release_info");
	}

	public void BeginClose()
	{
		m_closing = true;
		SuspendInteraction();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_running = false;
		m_version++;
		OnClickSelectCallBack = null;
		OnBeginDragAction = null;
		OnEndDragAction = null;
		m_loopListView.OnAddHandle = null;
		LoopListView2 loopListView = m_loopListView;
		loopListView.mOnBeginDragActionWithData = (Action<PointerEventData>)Delegate.Remove(loopListView.mOnBeginDragActionWithData, new Action<PointerEventData>(OnBeginDragIng));
		LoopListView2 loopListView2 = m_loopListView;
		loopListView2.mOnEndDragActionWithData = (Action<PointerEventData>)Delegate.Remove(loopListView2.mOnEndDragActionWithData, new Action<PointerEventData>(OnEndDragIng));
	}

	private void RefreshCellSelectState()
	{
		foreach (CellAreaLevelItemUIOptions levelOption in m_levelOptions)
		{
			levelOption.isSelected = !levelOption.isEmpty && levelOption.level == m_selectLevel;
		}
	}

	public void SetAreaLevelData(int areaType, int level, bool immediate = false)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		List<int> kiboDuelAreaLevelIds = store.GetKiboDuelAreaLevelIds(areaType);
		bool flag = m_running && m_areaType == areaType && kiboDuelAreaLevelIds != null && kiboDuelAreaLevelIds.Count - 1 == m_levelIndices.Count;
		if (flag)
		{
			for (int i = 1; i < kiboDuelAreaLevelIds.Count; i++)
			{
				if (!m_levelIndices.TryGetValue(kiboDuelAreaLevelIds.get_Item(i), out var value) || value != i + 1)
				{
					flag = false;
					break;
				}
			}
		}
		m_refreshing = true;
		try
		{
			if (!flag)
			{
				m_version++;
				m_areaType = areaType;
				m_levelOptions.Clear();
				m_levelIndices.Clear();
				AddEmptyToListData(2);
				if (kiboDuelAreaLevelIds != null)
				{
					for (int j = 1; j < kiboDuelAreaLevelIds.Count; j++)
					{
						m_levelIndices.Add(kiboDuelAreaLevelIds.get_Item(j), m_levelOptions.Count);
						m_levelOptions.Add(new CellAreaLevelItemUIOptions
						{
							level = kiboDuelAreaLevelIds.get_Item(j),
							areaType = areaType
						});
					}
				}
				AddEmptyToListData(2);
				if (!m_levelIndices.ContainsKey(level) && m_levelIndices.Count > 0)
				{
					level = m_levelOptions.get_Item(2).level;
				}
				m_selectLevel = level;
				m_targetLevel = level;
				m_state = InteractState.Idle;
				m_circleLevel = ((m_levelIndices.Count > 0) ? level : (-1));
				m_hasExplicitTarget = false;
				m_snapRequested = false;
				m_closing = false;
				m_running = true;
			}
			foreach (CellAreaLevelItemUIOptions levelOption in m_levelOptions)
			{
				if (!levelOption.isEmpty)
				{
					levelOption.rewardStatus = store.GetAreaLevelStatus(areaType, levelOption.level);
				}
			}
			RefreshCellSelectState();
			if (!flag)
			{
				m_loopListView.SetListItemCount(m_levelOptions.Count);
			}
			m_loopListView.RefreshAllShownItem();
			if (!flag && m_levelIndices.Count > 0)
			{
				m_loopListView.MovePanelToItemIndex(m_levelIndices.get_Item(level), m_loopListView.ViewPortTrans.rect.width * 0.5f);
				m_loopListView.SetSnapTargetItemIndex(m_levelIndices.get_Item(level));
				m_loopListView.FinishSnapImmediately();
				SampleInfoAnimation("anim_PetArea_release_info");
				RestoreShownCellPoses();
			}
			m_lastPosition = m_loopListView.ContainerTrans.anchoredPosition;
		}
		finally
		{
			m_refreshing = false;
		}
	}

	private void AddEmptyToListData(int count)
	{
		for (int i = 0; i < count; i++)
		{
			m_levelOptions.Add(new CellAreaLevelItemUIOptions
			{
				isEmpty = true
			});
		}
	}

	public void SetPrevLevel()
	{
		Navigate(-1);
	}

	public void SetNextLevel()
	{
		Navigate(1);
	}

	private void Navigate(int direction)
	{
		if (!CanInteract)
		{
			return;
		}
		int key = (m_hasExplicitTarget ? m_targetLevel : m_selectLevel);
		if (m_levelIndices.TryGetValue(key, out var value))
		{
			int num = Mathf.Clamp(value + direction, 2, m_levelOptions.Count - 3);
			if (num != value)
			{
				SetSelect(m_levelOptions.get_Item(num).level);
				AudioManager.Play("Play_SFX_System_UI_General_Click");
			}
		}
	}
}

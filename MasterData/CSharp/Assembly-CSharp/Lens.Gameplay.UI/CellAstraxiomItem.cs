using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAstraxiomItem : UIModule
{
	protected const string TEXT_LV = "text_lv";

	protected const string FRONT = "front";

	protected const string REWARD_HOR_LIST = "rewardHorList";

	protected const string COMPLETE = "complete";

	protected const string CURRENT_PROGRESS_VALUE = "currentProgressValue";

	protected const string TARGET_PROGRESS_VALUE = "targetProgressValue";

	protected const string IMG_BG = "img_bg";

	protected const string IMG_LINE_LONG = "imgLine_long";

	protected const string IMG_LINE_SHORT = "imgLine_short";

	protected const string IMG_ARROW = "imgArrow";

	protected const string BIG_NUB_COLOR = "bigNub_color";

	protected const string IMG_LINE_LONG_COLOR = "imgLine_long_color";

	protected const string IMG_LINE_SHORT_COLOR = "imgLine_short_color";

	protected LTextMeshProUGUIBinderWrap<string> m_textLv;

	protected LImageBinderWrapFloat m_front;

	protected LTableViewBinderWrapTable m_rewardHorList;

	protected GameObjectBinderWrapBool m_complete;

	protected LTextMeshProUGUIBinderWrap<string> m_currentProgressValue;

	protected LTextMeshProUGUIBinderWrap<string> m_targetProgressValue;

	protected LImageBinderWrap<string> m_imgBg;

	protected GameObjectBinderWrapBool m_imgLineLong;

	protected GameObjectBinderWrapBool m_imgLineShort;

	protected LImageBinderWrap<string> m_imgArrow;

	protected LTextMeshProUGUIBinderWrapColor m_bigNubColor;

	protected LImageBinderWrapColor m_imgLineLongColor;

	protected LImageBinderWrapColor m_imgLineShortColor;

	private UnityAction<GameObject, int, bool, CellBasicItem> m_rewardHorList_CellBasicItem_action;

	private TableComponent<CellBasicItem> m_rewardHorListCellBasicItemTable;

	protected const string BTN_GAMEPAD = "btn_gamepad";

	protected LButton m_btnGamepad;

	private const string TIMER_OPEN_RECEIVED = "astraxiomCellReceived";

	private const string TIMER_PROGRESS_ANIM = "astraxiomCellProgressAnim";

	private const float RECEIVED_DELAY = 0.2f;

	private List<RewardData> m_dataList;

	private TDExploreOculus m_config;

	private AstraxiomStore m_store;

	private AstraxiomCellAnimationPose m_animationPose;

	private int m_index;

	private bool m_hasSnapshot;

	private bool m_forcedCompleted;

	private bool m_suppressReceived;

	private bool m_hideCompleteDuringAnim;

	private bool m_deferCompleteMaskUntilRefresh;

	private bool m_hasTransitionProgress;

	private float m_transitionProgress;

	private AstraxiomProgressSnapshot m_snapshot;

	private LTableViewCell m_outerTableViewCell;

	private bool m_rewardListPausedForPool;

	public int PresentationVersion { get; private set; }

	public bool IsSubmitAnimationPlaying { get; private set; }

	private void AddrewardHorListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellBasicItem1")
		{
			CellBasicItem arg = m_rewardHorListCellBasicItemTable.Spawn(go, index);
			m_rewardHorList_CellBasicItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnGamepad = bind.GetComponent<LButton>("btn_gamepad");
		m_textLv = new LTextMeshProUGUIBinderWrap<string>("text_lv", bind);
		m_front = new LImageBinderWrapFloat("front", bind);
		m_rewardHorList = new LTableViewBinderWrapTable("rewardHorList", bind);
		m_complete = new GameObjectBinderWrapBool("complete", bind);
		m_currentProgressValue = new LTextMeshProUGUIBinderWrap<string>("currentProgressValue", bind);
		m_targetProgressValue = new LTextMeshProUGUIBinderWrap<string>("targetProgressValue", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgLineLong = new GameObjectBinderWrapBool("imgLine_long", bind);
		m_imgLineShort = new GameObjectBinderWrapBool("imgLine_short", bind);
		m_imgArrow = new LImageBinderWrap<string>("imgArrow", bind);
		m_bigNubColor = new LTextMeshProUGUIBinderWrapColor("bigNub_color", bind);
		m_imgLineLongColor = new LImageBinderWrapColor("imgLine_long_color", bind);
		m_imgLineShortColor = new LImageBinderWrapColor("imgLine_short_color", bind);
		m_rewardHorListCellBasicItemTable = AddComponent<TableComponent<CellBasicItem>>();
		m_rewardHorList.SetOnAddAction(AddrewardHorListAction);
	}

	private void ResetPresentation()
	{
		PresentationVersion++;
		IsSubmitAnimationPlaying = false;
		StopTimer("astraxiomCellReceived");
		StopTimer("astraxiomCellProgressAnim");
		m_animationPose?.Stop();
		m_forcedCompleted = false;
		m_suppressReceived = false;
		m_hideCompleteDuringAnim = false;
		m_hasTransitionProgress = false;
		m_transitionProgress = 0f;
		m_deferCompleteMaskUntilRefresh = false;
	}

	public override void Created()
	{
		m_rewardHorList_CellBasicItem_action = OnItemRewardAdd;
		m_animationPose = new AstraxiomCellAnimationPose(gameObject);
		m_store = StoreManager.GetStore<AstraxiomStore>();
		m_outerTableViewCell = gameObject.GetComponent<LTableViewCell>();
		if (m_outerTableViewCell != null)
		{
			m_outerTableViewCell.cellUseCallback += OnOuterCellUsed;
			m_outerTableViewCell.cellUnuseCallback += OnOuterCellUnused;
		}
		m_btnGamepad.onSelected.AddListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.AddListener(OnDeselectGamepad);
	}

	public override void Destroy()
	{
		ResetPresentation();
		if (m_outerTableViewCell != null)
		{
			m_outerTableViewCell.cellUseCallback -= OnOuterCellUsed;
			m_outerTableViewCell.cellUnuseCallback -= OnOuterCellUnused;
		}
		m_btnGamepad.onSelected.RemoveListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.RemoveListener(OnDeselectGamepad);
		base.Destroy();
	}

	public void SetDataContent(TDExploreOculus config, List<RewardData> rewardList, int index, AstraxiomProgressSnapshot? snapshot = null)
	{
		bool num = m_config == null || m_config.regionid != config.regionid || m_config.lv != config.lv;
		bool flag = ResumeRewardListForUse();
		if (num || flag || !IsSubmitAnimationPlaying)
		{
			ResetPresentation();
		}
		m_config = config;
		m_dataList = rewardList ?? new List<RewardData>();
		m_index = index;
		m_hasSnapshot = snapshot.HasValue && snapshot.Value.RegionId == config.regionid;
		if (m_hasSnapshot)
		{
			m_snapshot = snapshot.Value;
		}
		m_textLv.Value = TDWordsTable.Get("oculus_area_tips_04", m_config.lv.ToString());
		if ((num | flag) || m_rewardHorList.Count != m_dataList.Count)
		{
			m_rewardHorList.Count = m_dataList.Count;
		}
		RefreshState();
	}

	private void OnOuterCellUsed(int visibleIdx, int constraint, bool start, Action animCallback)
	{
		LTableView lTableView = m_rewardHorList?.Value;
		if (lTableView != null && !lTableView.enabled)
		{
			lTableView.enabled = true;
		}
		ResetRewardListScroll();
		animCallback?.Invoke();
	}

	private void OnOuterCellUnused()
	{
		ResetPresentation();
		LTableView lTableView = m_rewardHorList?.Value;
		if (!(lTableView == null))
		{
			ResetRewardListScroll();
			lTableView.enabled = false;
			m_rewardListPausedForPool = true;
		}
	}

	private bool ResumeRewardListForUse()
	{
		bool rewardListPausedForPool = m_rewardListPausedForPool;
		LTableView lTableView = m_rewardHorList?.Value;
		if (lTableView == null)
		{
			return rewardListPausedForPool;
		}
		if (!lTableView.enabled)
		{
			lTableView.enabled = true;
		}
		m_rewardListPausedForPool = false;
		ResetRewardListScroll();
		return rewardListPausedForPool;
	}

	private void ResetRewardListScroll()
	{
		LTableView lTableView = m_rewardHorList?.Value;
		if (!(lTableView == null))
		{
			lTableView.StopMovement();
			lTableView.velocity = Vector2.zero;
			if (lTableView.content != null)
			{
				lTableView.content.anchoredPosition = Vector2.zero;
			}
		}
	}

	private void OnItemRewardAdd(GameObject obj, int index, bool isAnimation, CellBasicItem cell)
	{
		if (cell != null && m_dataList != null && index >= 0 && index < m_dataList.Count)
		{
			RewardData rewardData = m_dataList.get_Item(index);
			cell.SetDataContent(new CellBasicItemParams
			{
				hasGet = GetRewardsHasGet(),
				itemType = rewardData.itemType,
				itemId = rewardData.itemId,
				itemNum = rewardData.itemNum,
				qualityLineActive = true
			}, -1);
		}
	}

	public void ApplySnapshot(AstraxiomProgressSnapshot snapshot)
	{
		if (!(m_config == null) && snapshot.RegionId == m_config.regionid)
		{
			ResetPresentation();
			m_snapshot = snapshot;
			m_hasSnapshot = true;
			RefreshState();
		}
	}

	public void ApplyStoreState()
	{
		if (!(m_config == null) && m_store != null)
		{
			ResetPresentation();
			m_hasSnapshot = false;
			RefreshState();
		}
	}

	public void SetTransitionProgress(float currentProgress)
	{
		if (!(m_config == null) && m_store != null)
		{
			m_forcedCompleted = false;
			m_suppressReceived = false;
			m_hideCompleteDuringAnim = false;
			m_hasTransitionProgress = true;
			m_transitionProgress = currentProgress;
			ApplyVisualState(EAstraxiomState.InProgress, currentProgress);
		}
	}

	public void PlayStageUnlockAnim(float speedMultiplier)
	{
		if (!(m_config == null))
		{
			StopTimer("astraxiomCellReceived");
			StopTimer("astraxiomCellProgressAnim");
			IsSubmitAnimationPlaying = false;
			m_forcedCompleted = true;
			m_suppressReceived = true;
			m_hideCompleteDuringAnim = true;
			m_deferCompleteMaskUntilRefresh = true;
			m_hasTransitionProgress = false;
			RefreshState();
			float num = Mathf.Max(0.1f, speedMultiplier);
			if (m_animationPose == null || !m_animationPose.PlayUnlock(num))
			{
				m_suppressReceived = false;
				m_hideCompleteDuringAnim = false;
				RefreshState();
			}
			else
			{
				IsSubmitAnimationPlaying = true;
				NewOrResetTimer("astraxiomCellReceived", OnTimerOpenReceived, 0.2f / num);
				NewOrResetTimer("astraxiomCellProgressAnim", OnTimerProgressAnimEnd, 0f, -1);
			}
		}
	}

	public void PlayStageProgressAnim(float speedMultiplier)
	{
		if (!(m_config == null))
		{
			StopTimer("astraxiomCellReceived");
			StopTimer("astraxiomCellProgressAnim");
			IsSubmitAnimationPlaying = false;
			m_forcedCompleted = false;
			m_suppressReceived = false;
			m_hideCompleteDuringAnim = false;
			float speedMultiplier2 = Mathf.Max(0.1f, speedMultiplier);
			if (m_animationPose == null || !m_animationPose.PlayUnlock(speedMultiplier2))
			{
				RefreshState();
				return;
			}
			IsSubmitAnimationPlaying = true;
			NewOrResetTimer("astraxiomCellProgressAnim", OnTimerProgressAnimEnd, 0f, -1);
		}
	}

	private void OnTimerOpenReceived(float _)
	{
		m_suppressReceived = false;
		SetRewardReceived(received: true);
	}

	private void OnTimerProgressAnimEnd(float _)
	{
		if (m_animationPose == null || !m_animationPose.IsUnlockPlaying)
		{
			StopTimer("astraxiomCellProgressAnim");
			IsSubmitAnimationPlaying = false;
			m_hideCompleteDuringAnim = false;
			RefreshState();
		}
	}

	public int GetStageLv()
	{
		if (!(m_config == null) && !(m_outerTableViewCell == null) && m_outerTableViewCell.id == m_index)
		{
			return m_config.lv;
		}
		return 0;
	}

	private EAstraxiomState GetDisplayedState(out int submitted)
	{
		submitted = 0;
		if (m_forcedCompleted)
		{
			return EAstraxiomState.Completed;
		}
		int num;
		if (m_hasSnapshot)
		{
			num = m_snapshot.CurrentLv;
			if (m_config.lv == num)
			{
				submitted = m_snapshot.CurrentStageSubmitted;
			}
		}
		else
		{
			num = m_store.GetCurrentLvByRegionid(m_config.regionid);
			if (m_config.lv == num)
			{
				submitted = m_store.GetCurrentSubmitAstraxiomNum(m_config.regionid, num);
			}
		}
		if (m_config.lv < num)
		{
			return EAstraxiomState.Completed;
		}
		if (m_config.lv == num)
		{
			return EAstraxiomState.InProgress;
		}
		return EAstraxiomState.NotUnlocked;
	}

	private bool GetRewardsHasGet()
	{
		if (m_suppressReceived || m_config == null)
		{
			return false;
		}
		int submitted;
		return GetDisplayedState(out submitted) == EAstraxiomState.Completed;
	}

	private void RefreshState()
	{
		if (m_config == null || m_store == null)
		{
			return;
		}
		EAstraxiomState eAstraxiomState = GetDisplayedState(out var submitted);
		int num;
		if (m_hasTransitionProgress)
		{
			num = ((!m_forcedCompleted) ? 1 : 0);
			if (num != 0)
			{
				eAstraxiomState = EAstraxiomState.InProgress;
			}
		}
		else
		{
			num = 0;
		}
		EAstraxiomState state = (m_hideCompleteDuringAnim ? EAstraxiomState.InProgress : eAstraxiomState);
		if (!IsSubmitAnimationPlaying)
		{
			m_animationPose?.ApplyStablePose(state);
		}
		if (num != 0)
		{
			ApplyVisualState(EAstraxiomState.InProgress, m_transitionProgress);
		}
		else
		{
			ApplyVisualState(eAstraxiomState, submitted);
		}
		SetRewardReceived(!m_suppressReceived && eAstraxiomState == EAstraxiomState.Completed);
	}

	private void ApplyVisualState(EAstraxiomState state, float submitted)
	{
		ColorUtility.TryParseHtmlString((state == EAstraxiomState.InProgress) ? "#c68529" : "#5d4c37", out var color);
		m_bigNubColor.Value = color;
		ColorUtility.TryParseHtmlString("#FCCD97", out var color2);
		ColorUtility.TryParseHtmlString("#C5BCB0", out var color3);
		color3.a = 0.8f;
		Color value = ((state == EAstraxiomState.NotUnlocked) ? color3 : color2);
		m_complete.Value = !m_hideCompleteDuringAnim && !m_deferCompleteMaskUntilRefresh && state == EAstraxiomState.Completed;
		if (m_index == 0)
		{
			m_imgLineLong.Value = false;
			m_imgLineShort.Value = true;
			m_imgLineShortColor.Value = value;
		}
		else
		{
			m_imgLineShort.Value = false;
			m_imgLineLong.Value = true;
			m_imgLineLongColor.Value = value;
		}
		int num = m_store.GetStageRequiredNum(m_config.regionid, m_config.lv);
		if (num <= 0)
		{
			num = 1;
		}
		float num2 = ((state == EAstraxiomState.Completed) ? ((float)num) : Mathf.Clamp(submitted, 0f, num));
		m_currentProgressValue.Value = Mathf.RoundToInt(num2).ToString();
		m_targetProgressValue.Value = ZString.Format("/{0}", num.ToString());
		m_front.Value = num2 / (float)num;
	}

	private void SetRewardReceived(bool received)
	{
		if (m_dataList == null)
		{
			return;
		}
		for (int i = 0; i < m_dataList.Count; i++)
		{
			if (m_rewardHorListCellBasicItemTable.TryGetCell(i, out var cell))
			{
				cell?.SetReceived(received);
			}
		}
	}

	private void OnSelectGamepad()
	{
		navigationBinding.enabled = true;
		inputActionBinding.enabled = true;
	}

	private void OnDeselectGamepad()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			navigationBinding.enabled = false;
			inputActionBinding.enabled = false;
		}
	}
}

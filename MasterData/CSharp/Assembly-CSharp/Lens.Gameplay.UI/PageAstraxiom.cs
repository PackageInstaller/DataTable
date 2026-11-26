using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Manager.Reward;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAstraxiom")]
public class PageAstraxiom : Page
{
	private enum ESubmitBtnState
	{
		Normal,
		Lack,
		Disabled
	}

	protected const string BTN_CLOSE = "btnClose";

	protected const string ASTRAXIOM_ICON = "astraxiomIcon";

	protected const string TEXT_MESH_PRO_DESC = "textMeshProDesc";

	protected const string TEXT_MESH_PRO_NUM = "textMeshPro_Num";

	protected const string CELL_HOR_TABLE_VIEW = "cellHorTableView";

	protected const string SUBMIT_BTN = "submitBtn";

	protected const string BTN_NAME = "btnName";

	protected const string SUBMIT_BTN_INTERACTABLE = "submitBtn_interactable";

	protected const string MASK_BTN = "maskBtn";

	protected const string MASK_BTN_OBJ = "maskBtn_obj";

	protected const string TABLE_VIEW_MASK = "tableViewMask";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LImageBinderWrap<string> m_astraxiomIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_textMeshProDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_textMeshProNum;

	protected LTableViewBinderWrapTable m_cellHorTableView;

	protected LButtonBinderWrap<UnityAction> m_submitBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_btnName;

	protected LButtonBinderWrapBool m_submitBtnInteractable;

	protected LButtonBinderWrap<UnityAction> m_maskBtn;

	protected GameObjectBinderWrapBool m_maskBtnObj;

	protected GameObjectBinderWrapBool m_tableViewMask;

	private UnityAction<GameObject, int, bool, CellAstraxiomItem> m_cellHorTableView_CellAstraxiomItem_action;

	private TableComponent<CellAstraxiomItem> m_cellHorTableViewCellAstraxiomItemTable;

	protected const string SUBMIT_ANIM = "submitAnim";

	protected Animation m_submitAnim;

	private const string ANIM_SUBMIT = "anim_astraxiomIcon_submit";

	private const float ANIMATION_SPEED_MULTIPLIER = 1f;

	private const float BASE_CELL_ANIM_INTERVAL = 0.2f;

	private const float BASE_PROGRESS_ANIM_DURATION = 0.2f;

	private const float REWARD_POPUP_DELAY_SECONDS = 2f;

	private const float SUBMIT_BTN_GRAY_FACTOR = 0.5f;

	private const string REWARD_AREA_NAME = "AreaReward";

	private AudioSourceWrap m_PlayingWrap;

	protected bool m_canPlayAudio;

	private List<TDExploreOculus> m_configs;

	private readonly List<CellBasicItemParams> m_pendingRewards = new List<CellBasicItemParams>();

	private AstraxiomStore m_store;

	private int m_regionId;

	private int m_requestId;

	private int m_pageSessionId;

	private int m_activeSequenceId;

	private bool m_isOpen;

	private bool m_requestPending;

	private bool m_sequenceRunning;

	private bool m_rewardDataReady;

	private bool m_needLocateOnOpen;

	private bool m_hasDisplaySnapshot;

	private float m_submitStartedAtRealtime;

	private AstraxiomProgressSnapshot m_displaySnapshot;

	private CancellationTokenSource m_submitAnimCts;

	private void AddcellHorTableViewAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellAstraxiomItem")
		{
			CellAstraxiomItem arg = m_cellHorTableViewCellAstraxiomItemTable.Spawn(go, index);
			m_cellHorTableView_CellAstraxiomItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_submitAnim = bind.GetComponent<Animation>("submitAnim");
		m_btnClose = new LButtonBinderWrap<UnityAction>("btnClose", bind);
		m_astraxiomIcon = new LImageBinderWrap<string>("astraxiomIcon", bind);
		m_textMeshProDesc = new LTextMeshProUGUIBinderWrap<string>("textMeshProDesc", bind);
		m_textMeshProNum = new LTextMeshProUGUIBinderWrap<string>("textMeshPro_Num", bind);
		m_cellHorTableView = new LTableViewBinderWrapTable("cellHorTableView", bind);
		m_submitBtn = new LButtonBinderWrap<UnityAction>("submitBtn", bind);
		m_btnName = new LTextMeshProUGUIBinderWrap<string>("btnName", bind);
		m_submitBtnInteractable = new LButtonBinderWrapBool("submitBtn_interactable", bind);
		m_maskBtn = new LButtonBinderWrap<UnityAction>("maskBtn", bind);
		m_maskBtnObj = new GameObjectBinderWrapBool("maskBtn_obj", bind);
		m_tableViewMask = new GameObjectBinderWrapBool("tableViewMask", bind);
		m_cellHorTableViewCellAstraxiomItemTable = AddComponent<TableComponent<CellAstraxiomItem>>();
		m_cellHorTableView.SetOnAddAction(AddcellHorTableViewAction);
	}

	public override void Created()
	{
		m_store = StoreManager.GetStore<AstraxiomStore>();
		m_tableViewMask.Value = false;
		m_btnClose.Add = ClosePage;
		m_cellHorTableView_CellAstraxiomItem_action = OnCellAstraxiomItemAdd;
		m_submitBtn.Add = SubmitAstraxiom;
		m_maskBtn.Add = OnMaskBtnClick;
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnGameReconnected);
		m_regionId = AzurWorld.areaManager.GetMapSceneId();
		RefreshSubmitBtnState();
		AudioManager.Play("Play_SFX_System_UI_General_Parchment_Open_L2", CameraManager.mainCamera.gameObject);
	}

	public override void Destroy()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnGameReconnected);
		base.Destroy();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_isOpen = true;
		m_pageSessionId++;
		m_regionId = AzurWorld.areaManager.GetMapSceneId();
		EventAdapter<EAstraxiomEvent>.GetInstance().RegisterEvent(EAstraxiomEvent.DataSynced, OnDataSynced);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChange);
		m_needLocateOnOpen = true;
		RefreshAll(reloadList: true);
		AddEvent();
	}

	private void AddEvent()
	{
		inputActionBinding?.RegisterInputIconBindCondition("Default", EIconInputType.Key, "ESubmit", (string area, EIconInputType type, string key) => ShowShortKey(area, type, key));
	}

	private void RemoveEvent()
	{
		inputActionBinding?.UnregisterInputIconBindCondition("Default", EIconInputType.Key, "ESubmit", (string area, EIconInputType type, string key) => ShowShortKey(area, type, key));
	}

	private bool ShowShortKey(string areaName, EIconInputType iconInputType, string iconKeyName)
	{
		return m_submitBtnInteractable.Value;
	}

	private void OnTriggerReceiveAll(bool isPressed)
	{
		if (m_maskBtnObj.Value)
		{
			OnMaskBtnClick();
		}
		else
		{
			SubmitAstraxiom();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_isOpen = false;
		m_pageSessionId++;
		m_submitAnimCts?.Cancel();
		m_sequenceRunning = false;
		m_tableViewMask.Value = false;
		m_hasDisplaySnapshot = false;
		if (m_submitAnim != null)
		{
			m_submitAnim.Stop("anim_astraxiomIcon_submit");
		}
		if (m_rewardDataReady)
		{
			ShowReward();
		}
		m_needLocateOnOpen = false;
		SetSubmitBtnGray(isGray: false);
		EventAdapter<EAstraxiomEvent>.GetInstance().UnregisterEvent(EAstraxiomEvent.DataSynced, OnDataSynced);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		RemoveEvent();
	}

	private void OnGameReconnected(EGameConnectStatus status, VarList args)
	{
		if (status == EGameConnectStatus.FullReconnected)
		{
			m_requestId++;
			m_activeSequenceId = -1;
			m_submitAnimCts?.Cancel();
			m_requestPending = false;
			m_sequenceRunning = false;
			m_tableViewMask.Value = false;
			m_hasDisplaySnapshot = false;
			if (m_submitAnim != null)
			{
				m_submitAnim.Stop("anim_astraxiomIcon_submit");
			}
			if (m_rewardDataReady)
			{
				ShowReward();
			}
		}
		if (m_isOpen)
		{
			RefreshDescAndNum();
			RefreshBtnName();
			if (!m_requestPending && !m_sequenceRunning && !m_hasDisplaySnapshot)
			{
				ApplyStoreStateToVisibleCells();
			}
		}
	}

	private void OnDataSynced(EAstraxiomEvent id, VarList args)
	{
		if (!m_isOpen)
		{
			return;
		}
		if (m_configs == null)
		{
			RefreshAll(reloadList: true);
			return;
		}
		RefreshDescAndNum();
		RefreshBtnName();
		if (!m_requestPending && !m_sequenceRunning && !m_hasDisplaySnapshot)
		{
			ApplyStoreStateToVisibleCells();
		}
	}

	private void OnBagChange(EBagEvent id, VarList args)
	{
		if (m_isOpen && m_configs != null)
		{
			RefreshDescAndNum();
			RefreshBtnName();
		}
	}

	private void RefreshAll(bool reloadList)
	{
		m_configs = TDExploreOculusTable.GetExploreOculusData(m_regionId);
		if (m_configs != null)
		{
			if (reloadList)
			{
				m_cellHorTableView.Count = m_configs.Count;
			}
			RefreshDescAndNum();
			RefreshBtnName();
			if (!reloadList && !m_hasDisplaySnapshot)
			{
				ApplyStoreStateToVisibleCells();
			}
			if (m_needLocateOnOpen)
			{
				m_needLocateOnOpen = false;
				LocateCurrentStageImmediate(m_store.GetCurrentLvByRegionid(m_regionId));
			}
		}
	}

	private void RefreshDescAndNum()
	{
		TDExploreOculusArea dataByRegionId = TDExploreOculusAreaTable.GetDataByRegionId(m_regionId);
		if (dataByRegionId != null)
		{
			m_textMeshProDesc.Value = TDWordsTable.Get("oculus_area_tips_01", dataByRegionId.instructions.value);
		}
		m_textMeshProNum.Value = ZString.Concat("X", m_store.GetAstraxiomOwnNum(m_regionId));
		string astraxiomIcon = m_store.GetAstraxiomIcon(m_regionId);
		if (!string.IsNullOrEmpty(astraxiomIcon))
		{
			m_astraxiomIcon.Value = astraxiomIcon;
		}
	}

	private ESubmitBtnState CalcSubmitBtnState()
	{
		if (m_requestPending || m_sequenceRunning)
		{
			return ESubmitBtnState.Disabled;
		}
		int currentLvByRegionid = m_store.GetCurrentLvByRegionid(m_regionId);
		int item = m_store.GetMaxLvAndAstraxiomNum(m_regionId).Item1;
		if (currentLvByRegionid > item)
		{
			return ESubmitBtnState.Disabled;
		}
		if (m_store.GetRemainNeedNum(m_regionId) <= 0)
		{
			return ESubmitBtnState.Disabled;
		}
		if (m_store.GetAstraxiomOwnNum(m_regionId) <= 0)
		{
			return ESubmitBtnState.Lack;
		}
		return ESubmitBtnState.Normal;
	}

	private void RefreshBtnName()
	{
		int currentLvByRegionid = m_store.GetCurrentLvByRegionid(m_regionId);
		int item = m_store.GetMaxLvAndAstraxiomNum(m_regionId).Item1;
		m_btnName.Value = ((currentLvByRegionid > item) ? TDWordsTable.Get("oculus_area_tips_02") : TDWordsTable.Get("oculus_area_tips_03"));
		RefreshSubmitBtnState();
	}

	private void RefreshSubmitBtnState()
	{
		ESubmitBtnState eSubmitBtnState = CalcSubmitBtnState();
		m_submitBtnInteractable.Value = eSubmitBtnState == ESubmitBtnState.Normal;
		SetSubmitBtnGray(eSubmitBtnState == ESubmitBtnState.Lack);
	}

	private void SetSubmitBtnGray(bool isGray)
	{
		m_maskBtnObj.Value = isGray;
	}

	private void OnMaskBtnClick()
	{
		if (CalcSubmitBtnState() == ESubmitBtnState.Lack)
		{
			WorldAdapter.ShowFlyMsg("notice_oculus_tips_01", isWordsKey: true);
		}
	}

	private void SubmitAstraxiom()
	{
		if (m_requestPending || m_sequenceRunning || CalcSubmitBtnState() == ESubmitBtnState.Lack)
		{
			return;
		}
		int remainNeedNum = m_store.GetRemainNeedNum(m_regionId);
		int num = Math.Min(m_store.GetAstraxiomOwnNum(m_regionId), remainNeedNum);
		if (num > 0)
		{
			m_requestPending = true;
			m_canPlayAudio = false;
			m_rewardDataReady = false;
			m_pendingRewards.Clear();
			m_submitStartedAtRealtime = Time.realtimeSinceStartup;
			int requestId = ++m_requestId;
			RefreshBtnName();
			if (m_submitAnim != null)
			{
				m_submitAnim.Play("anim_astraxiomIcon_submit");
			}
			m_store.Req_AstraxiomSubmit(m_regionId, num, (AstraxiomSubmitResult result) =>
			{
				OnSubmitResult(requestId, result);
			});
		}
	}

	private void OnSubmitResult(int requestId, AstraxiomSubmitResult result)
	{
		if (requestId != m_requestId)
		{
			return;
		}
		try
		{
			m_requestPending = false;
			int regionId = result.Before.RegionId;
			if (!result.IsSuccess)
			{
				if (m_isOpen)
				{
					RefreshAll(reloadList: false);
				}
				return;
			}
			int num = result.Before.CurrentLv - 1;
			int num2 = result.After.CurrentLv - 1;
			m_canPlayAudio = num2 > num;
			if (m_canPlayAudio)
			{
				m_store.BuildStageRewards(regionId, num, num2, m_pendingRewards);
				m_rewardDataReady = m_pendingRewards.Count > 0;
			}
			if (!m_isOpen || m_regionId != regionId)
			{
				ShowReward();
				PlayStageUpSound();
				if (m_isOpen)
				{
					RefreshAll(reloadList: false);
				}
				return;
			}
			RunSubmitPresentationAsync(requestId, result).Forget((Exception e) =>
			{
				if (!(e is OperationCanceledException))
				{
					MJLog.LogError("Astraxiom 提交流程异常：{0}", e);
				}
			});
		}
		finally
		{
			if (!m_sequenceRunning && m_tableViewMask.Value)
			{
				m_tableViewMask.Value = false;
			}
		}
	}

	private void PlayStageUpSound()
	{
		if (m_canPlayAudio)
		{
			m_canPlayAudio = false;
			if (m_PlayingWrap.IsValid())
			{
				m_PlayingWrap.Stop();
			}
			m_PlayingWrap = AudioManager.Play("Play_SFX_System_UI_Astraxiom_StageUp", CameraManager.mainCamera.gameObject, () =>
			{
			});
		}
	}

	private void LocateCurrentStageImmediate(int currentLv)
	{
		LTableView value = m_cellHorTableView.Value;
		if (value == null)
		{
			return;
		}
		int cellCount = GetCellCount();
		if (cellCount > 0)
		{
			int stageIndex = GetStageIndex(currentLv);
			if (stageIndex >= 0 && HasEnoughContentAfterStage(value, stageIndex))
			{
				value.ScrollToCellImmediate(stageIndex, LScrollRect.SnapAlign.Start);
			}
			else
			{
				value.ScrollToCellImmediate(cellCount - 1, LScrollRect.SnapAlign.End);
			}
		}
	}

	private bool HasEnoughContentAfterStage(LTableView view, int stageIndex)
	{
		LTableViewCell[] tableViewCellList = view.TableViewCellList;
		if (tableViewCellList == null || tableViewCellList.Length == 0 || tableViewCellList[0] == null)
		{
			return stageIndex < GetCellCount() - 1;
		}
		int direction = (int)view.direction;
		float num = tableViewCellList[0].GetSize(view).get_Item(direction);
		float num2 = num + view.cellSpacing;
		float num3 = view.GetComponent<RectTransform>().rect.size.get_Item(direction);
		if (num <= 0f || num2 <= 0f || num3 <= 0f)
		{
			return stageIndex < GetCellCount() - 1;
		}
		int num4 = GetCellCount() - 1 - stageIndex;
		return num + (float)num4 * num2 >= num3 - 0.1f;
	}

	private int GetCellCount()
	{
		if (m_configs != null)
		{
			return m_configs.Count;
		}
		return 0;
	}

	private int GetStageIndex(int lv)
	{
		int cellCount = GetCellCount();
		for (int i = 0; i < cellCount; i++)
		{
			if (m_configs.get_Item(i).lv == lv)
			{
				return i;
			}
		}
		return -1;
	}

	private List<int> CollectVisibleCompletedStageLevels(AstraxiomSubmitResult result)
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		LTableView value = m_cellHorTableView.Value;
		if (value == null)
		{
			return list;
		}
		IReadOnlyList<LTableViewCell> usingCells = value.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			if (TryGetUsingCell(usingCells.get_Item(i), out var cell))
			{
				int stageLv = cell.GetStageLv();
				if (stageLv >= result.Before.CurrentLv && stageLv < result.After.CurrentLv && hashSet.Add(stageLv))
				{
					list.Add(stageLv);
				}
			}
		}
		list.Sort();
		return list;
	}

	private void ApplySnapshotToVisibleCells(AstraxiomProgressSnapshot snapshot)
	{
		LTableView value = m_cellHorTableView.Value;
		if (value == null)
		{
			return;
		}
		IReadOnlyList<LTableViewCell> usingCells = value.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			if (TryGetUsingCell(usingCells.get_Item(i), out var cell))
			{
				cell.ApplySnapshot(snapshot);
			}
		}
	}

	private void ApplyStoreStateToVisibleCells()
	{
		LTableView value = m_cellHorTableView.Value;
		if (value == null)
		{
			return;
		}
		IReadOnlyList<LTableViewCell> usingCells = value.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			if (TryGetUsingCell(usingCells.get_Item(i), out var cell))
			{
				cell.ApplyStoreState();
			}
		}
	}

	private void ShowReward()
	{
		if (m_rewardDataReady)
		{
			m_rewardDataReady = false;
			RewardPageParam param = new RewardPageParam
			{
				itemList = new List<CellBasicItemParams>(m_pendingRewards)
			};
			m_pendingRewards.Clear();
			RewardManagerLuaBridge.OpenPage("pageReward", param, ignoreQueueCheck: false);
		}
	}

	private void ClosePage()
	{
		AudioManager.Play("Play_SFX_System_UI_General_Parchment_Close_L2", CameraManager.mainCamera.gameObject);
		UIManager.Close(name);
	}

	private static float GetAnimationSpeed()
	{
		return Mathf.Max(0.1f, 1f);
	}

	private static float GetScaledDuration(float baseDuration)
	{
		return baseDuration / GetAnimationSpeed();
	}

	private bool TryGetVisibleStageCell(int lv, out CellAstraxiomItem result)
	{
		result = null;
		LTableView value = m_cellHorTableView.Value;
		if (value == null)
		{
			return false;
		}
		IReadOnlyList<LTableViewCell> usingCells = value.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			if (TryGetUsingCell(usingCells.get_Item(i), out var cell) && cell.GetStageLv() == lv)
			{
				result = cell;
				return true;
			}
		}
		return false;
	}

	private bool TryGetUsingCell(LTableViewCell tableCell, out CellAstraxiomItem cell)
	{
		cell = null;
		if (tableCell != null && tableCell.id >= 0 && tableCell.gameObject.activeInHierarchy && m_cellHorTableViewCellAstraxiomItemTable.GetCells().TryGetValue(tableCell.gameObject, out cell))
		{
			return cell != null;
		}
		return false;
	}

	private bool HasSubmitAnimationPlaying()
	{
		LTableView value = m_cellHorTableView.Value;
		if (value == null)
		{
			return false;
		}
		IReadOnlyList<LTableViewCell> usingCells = value.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			if (TryGetUsingCell(usingCells.get_Item(i), out var cell) && cell.IsSubmitAnimationPlaying)
			{
				return true;
			}
		}
		return false;
	}

	private static async UniTask WaitRealtimeAsync(float duration, CancellationToken cancellationToken)
	{
		float deadline = Time.realtimeSinceStartup + duration;
		while (Time.realtimeSinceStartup < deadline)
		{
			await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
		}
	}

	private static async UniTask AnimateProgressAsync(CellAstraxiomItem cell, int from, int to, CancellationToken cancellationToken)
	{
		if (cell == null || to <= from)
		{
			return;
		}
		int presentationVersion = cell.PresentationVersion;
		float startTime = Time.realtimeSinceStartup;
		float endTime = startTime + GetScaledDuration(0.2f);
		while (Time.realtimeSinceStartup < endTime)
		{
			if (cell.PresentationVersion != presentationVersion)
			{
				return;
			}
			float t = Mathf.InverseLerp(startTime, endTime, Time.realtimeSinceStartup);
			cell.SetTransitionProgress(Mathf.Lerp(from, to, t));
			await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
		}
		if (cell.PresentationVersion == presentationVersion)
		{
			cell.SetTransitionProgress(to);
		}
	}

	private async UniTask RunSubmitPresentationAsync(int requestId, AstraxiomSubmitResult result)
	{
		m_submitAnimCts?.Cancel();
		CancellationTokenSource cts = (m_submitAnimCts = new CancellationTokenSource());
		CancellationToken cancellationToken = cts.Token;
		int pageSessionId = m_pageSessionId;
		m_activeSequenceId = requestId;
		m_sequenceRunning = true;
		m_displaySnapshot = result.Before;
		m_hasDisplaySnapshot = true;
		ApplySnapshotToVisibleCells(result.Before);
		RefreshBtnName();
		float rewardReadyTime = m_submitStartedAtRealtime + 2f;
		try
		{
			PlayStageUpSound();
			if (m_cellHorTableView.Value != null)
			{
				m_tableViewMask.Value = true;
				List<int> completedStageLevels = CollectVisibleCompletedStageLevels(result);
				float nextAnimStartTime = 0f;
				CellAstraxiomItem result2;
				for (int i = 0; i < completedStageLevels.Count; i++)
				{
					int stageLv = completedStageLevels.get_Item(i);
					if (TryGetVisibleStageCell(stageLv, out result2))
					{
						float num = nextAnimStartTime - Time.realtimeSinceStartup;
						if (num > 0f)
						{
							await WaitRealtimeAsync(num, cancellationToken);
						}
						if (TryGetVisibleStageCell(stageLv, out var result3))
						{
							result3.PlayStageUnlockAnim(GetAnimationSpeed());
							nextAnimStartTime = Time.realtimeSinceStartup + GetScaledDuration(0.2f);
						}
					}
				}
				if (result.After.CurrentStageSubmitted > 0 && TryGetVisibleStageCell(result.After.CurrentLv, out result2))
				{
					float num2 = nextAnimStartTime - Time.realtimeSinceStartup;
					if (num2 > 0f)
					{
						await WaitRealtimeAsync(num2, cancellationToken);
					}
					if (TryGetVisibleStageCell(result.After.CurrentLv, out var result4))
					{
						int num3 = ((result.Before.CurrentLv == result.After.CurrentLv) ? result.Before.CurrentStageSubmitted : 0);
						result4.PlayStageProgressAnim(GetAnimationSpeed());
						await AnimateProgressAsync(result4, num3, result.After.CurrentStageSubmitted, cancellationToken);
					}
				}
			}
			while (HasSubmitAnimationPlaying())
			{
				await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
			}
			m_tableViewMask.Value = false;
			while (Time.realtimeSinceStartup < rewardReadyTime)
			{
				await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
			}
		}
		finally
		{
			if (m_submitAnimCts == cts)
			{
				m_submitAnimCts = null;
				cts.Dispose();
			}
			if (m_activeSequenceId == requestId)
			{
				m_sequenceRunning = false;
				m_tableViewMask.Value = false;
				m_hasDisplaySnapshot = false;
				if (m_isOpen && m_pageSessionId == pageSessionId)
				{
					ApplyStoreStateToVisibleCells();
					RefreshDescAndNum();
					RefreshBtnName();
					ShowReward();
					LocateCurrentStageImmediate(result.After.CurrentLv);
				}
			}
		}
	}

	private void OnCellAstraxiomItemAdd(GameObject go, int index, bool isReload, CellAstraxiomItem cell)
	{
		if (!(go == null) && cell != null && index >= 0 && index < GetCellCount())
		{
			TDExploreOculus tDExploreOculus = m_configs.get_Item(index);
			List<RewardData> rewardList = DataUtil.ParseRewardConfig(tDExploreOculus.reward);
			AstraxiomProgressSnapshot? snapshot = (m_hasDisplaySnapshot ? new AstraxiomProgressSnapshot?(m_displaySnapshot) : ((AstraxiomProgressSnapshot?)null));
			cell.SetDataContent(tDExploreOculus, rewardList, index, snapshot);
		}
	}
}

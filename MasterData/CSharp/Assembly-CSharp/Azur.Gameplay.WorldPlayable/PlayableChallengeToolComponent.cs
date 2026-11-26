using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable.ChallengeGroupTool;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeToolComponent : PlayableUnitComponent
{
	private enum ETaskUIState
	{
		None = -1,
		Showing,
		TemporaryHidden,
		FinalClosed
	}

	private readonly PlayableChallengeGroupToolController m_Controller = new PlayableChallengeGroupToolController();

	private readonly List<int> m_NeedCloseTargets = new List<int>();

	private readonly HashSet<int> m_TempEntityIds = new HashSet<int>();

	private readonly List<PlayableUI_IndicatorComponent> m_IndicatorComponents = new List<PlayableUI_IndicatorComponent>();

	private readonly List<PlayableUI_IndicatorComponent> m_ExtraIndicatorComponents = new List<PlayableUI_IndicatorComponent>();

	private List<IPlayableObject> m_TempPlayableObjects = new List<IPlayableObject>();

	private PlayableChallengeGroupToolInitData m_InitData;

	private bool m_Initialized;

	private ChallengeOperateHandle m_ChallengeHandle;

	private bool m_IsTargetUIHidden;

	private ETaskUIState m_taskUIState = ETaskUIState.None;

	private readonly List<string> m_ChallengeTargetTexts = new List<string>();

	private PlayableUnit Playable
	{
		get
		{
			if (m_InitData != null && m_InitData.playableUnit != null)
			{
				return m_InitData.playableUnit;
			}
			return playableUnit;
		}
	}

	protected override void OnCreate()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
	}

	public override void OnPlayableStop()
	{
		CloseAllTargets();
	}

	public override void OnPlayableReset()
	{
		ClearRuntime();
	}

	public override void OnPlayableNodeDispose()
	{
		ClearRuntime();
	}

	protected override void OnDispose()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
		ClearRuntime();
	}

	private void ClearRuntime()
	{
		CloseAllTargets();
		m_InitData = null;
		m_Initialized = false;
		m_ChallengeHandle = default;
		m_IsTargetUIHidden = false;
		m_NeedCloseTargets.Clear();
		HideCurrentIndicators();
		m_TempPlayableObjects.Clear();
		m_TempEntityIds.Clear();
		m_ChallengeTargetTexts.Clear();
	}

	public void Init(PlayableChallengeGroupToolInitData initData)
	{
		CloseAllTargets();
		m_taskUIState = ETaskUIState.None;
		m_InitData = initData;
		m_Initialized = m_InitData != null && m_InitData.targets != null;
		if (!m_Initialized)
		{
			MJLog.LogError("[挑战目标组工具] 初始化失败，配置为空", ELogModule.Playable);
			return;
		}
		m_Controller.Init(m_InitData.targets.Count);
		for (int i = 0; i < m_InitData.targets.Count; i++)
		{
			SetTargetVisible(i, visible: false, createIfMissing: false);
		}
	}

	public void StartTarget(int targetIndex)
	{
		if (m_Initialized && m_Controller.TryStartTarget(targetIndex, m_NeedCloseTargets))
		{
			for (int i = 0; i < m_NeedCloseTargets.Count; i++)
			{
				CloseTarget(m_NeedCloseTargets.get_Item(i), closePage: false);
			}
			OpenTarget(targetIndex);
		}
	}

	public void CloseAllTargets()
	{
		if (m_InitData != null && m_InitData.uiMode != EChallengeTargetUIMode.Default)
		{
			SetTaskUIState(ETaskUIState.FinalClosed);
		}
		if (m_InitData != null && m_InitData.targets != null)
		{
			if (m_Controller.CloseAll(out var closedIndex))
			{
				CloseTarget(closedIndex, closePage: false);
			}
			for (int i = 0; i < m_InitData.targets.Count; i++)
			{
				SetTargetVisible(i, visible: false, createIfMissing: false);
			}
			if (m_InitData.uiMode == EChallengeTargetUIMode.Default)
			{
				m_ChallengeHandle.CloseChallengeTarget(immediately: true);
			}
		}
	}

	private void OpenTarget(int targetIndex)
	{
		TargetData target = GetTarget(targetIndex);
		if (target == null)
		{
			return;
		}
		m_IsTargetUIHidden = false;
		SetTargetVisible(targetIndex, visible: true, createIfMissing: true);
		ShowTargetIndicators(target);
		if (m_InitData.uiMode == EChallengeTargetUIMode.Default)
		{
			ChallengeMutexKey challengeMutexKey = ResolveChallengeKey(target);
			if (m_ChallengeHandle.IsValid && m_ChallengeHandle.Key != challengeMutexKey)
			{
				m_ChallengeHandle.CloseChallengeTarget(immediately: true);
			}
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(challengeMutexKey);
			m_ChallengeHandle.ClearTargets();
			for (int i = 0; i < target.children.Count; i++)
			{
				IChallengeItemInitData challengeItemInitData = BuildChallengeItemData(target.children.get_Item(i));
				if (challengeItemInitData != null)
				{
					m_ChallengeHandle.AddItem(challengeItemInitData);
				}
			}
		}
		else
		{
			ShowTargetInTaskUI(target);
		}
	}

	private void CloseTarget(int targetIndex, bool closePage = true)
	{
		if (GetTarget(targetIndex) == null)
		{
			return;
		}
		SetTargetVisible(targetIndex, visible: false, createIfMissing: false);
		HideCurrentIndicators();
		if (m_InitData.uiMode == EChallengeTargetUIMode.Default)
		{
			if (closePage)
			{
				m_ChallengeHandle.CloseChallengeTarget(immediately: true);
			}
		}
		else if (closePage)
		{
			SetTaskUIState(ETaskUIState.FinalClosed);
		}
	}

	public void HideCurrentTargetUI()
	{
		m_IsTargetUIHidden = true;
		if (m_InitData != null)
		{
			if (m_InitData.uiMode == EChallengeTargetUIMode.Default)
			{
				m_ChallengeHandle.CloseChallengeTarget(immediately: true);
				return;
			}
			HideCurrentIndicators();
			SetTaskUIState(ETaskUIState.TemporaryHidden);
		}
	}

	private void OnTransferSceneComplete(EGameFlowEvent id, VarList args)
	{
		if (m_Initialized && m_InitData != null && m_InitData.isDungeonPlayable && m_InitData.uiMode != EChallengeTargetUIMode.Default && m_taskUIState == ETaskUIState.Showing && !m_IsTargetUIHidden)
		{
			TargetData target = GetTarget(m_Controller.WorkingIndex);
			if (target != null)
			{
				ShowTargetInTaskUI(target);
			}
		}
	}

	private void ShowTargetInTaskUI(TargetData target)
	{
		if (m_taskUIState == ETaskUIState.FinalClosed)
		{
			return;
		}
		m_ChallengeTargetTexts.Clear();
		for (int i = 0; i < target.children.Count; i++)
		{
			TarChildData tarChildData = target.children.get_Item(i);
			if (tarChildData != null && !string.IsNullOrEmpty(tarChildData.targetWordsKey))
			{
				string item = tarChildData.targetWordsKey;
				TDWords data = TDWordsTable.GetData(tarChildData.targetWordsKey);
				if (data != null)
				{
					item = data.words.value;
				}
				m_ChallengeTargetTexts.Add(item);
			}
		}
		string value = string.Empty;
		if (!string.IsNullOrEmpty(m_InitData.targetTitleKey))
		{
			TDWords data2 = TDWordsTable.GetData(m_InitData.targetTitleKey);
			value = ((data2 != null) ? data2.words.value : m_InitData.targetTitleKey);
		}
		m_taskUIState = ETaskUIState.Showing;
		bool value2 = m_InitData.uiMode == EChallengeTargetUIMode.MainTask;
		VarList varList = VarList.Get();
		varList.AddInt((int)m_taskUIState);
		varList.AddBool(value2);
		varList.AddBool(m_InitData.isDungeonPlayable);
		varList.AddString(value);
		for (int j = 0; j < m_ChallengeTargetTexts.Count; j++)
		{
			varList.AddString(m_ChallengeTargetTexts.get_Item(j));
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayableChallengeTaskUIRefresh, varList);
	}

	private void SetTaskUIState(ETaskUIState state)
	{
		if (m_taskUIState != ETaskUIState.FinalClosed && (m_taskUIState != state || state == ETaskUIState.Showing) && m_InitData != null)
		{
			m_taskUIState = state;
			if (state != ETaskUIState.None)
			{
				bool value = m_InitData.uiMode == EChallengeTargetUIMode.MainTask;
				VarList varList = VarList.Get();
				varList.AddInt((int)state);
				varList.AddBool(value);
				varList.AddBool(m_InitData.isDungeonPlayable);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayableChallengeTaskUIRefresh, varList);
			}
		}
	}

	private TargetData GetTarget(int index)
	{
		if (m_InitData == null || m_InitData.targets == null)
		{
			return null;
		}
		if (index < 0 || index >= m_InitData.targets.Count)
		{
			return null;
		}
		return m_InitData.targets.get_Item(index);
	}

	private IChallengeItemInitData BuildChallengeItemData(TarChildData child)
	{
		if (child == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(child.targetWordsKey))
		{
			return null;
		}
		string content = child.targetWordsKey;
		TDWords data = TDWordsTable.GetData(child.targetWordsKey);
		if (data != null)
		{
			content = data.words.value;
		}
		return new ChallengeItemCounterInitData
		{
			itemType = EChallengeTargetItemType.Counter,
			Content = content,
			MaxNum = child.maxNum,
			StartNum = child.startNum,
			itemGroup = child.itemGroup
		};
	}

	private void ShowTargetIndicators(TargetData target)
	{
		HideCurrentIndicators();
		if (target == null || target.children == null)
		{
			return;
		}
		for (int i = 0; i < target.children.Count; i++)
		{
			TarChildData tarChildData = target.children.get_Item(i);
			if (tarChildData == null || string.IsNullOrEmpty(tarChildData.tag))
			{
				continue;
			}
			PlayableIndicatorData indicatorData = tarChildData.indicatorData;
			if (indicatorData.iconCfgId > 0)
			{
				if (string.IsNullOrEmpty(indicatorData.tagName))
				{
					indicatorData.tagName = tarChildData.tag;
				}
				PlayableUI_IndicatorComponent indicatorComponent = GetIndicatorComponent(m_IndicatorComponents.Count);
				if (indicatorComponent != null)
				{
					indicatorComponent.SetData(indicatorData).ShowIndicator();
					m_IndicatorComponents.Add(indicatorComponent);
				}
			}
		}
	}

	private PlayableUI_IndicatorComponent GetIndicatorComponent(int index)
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return null;
		}
		if (index == 0)
		{
			PlayableUI_IndicatorComponent playableUI_IndicatorComponent = playable.GetComponent<PlayableUI_IndicatorComponent>();
			if (playableUI_IndicatorComponent == null)
			{
				playableUI_IndicatorComponent = playable.AddComponent<PlayableUI_IndicatorComponent>();
				m_ExtraIndicatorComponents.Add(playableUI_IndicatorComponent);
			}
			return playableUI_IndicatorComponent;
		}
		PlayableUI_IndicatorComponent playableUI_IndicatorComponent2 = playable.AddComponent<PlayableUI_IndicatorComponent>();
		m_ExtraIndicatorComponents.Add(playableUI_IndicatorComponent2);
		return playableUI_IndicatorComponent2;
	}

	private void HideCurrentIndicators()
	{
		for (int i = 0; i < m_IndicatorComponents.Count; i++)
		{
			if (m_IndicatorComponents.get_Item(i) != null)
			{
				m_IndicatorComponents.get_Item(i).HideIndicator();
			}
		}
		m_IndicatorComponents.Clear();
		PlayableUnit playable = Playable;
		if (playable != null)
		{
			for (int j = 0; j < m_ExtraIndicatorComponents.Count; j++)
			{
				PlayableUI_IndicatorComponent playableUI_IndicatorComponent = m_ExtraIndicatorComponents.get_Item(j);
				if (playableUI_IndicatorComponent != null)
				{
					playableUI_IndicatorComponent.HideIndicator();
					playable.RemoveComponent(playableUI_IndicatorComponent);
				}
			}
		}
		m_ExtraIndicatorComponents.Clear();
	}

	private ChallengeMutexKey ResolveChallengeKey(TargetData target)
	{
		int detailId = Playable?.id ?? 0;
		if (target != null && int.TryParse(target.challengeTargetKey, out var result) && result > 0)
		{
			detailId = result;
		}
		return new ChallengeMutexKey(EChallengeMutexKey.Playable, detailId);
	}

	private void SetTargetVisible(int targetIndex, bool visible, bool createIfMissing)
	{
		TargetData target = GetTarget(targetIndex);
		if (target == null || target.children == null)
		{
			return;
		}
		for (int i = 0; i < target.children.Count; i++)
		{
			TarChildData tarChildData = target.children.get_Item(i);
			if (tarChildData != null && !string.IsNullOrEmpty(tarChildData.tag))
			{
				SetTagVisible(tarChildData.tag, visible, createIfMissing);
			}
		}
	}

	private void SetTagVisible(string tag, bool visible, bool createIfMissing)
	{
		PlayableUnit playableUnit = ((m_InitData != null) ? m_InitData.playableUnit : Playable);
		if (playableUnit == null || string.IsNullOrEmpty(tag))
		{
			return;
		}
		m_TempPlayableObjects.Clear();
		m_TempEntityIds.Clear();
		playableUnit.FindIPlayableObjects(tag, ref m_TempPlayableObjects);
		for (int i = 0; i < m_TempPlayableObjects.Count; i++)
		{
			IPlayableObject playableObject = m_TempPlayableObjects.get_Item(i);
			if (playableObject == null)
			{
				continue;
			}
			if (!playableObject.TryGetWorldEntity(out var entityHandle))
			{
				if (!createIfMissing)
				{
					continue;
				}
				playableObject.CreateInstance();
				if (!playableObject.TryGetWorldEntity(out entityHandle))
				{
					continue;
				}
			}
			if (entityHandle != null && entityHandle.IsValid() && entityHandle.entity != null)
			{
				int entityId = entityHandle.entity.data.entityId;
				if (!m_TempEntityIds.Contains(entityId))
				{
					m_TempEntityIds.Add(entityId);
					AzurWorld.visbleMgr.SetEntityVisible(visible, entityId, m_InitData.hideReason);
				}
			}
		}
	}
}

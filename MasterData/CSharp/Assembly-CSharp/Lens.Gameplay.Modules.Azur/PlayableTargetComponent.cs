using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableTargetComponent : PlayableUnitComponent
{
	private ChallengeOperateHandle m_ChallengeHandle;

	private bool m_HasRegistered;

	private bool m_HasOpened;

	private Dictionary<string, List<int>> m_CounterChallengeTargetIds;

	private Dictionary<string, List<PlayableChallengeItemCounterInitData>> m_CounterChallengeTargetInitDatas = new Dictionary<string, List<PlayableChallengeItemCounterInitData>>();

	private bool m_DisableAutoClose;

	public override bool removeWhenPlayableNodeDispose => true;

	private ChallengeOperateHandle EnsureChallengeHandle()
	{
		if (!m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, playableUnit.id));
		}
		return m_ChallengeHandle;
	}

	public bool AddCounterChallengeTargetItem(string paramName, int targetValue, string showMsgKey, EItemGroup itemGroup = EItemGroup.Subordinate, bool failWhenReachTarget = false)
	{
		Graph graph = playableUnit?.node?.blueprint?.graph;
		if (graph == null)
		{
			return false;
		}
		foreach (BBParameter allParameter in graph.GetAllParameters())
		{
			if (allParameter.name == paramName && allParameter is BBParameter<int> bBParameter)
			{
				if (!m_CounterChallengeTargetInitDatas.TryGetValue(paramName, out var value))
				{
					value = AzurCollectionPool<List<PlayableChallengeItemCounterInitData>, PlayableChallengeItemCounterInitData>.Get();
					m_CounterChallengeTargetInitDatas.Add(paramName, value);
				}
				PlayableChallengeItemCounterInitData playableChallengeItemCounterInitData = ClassManager.Get<PlayableChallengeItemCounterInitData>();
				playableChallengeItemCounterInitData.startValue = bBParameter.value;
				playableChallengeItemCounterInitData.itemGroup = itemGroup;
				playableChallengeItemCounterInitData.showMsgKey = showMsgKey;
				playableChallengeItemCounterInitData.targetValue = targetValue;
				playableChallengeItemCounterInitData.failWhenReachTarget = failWhenReachTarget;
				value.Add(playableChallengeItemCounterInitData);
				value.Sort((PlayableChallengeItemCounterInitData a, PlayableChallengeItemCounterInitData b) => a.targetValue - b.targetValue);
				return true;
			}
		}
		return false;
	}

	public void OpenChallengeTarget(bool hasResetPlayableEntry = false)
	{
		EnsureChallengeHandle();
		RegisterAllCounterChallengeTarget();
		if (m_HasRegistered)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, playableUnit.id));
			m_HasOpened = true;
			if (hasResetPlayableEntry)
			{
				m_ChallengeHandle.SetResetAction(OnResetEntryActivate);
			}
		}
	}

	public void CloseChallengeTarget()
	{
		if (m_HasRegistered)
		{
			m_ChallengeHandle.ClearTargets();
			ReleaseAllTargetIds();
			m_HasRegistered = false;
		}
		if (m_HasOpened)
		{
			m_ChallengeHandle.CloseChallengeTarget();
			m_HasOpened = false;
		}
		ReleaseChallengeTargetInitData();
	}

	public void SetDisableAutoHideWhenStop(bool newValue)
	{
		m_DisableAutoClose = newValue;
	}

	protected override void OnCreate()
	{
		ReleaseChallengeTargetInitData();
		m_CounterChallengeTargetIds = AzurCollectionPool<Dictionary<string, List<int>>, KeyValuePair<string, List<int>>>.Get();
		m_CounterChallengeTargetIds.Clear();
		SubscribeParamChangeEvent();
	}

	protected override void OnDispose()
	{
		CloseChallengeTarget();
		ReleaseChallengeTargetInitData();
		m_DisableAutoClose = false;
		m_HasOpened = false;
		m_HasRegistered = false;
		ReleaseAllTargetIds();
		if (m_CounterChallengeTargetIds != null)
		{
			AzurCollectionPool<Dictionary<string, List<int>>, KeyValuePair<string, List<int>>>.Release(m_CounterChallengeTargetIds);
			m_CounterChallengeTargetIds = null;
		}
		UnSubscribeParamChangeEvent();
	}

	public override void OnPlayableStop()
	{
		if (!m_DisableAutoClose)
		{
			CloseChallengeTarget();
		}
	}

	private void OnPlayableBlueprintParamChanged(PlayableUnit unit, string paramName)
	{
		if (string.IsNullOrEmpty(paramName))
		{
			return;
		}
		Graph graph = playableUnit?.node?.blueprint?.graph;
		if (graph == null)
		{
			return;
		}
		BBParameter<int> bBParameter = null;
		foreach (BBParameter allParameter in graph.GetAllParameters())
		{
			if (allParameter.name == paramName && allParameter is BBParameter<int> bBParameter2)
			{
				bBParameter = bBParameter2;
				break;
			}
		}
		if (bBParameter == null || !m_CounterChallengeTargetIds.TryGetValue(paramName, out var value) || value.Count <= 0)
		{
			return;
		}
		PlayableChallengeItemCounterUpdateData playableChallengeItemCounterUpdateData = ClassManager.Get<PlayableChallengeItemCounterUpdateData>();
		playableChallengeItemCounterUpdateData.newValue = bBParameter.value;
		foreach (int item in value)
		{
			playableChallengeItemCounterUpdateData.Id = item;
			m_ChallengeHandle.UpdateItemData(playableChallengeItemCounterUpdateData);
		}
		ClassManager.Free(playableChallengeItemCounterUpdateData);
	}

	private void ReleaseChallengeTargetInitData()
	{
		foreach (KeyValuePair<string, List<PlayableChallengeItemCounterInitData>> counterChallengeTargetInitData in m_CounterChallengeTargetInitDatas)
		{
			if (counterChallengeTargetInitData.Value == null)
			{
				continue;
			}
			foreach (PlayableChallengeItemCounterInitData item in counterChallengeTargetInitData.Value)
			{
				ClassManager.Free(item);
			}
			AzurCollectionPool<List<PlayableChallengeItemCounterInitData>, PlayableChallengeItemCounterInitData>.Release(counterChallengeTargetInitData.Value);
		}
		m_CounterChallengeTargetInitDatas.Clear();
	}

	private void RegisterAllCounterChallengeTarget()
	{
		m_ChallengeHandle.ClearTargets();
		m_HasRegistered = false;
		foreach (KeyValuePair<string, List<PlayableChallengeItemCounterInitData>> counterChallengeTargetInitData in m_CounterChallengeTargetInitDatas)
		{
			foreach (PlayableChallengeItemCounterInitData item in counterChallengeTargetInitData.Value)
			{
				int num = EnsureChallengeHandle().AddItem(item);
				if (num < 0)
				{
					MJLog.LogError("玩法{0} 目标组件注册计数挑战目标失败!", playableUnit?.id, ELogModule.Playable);
					continue;
				}
				m_HasRegistered = true;
				if (!m_CounterChallengeTargetIds.TryGetValue(counterChallengeTargetInitData.Key, out var value))
				{
					value = AzurCollectionPool<List<int>, int>.Get();
					value.Clear();
					m_CounterChallengeTargetIds.Add(counterChallengeTargetInitData.Key, value);
				}
				value.Add(num);
			}
		}
	}

	private void ReleaseAllTargetIds()
	{
		if (m_CounterChallengeTargetIds == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<int>> counterChallengeTargetId in m_CounterChallengeTargetIds)
		{
			AzurCollectionPool<List<int>, int>.Release(counterChallengeTargetId.Value);
		}
		m_CounterChallengeTargetIds.Clear();
	}

	private void SubscribeParamChangeEvent()
	{
		if (playableUnit?.node != null)
		{
			playableUnit.node.OnBlueprintParamChanged -= OnPlayableBlueprintParamChanged;
			playableUnit.node.OnBlueprintParamChanged += OnPlayableBlueprintParamChanged;
		}
	}

	private void UnSubscribeParamChangeEvent()
	{
		if (playableUnit?.node != null)
		{
			playableUnit.node.OnBlueprintParamChanged -= OnPlayableBlueprintParamChanged;
		}
	}

	private void OnResetEntryActivate()
	{
		if (playableUnit?.node != null && !playableUnit.IsFinish())
		{
			PlayableUnitHelper.ResetPlayableUnit(playableUnit);
		}
	}
}

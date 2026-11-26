using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Dungeon;

public abstract class DungeonPlayingBase : IMultipleDungeonPlaying, IClass
{
	protected Dictionary<EDungeonComponentType, IDungeonComponent> m_ComponentDict = new Dictionary<EDungeonComponentType, IDungeonComponent>();

	private Dictionary<EDungeonComponentType, Func<IDungeonComponentData, IDungeonComponent>> m_CreateFunction = new Dictionary<EDungeonComponentType, Func<IDungeonComponentData, IDungeonComponent>>();

	private PlayingData m_PlayingData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected PlayingData GetPlayingData => m_PlayingData;

	private IDungeonComponent CreateHeroAllDieComponent(IDungeonComponentData initData)
	{
		HeroAllDieComponent heroAllDieComponent = ClassManager.Get<HeroAllDieComponent>();
		heroAllDieComponent.Init(initData);
		return heroAllDieComponent;
	}

	private IDungeonComponent CreateMultipleStoryComponent(IDungeonComponentData initData)
	{
		MultipleStoryComponent multipleStoryComponent = ClassManager.Get<MultipleStoryComponent>();
		multipleStoryComponent.Init(initData);
		return multipleStoryComponent;
	}

	private IDungeonComponent CreateMultipleVoteSkipComponent(IDungeonComponentData initData)
	{
		MultipleVoteSkipStepComponent multipleVoteSkipStepComponent = ClassManager.Get<MultipleVoteSkipStepComponent>();
		multipleVoteSkipStepComponent.Init(initData);
		return multipleVoteSkipStepComponent;
	}

	private IDungeonComponent CreateMultipleEnterSceneComponent(IDungeonComponentData initData)
	{
		MultipleEnterSceneComponent multipleEnterSceneComponent = ClassManager.Get<MultipleEnterSceneComponent>();
		multipleEnterSceneComponent.Init(initData);
		return multipleEnterSceneComponent;
	}

	private IDungeonComponent CreateMultipleChallengeComponent(IDungeonComponentData initData)
	{
		MultipleChallengeComponent multipleChallengeComponent = ClassManager.Get<MultipleChallengeComponent>();
		multipleChallengeComponent.Init(initData);
		return multipleChallengeComponent;
	}

	private IDungeonComponent CreateMultipleQuitSceneComponent(IDungeonComponentData initData)
	{
		MultipleQuitComponent multipleQuitComponent = ClassManager.Get<MultipleQuitComponent>();
		multipleQuitComponent.Init(initData);
		return multipleQuitComponent;
	}

	private IDungeonComponent CreateSettlementComponent(IDungeonComponentData initData)
	{
		MultipleSettlementComponent multipleSettlementComponent = ClassManager.Get<MultipleSettlementComponent>();
		multipleSettlementComponent.Init(initData);
		return multipleSettlementComponent;
	}

	private IDungeonComponent CreateMaterialDungeonSettlementComponent(IDungeonComponentData initData)
	{
		MaterialDungeonSettlementComponent materialDungeonSettlementComponent = ClassManager.Get<MaterialDungeonSettlementComponent>();
		materialDungeonSettlementComponent.Init(initData);
		return materialDungeonSettlementComponent;
	}

	private IDungeonComponent CreateMultipleEnemyGroupBattleWaveComponent(IDungeonComponentData initData)
	{
		MultipleEnemyGroupBattleWaveComponent multipleEnemyGroupBattleWaveComponent = ClassManager.Get<MultipleEnemyGroupBattleWaveComponent>();
		multipleEnemyGroupBattleWaveComponent.Init(initData);
		return multipleEnemyGroupBattleWaveComponent;
	}

	private IDungeonComponent CreateMultipleWorldUnitAppearComponent(IDungeonComponentData initData)
	{
		MultipleWorldUnitAppearComponent multipleWorldUnitAppearComponent = ClassManager.Get<MultipleWorldUnitAppearComponent>();
		multipleWorldUnitAppearComponent.Init(initData);
		return multipleWorldUnitAppearComponent;
	}

	private IDungeonComponent CreateMultipleTeamComponent(IDungeonComponentData initData)
	{
		MultipleTeamComponent multipleTeamComponent = ClassManager.Get<MultipleTeamComponent>();
		multipleTeamComponent.Init(initData);
		return multipleTeamComponent;
	}

	private IDungeonComponent CreateMultipleCampaignRewardComponent(IDungeonComponentData initData)
	{
		MultipleCampaignRewardComponent multipleCampaignRewardComponent = ClassManager.Get<MultipleCampaignRewardComponent>();
		multipleCampaignRewardComponent.Init(initData);
		return multipleCampaignRewardComponent;
	}

	private IDungeonComponent CreateMultipleBluePrintComponent(IDungeonComponentData initData)
	{
		MultipleBluePrintComponent multipleBluePrintComponent = ClassManager.Get<MultipleBluePrintComponent>();
		multipleBluePrintComponent.Init(initData);
		return multipleBluePrintComponent;
	}

	private void InitComponentCreate()
	{
		if (m_CreateFunction.Count <= 0)
		{
			m_CreateFunction.Add(EDungeonComponentType.HeroAllDieComponent, CreateHeroAllDieComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleStory, CreateMultipleStoryComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleVoteSkip, CreateMultipleVoteSkipComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleEnterScene, CreateMultipleEnterSceneComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleChallengeComponent, CreateMultipleChallengeComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleQuitScene, CreateMultipleQuitSceneComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleSettlementComponent, CreateSettlementComponent);
			m_CreateFunction.Add(EDungeonComponentType.MaterialDungeonSettlement, CreateMaterialDungeonSettlementComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleTeamComponent, CreateMultipleTeamComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleWorldUnitAppear, CreateMultipleWorldUnitAppearComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleEnemyGroupBattleWave, CreateMultipleEnemyGroupBattleWaveComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleCampaignReward, CreateMultipleCampaignRewardComponent);
			m_CreateFunction.Add(EDungeonComponentType.MultipleBluePrint, CreateMultipleBluePrintComponent);
		}
	}

	public bool AddComponent(EDungeonComponentType componentType, IDungeonComponentData initData)
	{
		if (m_ComponentDict.ContainsKey(componentType))
		{
			return true;
		}
		if (m_CreateFunction.TryGetValue(componentType, out var value))
		{
			IDungeonComponent value2 = value(initData);
			m_ComponentDict.Add(componentType, value2);
			return true;
		}
		return false;
	}

	public void OnReset()
	{
		ClearComponent();
		OnDispose();
	}

	public bool SyncData(PlayingData data)
	{
		m_PlayingData = data;
		return true;
	}

	public bool Init()
	{
		InitComponentCreate();
		return OnInit();
	}

	protected abstract bool OnInit();

	public bool Start()
	{
		return OnStart();
	}

	protected abstract bool OnStart();

	public void Updata(float deltaTime)
	{
		OnUpdate(deltaTime);
		foreach (IDungeonComponent value in m_ComponentDict.Values)
		{
			value.Update(deltaTime);
		}
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	public void Pause()
	{
		OnPause();
	}

	protected virtual void OnPause()
	{
	}

	public void Resume()
	{
		OnResume();
	}

	protected virtual void OnResume()
	{
	}

	public PlayingData GetPlayingDate()
	{
		return m_PlayingData;
	}

	public IDungeonComponent GetDungeonComponent(EDungeonComponentType type)
	{
		if (m_ComponentDict.TryGetValue(type, out var value))
		{
			return value;
		}
		MJLog.LogError("找不到对应的component，类型：{0}", type, ELogModule.Dungeon);
		return null;
	}

	public void UpdateBlackboardValue(VarList data)
	{
		if (m_ComponentDict.TryGetValue(EDungeonComponentType.MultipleBluePrint, out var value) && value is MultipleBluePrintComponent multipleBluePrintComponent)
		{
			multipleBluePrintComponent.UpdateBlackboardValue(data);
		}
	}

	public bool QuitScene(bool isImmediately)
	{
		return OnQuitScene(isImmediately);
	}

	protected abstract bool OnQuitScene(bool isImmediately);

	protected abstract void OnDispose();

	private void ClearComponent()
	{
		foreach (KeyValuePair<EDungeonComponentType, IDungeonComponent> item in m_ComponentDict)
		{
			ClassManager.Free(item.Value);
		}
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Dungeon);
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.MultipleDungeonSettle);
		m_ComponentDict.Clear();
		m_CreateFunction.Clear();
	}
}

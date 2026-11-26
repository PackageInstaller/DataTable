using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("专用 苏亚化玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("苏亚化玩法配置、事件监听\n可在玩法asset中覆写怪物波次配置、生成间隔、剧情ID等。如无覆写配置则默认使用所有子对象怪物组且不播放剧情")]
public class PlayableSunyaMainNode : WorldUpdatableFlowNode
{
	private struct MonsterPositionSample
	{
		public Vector3 position;

		public float realtime;

		public int frame;

		public bool wasOutsideAirWall;
	}

	private sealed class StoryEndCallbackContext
	{
		private readonly PlayableSunyaMainNode m_Owner;

		private readonly int m_FlowVersion;

		private readonly int m_WaveIndex;

		private readonly PlayableObject m_MonsterGroup;

		public StoryEndCallbackContext(PlayableSunyaMainNode owner)
		{
			m_Owner = owner;
			m_FlowVersion = owner.m_PlayFlowVersion;
			m_WaveIndex = owner.m_CurrentMonsterWave;
			m_MonsterGroup = owner.m_CurrentActiveMonsterGroup;
		}

		public void OnWaveStoryEnd(bool isOver, StoryRealEndCallbackParam param)
		{
			m_Owner.OnWaveStoryEnd(m_FlowVersion, m_WaveIndex, m_MonsterGroup);
		}

		public void OnFinalStoryEnd(bool isOver, StoryRealEndCallbackParam param)
		{
			m_Owner.OnFinalStoryEnd(m_FlowVersion);
		}
	}

	protected enum EPlayableSunyaState
	{
		Idle,
		Start,
		Battle,
		Gap,
		Story,
		Finish
	}

	private ChallengeOperateHandle m_ChallengeHandle;

	[Name("所用怪物组索引", 0)]
	public BBParameter<string> monsterGroupSubObjIndexesStr;

	[Name("怪物组波次生成间隔", 0)]
	public BBParameter<string> monsterGroupSpawnIntervalStr;

	[Name("每波怪物组首次进战剧情ID", 0)]
	public BBParameter<string> storyIndexesStr;

	[Name("苏亚化消失演出前插入剧情ID", 0)]
	public BBParameter<int> finalStoryIndex;

	[Name("苏亚化消失演出前延迟", 0)]
	public BBParameter<float> finalStoryDelay;

	[Name("不生成宝箱", 0)]
	public BBParameter<bool> noNeedChest;

	[Name("挑战目标WordsKey", 0)]
	public BBParameter<string> challengeTargetWordKey;

	[Name("波次间飘字提示WordsKey", 0)]
	public BBParameter<string> waveFlyMessageWordsKey;

	[Name("所有波次完成后飘字", 0)]
	public BBParameter<string> waveFinishMsgWordsKey;

	[Name("空气墙半径", 0)]
	public BBParameter<float> airWallRadius;

	[Name("战斗中开启AOI屏蔽", 0)]
	public BBParameter<bool> isSetAOIDisable;

	[Name("不生成苏亚化核心", 0)]
	public BBParameter<bool> noSunyaCore;

	[Name("苏亚化消失演出Timeline名称", 0)]
	[ShowIf("_noSunyaCore", 0, false)]
	public BBParameter<string> sunyaClearTimelineName;

	private const string TAG_AIRWALL = "wall";

	private const string TAG_SUNYA_CORE = "core";

	private const string TAG_CHEST = "chest";

	private const float MONSTER_TELEPORT_DISTANCE = 10f;

	private int m_MaxMonsterWaveCount;

	private int m_CurrentMonsterWave;

	private int m_PlayFlowVersion;

	private bool m_IsInit;

	private float m_InternalTimer;

	private float m_WaitNextWaveTimer;

	private bool m_IsWaitingNextWave;

	private bool m_IsInBattle;

	private bool m_HasTriggeredWaveStory;

	private LangString m_ChallengeLangStr;

	private int m_ChallengeTargetItemId;

	private bool m_IsAirWallActive;

	private bool m_IsWaitingFinalPerformance;

	private float m_PlayFinalPerformanceTime;

	private bool m_IsPlayingFinalTimeline;

	private bool m_IsWaitingShowReward;

	private string m_WaveFlyMsg = "";

	private PlayableUnit m_PlayableUnit;

	private List<PlayableObject> m_MonsterGroupObjs;

	private WorldEcologyHideProcessor m_EcologyProcessor;

	private List<float> m_SpawnIntervals;

	private List<int> m_WaveStoryId;

	private PlayableObject m_CurrentActiveMonsterGroup;

	private PlayableObject m_Airwall;

	private PlayableObject m_SunyaCore;

	private PlayableObject m_Chest;

	private List<PlayableDirector> m_SunyaPlayableDirectors = new List<PlayableDirector>();

	private PlayableDirector m_SunyaClearPlayableDirector;

	private List<int> m_MonitoredMonsterEntityIds = new List<int>();

	private readonly Dictionary<int, MonsterPositionSample> m_MonsterPositionSamples = new Dictionary<int, MonsterPositionSample>();

	private FlowOutput m_Out;

	private FlowOutput m_OnEnterBattleOut;

	private FlowOutput m_OnMonsterWaveClearOut;

	private FlowOutput m_OnLeaveBattleOut;

	private FlowOutput m_AllFinishOut;

	private FlowOutput m_OnReset;

	private EPlayableSunyaState m_PlayFlowState;

	private bool _noSunyaCore => noSunyaCore?.value ?? false;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInputFlow);
		m_Out = AddFlowOutput("Out");
		m_OnEnterBattleOut = AddFlowOutput("进入战斗");
		m_OnMonsterWaveClearOut = AddFlowOutput("当前怪物波次清除完毕");
		m_OnLeaveBattleOut = AddFlowOutput("脱离战斗");
		m_AllFinishOut = AddFlowOutput("完成");
		m_OnReset = AddFlowOutput("重置时");
		AddValueOutput("当前怪物波数", () => m_CurrentMonsterWave);
	}

	protected override void OnStart()
	{
		m_ChallengeHandle = default;
		base.OnStart();
	}

	protected override void OnStop()
	{
		DeactivateEcology();
		if (m_ChallengeTargetItemId != 0)
		{
			m_ChallengeHandle.RemoveItem(m_ChallengeTargetItemId);
			CloseChallengeUI();
		}
		Dispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_IsInit)
		{
			return;
		}
		m_InternalTimer += deltaTime;
		m_EcologyProcessor?.ProcessPending();
		if (m_IsWaitingNextWave)
		{
			m_WaitNextWaveTimer += deltaTime;
			if (m_CurrentMonsterWave >= 0 && m_CurrentMonsterWave < m_SpawnIntervals.Count)
			{
				float num = m_SpawnIntervals.get_Item(m_CurrentMonsterWave);
				if (m_WaitNextWaveTimer >= num)
				{
					m_IsWaitingNextWave = false;
					m_WaitNextWaveTimer = 0f;
					SpawnMonsterWave();
				}
			}
		}
		if (m_IsWaitingFinalPerformance)
		{
			if (_noSunyaCore)
			{
				OnBeforeFinish();
				OnFinish();
			}
			else if (m_InternalTimer > m_PlayFinalPerformanceTime)
			{
				int num2 = finalStoryIndex?.value ?? 0;
				if (num2 != 0)
				{
					PlayFinalStory(num2);
				}
				else
				{
					PlayFinalTimeline();
				}
				m_IsWaitingFinalPerformance = false;
			}
		}
		if (m_IsPlayingFinalTimeline)
		{
			if (m_IsWaitingShowReward && m_SunyaClearPlayableDirector.time >= m_SunyaClearPlayableDirector.duration - 2.0)
			{
				m_IsWaitingShowReward = false;
				OnBeforeFinish();
			}
			if (m_SunyaClearPlayableDirector.time >= m_SunyaClearPlayableDirector.duration - 0.009999999776482582)
			{
				m_SunyaClearPlayableDirector.Pause();
				DestroySunyaCoreObject();
				m_IsPlayingFinalTimeline = false;
				OnFinish();
			}
		}
	}

	private void OnInputFlow(Flow f)
	{
		m_PlayFlowVersion++;
		m_IsInit = InitParameters();
		if (m_IsInit)
		{
			StartUpdateRunning();
		}
		if (!m_IsInit)
		{
			MJLog.LogError("[苏亚化] {0} 初始化玩法失败！", m_PlayableUnit?.id, ELogModule.Playable);
			m_Out.Call(f);
			return;
		}
		m_PlayFlowState = EPlayableSunyaState.Start;
		m_CurrentMonsterWave = 0;
		m_InternalTimer = 0f;
		m_WaitNextWaveTimer = 0f;
		m_IsWaitingNextWave = false;
		m_IsInBattle = false;
		m_HasTriggeredWaveStory = false;
		m_CurrentActiveMonsterGroup = null;
		m_MonsterPositionSamples.Clear();
		m_IsWaitingFinalPerformance = false;
		SpawnAirWall();
		SpawnSunyaCore();
		ActivateEcology();
		SpawnMonsterWave();
	}

	private bool InitParameters()
	{
		if (m_PlayableUnit == null)
		{
			m_PlayableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		}
		if (m_PlayableUnit == null)
		{
			MJLog.LogError("[苏亚化] 找不到玩法unit，初始化失败", ELogModule.Playable);
			return false;
		}
		if (m_MonsterGroupObjs == null)
		{
			m_MonsterGroupObjs = new List<PlayableObject>();
		}
		m_MonsterGroupObjs.Clear();
		if (string.IsNullOrEmpty(monsterGroupSubObjIndexesStr?.value))
		{
			foreach (PlayableObject item in m_PlayableUnit.FindAllPlayableObject())
			{
				if (item != null && item.IsEnemyGroup())
				{
					m_MonsterGroupObjs.Add(item);
				}
			}
		}
		else
		{
			string[] array = monsterGroupSubObjIndexesStr?.value.Split(',');
			foreach (string text in array)
			{
				if (string.IsNullOrEmpty(text))
				{
					MJLog.LogError("[苏亚化] {0} 怪物组波次Index配置错误，初始化失败", m_PlayableUnit.id, ELogModule.Playable);
					m_MonsterGroupObjs.Clear();
					return false;
				}
				PlayableObject playableObject2 = ((!int.TryParse(text, out var result)) ? m_PlayableUnit.FindFirstPlayableObjectWithTag(text) : m_PlayableUnit.FindPlayableObject(result));
				if (playableObject2 == null || !playableObject2.IsEnemyGroup())
				{
					MJLog.LogError("[苏亚化] {0} 怪物组波次{1}错误，找不到怪物组玩法物体或它不是怪物组，初始化失败", m_PlayableUnit.id, result, ELogModule.Playable);
					m_MonsterGroupObjs.Clear();
					return false;
				}
				m_MonsterGroupObjs.Add(playableObject2);
			}
		}
		m_MaxMonsterWaveCount = m_MonsterGroupObjs.Count;
		if (m_SpawnIntervals == null)
		{
			m_SpawnIntervals = AzurCollectionPool<List<float>, float>.Get();
		}
		m_SpawnIntervals.Clear();
		float result2 = 1f;
		if (!string.IsNullOrEmpty(monsterGroupSpawnIntervalStr?.value))
		{
			string[] array2 = monsterGroupSpawnIntervalStr.value.Split(",");
			_ = array2.Length;
			_ = m_MaxMonsterWaveCount;
			for (int j = 0; j < m_MaxMonsterWaveCount; j++)
			{
				if (j < array2.Length)
				{
					float.TryParse(array2[j], out result2);
				}
				m_SpawnIntervals.Add(result2);
			}
		}
		else
		{
			for (int k = 0; k < m_MaxMonsterWaveCount; k++)
			{
				m_SpawnIntervals.Add(result2);
			}
		}
		if (m_WaveStoryId == null)
		{
			m_WaveStoryId = AzurCollectionPool<List<int>, int>.Get();
		}
		m_WaveStoryId.Clear();
		if (!string.IsNullOrEmpty(storyIndexesStr?.value))
		{
			string[] array3 = storyIndexesStr.value.Split(",");
			_ = array3.Length;
			_ = m_MaxMonsterWaveCount;
			for (int l = 0; l < m_MaxMonsterWaveCount; l++)
			{
				int result3 = 0;
				if (l < array3.Length)
				{
					int.TryParse(array3[l], out result3);
				}
				m_WaveStoryId.Add(result3);
			}
		}
		m_ChallengeLangStr = TDWordsTable.GetData(challengeTargetWordKey.value).words;
		if (m_ChallengeLangStr == null)
		{
			MJLog.LogError("[苏亚化] {0} 给定的挑战目标Key:{1} 找不到对应words，初始化失败", m_PlayableUnit.id, challengeTargetWordKey?.value, ELogModule.Playable);
		}
		m_Airwall = m_PlayableUnit.FindFirstPlayableObjectWithTag("wall");
		if (m_Airwall == null)
		{
			MJLog.LogError("[苏亚化] {0} 未找到空气墙对象，初始化失败", m_PlayableUnit.id, ELogModule.Playable);
			return false;
		}
		if (!_noSunyaCore)
		{
			m_SunyaCore = m_PlayableUnit.FindFirstPlayableObjectWithTag("core");
			if (m_SunyaCore == null)
			{
				MJLog.LogError("[苏亚化] {0} 未找到苏亚化核心对象，初始化失败", m_PlayableUnit.id, ELogModule.Playable);
				return false;
			}
			if (string.IsNullOrEmpty(sunyaClearTimelineName?.value))
			{
				MJLog.LogError("[苏亚化] {0} 未配置苏亚化消失演出timeline，初始化失败", m_PlayableUnit.id, ELogModule.Playable);
				return false;
			}
		}
		m_Chest = m_PlayableUnit.FindFirstPlayableObjectWithTag("chest");
		m_WaveFlyMsg = TDWordsTable.Get(waveFlyMessageWordsKey?.value ?? "puzzle_floating_2");
		return true;
	}

	private void Dispose()
	{
		m_PlayFlowVersion++;
		if (m_PlayableUnit?.node != null)
		{
			m_PlayableUnit.node.OnPlayableStartEvent -= OnPlayableRealStart;
		}
		if (m_CurrentActiveMonsterGroup != null)
		{
			m_CurrentActiveMonsterGroup.OnEnemyGroupStatusChange -= OnMonsterGroupStatusChanged;
			m_CurrentActiveMonsterGroup = null;
		}
		if (m_SpawnIntervals != null)
		{
			m_SpawnIntervals.Clear();
			AzurCollectionPool<List<float>, float>.Release(m_SpawnIntervals);
			m_SpawnIntervals = null;
		}
		if (m_WaveStoryId != null)
		{
			m_WaveStoryId.Clear();
			AzurCollectionPool<List<int>, int>.Release(m_WaveStoryId);
			m_WaveStoryId = null;
		}
		m_IsInit = false;
		m_InternalTimer = 0f;
		m_WaitNextWaveTimer = 0f;
		m_IsWaitingNextWave = false;
		m_IsInBattle = false;
		m_HasTriggeredWaveStory = false;
		m_PlayFlowState = EPlayableSunyaState.Idle;
		m_IsAirWallActive = false;
		m_IsWaitingFinalPerformance = false;
		m_MonitoredMonsterEntityIds.Clear();
		m_MonsterPositionSamples.Clear();
		m_EcologyProcessor?.Dispose();
		m_EcologyProcessor = null;
	}

	private void SpawnMonsterWave()
	{
		if (m_CurrentMonsterWave < 0 || m_CurrentMonsterWave >= m_MaxMonsterWaveCount)
		{
			MJLog.LogError("[苏亚化] {0} 第{1}波怪物组索引超出范围0-{2}", m_PlayableUnit?.id, m_CurrentMonsterWave, m_MaxMonsterWaveCount, ELogModule.Playable);
			return;
		}
		m_CurrentActiveMonsterGroup = m_MonsterGroupObjs.get_Item(m_CurrentMonsterWave);
		m_HasTriggeredWaveStory = false;
		m_MonsterPositionSamples.Clear();
		m_CurrentActiveMonsterGroup.OnEnemyGroupStatusChange -= OnMonsterGroupStatusChanged;
		m_CurrentActiveMonsterGroup.OnEnemyGroupStatusChange += OnMonsterGroupStatusChanged;
		m_PlayFlowState = EPlayableSunyaState.Battle;
		m_CurrentActiveMonsterGroup.CreateEntity();
	}

	private void OnMonsterGroupStatusChanged(PlayableObject monsterGroup, PlayableObject.EnemyGroupStatus status)
	{
		if (monsterGroup != m_CurrentActiveMonsterGroup)
		{
			MJLog.LogError("[苏亚化] currentActiveMonsterGroup 意外出错！", ELogModule.Playable);
			return;
		}
		if (status == PlayableObject.EnemyGroupStatus.None)
		{
			monsterGroup.enemyGroup?.PropertyVariable.SetRuntimeData("ForbidLeaveBattle", value: true);
			monsterGroup.enemyGroup?.EventOnAllEnemyCreated.Remove(EnemyGroupTryEnterBattle);
			monsterGroup.enemyGroup?.EventOnAllEnemyCreated.Add(EnemyGroupTryEnterBattle);
		}
		switch (status)
		{
		case PlayableObject.EnemyGroupStatus.EnterBattle:
			OnWaveEnterBattle();
			break;
		case PlayableObject.EnemyGroupStatus.LeaveBattle:
			if (monsterGroup.enemyGroupLastLeaveBattleReason != ELeaveBattleReason.MonsterAllDie)
			{
				OnWaveLeaveBattle();
			}
			break;
		case PlayableObject.EnemyGroupStatus.AllEnemyDying:
			OnWaveClear();
			break;
		}
	}

	private void EnemyGroupTryEnterBattle(EnemyGroupUnit enemyGroupUnit)
	{
		enemyGroupUnit.TryEnterBattleWithAround(airWallRadius.value);
		enemyGroupUnit.EventOnAllEnemyCreated.Remove(EnemyGroupTryEnterBattle);
	}

	private void OnWaveEnterBattle()
	{
		if (!m_IsInit)
		{
			return;
		}
		if (!m_IsInBattle)
		{
			m_IsInBattle = true;
			if (!AzurWorld.PlayableUnitMgr.IsPlayableRunning(m_PlayableUnit.id))
			{
				if (IsOnFlyMount())
				{
					AzurWorld.mountMgr.ReqLeaveMount(isForce: true, OnPlayerMountStatusChanged);
				}
				else
				{
					TryStart();
				}
			}
			else
			{
				OnAfterPlayableRealStart();
			}
		}
		else if (AzurWorld.PlayableUnitMgr.IsPlayableRunning(m_PlayableUnit.id))
		{
			TryPlayWaveStory();
		}
	}

	private bool IsOnFlyMount()
	{
		if (AzurWorld.playerMgr.myPlayerUnitAdapter != null && AzurWorld.playerMgr.myPlayerData.isMountMainControl && MountUtil.CheckCanMountSwitchToStatusByConfigId(AzurWorld.mountMgr.GetRideMountConfigId(), WorldMapPlayerMountStatusType.WmpmstFly))
		{
			return true;
		}
		return false;
	}

	private void OnPlayerMountStatusChanged(int errorCode, object msg)
	{
		TryStart();
	}

	private void TryStart()
	{
		if (m_IsInit && m_IsInBattle && m_CurrentActiveMonsterGroup != null)
		{
			PlayableUnitHelper.TryStartPlayable(m_PlayableUnit, OnPlayableRealStart);
		}
	}

	private void OnPlayableRealStart(PlayableUnit playableUnit)
	{
		if (playableUnit != null && playableUnit.node != null && playableUnit == m_PlayableUnit)
		{
			playableUnit.node.OnPlayableStartEvent -= OnPlayableRealStart;
			OnAfterPlayableRealStart();
		}
	}

	private void OnAfterPlayableRealStart()
	{
		if (m_IsInit && m_IsInBattle && m_CurrentActiveMonsterGroup != null)
		{
			if (isSetAOIDisable.value)
			{
				m_EcologyProcessor?.SetBattleBlock(block: true);
			}
			ShowChallengeUI();
			ShowAirWall(active: true);
			if (m_MaxMonsterWaveCount > 1)
			{
				m_PlayableUnit.node?.SetBattleWaveMode(waveMode: true);
			}
			m_OnEnterBattleOut.Call(Flow.New);
			TryPlayWaveStory();
		}
	}

	private void OnWaveLeaveBattle()
	{
		m_IsInBattle = false;
		ResetPerformance();
		m_OnLeaveBattleOut.Call(Flow.New);
	}

	private void OnWaveClear()
	{
		if (m_CurrentActiveMonsterGroup == null)
		{
			return;
		}
		m_CurrentMonsterWave++;
		m_CurrentActiveMonsterGroup.OnEnemyGroupStatusChange -= OnMonsterGroupStatusChanged;
		m_CurrentActiveMonsterGroup = null;
		m_ChallengeHandle.UpdateItemData(new ChallengeItemCounterUpdateData
		{
			Id = m_ChallengeTargetItemId,
			DeltaNum = 1,
			UseNewNum = false,
			NewNum = 0
		});
		if (m_CurrentMonsterWave >= m_MaxMonsterWaveCount)
		{
			m_IsWaitingFinalPerformance = true;
			m_IsWaitingShowReward = true;
			m_PlayFinalPerformanceTime = m_InternalTimer + finalStoryDelay.value;
			WorldAdapter.ShowFlyMsg(waveFinishMsgWordsKey?.value ?? "puzzle_floating_3", isWordsKey: true);
		}
		else
		{
			m_IsWaitingNextWave = true;
			m_WaitNextWaveTimer = 0f;
			m_PlayFlowState = EPlayableSunyaState.Gap;
			if (m_CurrentMonsterWave >= 0 && m_CurrentMonsterWave < m_MaxMonsterWaveCount)
			{
				m_SpawnIntervals.get_Item(m_CurrentMonsterWave);
			}
			AzurWorld.FlymsgManager.EnqueueBattle(m_WaveFlyMsg, 0);
		}
		m_OnMonsterWaveClearOut.Call(Flow.New);
	}

	private void TryPlayWaveStory()
	{
		if (m_IsInit && m_IsInBattle && !m_HasTriggeredWaveStory && m_CurrentActiveMonsterGroup != null && m_CurrentActiveMonsterGroup.enemyGroupStatus == PlayableObject.EnemyGroupStatus.EnterBattle && m_WaveStoryId != null && m_CurrentMonsterWave >= 0 && m_CurrentMonsterWave < m_WaveStoryId.Count)
		{
			int num = m_WaveStoryId.get_Item(m_CurrentMonsterWave);
			if (num > 0)
			{
				m_HasTriggeredWaveStory = true;
				m_PlayFlowState = EPlayableSunyaState.Story;
				StoryEndCallbackContext storyEndCallbackContext = new StoryEndCallbackContext(this);
				AzurWorld.StoryMgr.PlayStory(num, storyEndCallbackContext.OnWaveStoryEnd);
			}
		}
	}

	private void OnWaveStoryEnd(int flowVersion, int waveIndex, PlayableObject monsterGroup)
	{
		if (m_IsInit && flowVersion == m_PlayFlowVersion && waveIndex == m_CurrentMonsterWave && monsterGroup != null && monsterGroup == m_CurrentActiveMonsterGroup && m_PlayFlowState == EPlayableSunyaState.Story)
		{
			m_PlayFlowState = EPlayableSunyaState.Battle;
		}
	}

	private void PlayFinalStory(int storyId)
	{
		m_PlayFlowState = EPlayableSunyaState.Story;
		StoryEndCallbackContext storyEndCallbackContext = new StoryEndCallbackContext(this);
		AzurWorld.StoryMgr.PlayStory(storyId, storyEndCallbackContext.OnFinalStoryEnd);
	}

	private void OnFinalStoryEnd(int flowVersion)
	{
		if (m_IsInit && flowVersion == m_PlayFlowVersion && m_CurrentMonsterWave >= m_MaxMonsterWaveCount && m_PlayFlowState == EPlayableSunyaState.Story && !m_IsPlayingFinalTimeline)
		{
			PlayFinalTimeline();
		}
	}

	private void PlayFinalTimeline()
	{
		m_IsPlayingFinalTimeline = true;
		m_SunyaClearPlayableDirector.Stop();
		m_SunyaClearPlayableDirector.Play();
		SyncState(4);
	}

	private void OnBeforeFinish()
	{
		AzurWorld.ChallengeMgr.ShowChallengeSettle(suc: true);
		ResetPerformance();
	}

	private void OnChestCreated(PlayableObject chestObject)
	{
		AzurWorld.ScreenUIMgr.CreateScreenUI(chestObject.entityHandle, ScreenUIDefine.EHideType.Time, 9999999f, 3);
		SyncState(5);
	}

	private void ResetPerformance()
	{
		m_EcologyProcessor?.SetBattleBlock(block: false);
		ShowAirWall(active: false);
		CloseChallengeUI();
	}

	private void OnFinish()
	{
		if (noNeedChest.value)
		{
			PlayableUnitHelper.SetPlayableUnitFinish(m_PlayableUnit);
		}
		m_AllFinishOut.Call(Flow.New);
		StopUpdateRunning();
	}

	private void OnResetCall()
	{
		m_OnReset.Call(Flow.New);
	}

	private void SyncState(int step)
	{
		if (m_PlayableUnit.stateStep != step)
		{
			PlayableUnitHelper.SyncPlayableUnitState(m_PlayableUnit, step);
		}
	}

	private void MonitorMonsterPositions(float deltaTime)
	{
		EnemyGroupUnit enemyGroupUnit = m_CurrentActiveMonsterGroup?.enemyGroup;
		if (enemyGroupUnit == null)
		{
			return;
		}
		m_MonitoredMonsterEntityIds.Clear();
		enemyGroupUnit.GetAllEnemyEntityId(ref m_MonitoredMonsterEntityIds);
		Vector3 monsterMonitorCenter = GetMonsterMonitorCenter();
		float num = Mathf.Max(0f, airWallRadius?.value ?? 0f);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int frameCount = Time.frameCount;
		foreach (int monitoredMonsterEntityId in m_MonitoredMonsterEntityIds)
		{
			if (monitoredMonsterEntityId == 0)
			{
				continue;
			}
			Entity entity = EntityManager.GetEntity(monitoredMonsterEntityId)?.entity;
			if (entity == null)
			{
				continue;
			}
			Vector3 vector = entity.transform.position;
			Vector3 vector2 = vector - monsterMonitorCenter;
			float magnitude = new Vector2(vector2.x, vector2.z).magnitude;
			bool flag = num > 0f && magnitude > num;
			if (m_MonsterPositionSamples.TryGetValue(monitoredMonsterEntityId, out var value))
			{
				Vector3.Distance(value.position, vector);
				_ = 10f;
				if (flag && !value.wasOutsideAirWall)
				{
					LogMonsterOutsideAirWall(monitoredMonsterEntityId, entity.data.configName, vector, monsterMonitorCenter, magnitude, num, deltaTime, value.position, value.realtime, value.frame);
				}
			}
			else if (flag)
			{
				LogMonsterOutsideAirWall(monitoredMonsterEntityId, entity.data.configName, vector, monsterMonitorCenter, magnitude, num, deltaTime, vector, realtimeSinceStartup, frameCount);
			}
			m_MonsterPositionSamples.set_Item(monitoredMonsterEntityId, new MonsterPositionSample
			{
				position = vector,
				realtime = realtimeSinceStartup,
				frame = frameCount,
				wasOutsideAirWall = flag
			});
		}
	}

	private Vector3 GetMonsterMonitorCenter()
	{
		if (m_SunyaCore != null)
		{
			return m_SunyaCore.Pos;
		}
		if (m_Airwall != null)
		{
			return m_Airwall.Pos;
		}
		return m_PlayableUnit?.Pos ?? Vector3.zero;
	}

	private void LogMonsterOutsideAirWall(int entityId, string configName, Vector3 position, Vector3 center, float distanceToCenter2D, float radius, float deltaTime, Vector3 previousPosition, float previousRealtime, int previousFrame)
	{
	}

	private void SpawnSunyaCore()
	{
		if (!_noSunyaCore && m_SunyaCore != null)
		{
			m_SunyaCore.CreateEntity();
			if (m_SunyaCore.entity != null && m_SunyaCore.entityId != 0)
			{
				OnSunyaCoreCreated(m_SunyaCore);
				return;
			}
			m_SunyaCore.OnEntityCreated -= OnSunyaCoreCreated;
			m_SunyaCore.OnEntityCreated += OnSunyaCoreCreated;
		}
	}

	private void OnSunyaCoreCreated(PlayableObject sunyaCoreObject)
	{
		if (sunyaCoreObject?.entityHandle == null || !GraphHelper.GetTimeLineDirector(sunyaCoreObject.entityHandle, sunyaClearTimelineName.value, m_SunyaPlayableDirectors, ref m_SunyaClearPlayableDirector))
		{
			return;
		}
		if (m_SunyaClearPlayableDirector != null && m_SunyaClearPlayableDirector.state == PlayState.Playing)
		{
			m_SunyaClearPlayableDirector.Pause();
		}
		Transform transform = sunyaCoreObject.entityHandle.entity?.transform?.GetRawTransform();
		if (transform != null)
		{
			SunyaVolume componentInChildren = transform.GetComponentInChildren<SunyaVolume>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.maxRange = airWallRadius.value;
			}
		}
	}

	private void DestroySunyaCoreObject()
	{
		if (_noSunyaCore || m_SunyaCore == null)
		{
			return;
		}
		if (!m_SunyaCore.TryGetWorldEntity(out var entityHandle) || m_SunyaCore.GetAoiItemSid() == 0)
		{
			m_SunyaCore.DestroyInstance();
			return;
		}
		WorldHelper.DissolveEntity(entityHandle, destroy: false, 2f, isShow: false, EEntityHideSource.BluePrintCommon, () =>
		{
			m_SunyaCore.DestroyInstance();
		});
	}

	private void SpawnAirWall()
	{
		if (m_Airwall != null)
		{
			m_Airwall.CreateEntity();
			m_Airwall.SetIgnoreAoi(ignore: true);
			if (m_Airwall.entity != null && m_Airwall.entityId != 0)
			{
				OnAirWallCreated(m_Airwall);
				return;
			}
			m_Airwall.OnEntityCreated -= OnAirWallCreated;
			m_Airwall.OnEntityCreated += OnAirWallCreated;
		}
	}

	private void OnAirWallCreated(PlayableObject airWallObject)
	{
		airWallObject.OnEntityCreated -= OnAirWallCreated;
		EntityHandle entityHandle = airWallObject.entityHandle;
		if (entityHandle != null && entityHandle.entity != null)
		{
			AirWallSystem system = entityHandle.entity.GetSystem<AirWallSystem>();
			if (system == null)
			{
				system = ClassManager.Get<AirWallSystem>();
				entityHandle.entity.AddSystem(system);
			}
			using (LeaveWallTransmitArgs leaveWallTransmitArgs = ClassManager.Get<LeaveWallTransmitArgs>())
			{
				leaveWallTransmitArgs.radius = airWallRadius.value;
				leaveWallTransmitArgs.centerPos = entityHandle.entity.transform.position;
				leaveWallTransmitArgs.disableEffect = false;
				leaveWallTransmitArgs.setParentToEntity = true;
				entityHandle.entity.Transmit(ETransmitType.CreateLeaveWall, leaveWallTransmitArgs);
			}
			ShowAirWall(active: false);
		}
	}

	private void ShowAirWall(bool active)
	{
		if (m_Airwall.entityHandle?.entity == null)
		{
			return;
		}
		AzurWorld.visbleMgr.SetEntityVisible(active, m_Airwall.entityHandle.entity.data.entityId, EEntityHideSource.Common);
		if (active)
		{
			m_Airwall.entityHandle.entity.Transmit(ETransmitType.StartCheckLeaveWall, null);
			if (!m_IsAirWallActive)
			{
				EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.BattleStateChange, OnBattleStateChangeSetAirWall);
			}
		}
		else
		{
			m_PlayableUnit.node?.CancelAutoEnterBattle();
			if (m_IsAirWallActive)
			{
				EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.BattleStateChange, OnBattleStateChangeSetAirWall);
			}
		}
		m_IsAirWallActive = active;
	}

	private void OnBattleStateChangeSetAirWall(EBattleEvents eBattleEvent, VarList args)
	{
		if (m_IsAirWallActive && args.GetInt(1) == 3)
		{
			m_IsInBattle = false;
			ResetPerformance();
		}
	}

	private void ShowChallengeUI()
	{
		ChallengeMutexKey sourceKey = ChallengeHelper.GetSourceKey(graph.graphTarget?.GetTarget<PlayableUnit>(), graph.GetInstanceID());
		m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(sourceKey);
		m_ChallengeHandle.ClearTargets();
		ChallengeItemCounterInitData data = new ChallengeItemCounterInitData
		{
			Content = m_ChallengeLangStr.value,
			MaxNum = m_MaxMonsterWaveCount,
			StartNum = m_CurrentMonsterWave,
			itemGroup = EItemGroup.Main
		};
		m_ChallengeTargetItemId = m_ChallengeHandle.AddItem(data);
	}

	private void CloseChallengeUI()
	{
		m_ChallengeHandle.CloseChallengeTarget();
	}

	private void ActivateEcology()
	{
		if (m_PlayableUnit != null && m_Airwall != null)
		{
			if (m_EcologyProcessor == null)
			{
				m_EcologyProcessor = new WorldEcologyHideProcessor(EEntityHideSource.SunyaPlayable, "[苏亚化][Ecology]", WorldEcologyHideProcessor.IsDefaultProtectedEnemyGroup);
			}
			m_EcologyProcessor.TryActivateOrRefresh(new WorldEcologyHideProcessor.AreaParams
			{
				areaKey = m_PlayableUnit.id,
				center = m_Airwall.Pos,
				radius = (airWallRadius?.value ?? 25f),
				logIdentity = $"playableId:{m_PlayableUnit.id}",
				blockAOICreate = true,
				aoiExcludeId = m_PlayableUnit.id,
				aoiExcludeHeight = 500f
			});
		}
	}

	private void DeactivateEcology()
	{
		if (m_PlayableUnit != null)
		{
			m_EcologyProcessor?.SetBattleBlock(block: false);
			m_EcologyProcessor?.DeactivateArea(m_PlayableUnit.id);
		}
	}
}

using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Story.NpcDialog;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogController : IClass
{
	private enum EStage
	{
		Init,
		Apply,
		Playing,
		Revert,
		End
	}

	private EStage _stageValue;

	private bool _isEnd;

	private bool _isPaused;

	private List<List<NpcDialogProcess>> _currentSteps;

	private int _currentStepIndex;

	private bool _isApplyDirection;

	private List<List<NpcDialogProcess>> _applySteps = new List<List<NpcDialogProcess>>();

	private List<List<NpcDialogProcess>> _revertSteps = new List<List<NpcDialogProcess>>();

	private List<NpcDialogProcess> _allProcesses = new List<NpcDialogProcess>();

	private NpcDialogPlayer _player;

	private Dictionary<(int, long), NpcDialogActor> _npcActors = new Dictionary<(int, long), NpcDialogActor>();

	private HashSet<(int, long)> _pendingNpcRefs;

	private Dictionary<(int, long), (Vector3, float)> _npcWaitingTurns;

	private bool _hasNpcCreatedListener;

	private List<EntityHandle> _npcList;

	private Action<bool, StoryRealEndCallbackParam> _storyRealEndCallback;

	private Action<StoryReturnParam> _sectionBeginCb;

	private Action<StoryReturnParam> _sectionEndCb;

	private EStage _stage
	{
		get
		{
			return _stageValue;
		}
		set
		{
			_stageValue = value;
		}
	}

	public NpcDialogGroupData data { get; set; }

	public int storyId { get; set; }

	public bool IsTaskStory { get; private set; }

	public EStoryStopReason stopReason { get; private set; }

	public int endTag { get; set; }

	public bool isSkip { get; set; }

	public bool isContinuous { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Play(int storyId, Action<bool, StoryRealEndCallbackParam> storyRealEndCallback, Action<StoryReturnParam> sectionBeginCb, Action<StoryReturnParam> sectionEndCb, StoryCallPlayParam param = null, bool isContinuous = false)
	{
		this.storyId = storyId;
		_npcList = param?.npcList;
		_storyRealEndCallback = storyRealEndCallback;
		_sectionBeginCb = sectionBeginCb;
		_sectionEndCb = sectionEndCb;
		_isEnd = false;
		stopReason = EStoryStopReason.Normal;
		IsTaskStory = param?.isTaskStory ?? false;
		isSkip = false;
		this.isContinuous = isContinuous;
		endTag = 0;
		_applySteps.Clear();
		_revertSteps.Clear();
		_allProcesses.Clear();
		_player = null;
		_stage = EStage.Init;
		InitData();
		InitNpcActors();
		BuildSteps();
		_sectionBeginCb?.Invoke(new StoryReturnParam());
		StartApply();
	}

	public void OnUpdate(float deltaTime)
	{
		if (_isEnd || _isPaused)
		{
			return;
		}
		RefreshMainPlayerActor();
		if (_stage == EStage.Apply || _stage == EStage.Revert)
		{
			UpdateSteps(deltaTime);
		}
		if (_stage == EStage.Playing && _player != null)
		{
			_player.OnUpdate(deltaTime);
		}
		foreach (KeyValuePair<(int, long), NpcDialogActor> npcActor in _npcActors)
		{
			npcActor.Value.OnUpdate(deltaTime);
		}
	}

	private void StartSteps(List<List<NpcDialogProcess>> steps, bool isApply, Action onAllComplete)
	{
		_currentSteps = steps;
		_currentStepIndex = 0;
		_isApplyDirection = isApply;
		TryStartCurrentStep(onAllComplete);
	}

	private void TryStartCurrentStep(Action onAllComplete)
	{
		if (_currentStepIndex >= _currentSteps.Count)
		{
			onAllComplete?.Invoke();
			return;
		}
		foreach (NpcDialogProcess item in _currentSteps.get_Item(_currentStepIndex))
		{
			if (_isApplyDirection)
			{
				item.Apply(this);
			}
			else
			{
				item.Revert(this);
			}
		}
	}

	private void UpdateSteps(float deltaTime)
	{
		if (_currentSteps == null || _currentStepIndex >= _currentSteps.Count)
		{
			return;
		}
		List<NpcDialogProcess> list = _currentSteps.get_Item(_currentStepIndex);
		bool flag = true;
		foreach (NpcDialogProcess item in list)
		{
			if (!(_isApplyDirection ? item.IsApplyComplete : item.IsRevertComplete))
			{
				if (_isApplyDirection)
				{
					item.ApplyUpdate(this, deltaTime);
				}
				else
				{
					item.RevertUpdate(this, deltaTime);
				}
				if (!(_isApplyDirection ? item.IsApplyComplete : item.IsRevertComplete))
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			_currentStepIndex++;
			if (_stage == EStage.Apply)
			{
				TryStartCurrentStep(OnApplyAllComplete);
			}
			else if (_stage == EStage.Revert)
			{
				TryStartCurrentStep(DoEnd);
			}
		}
	}

	private void StartApply()
	{
		_stage = EStage.Apply;
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayStory);
		InputManager.SetUIActionEnabled(v: false);
		StartSteps(_applySteps, isApply: true, OnApplyAllComplete);
	}

	private void OnApplyAllComplete()
	{
		ReleasePlayStoryInputLock();
		_stage = EStage.Playing;
		_player = new NpcDialogPlayer();
		_player.OnEnter(this, OnPlayingComplete);
	}

	private void OnPlayingComplete()
	{
		if (!_isEnd)
		{
			_player.OnExit();
			StartRevert(EStoryStopReason.Normal);
		}
	}

	private void StartRevert(EStoryStopReason reason)
	{
		stopReason = reason;
		_stage = EStage.Revert;
		StartSteps(_revertSteps, isApply: false, DoEnd);
	}

	public void PlayNextDialog()
	{
		if (_stage == EStage.Playing && _player != null)
		{
			_player.PlayNext();
		}
	}

	public void JumpToDialog(int dialogId)
	{
		if (_stage == EStage.Playing && _player != null)
		{
			_player.JumpToDialog(dialogId);
		}
	}

	public void TryPlayNextDialog()
	{
		if (_stage == EStage.Playing && _player != null)
		{
			_player.TryPlayNextDialog();
		}
	}

	public void PauseOnReview(bool isPause)
	{
		_isPaused = isPause;
		AudioManager.Play(isPause ? "Global_Pause_Narrative" : "Global_Resume_Narrative");
		(UIManager.GetPage("dialogNpcWindow_NewStory") as PageStory)?.SetUIPause(isPause);
		_player?.SetPause(isPause);
	}

	public void SkipNpcDialog()
	{
		if (!_isEnd && _stage == EStage.Playing)
		{
			isSkip = true;
			_player?.SkipNpcDialog();
		}
	}

	public void Stop(EStoryStopReason reason = EStoryStopReason.Normal)
	{
		if (!_isEnd && _stage == EStage.Playing)
		{
			_player?.OnExit();
			_player = null;
			StartRevert(reason);
		}
	}

	public void ForceDispose()
	{
		if (_isEnd)
		{
			return;
		}
		if (_stage == EStage.Playing)
		{
			_player?.OnExit();
			_player = null;
			StartRevert(EStoryStopReason.Force);
		}
		else
		{
			if (_stage != EStage.Apply && _stage != EStage.Init)
			{
				return;
			}
			_player?.OnExit();
			_player = null;
			stopReason = EStoryStopReason.Force;
			foreach (NpcDialogProcess allProcess in _allProcesses)
			{
				allProcess.ForceRevert(this);
			}
			ReleasePlayStoryInputLock();
			DoEnd();
		}
	}

	private void DoEnd()
	{
		if (!_isEnd)
		{
			ReleasePlayStoryInputLock();
			_isEnd = true;
			_stage = EStage.End;
			_currentSteps = null;
			DisposeAllNpcActors();
			AzurWorld.StoryMgr?.ClearPlayedFrag();
			StoreManager.GetStore<StoryStore>()?.ReportStoryWatch(storyId, 1, endTag, isSkip);
			Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = _storyRealEndCallback;
			_storyRealEndCallback = null;
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.StoryRealEnd, VarList.Get() < storyId);
			StoryReturnParam storyReturnParam = new StoryReturnParam
			{
				EndTag = endTag,
				SkipTag = (isSkip ? 1 : 0)
			};
			_sectionEndCb?.Invoke(storyReturnParam);
			AzurWorld.NpcDialogMgr?.OnNpcDialogEnd(this);
			if (storyRealEndCallback != null && stopReason == EStoryStopReason.Normal)
			{
				storyRealEndCallback(arg1: true, new StoryRealEndCallbackParam
				{
					stopTag = endTag,
					endParam = storyReturnParam
				});
			}
		}
	}

	private static void ReleasePlayStoryInputLock()
	{
		if (InputManager.GetForbidInput(InputManager.EForbidInputReason.PlayStory))
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayStory);
		}
		InputManager.SetUIActionEnabled(v: true);
	}

	private void InitData()
	{
		List<int> idListByStoryId = TDStoryConvenientTable.GetIdListByStoryId(storyId);
		if (idListByStoryId == null || idListByStoryId.Count == 0)
		{
			return;
		}
		NpcDialogGroupData npcDialogGroupData = new NpcDialogGroupData
		{
			storyId = storyId,
			dialogDataDict = new Dictionary<int, NpcDialogItemData>(),
			dialogIdList = new List<int>()
		};
		for (int i = 0; i < idListByStoryId.Count; i++)
		{
			TDStoryConvenient tDStoryConvenient = TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetData(idListByStoryId.get_Item(i));
			int result = -1;
			if (!string.IsNullOrEmpty(tDStoryConvenient.next_ID))
			{
				int.TryParse(tDStoryConvenient.next_ID, out result);
				if (result == 0)
				{
					result = -1;
				}
			}
			List<NpcDialogOption> list = new List<NpcDialogOption>();
			TryAddOption(list, tDStoryConvenient.option1.value, tDStoryConvenient.option1_GotoiD);
			TryAddOption(list, tDStoryConvenient.option2.value, tDStoryConvenient.option2_GotoiD);
			TryAddOption(list, tDStoryConvenient.option3.value, tDStoryConvenient.option3_GotoiD);
			TryAddOption(list, tDStoryConvenient.option4.value, tDStoryConvenient.option4_GotoiD);
			TryAddOption(list, tDStoryConvenient.option5.value, tDStoryConvenient.option5_GotoiD);
			ParseUnlockConditions(list, tDStoryConvenient.option_unlockcondition);
			NpcDialogItemData value = new NpcDialogItemData
			{
				id = tDStoryConvenient.id,
				speakerName = tDStoryConvenient.speaker_Name.value,
				dialogContent = tDStoryConvenient.dialog_Detail.value,
				uiStyle = TDStoryConvenientTable.ConvertType(tDStoryConvenient.type),
				isBlackFadeIn = (tDStoryConvenient.fadeIn == 1),
				isBlackFadeOut = (tDStoryConvenient.fadeOut == 1),
				nextId = result,
				heroId = TDStoryConvenientTable.ParseHeroId(tDStoryConvenient.hero_id),
				heroEmotionId = TDStoryConvenientTable.ParseHeroEmotionId(tDStoryConvenient.hero_id),
				voiceEventId = tDStoryConvenient.voiceEventId,
				sound = tDStoryConvenient.sound,
				options = ((list.Count > 0) ? list : null),
				tagId = tDStoryConvenient.tag_id,
				playerPosition = tDStoryConvenient.player_position,
				playerRotation = tDStoryConvenient.player_rotation,
				turnConfigs = ParseTurnConfigs(tDStoryConvenient.turn),
				animConfigs = ParseAnimConfigs(tDStoryConvenient.play_anim),
				expandId = (ENpcDialogExpand)tDStoryConvenient.expandld,
				expandParams = tDStoryConvenient.expandParams,
				npcDialogType = ((tDStoryConvenient.expandld == 1) ? ENpcDialogType.Book : ENpcDialogType.Dialog),
				voiceNpcType = (EVoiceNpcType)tDStoryConvenient.voiceNpcType,
				voiceNpcId = tDStoryConvenient.voiceNpcId
			};
			npcDialogGroupData.dialogDataDict.Add(value.id, value);
			npcDialogGroupData.dialogIdList.Add(value.id);
		}
		TDStoryConvenient tDStoryConvenient2 = TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetData(idListByStoryId.get_Item(0));
		npcDialogGroupData.forceDismount = tDStoryConvenient2.forceDismount == 1;
		npcDialogGroupData.forceSwitchProtagonist = tDStoryConvenient2.forceSwitchProtagonist != -1;
		data = npcDialogGroupData;
	}

	private static void TryAddOption(List<NpcDialogOption> options, string text, int gotoId)
	{
		if (!string.IsNullOrEmpty(text))
		{
			options.Add(new NpcDialogOption
			{
				text = text,
				gotoId = gotoId
			});
		}
	}

	private static void ParseUnlockConditions(List<NpcDialogOption> options, string unlockConditionStr)
	{
		if (options == null || options.Count == 0 || string.IsNullOrEmpty(unlockConditionStr))
		{
			return;
		}
		string[] array = unlockConditionStr.Split('|');
		for (int i = 0; i < array.Length && i < options.Count; i++)
		{
			string text = array[i];
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split('#');
				if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					NpcDialogOption value = options.get_Item(i);
					value.unlockConditionType = result;
					value.unlockConditionParam = result2;
					options.set_Item(i, value);
				}
			}
		}
	}

	private static List<NpcDialogTurnData> ParseTurnConfigs(string turnString)
	{
		string[] array = turnString.Split('|');
		List<NpcDialogTurnData> list = new List<NpcDialogTurnData>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			if (array2.Length >= 5 && int.TryParse(array2[0], out var result) && long.TryParse(array2[1], out var result2) && int.TryParse(array2[2], out var result3) && long.TryParse(array2[3], out var result4) && float.TryParse(array2[4], out var result5))
			{
				list.Add(new NpcDialogTurnData
				{
					source = new NpcDialogActorRef
					{
						taskId = result,
						npcId = result2
					},
					target = new NpcDialogActorRef
					{
						taskId = result3,
						npcId = result4
					},
					rotateSpeed = result5
				});
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private static List<NpcDialogAnimData> ParseAnimConfigs(string animString)
	{
		string[] array = animString.Split('|');
		List<NpcDialogAnimData> list = new List<NpcDialogAnimData>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			if (array2.Length < 3 || !int.TryParse(array2[0], out var result) || !long.TryParse(array2[1], out var result2))
			{
				continue;
			}
			List<string> list2 = new List<string>();
			for (int j = 2; j < array2.Length; j++)
			{
				if (!string.IsNullOrEmpty(array2[j]))
				{
					list2.Add(array2[j]);
				}
			}
			if (list2.Count != 0)
			{
				list.Add(new NpcDialogAnimData
				{
					npc = new NpcDialogActorRef
					{
						taskId = result,
						npcId = result2
					},
					anims = list2
				});
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private void InitNpcActors()
	{
		if (data.dialogDataDict == null)
		{
			return;
		}
		HashSet<(int, long)> hashSet = new HashSet<(int, long)>();
		foreach (KeyValuePair<int, NpcDialogItemData> item3 in data.dialogDataDict)
		{
			NpcDialogItemData value = item3.Value;
			if (value.turnConfigs != null)
			{
				for (int i = 0; i < value.turnConfigs.Count; i++)
				{
					hashSet.Add((value.turnConfigs.get_Item(i).source.taskId, value.turnConfigs.get_Item(i).source.npcId));
					hashSet.Add((value.turnConfigs.get_Item(i).target.taskId, value.turnConfigs.get_Item(i).target.npcId));
				}
			}
			if (value.animConfigs != null)
			{
				for (int j = 0; j < value.animConfigs.Count; j++)
				{
					hashSet.Add((value.animConfigs.get_Item(j).npc.taskId, value.animConfigs.get_Item(j).npc.npcId));
				}
			}
		}
		foreach (var item4 in hashSet)
		{
			int item = item4.Item1;
			long item2 = item4.Item2;
			NpcDialogActorRef npcRef = new NpcDialogActorRef
			{
				taskId = item,
				npcId = item2
			};
			NpcDialogActor npcDialogActor = new NpcDialogActor();
			if (npcDialogActor.Init(npcRef, _npcList))
			{
				_npcActors.set_Item((item, item2), npcDialogActor);
			}
			else if (npcRef.IsTaskNpc)
			{
				if (_pendingNpcRefs == null)
				{
					_pendingNpcRefs = new HashSet<(int, long)>();
				}
				_pendingNpcRefs.Add((item, item2));
			}
		}
		HashSet<(int, long)> pendingNpcRefs = _pendingNpcRefs;
		if (pendingNpcRefs != null && pendingNpcRefs.Count > 0)
		{
			RegisterNpcCreatedEvent();
		}
	}

	private NpcDialogActor GetNpcActor(NpcDialogActorRef npcRef)
	{
		(int, long) key = (npcRef.taskId, npcRef.npcId);
		_npcActors.TryGetValue(key, out var value);
		return value;
	}

	public void ExecuteTurns(List<NpcDialogTurnData> turnConfigs)
	{
		if (turnConfigs == null)
		{
			return;
		}
		for (int i = 0; i < turnConfigs.Count; i++)
		{
			NpcDialogTurnData npcDialogTurnData = turnConfigs.get_Item(i);
			NpcDialogActor npcActor = GetNpcActor(npcDialogTurnData.source);
			if (npcActor == null)
			{
				if (npcDialogTurnData.source.IsTaskNpc)
				{
					if (_npcWaitingTurns == null)
					{
						_npcWaitingTurns = new Dictionary<(int, long), (Vector3, float)>();
					}
					Vector3 configPos = NpcDialogActor.GetConfigPos(npcDialogTurnData.target);
					_npcWaitingTurns.TryAdd((npcDialogTurnData.source.taskId, npcDialogTurnData.source.npcId), (configPos, npcDialogTurnData.rotateSpeed));
				}
				continue;
			}
			NpcDialogActor npcActor2 = GetNpcActor(npcDialogTurnData.target);
			if (npcActor2 != null)
			{
				npcActor.TurnToward(npcActor2, npcDialogTurnData.rotateSpeed);
				continue;
			}
			Vector3 configPos2 = NpcDialogActor.GetConfigPos(npcDialogTurnData.target);
			if (configPos2 != Vector3.zero)
			{
				npcActor.TurnTowardPosition(configPos2, npcDialogTurnData.rotateSpeed);
			}
		}
	}

	public void ExecuteAnims(List<NpcDialogAnimData> animConfigs)
	{
		if (animConfigs != null)
		{
			for (int i = 0; i < animConfigs.Count; i++)
			{
				NpcDialogAnimData npcDialogAnimData = animConfigs.get_Item(i);
				GetNpcActor(npcDialogAnimData.npc)?.PlayAnimations(npcDialogAnimData.anims);
			}
		}
	}

	private void DisposeAllNpcActors()
	{
		UnregisterNpcCreatedEvent();
		_pendingNpcRefs?.Clear();
		_npcWaitingTurns?.Clear();
		foreach (KeyValuePair<(int, long), NpcDialogActor> npcActor in _npcActors)
		{
			npcActor.Value.Dispose();
		}
		_npcActors.Clear();
	}

	private void RefreshMainPlayerActor()
	{
		if (_stage == EStage.Revert || _stage == EStage.End)
		{
			return;
		}
		(int, int) tuple = (0, 0);
		Dictionary<(int, long), NpcDialogActor> npcActors = _npcActors;
		(int, int) tuple2 = tuple;
		if (npcActors.TryGetValue((tuple2.Item1, tuple2.Item2), out var value) && value.TryRefreshMainPlayerEntity(_npcActors) && _stage == EStage.Playing && _player != null)
		{
			NpcDialogItemData currentData = _player.GetCurrentData();
			if (currentData.turnConfigs != null)
			{
				ExecuteTurns(currentData.turnConfigs);
			}
		}
	}

	private void RegisterNpcCreatedEvent()
	{
		if (!_hasNpcCreatedListener)
		{
			EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitCreated);
			_hasNpcCreatedListener = true;
		}
	}

	private void UnregisterNpcCreatedEvent()
	{
		if (_hasNpcCreatedListener)
		{
			EventAdapter<EWorldObjectEvent>.instance?.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitCreated);
			_hasNpcCreatedListener = false;
		}
	}

	private void OnWorldUnitCreated(EWorldObjectEvent id, VarList args)
	{
		if (_pendingNpcRefs == null || _pendingNpcRefs.Count == 0 || !args.GetBool(2))
		{
			return;
		}
		List<(int, long)> list = new List<(int, long)>();
		foreach (var pendingNpcRef in _pendingNpcRefs)
		{
			NpcDialogActorRef npcRef = new NpcDialogActorRef
			{
				taskId = pendingNpcRef.Item1,
				npcId = pendingNpcRef.Item2
			};
			NpcDialogActor npcDialogActor = new NpcDialogActor();
			if (!npcDialogActor.Init(npcRef, _npcList))
			{
				continue;
			}
			_npcActors.set_Item(pendingNpcRef, npcDialogActor);
			list.Add(pendingNpcRef);
			if (_stage == EStage.Playing && _player != null && _npcWaitingTurns.TryGetValue(pendingNpcRef, out var value))
			{
				if (value.Item1 != Vector3.zero)
				{
					npcDialogActor.TurnTowardPosition(value.Item1, value.Item2);
				}
				_npcWaitingTurns.Remove(pendingNpcRef);
			}
		}
		foreach (var item in list)
		{
			_pendingNpcRefs.Remove(item);
		}
		if (_pendingNpcRefs.Count == 0)
		{
			UnregisterNpcCreatedEvent();
		}
	}

	private void BuildSteps()
	{
		NpcDialogItemData firstItem = data.GetFirstItem();
		NpcDialogEnvProcess npcDialogEnvProcess = new NpcDialogEnvProcess();
		NpcDialogMountProcess npcDialogMountProcess = new NpcDialogMountProcess();
		NpcDialogUIProcess npcDialogUIProcess = new NpcDialogUIProcess();
		NpcDialogCameraProcess npcDialogCameraProcess = new NpcDialogCameraProcess();
		NpcDialogSceneProcess npcDialogSceneProcess = null;
		if (firstItem.HasSceneSetup())
		{
			npcDialogSceneProcess = new NpcDialogSceneProcess();
		}
		AddApplyStep(npcDialogEnvProcess);
		AddApplyStep(npcDialogMountProcess);
		if (npcDialogSceneProcess != null)
		{
			AddApplyStep(npcDialogSceneProcess);
		}
		AddApplyStep(npcDialogCameraProcess);
		AddApplyStep(npcDialogUIProcess);
		AddRevertStep(npcDialogUIProcess);
		AddRevertStep(npcDialogMountProcess);
		AddRevertStep(npcDialogCameraProcess);
		AddRevertStep(npcDialogEnvProcess);
	}

	private void AddApplyStep(params NpcDialogProcess[] processes)
	{
		_applySteps.Add(new List<NpcDialogProcess>(processes));
		foreach (NpcDialogProcess item in processes)
		{
			if (!_allProcesses.Contains(item))
			{
				_allProcesses.Add(item);
			}
		}
	}

	private void AddRevertStep(params NpcDialogProcess[] processes)
	{
		_revertSteps.Add(new List<NpcDialogProcess>(processes));
	}

	public void OnReset()
	{
		DisposeAllNpcActors();
		_applySteps.Clear();
		_revertSteps.Clear();
		_allProcesses.Clear();
		_currentSteps = null;
		_player = null;
		data = default;
		endTag = 0;
		_storyRealEndCallback = null;
		_sectionBeginCb = null;
		_sectionEndCb = null;
	}
}

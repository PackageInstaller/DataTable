using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogHandler : INpcDialogHandler
{
	private NpcDialogPlayer _player;

	private NpcDialogItemData _data;

	private bool _hasActiveOptions;

	private float _playStartTime;

	public NpcDialogHandler(NpcDialogPlayer player, NpcDialogItemData data)
	{
		_player = player;
		_data = data;
		_hasActiveOptions = false;
		_playStartTime = 0f;
	}

	public void Play()
	{
		_playStartTime = Time.time;
		NpcDialogController controller = _player.GetController();
		List<NpcDialogAnimData> animConfigs = FilterAnimsExcludingTurnActors(_data.animConfigs, _data.turnConfigs);
		controller.ExecuteAnims(animConfigs);
		controller.ExecuteTurns(_data.turnConfigs);
		TryDispatchDialogueInteract();
		if (_data.HasOptions())
		{
			List<StoryBranchOption> list = new List<StoryBranchOption>();
			int storyId = _player.GetStoryId();
			for (int i = 0; i < _data.options.Count; i++)
			{
				NpcDialogOption npcDialogOption = _data.options.get_Item(i);
				StoryBranchOption storyBranchOption = new StoryBranchOption(npcDialogOption.text, npcDialogOption.gotoId, i);
				if (npcDialogOption.unlockConditionType != 0 && !CheckUnlockCondition(npcDialogOption.unlockConditionType, npcDialogOption.unlockConditionParam))
				{
					storyBranchOption.isLocked = true;
				}
				if (NpcDialogOptionGrayCache.IsClicked(storyId, _data.id, i))
				{
					storyBranchOption.isGreyed = true;
				}
				list.Add(storyBranchOption);
			}
			PlayDialogWithBranch(list);
		}
		else
		{
			PlayDialogNormal();
		}
	}

	private void TryDispatchDialogueInteract()
	{
		if (_data.expandId == ENpcDialogExpand.DialogueInteract && EventAdapter<EStoryEvent>.instance != null)
		{
			if (!int.TryParse(_data.expandParams, out var result))
			{
				MJLog.LogError("[NpcDialog] expandId=2 但 expandParams 非 int: {0} dialogId={1}", _data.expandParams, _data.id);
				return;
			}
			StoryCustomEventBehaviour.StoryCustomEventParam value = new StoryCustomEventBehaviour.StoryCustomEventParam
			{
				intValue1 = result
			};
			VarList varList = VarList.Get();
			varList.AddString("dialogueInteract");
			varList.AddObject(value);
			varList.AddBool(value: true);
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.TimelineClipCustomEvent, varList);
		}
	}

	public void Stop()
	{
		_hasActiveOptions = false;
	}

	public bool CanPlayNext()
	{
		if (_hasActiveOptions)
		{
			return false;
		}
		if (Time.time - _playStartTime < 1f)
		{
			return false;
		}
		return true;
	}

	public void OnUpdate(float deltaTime)
	{
	}

	private void PlayDialogNormal()
	{
		string realDialogContent = StoryRuntimeHelper.GetRealDialogContent(_data.dialogContent, _data.speakerName);
		string realSpeakerName = StoryRuntimeHelper.GetRealSpeakerName(_data.speakerName);
		int heroId = int.Parse(StoryRuntimeHelper.GetRealHeroId(_data.heroId.ToString(), out var _));
		UIManager.GetPage<PageStoryNpcDialog>("dialogNpcWindow_NewStory")?.UpdateText(realSpeakerName, realDialogContent, canSkip: true, _data.uiStyle, heroId, _player.OnWriterEnd, _data.heroEmotionId, BuildDialogExtParams());
		PlayVoice(_data.voiceEventId);
		PlaySound(_data.sound);
		AzurWorld.StoryMgr?.CollectPlayedDialog(_data.id, realSpeakerName, realDialogContent, _data.voiceEventId);
	}

	private void PlayDialogWithBranch(List<StoryBranchOption> branchOptions)
	{
		string realDialogContent = StoryRuntimeHelper.GetRealDialogContent(_data.dialogContent, _data.speakerName);
		string realSpeakerName = StoryRuntimeHelper.GetRealSpeakerName(_data.speakerName);
		int heroId = int.Parse(StoryRuntimeHelper.GetRealHeroId(_data.heroId.ToString(), out var _));
		PageStoryNpcDialog page = UIManager.GetPage<PageStoryNpcDialog>("dialogNpcWindow_NewStory");
		if (page == null)
		{
			return;
		}
		_hasActiveOptions = true;
		page.UpdateText(realSpeakerName, realDialogContent, canSkip: true, _data.uiStyle, heroId, () =>
		{
			page.OpenBranchModule(new PageStoryBranchParams
			{
				id = _player.GetStoryId(),
				dialogID = _data.id,
				textList = branchOptions,
				callback = (int optionIndex, int nextId) =>
				{
					OnBranchSelected(_data.id, optionIndex, nextId, branchOptions);
				},
				pageName = "dialogNpcWindow_NewStory"
			});
		}, _data.heroEmotionId, BuildDialogExtParams());
		PlayVoice(_data.voiceEventId);
		PlaySound(_data.sound);
		AzurWorld.StoryMgr?.CollectPlayedDialog(_data.id, realSpeakerName, realDialogContent, _data.voiceEventId);
	}

	private void OnBranchSelected(int dialogId, int optionIndex, int nextId, List<StoryBranchOption> branchOptions)
	{
		_hasActiveOptions = false;
		if (optionIndex >= 0 && optionIndex < _data.options.Count)
		{
			AzurWorld.StoryMgr?.CollectPlayedDialog(dialogId, null, _data.options.get_Item(optionIndex).text, null, isBranch: true);
		}
		if (optionIndex >= 0 && optionIndex < _data.options.Count)
		{
			NpcDialogOptionGrayCache.MarkClicked(_player.GetStoryId(), dialogId, optionIndex);
		}
		if (nextId > 0 && _player.HasDialog(nextId))
		{
			_player.JumpToDialog(nextId);
		}
		else
		{
			_player.PlayNext();
		}
	}

	private void PlayVoice(string voiceEventId)
	{
		if (!string.IsNullOrEmpty(voiceEventId))
		{
			if (_data.voiceNpcType == EVoiceNpcType.WorldNpc || _data.voiceNpcType == EVoiceNpcType.TaskNpc)
			{
				_player.PlayVoiceAudio3D(voiceEventId, _data.voiceNpcType, _data.voiceNpcId);
			}
			else
			{
				_player.PlayVoiceAudio(voiceEventId);
			}
		}
	}

	private void PlaySound(string sound)
	{
		if (!string.IsNullOrEmpty(sound))
		{
			_player.PlaySoundAudio(sound);
		}
	}

	private static bool CheckUnlockCondition(int condType, int condParam)
	{
		if (condType == 2007)
		{
			if (AzurWorld.TaskMgr != null)
			{
				return AzurWorld.TaskMgr.IsFinishTask(condParam);
			}
			return false;
		}
		return true;
	}

	private List<NpcDialogAnimData> FilterAnimsExcludingTurnActors(List<NpcDialogAnimData> animConfigs, List<NpcDialogTurnData> turnConfigs)
	{
		if (animConfigs == null || animConfigs.Count == 0)
		{
			return animConfigs;
		}
		if (turnConfigs == null || turnConfigs.Count == 0)
		{
			return animConfigs;
		}
		HashSet<(int, long)> hashSet = new HashSet<(int, long)>();
		foreach (NpcDialogTurnData turnConfig in turnConfigs)
		{
			hashSet.Add((turnConfig.source.taskId, turnConfig.source.npcId));
		}
		List<NpcDialogAnimData> list = new List<NpcDialogAnimData>();
		foreach (NpcDialogAnimData animConfig in animConfigs)
		{
			if (!hashSet.Contains((animConfig.npc.taskId, animConfig.npc.npcId)))
			{
				list.Add(animConfig);
			}
		}
		return list;
	}

	private DialogUpdateExtParams BuildDialogExtParams()
	{
		return new DialogUpdateExtParams
		{
			isBlackFadeIn = _data.isBlackFadeIn,
			isBlackFadeOut = _data.isBlackFadeOut
		};
	}
}

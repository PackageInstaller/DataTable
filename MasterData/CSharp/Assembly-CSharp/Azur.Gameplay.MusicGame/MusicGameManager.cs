using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

public class MusicGameManager : BasePlay
{
	private bool m_IsPlaying;

	private int m_CurrentPlayId;

	private int m_SuccessPerformStageId;

	private string m_CurrentTrackName;

	private string m_CurrentMusicName;

	private float m_CurrentTrackBPM;

	private MusicGameResult m_CachedResult;

	private float m_CachedCurrentHighest;

	private int m_LeftNoteSFXIndex;

	private int m_RightNoteSFXIndex;

	private int m_BothNoteSFXIndex;

	private float m_NoteSFXVolume = 1f;

	private int m_LagAdjustLevel;

	private EventAdapter<EMusicGameEvents> m_MusicGameEventMgr;

	private AudioSourceWrap m_InputSoundWrap;

	private AudioSourceWrap m_PressingSoundWrap;

	private AudioSourceWrap m_MusicWrap;

	private bool m_IsMusicPaused;

	private float m_DefaultNoteCreateWindow;

	private float m_MissBadThreshold;

	private float m_BadGoodThreshold;

	private float m_GoodPerfectThreshold;

	private string m_SfxGroupName;

	private float m_FeverThreshold;

	private float m_SSS_SS;

	private float m_SS_S;

	private float m_S_A;

	private float m_A_B;

	private float m_B_C;

	private float m_C_D;

	private float m_PerfectScore;

	private float m_GoodScore;

	private float m_NormalScore;

	private float m_WrongScore;

	private float m_MissScore;

	private float m_LongNoteComboScore;

	private float m_LongNoteComboAddTime;

	private float m_LagAdjustmentPerLevel;

	private int m_LagAdjustmentLevelCount;

	private string m_LagAdjustmentSfxName;

	private string m_LagAdjustmentHintTextKey;

	private int m_HappyEffectNeedComboCount;

	private Dictionary<EMusicGameSingleScore, Dictionary<EMusicGameNoteType, string>> m_NoteGetScoreSfxMap;

	private Dictionary<EMusicGameNoteType, List<MusicGameInputSfxConfig>> m_InputSoundConfig;

	public bool IsPlaying => m_IsPlaying;

	public float DefaultNoteCreateWindow => m_DefaultNoteCreateWindow;

	public float MissBadThreshold => m_MissBadThreshold;

	public float BadGoodThreshold => m_BadGoodThreshold;

	public float GoodPerfectThreshold => m_GoodPerfectThreshold;

	public float FeverThreshold => m_FeverThreshold;

	public float PerfectScore => m_PerfectScore;

	public float GoodScore => m_GoodScore;

	public float NormalScore => m_NormalScore;

	public float WrongScore => m_WrongScore;

	public float MissScore => m_MissScore;

	public float LongNoteComboScore => m_LongNoteComboScore;

	public float LongNoteComboAddTime => m_LongNoteComboAddTime;

	public float LagAdjustmentPerLevel => m_LagAdjustmentPerLevel;

	public int LagAdjustmentLevelCount => m_LagAdjustmentLevelCount;

	public string LagAdjustmentSfxName => m_LagAdjustmentSfxName;

	public string LagAdjustmentHintTextKey => m_LagAdjustmentHintTextKey;

	public int HappyEffectNeedComboCount => m_HappyEffectNeedComboCount;

	protected override void OnCreate()
	{
		m_MusicGameEventMgr = EventAdapter<EMusicGameEvents>.CreateInstance();
		InitStaticConfig();
	}

	protected override void OnDispose()
	{
		m_MusicGameEventMgr.Dispose();
		ClearStaticConfig();
	}

	public void StartMusicGame(string trackName, string musicName, int playId = 0)
	{
		StartMusicGame(trackName, musicName, playId, null);
	}

	internal void StartMusicGame(string trackName, string musicName, int playId, Action<bool> onUIOpened)
	{
		if (m_CachedResult == null)
		{
			m_CachedResult = new MusicGameResult();
		}
		m_CachedResult.Clear();
		m_IsPlaying = true;
		m_CurrentTrackName = trackName;
		m_CurrentMusicName = musicName;
		m_CurrentPlayId = playId;
		PageMusicGameOptions pageMusicGameOptions = ClassManager.Get<PageMusicGameOptions>();
		pageMusicGameOptions.trackName = trackName;
		pageMusicGameOptions.musicName = musicName;
		UIManager.Open("pageMusicGame", pageMusicGameOptions, onUIOpened);
	}

	public void ShowMusicGameResult(in MusicGameResultParam result)
	{
		m_CachedResult.Set(result);
		m_CachedCurrentHighest = Mathf.Max(result.Score, m_CachedCurrentHighest);
		m_MusicGameEventMgr.Dispatch(EMusicGameEvents.GameEnd);
		ChangeIntoSuccessPerformStage();
	}

	public void ExitMusicGame()
	{
		UIManager.Close("pageMusicGame");
		UIManager.Close("pageMusicGameResult");
		StopMusicGame(isInterrupted: true);
	}

	public void StopMusicGame(bool isInterrupted = false)
	{
		ExitSuccessPerformStage();
		m_MusicGameEventMgr.Dispatch(isInterrupted ? EMusicGameEvents.GameInterrupted : EMusicGameEvents.WholeCompleted);
		m_CurrentTrackName = null;
		m_CurrentMusicName = null;
		m_CurrentTrackBPM = 0f;
		m_IsPlaying = false;
	}

	public void RetryMusicGameFromResultUI()
	{
		m_MusicGameEventMgr.Dispatch(EMusicGameEvents.GameRestart);
		UIManager.Close("pageMusicGameResult", null, RetryMusicGame);
	}

	public void ClearCachedData()
	{
		m_CachedResult?.Clear();
		m_CachedResult = null;
		m_CachedCurrentHighest = 0f;
		m_CurrentPlayId = 0;
	}

	private void ChangeIntoSuccessPerformStage()
	{
		if (AzurWorld.PlayableUnitMgr.PlayableUnits.TryGetValue(m_CurrentPlayId, out var value) && value != null)
		{
			PlayableStageController component = value.GetComponent<PlayableStageController>();
			if (component.TryGetTypeDefaultStage(50002, out var stage))
			{
				m_SuccessPerformStageId = stage.id;
				stage.CancelStageEnterEvent(OnSuccessPerformStageEnter);
				stage.ListenStageEnterEvent(OnSuccessPerformStageEnter);
				stage.CancelStageSkipEvent(OnSuccessPerformStageSkip);
				stage.ListenStageSkipEvent(OnSuccessPerformStageSkip);
				if (!component.ChangeIntoStage(stage))
				{
					stage.CancelStageEnterEvent(OnSuccessPerformStageEnter);
					stage.CancelStageSkipEvent(OnSuccessPerformStageSkip);
					OpenMusicGameResultUI();
				}
				return;
			}
		}
		OpenMusicGameResultUI();
	}

	private void ExitSuccessPerformStage()
	{
		if (m_CurrentPlayId == 0 || m_SuccessPerformStageId == 0)
		{
			return;
		}
		int successPerformStageId = m_SuccessPerformStageId;
		m_SuccessPerformStageId = 0;
		if (!AzurWorld.PlayableUnitMgr.PlayableUnits.TryGetValue(m_CurrentPlayId, out var value) || value == null)
		{
			return;
		}
		PlayableStageController component = value.GetComponent<PlayableStageController>();
		if (component.TryGetStage(successPerformStageId, out var stage))
		{
			if (component.runningStage == stage)
			{
				component.ExitStage();
			}
			stage.CancelStageEnterEvent(OnSuccessPerformStageEnter);
			stage.CancelStageSkipEvent(OnSuccessPerformStageSkip);
		}
	}

	private void OnSuccessPerformStageEnter(PlayableStage curStage, PlayableStage prevStage, bool isEnterOnStart)
	{
		curStage.CancelStageEnterEvent(OnSuccessPerformStageEnter);
		curStage.CancelStageSkipEvent(OnSuccessPerformStageSkip);
		OpenMusicGameResultUI();
	}

	private void OnSuccessPerformStageSkip(PlayableStage curStage)
	{
		curStage.CancelStageEnterEvent(OnSuccessPerformStageEnter);
		curStage.CancelStageSkipEvent(OnSuccessPerformStageSkip);
		UIManager.Close("pageMusicGame");
		StopMusicGame();
	}

	private void OpenMusicGameResultUI()
	{
		if (m_CachedResult == null)
		{
			MJLog.LogError("花灵变身 | 音乐游戏结算UI打开失败, 没有游玩数据", ELogModule.Playable);
			StopMusicGame(isInterrupted: true);
			return;
		}
		PageMusicGameResultOptions pageMusicGameResultOptions = ClassManager.Get<PageMusicGameResultOptions>();
		pageMusicGameResultOptions.scorePercentage = GetCurrentScorePercentage();
		pageMusicGameResultOptions.historyHighestScorePercentage = Mathf.Max(GetHistoryHighestPercentage(), GetCurrentMaxScorePercentage());
		pageMusicGameResultOptions.perfectCount = m_CachedResult.PerfectCount;
		pageMusicGameResultOptions.goodCount = m_CachedResult.GoodCount;
		pageMusicGameResultOptions.badCount = m_CachedResult.BadCount;
		pageMusicGameResultOptions.wrongCount = m_CachedResult.WrongCount;
		pageMusicGameResultOptions.missCount = m_CachedResult.MissCount;
		pageMusicGameResultOptions.maxComboCount = m_CachedResult.MaxCombo;
		UIManager.Open("pageMusicGameResult", pageMusicGameResultOptions);
	}

	private void RetryMusicGame()
	{
		StartMusicGame(m_CurrentTrackName, m_CurrentMusicName, m_CurrentPlayId);
	}

	public float GetCurrentScorePercentage()
	{
		if (m_CachedResult == null)
		{
			return 0f;
		}
		float num = m_CachedResult.Score / m_CachedResult.MaxScore;
		if (num > 1f)
		{
			num = 1f;
		}
		return Mathf.Floor(num * 10000f) * 0.0001f;
	}

	public float GetCurrentMaxScorePercentage()
	{
		if (m_CachedResult == null)
		{
			return 0f;
		}
		float num = m_CachedCurrentHighest / m_CachedResult.MaxScore;
		if (num > 1f)
		{
			num = 1f;
		}
		return Mathf.Floor(num * 10000f) * 0.0001f;
	}

	public float GetHistoryHighestPercentage()
	{
		if (m_CurrentPlayId == 0)
		{
			return 0f;
		}
		return (float)AzurWorld.PlayableUnitMgr.GetPlayableFinishScore(m_CurrentPlayId) * 0.0001f;
	}

	public void SetCurrentTrackBPM(float bpm)
	{
		m_CurrentTrackBPM = bpm;
	}

	public float GetCurrentTrackBPM()
	{
		return m_CurrentTrackBPM;
	}

	public void PlayInputSound(EMusicGameNoteType noteType, EMusicGameInputType inputType)
	{
		string inputSoundName = GetInputSoundName(noteType, inputType);
		if (!string.IsNullOrEmpty(inputSoundName))
		{
			m_InputSoundWrap = AudioManager.Play(inputSoundName, null, null, loadAsync: false);
		}
	}

	public void PlayPressingSound(EMusicGameNoteType noteType)
	{
		string inputSoundName = GetInputSoundName(noteType, EMusicGameInputType.Press);
		if (!string.IsNullOrEmpty(inputSoundName))
		{
			StopPressingSound();
			m_PressingSoundWrap = AudioManager.Play(inputSoundName, null, null, loadAsync: false);
		}
	}

	public void StopPressingSound()
	{
		m_PressingSoundWrap.Stop();
	}

	public void PlayFeverSound()
	{
		AudioManager.Play(GetStartFeverSoundName(), null, null, loadAsync: false);
	}

	public void StopFeverSound()
	{
		AudioManager.Play(GetStopFeverSoundName(), null, null, loadAsync: false);
	}

	public void PlayMusic(string musicName)
	{
		if (!string.IsNullOrEmpty(musicName))
		{
			m_MusicWrap.Stop();
			m_MusicWrap = AudioManager.Play(musicName, null, null, loadAsync: false);
			m_IsMusicPaused = false;
		}
	}

	public void PauseMusic()
	{
		if (!m_IsMusicPaused)
		{
			AudioManager.Play("Bus_Control_GamePlay_Pause", null, null, loadAsync: false);
			m_IsMusicPaused = true;
		}
	}

	public void ResumeMusic()
	{
		if (m_IsMusicPaused)
		{
			AudioManager.Play("Bus_Control_GamePlay_Resume", null, null, loadAsync: false);
			m_IsMusicPaused = false;
		}
	}

	public void StopMusic()
	{
		m_MusicWrap.Stop();
	}

	private void InitStaticConfig()
	{
		string gameConfigRelativePath = MusicGameHelper.GetGameConfigRelativePath();
		AssetManager.Instance.LoadAssetAsync<MusicGameConfig>(gameConfigRelativePath, EAssetOperationModule.World, OnConfigAssetLoaded);
	}

	private void OnConfigAssetLoaded(AssetOperation configOp)
	{
		if (!configOp.IsValid)
		{
			MJLog.LogError("花灵变身节奏玩法: 没有找到配置文件: {0}, path");
			return;
		}
		MusicGameConfig asset = configOp.GetAsset<MusicGameConfig>();
		m_DefaultNoteCreateWindow = asset.DefaultNoteCreateWindow;
		m_MissBadThreshold = asset.MissBadThreshold;
		m_BadGoodThreshold = asset.BadGoodThreshold;
		m_GoodPerfectThreshold = asset.GoodPerfectThreshold;
		m_SfxGroupName = asset.SfxSoundGroupName;
		m_InputSoundConfig = new Dictionary<EMusicGameNoteType, List<MusicGameInputSfxConfig>>();
		List<MusicGameInputSfxConfig> list = new List<MusicGameInputSfxConfig>(asset.LeftNoteSfxConfigs.Count);
		List<MusicGameInputSfxConfig> list2 = new List<MusicGameInputSfxConfig>(asset.RightNoteSfxConfigs.Count);
		List<MusicGameInputSfxConfig> list3 = new List<MusicGameInputSfxConfig>(asset.BothNoteSfxConfigs.Count);
		list.AddRange(asset.LeftNoteSfxConfigs);
		list2.AddRange(asset.RightNoteSfxConfigs);
		list3.AddRange(asset.BothNoteSfxConfigs);
		m_InputSoundConfig.set_Item(EMusicGameNoteType.Left, list);
		m_InputSoundConfig.set_Item(EMusicGameNoteType.Right, list2);
		m_InputSoundConfig.set_Item(EMusicGameNoteType.Both, list3);
		m_SSS_SS = asset.SSS_SS;
		m_SS_S = asset.SS_S;
		m_S_A = asset.S_A;
		m_A_B = asset.A_B;
		m_B_C = asset.B_C;
		m_C_D = asset.C_D;
		m_FeverThreshold = asset.FeverThreshold;
		m_PerfectScore = asset.SingleScorePerfect;
		m_GoodScore = asset.SingleScoreGood;
		m_NormalScore = asset.SingleScoreNormal;
		m_WrongScore = asset.SingleScoreWrong;
		m_MissScore = asset.SingleScoreMiss;
		m_LongNoteComboScore = asset.SingleScoreLongNoteCombo;
		m_LongNoteComboAddTime = asset.SingleScoreLongNoteComboAddTime;
		m_LagAdjustmentPerLevel = asset.LagAdjustmentPerLevel;
		m_LagAdjustmentLevelCount = asset.LagAdjustmentLevelCount;
		m_LagAdjustmentSfxName = asset.LagAdjustmentSfxName;
		m_LagAdjustmentHintTextKey = asset.LagAdjustmentHintTextKey;
		m_HappyEffectNeedComboCount = asset.HappyEffectNeedComboCount;
		m_NoteGetScoreSfxMap = new Dictionary<EMusicGameSingleScore, Dictionary<EMusicGameNoteType, string>>(5);
		m_NoteGetScoreSfxMap.set_Item(EMusicGameSingleScore.Perfect, new Dictionary<EMusicGameNoteType, string>(3)
		{
			[EMusicGameNoteType.Left] = asset.LeftPerfectSfxName,
			[EMusicGameNoteType.Right] = asset.RightPerfectSfxName,
			[EMusicGameNoteType.Both] = asset.BothPerfectSfxName
		});
		m_NoteGetScoreSfxMap.set_Item(EMusicGameSingleScore.Good, new Dictionary<EMusicGameNoteType, string>(3)
		{
			[EMusicGameNoteType.Left] = asset.LeftGoodSfxName,
			[EMusicGameNoteType.Right] = asset.RightGoodSfxName,
			[EMusicGameNoteType.Both] = asset.BothGoodSfxName
		});
		m_NoteGetScoreSfxMap.set_Item(EMusicGameSingleScore.Normal, new Dictionary<EMusicGameNoteType, string>(3)
		{
			[EMusicGameNoteType.Left] = asset.LeftNormalSfxName,
			[EMusicGameNoteType.Right] = asset.RightNormalSfxName,
			[EMusicGameNoteType.Both] = asset.BothNormalSfxName
		});
		m_NoteGetScoreSfxMap.set_Item(EMusicGameSingleScore.Wrong, new Dictionary<EMusicGameNoteType, string>(3)
		{
			[EMusicGameNoteType.Left] = asset.LeftWrongSfxName,
			[EMusicGameNoteType.Right] = asset.RightWrongSfxName,
			[EMusicGameNoteType.Both] = asset.BothWrongSfxName
		});
		m_NoteGetScoreSfxMap.set_Item(EMusicGameSingleScore.Miss, new Dictionary<EMusicGameNoteType, string>(3)
		{
			[EMusicGameNoteType.Left] = asset.LeftMissSfxName,
			[EMusicGameNoteType.Right] = asset.RightMissSfxName,
			[EMusicGameNoteType.Both] = asset.BothMissSfxName
		});
		configOp.Dispose();
		InitSettings();
	}

	private void ClearStaticConfig()
	{
		m_InputSoundConfig.Clear();
	}

	public void GetInputSoundNames(EMusicGameNoteType noteType, ref List<string> result)
	{
		if (!m_InputSoundConfig.TryGetValue(noteType, out var value))
		{
			return;
		}
		foreach (MusicGameInputSfxConfig item in value)
		{
			string text = TDWordsTable.GetValue(item.NameKey);
			if (string.IsNullOrEmpty(text))
			{
				text = item.NameKey;
			}
			result.Add(text);
		}
	}

	private string GetInputSoundName(EMusicGameNoteType noteType, EMusicGameInputType inputType)
	{
		if (!m_InputSoundConfig.TryGetValue(noteType, out var value))
		{
			return null;
		}
		int noteSFX = GetNoteSFX(noteType);
		return value.get_Item(noteSFX).GetSfxName(inputType);
	}

	public EMusicGameScoreRate GetScoreRate(float scorePercentage)
	{
		if (scorePercentage >= m_SSS_SS)
		{
			return EMusicGameScoreRate.SSS;
		}
		if (scorePercentage >= m_SS_S)
		{
			return EMusicGameScoreRate.SS;
		}
		if (scorePercentage >= m_S_A)
		{
			return EMusicGameScoreRate.S;
		}
		if (scorePercentage >= m_A_B)
		{
			return EMusicGameScoreRate.A;
		}
		if (scorePercentage >= m_B_C)
		{
			return EMusicGameScoreRate.B;
		}
		if (scorePercentage >= m_C_D)
		{
			return EMusicGameScoreRate.C;
		}
		return EMusicGameScoreRate.D;
	}

	public string GetScoreSoundName(EMusicGameSingleScore score, EMusicGameNoteType noteType)
	{
		if (!m_NoteGetScoreSfxMap.TryGetValue(score, out var value))
		{
			return string.Empty;
		}
		if (!value.TryGetValue(noteType, out var value2))
		{
			return string.Empty;
		}
		return value2;
	}

	private string GetStartFeverSoundName()
	{
		return "Play_SFX_System_UI_RhythmGame_Fever";
	}

	private string GetStopFeverSoundName()
	{
		return "Stop_SFX_System_UI_RhythmGame_Fever";
	}

	public void DispatchEvent(EMusicGameEvents eventType)
	{
		m_MusicGameEventMgr.Dispatch(eventType);
	}

	public void RegisterEvent(EMusicGameEvents eventType, IEventDispatcher<EMusicGameEvents>.Listener listener)
	{
		m_MusicGameEventMgr.Listen(eventType, listener);
	}

	public void DeregisterEvent(EMusicGameEvents eventType, IEventDispatcher<EMusicGameEvents>.Listener listener)
	{
		m_MusicGameEventMgr.Cancel(eventType, listener);
	}

	private void InitSettings()
	{
		m_LeftNoteSFXIndex = PlayerPrefsUtility.GetInt("MusicGameLeftSfxIndex");
		m_RightNoteSFXIndex = PlayerPrefsUtility.GetInt("MusicGameRightSfxIndex");
		m_BothNoteSFXIndex = PlayerPrefsUtility.GetInt("MusicGameBothSfxIndex");
		m_NoteSFXVolume = PlayerPrefsUtility.GetFloat("MusicGameSfxVolume", 50f);
		m_LagAdjustLevel = PlayerPrefsUtility.GetInt("MusicGameLagAdjust");
		CheckNoteSFXIndex(EMusicGameNoteType.Left, m_LeftNoteSFXIndex);
		CheckNoteSFXIndex(EMusicGameNoteType.Right, m_RightNoteSFXIndex);
		CheckNoteSFXIndex(EMusicGameNoteType.Both, m_BothNoteSFXIndex);
		SetAudioRTPC();
	}

	public int GetNoteSFX(EMusicGameNoteType noteType)
	{
		return noteType switch
		{
			EMusicGameNoteType.Left => m_LeftNoteSFXIndex, 
			EMusicGameNoteType.Right => m_RightNoteSFXIndex, 
			EMusicGameNoteType.Both => m_BothNoteSFXIndex, 
			_ => 0, 
		};
	}

	public void SetNoteSFX(EMusicGameNoteType noteType, int index)
	{
		switch (noteType)
		{
		case EMusicGameNoteType.Left:
			m_LeftNoteSFXIndex = index;
			PlayerPrefsUtility.SetInt("MusicGameLeftSfxIndex", index);
			break;
		case EMusicGameNoteType.Right:
			m_RightNoteSFXIndex = index;
			PlayerPrefsUtility.SetInt("MusicGameRightSfxIndex", index);
			break;
		case EMusicGameNoteType.Both:
			m_BothNoteSFXIndex = index;
			PlayerPrefsUtility.SetInt("MusicGameBothSfxIndex", index);
			break;
		}
	}

	private void CheckNoteSFXIndex(EMusicGameNoteType noteType, int index)
	{
		if (m_InputSoundConfig.TryGetValue(noteType, out var value) && (index < 0 || index >= value.Count))
		{
			index = 0;
			SetNoteSFX(noteType, index);
		}
	}

	public float GetNoteSFXVolume()
	{
		return m_NoteSFXVolume;
	}

	public void SetNoteSFXVolume(float volume)
	{
		m_NoteSFXVolume = volume;
		SetAudioRTPC();
		PlayerPrefsUtility.SetFloat("MusicGameSfxVolume", volume);
	}

	private void SetAudioRTPC()
	{
		if (!string.IsNullOrEmpty(m_SfxGroupName))
		{
			AudioManager.SetRTPCValue(m_SfxGroupName, m_NoteSFXVolume, 0uL);
		}
	}

	public int GetLagAdjustmentLevel()
	{
		return m_LagAdjustLevel;
	}

	public float GetLagAdjust()
	{
		return (float)m_LagAdjustLevel * m_LagAdjustmentPerLevel;
	}

	public void SetLagAdjustment(int lagAdjustLevel)
	{
		m_LagAdjustLevel = lagAdjustLevel;
		PlayerPrefsUtility.SetFloat("MusicGameLagAdjust", lagAdjustLevel);
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

public class MusicGameLogicManager : IClass
{
	private bool m_IsLeftHold;

	private float m_LastLeftDownTime;

	private float m_LastLeftUpTime;

	private bool m_IsRightHold;

	private float m_LastRightDownTime;

	private float m_LastRightUpTime;

	private float m_LastBothDownTime;

	private float m_LastBothUpTime;

	private float m_NoteCreateWindowTime;

	private List<MusicGameTrackUpdater> m_TrackUpdaters;

	private float m_LagAdjustTime;

	private float m_MissBadThreshold;

	private float m_Duration;

	private float m_Bpm;

	private float m_TotalDuration;

	private float m_CurrentScore;

	private float m_MaxScore;

	private int m_CurrentCombo;

	private int m_MaxCombo;

	private int m_PerfectCount;

	private int m_GoodCount;

	private int m_BadCount;

	private int m_WrongCount;

	private int m_MissCount;

	private List<(EMusicGameNoteType, EMusicGameInputType)> m_CurrentFrameOperation = new List<(EMusicGameNoteType, EMusicGameInputType)>(2);

	private List<(int, TrackOperation)> m_TrackOperationList = new List<(int, TrackOperation)>(3);

	private static readonly List<(EMusicGameNoteType, EMusicGameInputType)> s_EmptyOperation = new List<(EMusicGameNoteType, EMusicGameInputType)>(0);

	private static readonly Comparison<(EMusicGameNoteType, EMusicGameInputType)> s_SortInputComparison = SortInput;

	private static readonly Comparison<(int, TrackOperation)> s_SortTrackComparison = SortTrack;

	private OnNoteGetScore m_OnNoteGetScore;

	private OnLongNoteGetExtraScore m_OnLongNoteGetExtraScore;

	private OnNewNoteGetIntoWindow m_OnNewNoteGetIntoWindow;

	private OnLongNoteDownPage m_OnLongNoteDown;

	private float m_PerfectScore;

	private float m_GoodScore;

	private float m_NormalScore;

	private float m_WrongScore;

	private float m_MissScore;

	private float m_LongNoteExtraScore;

	private float m_LongNoteExtraScoreAddTime;

	public float WindowTime => m_NoteCreateWindowTime;

	public float Duration => m_Duration;

	public float Bpm => m_Bpm;

	public float TotalDuration => m_TotalDuration;

	public float CurrentScore => m_CurrentScore;

	public float MaxScore => m_MaxScore;

	public int CurrentCombo => m_CurrentCombo;

	public int MaxCombo => m_MaxCombo;

	public int PerfectCount => m_PerfectCount;

	public int GoodCount => m_GoodCount;

	public int BadCount => m_BadCount;

	public int WrongCount => m_WrongCount;

	public int MissCount => m_MissCount;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool Init(string trackName, float windowTime, OnNoteGetScore onNoteGetScore, OnLongNoteGetExtraScore onLongNoteGetExtraScore, OnNewNoteGetIntoWindow onNewNoteGetIntoWindow, OnLongNoteDownPage onLongNoteDownPage)
	{
		string trackRelativePath = MusicGameHelper.GetTrackRelativePath(trackName);
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<MusicGameTrackConfig>(trackRelativePath, EAssetOperationModule.World);
		if (!assetOperation.IsValid)
		{
			MJLog.LogError(ZString.Format("花灵变身节奏玩法: 没有找到谱面文件: {0}", trackRelativePath));
			return false;
		}
		MusicGameTrackConfig asset = assetOperation.GetAsset<MusicGameTrackConfig>();
		m_Duration = asset.duration;
		m_Bpm = asset.bpm;
		m_TotalDuration = m_Duration + 3f;
		AzurWorld.MusicGameMgr.SetCurrentTrackBPM(m_Bpm);
		m_OnNoteGetScore = onNoteGetScore;
		m_OnLongNoteGetExtraScore = onLongNoteGetExtraScore;
		m_OnNewNoteGetIntoWindow = onNewNoteGetIntoWindow;
		m_OnLongNoteDown = onLongNoteDownPage;
		m_NoteCreateWindowTime = windowTime;
		m_TrackUpdaters = AzurCollectionPool<List<MusicGameTrackUpdater>, MusicGameTrackUpdater>.Get();
		MusicGameTrackUpdater item = ClassManager.Get<MusicGameTrackUpdaterL>();
		MusicGameTrackUpdater item2 = ClassManager.Get<MusicGameTrackUpdaterR>();
		MusicGameTrackUpdater item3 = ClassManager.Get<MusicGameTrackUpdaterBoth>();
		m_TrackUpdaters.Add(item);
		m_TrackUpdaters.Add(item2);
		m_TrackUpdaters.Add(item3);
		foreach (MusicGameTrackUpdater trackUpdater in m_TrackUpdaters)
		{
			trackUpdater.Init(windowTime, asset.notes, AzurWorld.MusicGameMgr.MissBadThreshold, AzurWorld.MusicGameMgr.BadGoodThreshold, AzurWorld.MusicGameMgr.GoodPerfectThreshold, OnNoteGetScore, OnLongNoteGetExtraScore, OnNewNoteGetInWindow, OnLongNoteDown, OnAllNoteCompleted);
		}
		InitScoreData();
		m_MaxScore = GetMaxScore(asset);
		assetOperation.Dispose();
		m_CurrentFrameOperation.Clear();
		m_CurrentScore = 0f;
		m_CurrentCombo = 0;
		m_MaxCombo = 0;
		m_PerfectCount = 0;
		m_GoodCount = 0;
		m_BadCount = 0;
		m_WrongCount = 0;
		m_MissCount = 0;
		m_LagAdjustTime = AzurWorld.MusicGameMgr.GetLagAdjust();
		m_MissBadThreshold = AzurWorld.MusicGameMgr.MissBadThreshold;
		return true;
	}

	public void OnReset()
	{
		m_IsLeftHold = false;
		m_LastLeftDownTime = float.NegativeInfinity;
		m_LastLeftUpTime = float.NegativeInfinity;
		m_IsRightHold = false;
		m_LastRightDownTime = float.NegativeInfinity;
		m_LastRightUpTime = float.NegativeInfinity;
		m_OnNoteGetScore = null;
		m_OnLongNoteGetExtraScore = null;
		m_OnNewNoteGetIntoWindow = null;
		m_OnLongNoteDown = null;
		m_CurrentScore = 0f;
		m_MaxScore = 0f;
		m_CurrentCombo = 0;
		m_MaxCombo = 0;
		m_PerfectCount = 0;
		m_GoodCount = 0;
		m_BadCount = 0;
		m_WrongCount = 0;
		m_MissCount = 0;
		foreach (MusicGameTrackUpdater trackUpdater in m_TrackUpdaters)
		{
			ClassManager.Free(trackUpdater);
		}
		m_TrackUpdaters = null;
	}

	public void SetWindowTime(float currentElapsedTime, float windowTime)
	{
		foreach (MusicGameTrackUpdater trackUpdater in m_TrackUpdaters)
		{
			trackUpdater?.SetWindowTime(currentElapsedTime, windowTime);
		}
	}

	public void Update(float deltaTime, float elapsedTime, bool isLeftHold, bool isRightHold)
	{
		EMusicGameInputType eMusicGameInputType = ProcessLeftInteractType(elapsedTime, isLeftHold);
		EMusicGameInputType eMusicGameInputType2 = ProcessRightInteractType(elapsedTime, isRightHold);
		EMusicGameInputType eMusicGameInputType3 = ProcessBothInteractType(elapsedTime, eMusicGameInputType, eMusicGameInputType2);
		if (IsValidOperation(eMusicGameInputType3))
		{
			m_CurrentFrameOperation.Add((EMusicGameNoteType.Both, eMusicGameInputType3));
		}
		else
		{
			if (IsValidOperation(eMusicGameInputType))
			{
				m_CurrentFrameOperation.Add((EMusicGameNoteType.Left, eMusicGameInputType));
			}
			if (IsValidOperation(eMusicGameInputType2))
			{
				m_CurrentFrameOperation.Add((EMusicGameNoteType.Right, eMusicGameInputType2));
			}
		}
		m_CurrentFrameOperation.Sort(s_SortInputComparison);
		UpdatePlayInputSound(elapsedTime, m_CurrentFrameOperation);
		UpdateTrack(deltaTime, elapsedTime);
		m_CurrentFrameOperation.Clear();
	}

	public void UpdateTrack(float deltaTime, float elapsedTime)
	{
		m_TrackOperationList.Clear();
		for (int i = 0; i < m_TrackUpdaters.Count; i++)
		{
			TrackOperation lastOperation = m_TrackUpdaters.get_Item(i).GetLastOperation();
			m_TrackOperationList.Add((i, lastOperation));
		}
		m_TrackOperationList.Sort(s_SortTrackComparison);
		for (int j = 0; j < m_TrackOperationList.Count; j++)
		{
			int item = m_TrackOperationList.get_Item(j).Item1;
			MusicGameTrackUpdater musicGameTrackUpdater = m_TrackUpdaters.get_Item(item);
			if (j == 0)
			{
				musicGameTrackUpdater.Update(deltaTime, elapsedTime, m_CurrentFrameOperation);
			}
			else
			{
				musicGameTrackUpdater.Update(deltaTime, elapsedTime, s_EmptyOperation);
			}
		}
	}

	private static int SortTrack((int, TrackOperation) a, (int, TrackOperation) b)
	{
		TrackOperation item = a.Item2;
		TrackOperation item2 = b.Item2;
		int num = item.time.CompareTo(item2.time);
		if (num == 0)
		{
			if (item.operation == EMusicGameTrackOperation.LongNoteDown && item2.operation == EMusicGameTrackOperation.LongNoteUp)
			{
				return -1;
			}
			if (item.operation == EMusicGameTrackOperation.LongNoteUp && item2.operation == EMusicGameTrackOperation.LongNoteDown)
			{
				return 1;
			}
		}
		return num;
	}

	private static int SortInput((EMusicGameNoteType, EMusicGameInputType) a, (EMusicGameNoteType, EMusicGameInputType) b)
	{
		if (a.Item2 == EMusicGameInputType.Up && b.Item2 != EMusicGameInputType.Up)
		{
			return -1;
		}
		if (b.Item2 == EMusicGameInputType.Up && a.Item2 != EMusicGameInputType.Up)
		{
			return 1;
		}
		return a.Item2.CompareTo(b.Item2);
	}

	private EMusicGameInputType ProcessLeftInteractType(float elapsedTime, bool isLeftHold)
	{
		EMusicGameInputType result;
		if (m_IsLeftHold == isLeftHold)
		{
			result = (m_IsLeftHold ? EMusicGameInputType.Press : EMusicGameInputType.None);
		}
		else
		{
			if (m_IsLeftHold)
			{
				result = EMusicGameInputType.Up;
				m_LastLeftUpTime = elapsedTime;
			}
			else
			{
				result = EMusicGameInputType.Down;
				m_LastLeftDownTime = elapsedTime;
			}
			m_IsLeftHold = isLeftHold;
		}
		return result;
	}

	private EMusicGameInputType ProcessRightInteractType(float elapsedTime, bool isRightHold)
	{
		EMusicGameInputType result;
		if (m_IsRightHold == isRightHold)
		{
			result = (m_IsRightHold ? EMusicGameInputType.Press : EMusicGameInputType.None);
		}
		else
		{
			if (m_IsRightHold)
			{
				result = EMusicGameInputType.Up;
				m_LastRightUpTime = elapsedTime;
			}
			else
			{
				result = EMusicGameInputType.Down;
				m_LastRightDownTime = elapsedTime;
			}
			m_IsRightHold = isRightHold;
		}
		return result;
	}

	private EMusicGameInputType ProcessBothInteractType(float elapsedTime, EMusicGameInputType left, EMusicGameInputType right)
	{
		EMusicGameInputType eMusicGameInputType = EMusicGameInputType.None;
		if (left == right)
		{
			eMusicGameInputType = left;
			switch (eMusicGameInputType)
			{
			case EMusicGameInputType.Up:
				m_LastBothUpTime = elapsedTime;
				break;
			case EMusicGameInputType.Down:
				m_LastBothDownTime = elapsedTime;
				break;
			}
		}
		else if ((left == EMusicGameInputType.Down && right == EMusicGameInputType.Press) || (left == EMusicGameInputType.Press && right == EMusicGameInputType.Down))
		{
			if (IsInBothDownWindow())
			{
				eMusicGameInputType = EMusicGameInputType.Down;
				m_LastBothDownTime = elapsedTime;
			}
		}
		else if (((left == EMusicGameInputType.Up && right == EMusicGameInputType.None) || (left == EMusicGameInputType.None && right == EMusicGameInputType.Up)) && IsInBothUpWindow())
		{
			eMusicGameInputType = EMusicGameInputType.Up;
			m_LastBothUpTime = elapsedTime;
		}
		return eMusicGameInputType;
	}

	private bool IsInBothDownWindow()
	{
		return Mathf.Abs(m_LastLeftDownTime - m_LastRightDownTime) <= 0.04f;
	}

	private bool IsInBothUpWindow()
	{
		return Mathf.Abs(m_LastLeftUpTime - m_LastRightUpTime) <= 0.04f;
	}

	private bool IsValidOperation(EMusicGameInputType type)
	{
		if (type != EMusicGameInputType.Down)
		{
			return type == EMusicGameInputType.Up;
		}
		return true;
	}

	private void OnNewNoteGetInWindow(in MusicGameNoteConfig noteConfig)
	{
		m_OnNewNoteGetIntoWindow?.Invoke(in noteConfig);
	}

	private void OnNoteGetScore(in MusicGameNoteConfig noteConfig, EMusicGameSingleScore score)
	{
		AddCombo(score);
		AddScore(score);
		m_OnNoteGetScore?.Invoke(in noteConfig, score);
	}

	private void OnLongNoteGetExtraScore(in MusicGameNoteConfig noteConfig)
	{
		AddLongNoteExtraComboAndScore();
		m_OnLongNoteGetExtraScore?.Invoke(in noteConfig);
	}

	private void OnLongNoteDown(in MusicGameNoteConfig noteConfig, EMusicGameSingleScore score, MusicGameTrackUpdater fromUpdater)
	{
		AddCombo(score);
		AddScore(score);
		m_OnLongNoteDown?.Invoke(in noteConfig, score);
		foreach (MusicGameTrackUpdater trackUpdater in m_TrackUpdaters)
		{
			if (trackUpdater != fromUpdater)
			{
				trackUpdater?.TryFinishCurHoldingLongNotes(GetLastDownTime(noteConfig.noteType));
			}
		}
	}

	private void OnAllNoteCompleted()
	{
		foreach (MusicGameTrackUpdater trackUpdater in m_TrackUpdaters)
		{
			if (!trackUpdater.IsAllNotesCompleted)
			{
				return;
			}
		}
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.AllNoteComplete);
	}

	private void InitScoreData()
	{
		m_PerfectScore = AzurWorld.MusicGameMgr.PerfectScore;
		m_GoodScore = AzurWorld.MusicGameMgr.GoodScore;
		m_NormalScore = AzurWorld.MusicGameMgr.NormalScore;
		m_WrongScore = AzurWorld.MusicGameMgr.WrongScore;
		m_MissScore = AzurWorld.MusicGameMgr.MissScore;
		m_LongNoteExtraScore = AzurWorld.MusicGameMgr.LongNoteComboScore;
		m_LongNoteExtraScoreAddTime = AzurWorld.MusicGameMgr.LongNoteComboAddTime;
	}

	private void AddScore(EMusicGameSingleScore score)
	{
		switch (score)
		{
		case EMusicGameSingleScore.Perfect:
			m_CurrentScore += m_PerfectScore;
			m_PerfectCount++;
			break;
		case EMusicGameSingleScore.Good:
			m_CurrentScore += m_GoodScore;
			m_GoodCount++;
			break;
		case EMusicGameSingleScore.Normal:
			m_CurrentScore += m_NormalScore;
			m_BadCount++;
			break;
		case EMusicGameSingleScore.Miss:
			m_CurrentScore += m_MissScore;
			m_MissCount++;
			break;
		case EMusicGameSingleScore.Wrong:
			m_CurrentScore += m_WrongScore;
			m_WrongCount++;
			break;
		}
	}

	private void AddCombo(EMusicGameSingleScore score)
	{
		switch (score)
		{
		case EMusicGameSingleScore.Perfect:
		case EMusicGameSingleScore.Good:
			IncreaseCombo();
			break;
		default:
			ResetCombo();
			break;
		case EMusicGameSingleScore.None:
			break;
		}
	}

	private void AddLongNoteExtraComboAndScore()
	{
		m_CurrentScore += m_LongNoteExtraScore;
		IncreaseCombo();
	}

	private void IncreaseCombo()
	{
		if (m_CurrentCombo == 0)
		{
			AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.ComboStart);
		}
		m_CurrentCombo++;
		m_MaxCombo = Mathf.Max(m_MaxCombo, m_CurrentCombo);
		if (m_CurrentCombo == AzurWorld.MusicGameMgr.HappyEffectNeedComboCount)
		{
			AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.ComboReachCertainAmount);
		}
	}

	private void ResetCombo()
	{
		m_CurrentCombo = 0;
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.ComboInterrupted);
	}

	private float GetMaxScore(MusicGameTrackConfig trackData)
	{
		int num = 0;
		int num2 = 0;
		float num3 = 0f;
		int num4 = 0;
		foreach (MusicGameNoteConfig note in trackData.notes)
		{
			if (!note.IsLongNote)
			{
				num++;
				continue;
			}
			num2++;
			int longNoteExtraComboCount = MusicGameHelper.GetLongNoteExtraComboCount(note.duration, m_LongNoteExtraScoreAddTime);
			num3 += (float)longNoteExtraComboCount * m_LongNoteExtraScore;
			num4 += longNoteExtraComboCount;
		}
		float num5 = (float)num * m_PerfectScore;
		float num6 = (float)num2 * m_PerfectScore * 2f;
		return num5 + num6 + num3;
	}

	private void UpdatePlayInputSound(float elapsedTime, IReadOnlyList<(EMusicGameNoteType, EMusicGameInputType)> operations)
	{
		foreach (var operation in operations)
		{
			PlayInputSound(elapsedTime, operation.Item1, operation.Item2);
		}
	}

	private void PlayInputSound(float elapsedTime, EMusicGameNoteType noteType, EMusicGameInputType inputType)
	{
		if (inputType != EMusicGameInputType.Up)
		{
			AzurWorld.MusicGameMgr.PlayInputSound(noteType, inputType);
		}
	}

	private float GetLastDownTime(EMusicGameNoteType noteType)
	{
		return noteType switch
		{
			EMusicGameNoteType.Left => m_LastLeftDownTime, 
			EMusicGameNoteType.Right => m_LastRightDownTime, 
			EMusicGameNoteType.Both => m_LastBothDownTime, 
			_ => float.NegativeInfinity, 
		};
	}
}

using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

public abstract class MusicGameTrackUpdater : IClass
{
	protected float m_MissBadThreshold;

	private float m_BadGoodThreshold;

	private float m_GoodPerfectThreshold;

	protected int m_CurrentNoteIndex;

	private int m_NextCreateNoteIndex;

	protected float m_NoteCreateWindowTime;

	protected List<MusicGameNoteConfig> m_Notes;

	protected Dictionary<int, MusicGameNoteConfig> m_NotesMap;

	protected Dictionary<int, int> m_HoldingLongNotes;

	protected OnNoteGetScore m_OnNoteGetScore;

	protected OnLongNoteGetExtraScore m_OnLongNoteGetExtraScore;

	protected OnNewNoteGetIntoWindow m_OnNewNoteGetIntoWindow;

	protected OnLongNoteDownLogic m_OnLongNoteDown;

	protected OnAllNoteCompleted m_OnAllNoteCompleted;

	public bool IsAllNotesCompleted
	{
		get
		{
			if (m_Notes != null)
			{
				return m_CurrentNoteIndex >= m_Notes.Count;
			}
			return true;
		}
	}

	public float NoteCreateWindowTime => m_NoteCreateWindowTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(float windowTime, IReadOnlyList<MusicGameNoteConfig> notes, float missBadThreshold, float badGoodThreshold, float goodPerfectThreshold, OnNoteGetScore onNoteGetScore, OnLongNoteGetExtraScore onLongNoteGetExtraScore, OnNewNoteGetIntoWindow onNewNoteGetIntoWindow, OnLongNoteDownLogic onLongNoteDown, OnAllNoteCompleted onAllNoteCompleted)
	{
		m_NoteCreateWindowTime = windowTime;
		m_Notes = AzurCollectionPool<List<MusicGameNoteConfig>, MusicGameNoteConfig>.Get();
		m_NotesMap = AzurCollectionPool<Dictionary<int, MusicGameNoteConfig>, KeyValuePair<int, MusicGameNoteConfig>>.Get();
		m_HoldingLongNotes = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		for (int i = 0; i < notes.Count; i++)
		{
			MusicGameNoteConfig musicGameNoteConfig = notes.get_Item(i);
			if (FilterNote(musicGameNoteConfig))
			{
				m_Notes.Add(musicGameNoteConfig);
				m_NotesMap.Add(musicGameNoteConfig.uIndex, musicGameNoteConfig);
			}
		}
		m_MissBadThreshold = missBadThreshold;
		m_BadGoodThreshold = badGoodThreshold;
		m_GoodPerfectThreshold = goodPerfectThreshold;
		m_OnNoteGetScore = onNoteGetScore;
		m_OnLongNoteGetExtraScore = onLongNoteGetExtraScore;
		m_OnNewNoteGetIntoWindow = onNewNoteGetIntoWindow;
		m_OnLongNoteDown = onLongNoteDown;
		m_OnAllNoteCompleted = onAllNoteCompleted;
		OnInit();
	}

	protected virtual void OnInit()
	{
	}

	public void OnReset()
	{
		m_CurrentNoteIndex = 0;
		m_NoteCreateWindowTime = 0f;
		m_NextCreateNoteIndex = 0;
		m_OnNoteGetScore = null;
		m_OnLongNoteGetExtraScore = null;
		m_OnNewNoteGetIntoWindow = null;
		m_OnLongNoteDown = null;
		AzurCollectionPool<List<MusicGameNoteConfig>, MusicGameNoteConfig>.Release(m_Notes);
		m_Notes = null;
		AzurCollectionPool<Dictionary<int, MusicGameNoteConfig>, KeyValuePair<int, MusicGameNoteConfig>>.Release(m_NotesMap);
		m_NotesMap = null;
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_HoldingLongNotes);
		m_HoldingLongNotes = null;
	}

	protected abstract bool FilterNote(MusicGameNoteConfig note);

	public void Update(float deltaTime, float elapsedTime, IReadOnlyList<(EMusicGameNoteType, EMusicGameInputType)> operations)
	{
		if (m_CurrentNoteIndex < m_Notes.Count)
		{
			UpdateLongNoteExtraScore(elapsedTime);
			ProcessOperations(elapsedTime, operations);
			UpdateMiss(elapsedTime);
			UpdateNewNotes(elapsedTime);
		}
	}

	protected abstract void ProcessOperations(float elapsedTime, IReadOnlyList<(EMusicGameNoteType, EMusicGameInputType)> operations);

	protected virtual void UpdateMiss(float elapsedTime)
	{
		if (m_CurrentNoteIndex >= m_Notes.Count)
		{
			return;
		}
		MusicGameNoteConfig note = m_Notes.get_Item(m_CurrentNoteIndex);
		float num = note.time + m_MissBadThreshold;
		bool flag = false;
		if (note.IsLongNote && m_HoldingLongNotes.ContainsKey(note.uIndex))
		{
			num += note.duration;
			num -= m_MissBadThreshold;
			flag = true;
		}
		if (!(num > elapsedTime))
		{
			if (flag)
			{
				m_HoldingLongNotes.Remove(note.uIndex);
			}
			if (flag)
			{
				SendScoreAndNextNote(in note, EMusicGameSingleScore.Perfect);
			}
			else
			{
				SendScoreAndNextNote(in note, EMusicGameSingleScore.Miss);
			}
		}
	}

	private void UpdateNewNotes(float elapsedTime)
	{
		float num = elapsedTime + m_NoteCreateWindowTime;
		while (m_NextCreateNoteIndex < m_Notes.Count)
		{
			MusicGameNoteConfig noteConfig = m_Notes.get_Item(m_NextCreateNoteIndex);
			if (noteConfig.time <= num)
			{
				m_OnNewNoteGetIntoWindow?.Invoke(in noteConfig);
				m_NextCreateNoteIndex++;
				continue;
			}
			break;
		}
	}

	private void UpdateLongNoteExtraScore(float elapsedTime)
	{
		if (m_HoldingLongNotes.Count == 0)
		{
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, int> holdingLongNote in m_HoldingLongNotes)
		{
			MusicGameNoteConfig noteConfig = m_NotesMap.get_Item(holdingLongNote.Key);
			int longNoteExtraComboCount = MusicGameHelper.GetLongNoteExtraComboCount((elapsedTime >= noteConfig.time + noteConfig.duration) ? noteConfig.duration : Mathf.Clamp(elapsedTime - noteConfig.time, 0f, noteConfig.duration), AzurWorld.MusicGameMgr.LongNoteComboAddTime);
			if (longNoteExtraComboCount > holdingLongNote.Value)
			{
				for (int i = holdingLongNote.Value; i < longNoteExtraComboCount; i++)
				{
					m_OnLongNoteGetExtraScore?.Invoke(in noteConfig);
				}
				list.Add(holdingLongNote.Key);
				list2.Add(longNoteExtraComboCount);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			m_HoldingLongNotes.set_Item(list.get_Item(j), list2.get_Item(j));
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		AzurCollectionPool<List<int>, int>.Release(list2);
	}

	protected void CompleteLongNoteExtraScore(in MusicGameNoteConfig note)
	{
		if (m_HoldingLongNotes.TryGetValue(note.uIndex, out var value))
		{
			int longNoteExtraComboCount = MusicGameHelper.GetLongNoteExtraComboCount(note.duration, AzurWorld.MusicGameMgr.LongNoteComboAddTime);
			m_HoldingLongNotes.set_Item(note.uIndex, longNoteExtraComboCount);
			for (int i = value; i < longNoteExtraComboCount; i++)
			{
				m_OnLongNoteGetExtraScore?.Invoke(in note);
			}
		}
	}

	public void SetWindowTime(float currentElapsedTime, float windowTime)
	{
		m_NoteCreateWindowTime = windowTime;
	}

	protected bool GetScoreByTime(float inputTime, float targetTime, out EMusicGameSingleScore score)
	{
		bool result = true;
		score = EMusicGameSingleScore.Miss;
		float num = Mathf.Abs(inputTime - targetTime);
		if (num <= m_GoodPerfectThreshold)
		{
			score = EMusicGameSingleScore.Perfect;
		}
		else if (num <= m_BadGoodThreshold)
		{
			score = EMusicGameSingleScore.Good;
		}
		else if (num <= m_MissBadThreshold)
		{
			score = EMusicGameSingleScore.Normal;
		}
		else
		{
			result = false;
		}
		return result;
	}

	protected void SendScoreAndNextNote(in MusicGameNoteConfig note, EMusicGameSingleScore score)
	{
		m_OnNoteGetScore?.Invoke(in note, score);
		m_CurrentNoteIndex++;
		if (m_CurrentNoteIndex >= m_Notes.Count)
		{
			m_OnAllNoteCompleted?.Invoke();
		}
	}

	public void TryFinishCurHoldingLongNotes(float elapsedTime)
	{
		if (m_HoldingLongNotes.Count == 0)
		{
			return;
		}
		UpdateLongNoteExtraScore(elapsedTime);
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.AddRange(m_HoldingLongNotes.Keys);
		foreach (int item in list)
		{
			MusicGameNoteConfig note = m_NotesMap.get_Item(item);
			if (GetScoreByTime(elapsedTime, note.time + note.duration, out var _))
			{
				CompleteLongNoteExtraScore(in note);
			}
			SendScoreAndNextNote(in note, EMusicGameSingleScore.Perfect);
		}
		m_HoldingLongNotes.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	public TrackOperation GetLastOperation()
	{
		float time = float.MaxValue;
		EMusicGameTrackOperation operation = EMusicGameTrackOperation.Normal;
		if (m_CurrentNoteIndex < m_Notes.Count)
		{
			MusicGameNoteConfig musicGameNoteConfig = m_Notes.get_Item(m_CurrentNoteIndex);
			if (musicGameNoteConfig.IsLongNote)
			{
				if (m_HoldingLongNotes.ContainsKey(musicGameNoteConfig.uIndex))
				{
					operation = EMusicGameTrackOperation.LongNoteUp;
					time = musicGameNoteConfig.time + musicGameNoteConfig.duration;
				}
				else
				{
					operation = EMusicGameTrackOperation.LongNoteDown;
					time = musicGameNoteConfig.time;
				}
			}
			else
			{
				time = musicGameNoteConfig.time;
			}
		}
		return new TrackOperation
		{
			time = time,
			operation = operation
		};
	}
}

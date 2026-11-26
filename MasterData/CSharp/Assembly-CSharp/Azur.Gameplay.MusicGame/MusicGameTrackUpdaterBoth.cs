using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.MusicGame;

public class MusicGameTrackUpdaterBoth : MusicGameTrackUpdater
{
	private HashSet<int> m_SinglePressedNoteIndex;

	protected override void OnInit()
	{
		m_SinglePressedNoteIndex = AzurCollectionPool<HashSet<int>, int>.Get();
	}

	protected override bool FilterNote(MusicGameNoteConfig note)
	{
		return note.noteType == EMusicGameNoteType.Both;
	}

	protected override void ProcessOperations(float elapsedTime, IReadOnlyList<(EMusicGameNoteType, EMusicGameInputType)> operations)
	{
		MusicGameNoteConfig note = m_Notes.get_Item(m_CurrentNoteIndex);
		foreach (var (eMusicGameNoteType, eMusicGameInputType) in operations)
		{
			EMusicGameSingleScore score4;
			if (eMusicGameNoteType != EMusicGameNoteType.Both && eMusicGameInputType == EMusicGameInputType.Down)
			{
				if (!m_HoldingLongNotes.ContainsKey(note.uIndex) && GetScoreByTime(elapsedTime, note.time, out var _))
				{
					m_SinglePressedNoteIndex.Add(note.uIndex);
				}
			}
			else if (note.IsLongNote)
			{
				EMusicGameSingleScore score3;
				if (m_HoldingLongNotes.ContainsKey(note.uIndex))
				{
					if (eMusicGameInputType == EMusicGameInputType.Up)
					{
						float targetTime = note.time + note.duration;
						if (GetScoreByTime(elapsedTime, targetTime, out var _))
						{
							CompleteLongNoteExtraScore(in note);
							SendScoreAndNextNote(in note, EMusicGameSingleScore.Perfect);
						}
						else
						{
							SendScoreAndNextNote(in note, EMusicGameSingleScore.Miss);
						}
						m_HoldingLongNotes.Remove(note.uIndex);
					}
				}
				else if (eMusicGameInputType == EMusicGameInputType.Down && GetScoreByTime(elapsedTime, note.time, out score3))
				{
					m_HoldingLongNotes.Add(note.uIndex, 1);
					m_OnLongNoteGetExtraScore?.Invoke(in note);
					m_OnLongNoteDown?.Invoke(in note, EMusicGameSingleScore.Perfect, this);
				}
			}
			else if (eMusicGameInputType == EMusicGameInputType.Down && GetScoreByTime(elapsedTime, note.time, out score4))
			{
				SendScoreAndNextNote(in note, score4);
			}
		}
	}

	protected override void UpdateMiss(float elapsedTime)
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
			EMusicGameSingleScore score = EMusicGameSingleScore.Miss;
			if (m_SinglePressedNoteIndex.Contains(note.uIndex))
			{
				score = EMusicGameSingleScore.Wrong;
				m_SinglePressedNoteIndex.Remove(note.uIndex);
			}
			if (flag)
			{
				score = EMusicGameSingleScore.Perfect;
				m_HoldingLongNotes.Remove(note.uIndex);
			}
			SendScoreAndNextNote(in note, score);
		}
	}
}

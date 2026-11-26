using System.Collections.Generic;

namespace Azur.Gameplay.MusicGame;

public abstract class MusicGameTrackUpdaterSingle : MusicGameTrackUpdater
{
	protected override void ProcessOperations(float elapsedTime, IReadOnlyList<(EMusicGameNoteType, EMusicGameInputType)> operations)
	{
		foreach (var (eMusicGameNoteType, eMusicGameInputType) in operations)
		{
			if (eMusicGameNoteType == EMusicGameNoteType.Both && eMusicGameInputType == EMusicGameInputType.Up)
			{
				continue;
			}
			MusicGameNoteConfig note = m_Notes.get_Item(m_CurrentNoteIndex);
			EMusicGameSingleScore score3;
			if (note.IsLongNote)
			{
				EMusicGameSingleScore score2;
				if (m_HoldingLongNotes.ContainsKey(note.uIndex))
				{
					if (eMusicGameInputType == EMusicGameInputType.Up && eMusicGameNoteType == note.noteType)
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
				else if (eMusicGameInputType == EMusicGameInputType.Down && GetScoreByTime(elapsedTime, note.time, out score2))
				{
					if (eMusicGameNoteType != note.noteType)
					{
						SendScoreAndNextNote(in note, EMusicGameSingleScore.Wrong);
						continue;
					}
					m_HoldingLongNotes.Add(note.uIndex, 1);
					m_OnLongNoteGetExtraScore?.Invoke(in note);
					m_OnLongNoteDown?.Invoke(in note, EMusicGameSingleScore.Perfect, this);
				}
			}
			else if (eMusicGameInputType == EMusicGameInputType.Down && GetScoreByTime(elapsedTime, note.time, out score3))
			{
				if (eMusicGameNoteType != note.noteType)
				{
					score3 = EMusicGameSingleScore.Wrong;
				}
				SendScoreAndNextNote(in note, score3);
			}
		}
	}
}

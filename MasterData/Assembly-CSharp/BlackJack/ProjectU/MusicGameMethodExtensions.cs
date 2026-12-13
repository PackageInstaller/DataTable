using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.RhythmTool;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU;

public static class MusicGameMethodExtensions
{
	public static float GetSongDuration(this ConfigDataMusicalSongInfo _1)
	{
		return Mathf.Max(0f, AudioPlayUtility.GetEventLength(_1.MusicRes));
	}

	public static string GetMusicalNoteSoundEffect(this ConfigDataMusicalSongInfo _1, MusicalNoteType _1, MusicGamePointerEvt _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		if (_1 == MusicGamePointerEvt.None)
		{
			return string.Empty;
		}
		ConfigDataMusicalNoteSoundEffectVO configDataMusicalNoteSoundEffectVO = ConfigDataLoader.Instance.GetConfigDataMusicalNoteSoundEffectVO(_1.SoundEffectID);
		if (configDataMusicalNoteSoundEffectVO == null)
		{
			return string.Empty;
		}
		switch (_1)
		{
		case MusicalNoteType.MusicalNoteType_Left:
			return configDataMusicalNoteSoundEffectVO.Left;
		case MusicalNoteType.MusicalNoteType_Right:
			return configDataMusicalNoteSoundEffectVO.Right;
		case MusicalNoteType.MusicalNoteType_Pair:
			return configDataMusicalNoteSoundEffectVO.Pair;
		case MusicalNoteType.MusicalNoteType_ComboLeft:
			return configDataMusicalNoteSoundEffectVO.ComboLeft;
		case MusicalNoteType.MusicalNoteType_ComboRight:
			return configDataMusicalNoteSoundEffectVO.ComboRight;
		case MusicalNoteType.MusicalNoteType_LeftLong:
			switch (_1)
			{
			case MusicGamePointerEvt.Down:
				return configDataMusicalNoteSoundEffectVO.LeftLongDown;
			case MusicGamePointerEvt.Up:
				return configDataMusicalNoteSoundEffectVO.LeftLongUp;
			}
			break;
		case MusicalNoteType.MusicalNoteType_RightLong:
			switch (_1)
			{
			case MusicGamePointerEvt.Down:
				return configDataMusicalNoteSoundEffectVO.RightLongDown;
			case MusicGamePointerEvt.Up:
				return configDataMusicalNoteSoundEffectVO.RightLongUp;
			}
			break;
		}
		return string.Empty;
	}

	public static MusicalNoteType GetMusicalNoteType(this MusicGameMarkerData _1)
	{
		return _1.note switch
		{
			MusicGameNote.Left => MusicalNoteType.MusicalNoteType_Left, 
			MusicGameNote.Right => MusicalNoteType.MusicalNoteType_Right, 
			MusicGameNote.Pair => MusicalNoteType.MusicalNoteType_Pair, 
			MusicGameNote.ComboLeft => MusicalNoteType.MusicalNoteType_ComboLeft, 
			MusicGameNote.ComboRight => MusicalNoteType.MusicalNoteType_ComboRight, 
			MusicGameNote.LeftLong => MusicalNoteType.MusicalNoteType_LeftLong, 
			MusicGameNote.RightLong => MusicalNoteType.MusicalNoteType_RightLong, 
			_ => throw new InvalidCastException($"can not cast 'RhythmTool.MusicGameNote.{_1.note.ToString()}' to 'BlackJack.ConfigData.MusicalNoteType'!"), 
		};
	}

	public static float GetArriveTs(this ConfigDataMusicalNoteInfo _1)
	{
		float result = 0f;
		float.TryParse(_1.ArriveTs, out result);
		return result;
	}

	public static float GetDuration(this ConfigDataMusicalNoteInfo _1)
	{
		float result = 0f;
		float.TryParse(_1.Duration, out result);
		return result;
	}

	public static float GetStayEndTs(this ConfigDataMusicalNoteInfo _1)
	{
		float result = 0f;
		float.TryParse(_1.StayEndTs, out result);
		return result;
	}

	public static float GetNormalizedPercent(this ConfigDataMusicalEvaluateJudge _1)
	{
		return (float)Mathf.Clamp(_1.Percent, 0, 100) * 0.01f;
	}

	public static int GetRangeMaxValue(this ConfigDataComboScoreInfo _1)
	{
		return _1.ExcellentScore;
	}

	public static float GetNormalizedPercent(this ConfigDataTrackEvaluateJudge _1)
	{
		return (float)_1.Percent * 0.01f;
	}
}

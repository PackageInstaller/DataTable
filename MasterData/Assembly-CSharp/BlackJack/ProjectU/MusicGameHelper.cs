using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.RhythmTool;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU;

public static class MusicGameHelper
{
	public static Dictionary<int, int> TheoreticalMaxScoreCache = new Dictionary<int, int>();

	public static float GetSecondsPerBeat(int _1)
	{
		if (_1 <= 0)
		{
			return 0f;
		}
		return 60f / (float)_1;
	}

	public static float GetSecondsPerSection(int _1, int _1 = 4)
	{
		if (_1 <= 0)
		{
			return 0f;
		}
		return (float)_1 * GetSecondsPerBeat(_1);
	}

	public static float GetSecondsBySectionAndBeat(int _1, int _1, float _1, int _1 = 4)
	{
		if (_1 <= 0 || _1 < 0f)
		{
			return 0f;
		}
		return ((float)((_1 - 1) * _1) + _1) * GetSecondsPerBeat(_1);
	}

	public static List<MusicGameMarkerData> GetMusicGameMarkerInfos(int _1)
	{
		try
		{
			List<MusicGameMarkerData> list = new List<MusicGameMarkerData>();
			ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(_1);
			RhythmData rhythmData = ResourceManager.Instance.LoadAssetSync<RhythmData>(configDataMusicalSongInfo.NotesRes);
			if (rhythmData == null)
			{
				Debug.LogError($"请确保'曲目ID:{_1}'音符资源是否存在或是否配置正确！\n{configDataMusicalSongInfo.NotesRes}");
				return list;
			}
			Track<MusicGameMarkerData> track = rhythmData.GetTrack<MusicGameMarkerData>();
			if (track == null)
			{
				Debug.LogError($"请确保'曲目ID:{_1}'的音符资源'{configDataMusicalSongInfo.NotesRes}'中存在音游标记轨");
				return list;
			}
			track.GetFeatures(list);
			return list.OrderBy((MusicGameMarkerData musicGameMarkerData) => musicGameMarkerData.timestamp).ToList();
		}
		catch (Exception ex)
		{
			Debug.LogError($"请确保'曲目ID:{_1}'音符资源是否存在或是否配置正确！\n{ex.ToString()}");
			return new List<MusicGameMarkerData>();
		}
	}

	[Obsolete]
	public static MusicalNoteType ParseAkMarkerLabel(string _1)
	{
		return _1 switch
		{
			"L" => MusicalNoteType.MusicalNoteType_Left, 
			"R" => MusicalNoteType.MusicalNoteType_Right, 
			"SJ" => MusicalNoteType.MusicalNoteType_Pair, 
			"LDL" => MusicalNoteType.MusicalNoteType_ComboLeft, 
			"LDR" => MusicalNoteType.MusicalNoteType_ComboRight, 
			"L1" => MusicalNoteType.MusicalNoteType_LeftLong, 
			"L2" => MusicalNoteType.MusicalNoteType_LeftLong, 
			"R1" => MusicalNoteType.MusicalNoteType_RightLong, 
			"R2" => MusicalNoteType.MusicalNoteType_RightLong, 
			_ => MusicalNoteType.MusicalNoteType_Left, 
		};
	}

	public static ConfigDataMusicalSongInfo GetEasySongInfo(MusicalSongType _1)
	{
		return ConfigDataLoader.Instance.GetMusicalSongInfoByTypeAndDifficulty(_1, MusicalDifficultyType.MusicalDifficultyType_Easy);
	}

	public static ConfigDataMusicalSongInfo GetHardSongInfo(MusicalSongType _1)
	{
		return ConfigDataLoader.Instance.GetMusicalSongInfoByTypeAndDifficulty(_1, MusicalDifficultyType.MusicalDifficultyType_Hard);
	}

	public static float GetEvaluateJudgeDistance(MusicalEvaluateType _1, float _1)
	{
		foreach (KeyValuePair<int, ConfigDataMusicalEvaluateJudge> item in ConfigDataLoader.Instance.GetAllConfigDataMusicalEvaluateJudge())
		{
			ConfigDataMusicalEvaluateJudge value = item.Value;
			if (value.EvaluateType == _1)
			{
				return value.GetNormalizedPercent() * _1;
			}
		}
		return 0f;
	}

	public static int GetScoreValue(MusicalNoteType _1, MusicalEvaluateType _1)
	{
		if (_1 == MusicalEvaluateType.MusicalEvaluateType_Miss)
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataMusicalNoteScoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMusicalNoteScoreInfo())
		{
			ConfigDataMusicalNoteScoreInfo value = item.Value;
			if (value.NoteType == _1)
			{
				return _1 switch
				{
					MusicalEvaluateType.MusicalEvaluateType_Excellent => value.ExcellentScore, 
					MusicalEvaluateType.MusicalEvaluateType_Perfect => value.PerfectScore, 
					MusicalEvaluateType.MusicalEvaluateType_Good => value.GoodScore, 
					_ => 0, 
				};
			}
		}
		return 0;
	}

	public static int GetComboScoreBaseValue(int _1)
	{
		if (_1 <= 0)
		{
			return 0;
		}
		List<ConfigDataComboScoreInfo> list = ConfigDataLoader.Instance.GetAllConfigDataComboScoreInfo().Values.OrderBy((ConfigDataComboScoreInfo configDataComboScoreInfo) => configDataComboScoreInfo.GetRangeMaxValue()).ToList();
		foreach (ConfigDataComboScoreInfo item in list)
		{
			int rangeMaxValue = item.GetRangeMaxValue();
			if (_1 <= rangeMaxValue)
			{
				return item.BaseValue;
			}
		}
		return list.LastOrDefault()?.BaseValue ?? 0;
	}

	public static int CalculateComboScore(int _1)
	{
		if (_1 <= 0)
		{
			return 0;
		}
		return GetComboScoreBaseValue(_1) * _1;
	}

	public static float CalculateHitScore(int _1, int _1)
	{
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MusicalHitBaseValue);
		if (num <= 0)
		{
			Debug.LogError("请策划检查 '常量.xlsx - 常量枚举' 的字段 'MusicalHitBaseValue' 值！");
		}
		return (float)(_1 * num) * (100f / (float)_1);
	}

	public static float CalculateHitTheoreticalMaxScore(int _1)
	{
		return CalculateHitScore(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MusicalHitMaxClickCount), _1);
	}

	public static MusicalEvaluateType EvaluateSong(int _1, int _1)
	{
		if (_1 <= 0)
		{
			return MusicalEvaluateType.MusicalEvaluateType_Miss;
		}
		float num = 0f;
		if (_1 > 0 && _1 >= 0)
		{
			num = 1f * (float)_1 / (float)_1;
		}
		List<ConfigDataTrackEvaluateJudge> list = ConfigDataLoader.Instance.GetAllConfigDataTrackEvaluateJudge().Values.OrderByDescending((ConfigDataTrackEvaluateJudge configDataTrackEvaluateJudge2) => configDataTrackEvaluateJudge2.Percent).ToList();
		foreach (ConfigDataTrackEvaluateJudge item in list)
		{
			if (num >= item.GetNormalizedPercent())
			{
				return item.EvaluateType;
			}
		}
		ConfigDataTrackEvaluateJudge configDataTrackEvaluateJudge = list.LastOrDefault();
		if (configDataTrackEvaluateJudge == null)
		{
			Debug.LogError("TrackEvaluateJudge表配置有误！");
			return MusicalEvaluateType.MusicalEvaluateType_Miss;
		}
		return configDataTrackEvaluateJudge.EvaluateType;
	}

	public static MusicalEvaluateType CalculateSongEvaluate(int _1, int _1, List<MusicGameMarkerData> _1, int _1, out int _1)
	{
		_1 = CalculateSongTheoreticalMaxScore(_1, _1, _1);
		return EvaluateSong(_1, _1);
	}

	public static int CalculateSongTheoreticalMaxScore(int _1, List<MusicGameMarkerData> _1, int _1)
	{
		if (TheoreticalMaxScoreCache.ContainsKey(_1))
		{
			return TheoreticalMaxScoreCache.get_Item(_1);
		}
		int count = _1.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (MusicGameMarkerData item in _1)
		{
			MusicalNoteType musicalNoteType = item.GetMusicalNoteType();
			int scoreValue = GetScoreValue(musicalNoteType, MusicalEvaluateType.MusicalEvaluateType_Excellent);
			if (IsLongPressMusicalNote(musicalNoteType))
			{
				num += scoreValue * 2;
				num2 += 2;
			}
			else
			{
				num += scoreValue;
				num2++;
			}
			if (IsHitMusicalNote(musicalNoteType))
			{
				num3++;
			}
		}
		int num4 = count * GetComboScoreBaseValue(num2);
		int num5 = Mathf.CeilToInt(CalculateHitTheoreticalMaxScore(_1));
		int num6 = num3 * num5;
		int num7 = num + num4 + num6;
		TheoreticalMaxScoreCache.set_Item(_1, num7);
		return num7;
	}

	public static int GetEasySongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1)
	{
		_1 = GetEasySongInfo(_1);
		if (_1 == null)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024hbe(_1.ID)?.HighestScore ?? 0;
	}

	public static int GetHardSongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1)
	{
		_1 = GetHardSongInfo(_1);
		if (_1 == null)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024hbe(_1.ID)?.HighestScore ?? 0;
	}

	public static bool IsSongUnlock(int _1)
	{
		return GameStaticVar.gamePlayer._0024gbe().Contains(_1);
	}

	public static bool HasHomeMusicGameRedPoint()
	{
		if (!MusicGameUITask.CheckOpen(_1: false))
		{
			return false;
		}
		if (HasHomeMusicGameAchievementRedPoint())
		{
			return true;
		}
		if (HasHomeMusicGameUnlockRedPoint())
		{
			return true;
		}
		return false;
	}

	public static bool HasHomeMusicGameAchievementRedPoint()
	{
		return CommonActivityAchievementUITask.HasReadPoint(MissionType.MissionType_HomeMusicGame);
	}

	public static bool HasHomeMusicGameUnlockRedPoint()
	{
		List<int> list = ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo().Keys.ToList();
		if (list.IsNullOrEmpty())
		{
			return false;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		foreach (int item in list)
		{
			if (IsSongUnlock(item) && !gamePlayer._0024vzd(GameFunctionType.GameFunctionType_HomeMusicGame, item))
			{
				return true;
			}
		}
		return false;
	}

	public static void MarkHomeMusicGameUnlockAsRead(List<int> _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		foreach (int item in _1)
		{
			MarkHomeMusicGameUnlockAsRead(item);
		}
	}

	public static void MarkHomeMusicGameUnlockAsRead(int _1)
	{
		GameStaticVar.gamePlayer?._0024Xzd(GameFunctionType.GameFunctionType_HomeMusicGame, _1);
	}

	public static bool IsLongPressMusicalNote(MusicalNoteType _1)
	{
		if (_1 != MusicalNoteType.MusicalNoteType_LeftLong)
		{
			return _1 == MusicalNoteType.MusicalNoteType_RightLong;
		}
		return true;
	}

	public static bool IsHitMusicalNote(MusicalNoteType _1)
	{
		if (_1 != MusicalNoteType.MusicalNoteType_ComboLeft)
		{
			return _1 == MusicalNoteType.MusicalNoteType_ComboRight;
		}
		return true;
	}

	public static bool GetMusicalNoteLocation(MusicalNoteType _1)
	{
		switch (_1)
		{
		case MusicalNoteType.MusicalNoteType_Left:
		case MusicalNoteType.MusicalNoteType_LeftLong:
		case MusicalNoteType.MusicalNoteType_Pair:
		case MusicalNoteType.MusicalNoteType_ComboLeft:
			return true;
		case MusicalNoteType.MusicalNoteType_Right:
		case MusicalNoteType.MusicalNoteType_RightLong:
		case MusicalNoteType.MusicalNoteType_ComboRight:
			return false;
		default:
			throw new ArgumentException();
		}
	}

	public static bool IsComboEvaluate(MusicalEvaluateType _1)
	{
		if (_1 != MusicalEvaluateType.MusicalEvaluateType_Excellent && _1 != MusicalEvaluateType.MusicalEvaluateType_Perfect)
		{
			return _1 == MusicalEvaluateType.MusicalEvaluateType_Good;
		}
		return true;
	}

	public static string NoteTypeToString(MusicalNoteType _1)
	{
		return _1.ToString().Replace("MusicalNoteType_", string.Empty);
	}

	public static string EvaluateTypeToString(MusicalEvaluateType _1)
	{
		return _1.ToString().Replace("MusicalEvaluateType_", string.Empty);
	}

	public static string AreaTypeToString(MusicalNoteSpawnAreaType _1)
	{
		return _1.ToString().Replace("MusicalNoteSpawnAreaType_", string.Empty);
	}

	public static string DifficultyTypeToString(MusicalDifficultyType _1)
	{
		return _1.ToString().Replace("MusicalDifficultyType_", string.Empty);
	}

	public static void ShowTip1()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeMusicGameLoc01);
	}
}

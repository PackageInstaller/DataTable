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

	public static float GetSecondsPerBeat(int p1)
	{
		if (p1 <= 0)
		{
			return 0f;
		}
		return 60f / (float)p1;
	}

	public static float GetSecondsPerSection(int p1, int p2 = 4)
	{
		if (p2 <= 0)
		{
			return 0f;
		}
		return (float)p2 * GetSecondsPerBeat(p1);
	}

	public static float GetSecondsBySectionAndBeat(int p1, int p2, float p3, int p4 = 4)
	{
		if (p2 <= 0 || p3 < 0f)
		{
			return 0f;
		}
		return ((float)((p2 - 1) * p4) + p3) * GetSecondsPerBeat(p1);
	}

	public static List<MusicGameMarkerData> GetMusicGameMarkerInfos(int p1)
	{
		try
		{
			List<MusicGameMarkerData> list = new List<MusicGameMarkerData>();
			ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(p1);
			RhythmData rhythmData = ResourceManager.Instance.LoadAssetSync<RhythmData>(configDataMusicalSongInfo.NotesRes);
			if (rhythmData == null)
			{
				Debug.LogError($"请确保'曲目ID:{p1}'音符资源是否存在或是否配置正确！\n{configDataMusicalSongInfo.NotesRes}");
				return list;
			}
			Track<MusicGameMarkerData> track = rhythmData.GetTrack<MusicGameMarkerData>();
			if (track == null)
			{
				Debug.LogError($"请确保'曲目ID:{p1}'的音符资源'{configDataMusicalSongInfo.NotesRes}'中存在音游标记轨");
				return list;
			}
			track.GetFeatures(list);
			return list.OrderBy((MusicGameMarkerData musicGameMarkerData) => musicGameMarkerData.timestamp).ToList();
		}
		catch (Exception ex)
		{
			Debug.LogError($"请确保'曲目ID:{p1}'音符资源是否存在或是否配置正确！\n{ex.ToString()}");
			return new List<MusicGameMarkerData>();
		}
	}

	[Obsolete]
	public static MusicalNoteType ParseAkMarkerLabel(string p1)
	{
		return p1 switch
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

	public static ConfigDataMusicalSongInfo GetEasySongInfo(MusicalSongType p1)
	{
		return ConfigDataLoader.Instance.GetMusicalSongInfoByTypeAndDifficulty(p1, MusicalDifficultyType.MusicalDifficultyType_Easy);
	}

	public static ConfigDataMusicalSongInfo GetHardSongInfo(MusicalSongType p1)
	{
		return ConfigDataLoader.Instance.GetMusicalSongInfoByTypeAndDifficulty(p1, MusicalDifficultyType.MusicalDifficultyType_Hard);
	}

	public static float GetEvaluateJudgeDistance(MusicalEvaluateType p1, float p2)
	{
		foreach (KeyValuePair<int, ConfigDataMusicalEvaluateJudge> item in ConfigDataLoader.Instance.GetAllConfigDataMusicalEvaluateJudge())
		{
			ConfigDataMusicalEvaluateJudge value = item.Value;
			if (value.EvaluateType == p1)
			{
				return value.GetNormalizedPercent() * p2;
			}
		}
		return 0f;
	}

	public static int GetScoreValue(MusicalNoteType p1, MusicalEvaluateType p2)
	{
		if (p2 == MusicalEvaluateType.MusicalEvaluateType_Miss)
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataMusicalNoteScoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMusicalNoteScoreInfo())
		{
			ConfigDataMusicalNoteScoreInfo value = item.Value;
			if (value.NoteType == p1)
			{
				return p2 switch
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

	public static int GetComboScoreBaseValue(int p1)
	{
		if (p1 <= 0)
		{
			return 0;
		}
		List<ConfigDataComboScoreInfo> list = ConfigDataLoader.Instance.GetAllConfigDataComboScoreInfo().Values.OrderBy((ConfigDataComboScoreInfo p2) => p2.GetRangeMaxValue()).ToList();
		foreach (ConfigDataComboScoreInfo item in list)
		{
			int rangeMaxValue = item.GetRangeMaxValue();
			if (p1 <= rangeMaxValue)
			{
				return item.BaseValue;
			}
		}
		return list.LastOrDefault()?.BaseValue ?? 0;
	}

	public static int CalculateComboScore(int p1)
	{
		if (p1 <= 0)
		{
			return 0;
		}
		return GetComboScoreBaseValue(p1) * p1;
	}

	public static float CalculateHitScore(int p1, int p2)
	{
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MusicalHitBaseValue);
		if (num <= 0)
		{
			Debug.LogError("请策划检查 '常量.xlsx - 常量枚举' 的字段 'MusicalHitBaseValue' 值！");
		}
		return (float)(p1 * num) * (100f / (float)p2);
	}

	public static float CalculateHitTheoreticalMaxScore(int p1)
	{
		return CalculateHitScore(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MusicalHitMaxClickCount), p1);
	}

	public static MusicalEvaluateType EvaluateSong(int p1, int p2)
	{
		if (p2 <= 0)
		{
			return MusicalEvaluateType.MusicalEvaluateType_Miss;
		}
		float num = 0f;
		if (p1 > 0 && p2 >= 0)
		{
			num = 1f * (float)p2 / (float)p1;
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

	public static MusicalEvaluateType CalculateSongEvaluate(int p1, int p2, List<MusicGameMarkerData> p3, int p4, out int p5)
	{
		p5 = CalculateSongTheoreticalMaxScore(p1, p3, p2);
		return EvaluateSong(p5, p4);
	}

	public static int CalculateSongTheoreticalMaxScore(int p1, List<MusicGameMarkerData> p2, int p3)
	{
		if (TheoreticalMaxScoreCache.ContainsKey(p1))
		{
			return TheoreticalMaxScoreCache.get_Item(p1);
		}
		int count = p2.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (MusicGameMarkerData item in p2)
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
		int num5 = Mathf.CeilToInt(CalculateHitTheoreticalMaxScore(p3));
		int num6 = num3 * num5;
		int num7 = num + num4 + num6;
		TheoreticalMaxScoreCache.set_Item(p1, num7);
		return num7;
	}

	public static int GetEasySongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		p2 = GetEasySongInfo(p1);
		if (p2 == null)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024jce(p2.ID)?.HighestScore ?? 0;
	}

	public static int GetHardSongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		p2 = GetHardSongInfo(p1);
		if (p2 == null)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024jce(p2.ID)?.HighestScore ?? 0;
	}

	public static bool IsSongUnlock(int p1)
	{
		return GameStaticVar.gamePlayer._0024ice().Contains(p1);
	}

	public static bool HasHomeMusicGameRedPoint()
	{
		if (!MusicGameUITask.CheckOpen(p1: false))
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
			if (IsSongUnlock(item) && !gamePlayer._0024xaD(GameFunctionType.GameFunctionType_HomeMusicGame, item))
			{
				return true;
			}
		}
		return false;
	}

	public static void MarkHomeMusicGameUnlockAsRead(List<int> p1)
	{
		if (p1.IsNullOrEmpty())
		{
			return;
		}
		foreach (int item in p1)
		{
			MarkHomeMusicGameUnlockAsRead(item);
		}
	}

	public static void MarkHomeMusicGameUnlockAsRead(int p1)
	{
		GameStaticVar.gamePlayer?._0024ZaD(GameFunctionType.GameFunctionType_HomeMusicGame, p1);
	}

	public static bool IsLongPressMusicalNote(MusicalNoteType p1)
	{
		if (p1 != MusicalNoteType.MusicalNoteType_LeftLong)
		{
			return p1 == MusicalNoteType.MusicalNoteType_RightLong;
		}
		return true;
	}

	public static bool IsHitMusicalNote(MusicalNoteType p1)
	{
		if (p1 != MusicalNoteType.MusicalNoteType_ComboLeft)
		{
			return p1 == MusicalNoteType.MusicalNoteType_ComboRight;
		}
		return true;
	}

	public static bool GetMusicalNoteLocation(MusicalNoteType p1)
	{
		switch (p1)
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

	public static bool IsComboEvaluate(MusicalEvaluateType p1)
	{
		if (p1 != MusicalEvaluateType.MusicalEvaluateType_Excellent && p1 != MusicalEvaluateType.MusicalEvaluateType_Perfect)
		{
			return p1 == MusicalEvaluateType.MusicalEvaluateType_Good;
		}
		return true;
	}

	public static string NoteTypeToString(MusicalNoteType p1)
	{
		return p1.ToString().Replace("MusicalNoteType_", string.Empty);
	}

	public static string EvaluateTypeToString(MusicalEvaluateType p1)
	{
		return p1.ToString().Replace("MusicalEvaluateType_", string.Empty);
	}

	public static string AreaTypeToString(MusicalNoteSpawnAreaType p1)
	{
		return p1.ToString().Replace("MusicalNoteSpawnAreaType_", string.Empty);
	}

	public static string DifficultyTypeToString(MusicalDifficultyType p1)
	{
		return p1.ToString().Replace("MusicalDifficultyType_", string.Empty);
	}

	public static void ShowTip1()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeMusicGameLoc01);
	}
}

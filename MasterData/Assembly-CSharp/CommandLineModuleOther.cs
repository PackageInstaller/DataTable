using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.RhythmTool;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

public class CommandLineModuleOther : CommandLineModule
{
	protected void Start()
	{
		commands.Add("springmusicgamecomplete", SpringMusicGameComplete);
		commands.Add("musicgamecomplete", HomeMusicGameComplete);
		commands.Add("musicgamedebug", MusicGameDebug);
		commands.Add("musicgameauto", MusicGameAuto);
		commands.Add("musicgamemaxscore", MusicGameMaxScore);
		commands.Add("musicgameinfos", MusicGameInfos);
		commands.Add("hometravelcharexp", HandleHomeTravelShowCharExp);
		commands.Add("hometravelbookpreview", HandleHomeTravelBookPreview);
		commands.Add("hometravelcheckacv", CheckHomeTravelAcv);
		commands.Add("hometravellocaldata", OutputHomeTravelLocalData);
		commands.Add("hometravellocaldatadelete", DeleteHomeTravelLocalData);
		commands.Add("playsound", PlaySound);
		commands.Add("playbgm", PlayBGM);
		commands.Add("itemtypes", ShowItemTypes);
		commands.Add("items", ShowItems);
		commands.Add("delayworldmaploading", DelayWorldMapLoading);
		commands.Add("delayclosepeakarenapanel", DelayClosePeakArenaPanel);
		commands.Add("tiandizhanjiresetplayvideo", TianDiZhanJiResetPlayVideo);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("springmusicgamecomplete：完成舞狮醒春活动音游曲目，参数：曲目ID 得分 连击最大值 连打总数");
		stringBuilder.AppendLine("musicgamecomplete：完成家园音游曲目，参数：曲目ID 得分 连击最大值 连打总数");
		stringBuilder.AppendLine("musicgamedebug：音游调试信息，参数：0关闭，1开启");
		stringBuilder.AppendLine("musicgameauto：音游自动化，参数：0关闭，1开启");
		stringBuilder.AppendLine("musicgamemaxscore：列出所有音游曲目的理论最高分");
		stringBuilder.AppendLine("musicgameinfos：列出所有音游曲目信息及时长");
		stringBuilder.AppendLine("————————————————");
		stringBuilder.AppendLine("hometravelcharexp：家园游历英灵经验值展示，参数：0关闭，1开启");
		stringBuilder.AppendLine("hometravelbookpreview：家园游记预览，即未解锁的游记允许展示，参数：0关闭，1开启");
		stringBuilder.AppendLine("hometravelcheckacv：家园游历检查成就所需事件是否含奖励");
		stringBuilder.AppendLine("hometravellocaldata：查看家园游历本地存储的数据");
		stringBuilder.AppendLine("hometravellocaldatadelete：删除家园游历本地存储的数据");
		stringBuilder.AppendLine("————————————————");
		stringBuilder.AppendLine("playsound：播放音效，参数：eventName");
		stringBuilder.AppendLine("playbgm：播放背景音乐，参数：backgroundMusicName");
		stringBuilder.AppendLine("————————————————");
		stringBuilder.AppendLine("itemtypes：列出所有物品类型");
		stringBuilder.AppendLine("items：列出所有指定类型的物品，参数：物品类型ID");
		stringBuilder.AppendLine("————————————————");
		stringBuilder.AppendLine("delayworldmaploading：延长世界地图的Loading时间，参数：0关闭，1开启");
		stringBuilder.AppendLine("delayclosepeakarenapanel：延长巅峰界面的关闭时间，参数1：0关闭，1开启；参数2（可选）:notfix");
		stringBuilder.AppendLine("————————————————");
		stringBuilder.AppendLine("tiandizhanjiresetplayvideo：天地战纪重置视频播放记录");
		stringBuilder.AppendLine("————————————————");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void SpringMusicGameComplete(string[] _1)
	{
		if (_1.Length != 6)
		{
			CommandLineModule.PrintWarning("使用命令失败，参数格式须为：曲目ID 得分 连击总数 连打总数");
			return;
		}
		int songId = int.Parse(_1[2]);
		int num = int.Parse(_1[3]);
		int num2 = int.Parse(_1[4]);
		int num3 = int.Parse(_1[5]);
		ConfigDataMusicalSongInfo value = null;
		ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo().TryGetValue(songId, out value);
		if (value == null)
		{
			CommandLineModule.PrintWarning("使用命令失败，表中不存在曲目ID " + songId);
			return;
		}
		int bPM = value.BPM;
		List<MusicGameMarkerData> musicGameMarkerInfos = MusicGameHelper.GetMusicGameMarkerInfos(songId);
		MusicalEvaluateType musicalEvaluateType = MusicGameHelper.CalculateSongEvaluate(songId, bPM, musicGameMarkerInfos, num, out var _);
		SpringMusicCompleteNetTask springMusicCompleteNetTask = new SpringMusicCompleteNetTask(songId, num, num2, num3, musicalEvaluateType);
		springMusicCompleteNetTask.EventOnStop += (Task task) =>
		{
			SpringMusicCompleteNetTask springMusicCompleteNetTask2 = task as SpringMusicCompleteNetTask;
			if (springMusicCompleteNetTask2.IsNetworkError)
			{
				CommandLineModule.PrintError("SpringMusicCompleteNetTask NetworkError!");
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(springMusicCompleteNetTask2.Result);
				if (springMusicCompleteNetTask2.Result == 0)
				{
					CommandLineModule.PrintSuccess($"使用命令成功，已完成曲目'{songId}'，请重新进入音游界面");
				}
			}
		};
		springMusicCompleteNetTask.Start();
	}

	private void HomeMusicGameComplete(string[] _1)
	{
		if (_1.Length != 6)
		{
			CommandLineModule.PrintWarning("使用命令失败，参数格式须为：曲目ID 得分 连击总数 连打总数");
			return;
		}
		int songId = int.Parse(_1[2]);
		int num = int.Parse(_1[3]);
		int batterCount = int.Parse(_1[4]);
		int blowCount = int.Parse(_1[5]);
		ConfigDataMusicalSongInfo value = null;
		ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo().TryGetValue(songId, out value);
		if (value == null)
		{
			CommandLineModule.PrintWarning("使用命令失败，表中不存在曲目ID " + songId);
			return;
		}
		int bPM = value.BPM;
		List<MusicGameMarkerData> musicGameMarkerInfos = MusicGameHelper.GetMusicGameMarkerInfos(songId);
		MusicalEvaluateType evaluation = MusicGameHelper.CalculateSongEvaluate(songId, bPM, musicGameMarkerInfos, num, out var _);
		HomeMusicGameCompleteNetTask homeMusicGameCompleteNetTask = new HomeMusicGameCompleteNetTask(new MusicGameSongPlayResult
		{
			SongId = songId,
			Score = num,
			BatterCount = batterCount,
			BlowCount = blowCount,
			Evaluation = (int)evaluation
		});
		homeMusicGameCompleteNetTask.EventOnStop += (Task task) =>
		{
			HomeMusicGameCompleteNetTask homeMusicGameCompleteNetTask2 = task as HomeMusicGameCompleteNetTask;
			if (homeMusicGameCompleteNetTask2.IsNetworkError)
			{
				CommandLineModule.PrintError("HomeMusicGameCompleteNetTask NetworkError!");
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(homeMusicGameCompleteNetTask2.Result);
				if (homeMusicGameCompleteNetTask2.Result == 0)
				{
					CommandLineModule.PrintSuccess($"使用命令成功，已完成曲目'{songId}'，请重新进入音游界面");
				}
			}
		};
		homeMusicGameCompleteNetTask.Start();
	}

	private void MusicGameDebug(string[] _1)
	{
		if (_1.Length != 3)
		{
			CommandLineModule.PrintWarning("使用'MusicGameDebug'命令失败，参数须为：0或1");
			return;
		}
		string text = _1[2];
		if (text == "0")
		{
			MusicGameDebugUIController.IsEnableDebugInfo = false;
			CommandLineModule.PrintSuccess("已关闭音游调试信息");
		}
		else if (text == "1")
		{
			MusicGameDebugUIController.IsEnableDebugInfo = true;
			CommandLineModule.PrintSuccess("已开启音游调试信息");
		}
	}

	private void MusicGameAuto(string[] _1)
	{
		if (_1.Length != 3)
		{
			CommandLineModule.PrintWarning("使用'MusicGameAuto'命令失败，参数须为：0或1");
			return;
		}
		string text = _1[2];
		if (text == "0")
		{
			MusicGameDebugUIController.EnableAutoGame = 0;
			CommandLineModule.PrintSuccess("已关闭音游自动化");
		}
		else if (text == "1")
		{
			MusicGameDebugUIController.EnableAutoGame = 1025;
			CommandLineModule.PrintSuccess("已开启音游自动化，请勿手动玩");
		}
	}

	private void MusicGameMaxScore(string[] _1)
	{
		foreach (ConfigDataMusicalSongInfo item in ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo().Values.ToList())
		{
			int iD = item.ID;
			List<MusicGameMarkerData> musicGameMarkerInfos = MusicGameHelper.GetMusicGameMarkerInfos(iD);
			int num = MusicGameHelper.CalculateSongTheoreticalMaxScore(iD, musicGameMarkerInfos, item.BPM);
			int highestScore = item.HighestScore;
			string text = $"ID：{iD}，{item.Name}，{MusicGameHelper.DifficultyTypeToString(item.Difficulty)}，理论最高分：{num}，作弊校验配置：{highestScore}";
			if (highestScore > num)
			{
				CommandLineModule.PrintSuccess(text);
			}
			else
			{
				CommandLineModule.PrintWarning(text);
			}
		}
	}

	private void MusicGameInfos(string[] _1)
	{
		foreach (ConfigDataMusicalSongInfo item in ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo().Values.ToList())
		{
			float songDuration = item.GetSongDuration();
			if (songDuration > 0f)
			{
				CommandLineModule.PrintSuccess($"ID：{item.ID}，{item.Name}，{MusicGameHelper.DifficultyTypeToString(item.Difficulty)}，{item.MusicRes}，时长{songDuration}s");
			}
			else
			{
				CommandLineModule.PrintWarning($"ID：{item.ID}，{item.Name}，{MusicGameHelper.DifficultyTypeToString(item.Difficulty)}，{item.MusicRes}，时长{songDuration}s");
			}
			CommandLineModule.Print(item.NotesRes);
			CommandLineModule.Print("————————————————");
		}
	}

	private void HandleHomeTravelShowCharExp(string[] _1)
	{
		if (_1.Length != 3)
		{
			CommandLineModule.PrintWarning("使用命令失败，参数须为：0或1");
			return;
		}
		string text = _1[2];
		if (text == "0")
		{
			TravelUIUtility.IsEnableShowCharExp = false;
			CommandLineModule.PrintSuccess("已关闭游历英灵经验值的展示");
		}
		else if (text == "1")
		{
			TravelUIUtility.IsEnableShowCharExp = true;
			CommandLineModule.PrintSuccess("已开启游历英灵经验值的展示");
		}
	}

	private void HandleHomeTravelBookPreview(string[] _1)
	{
		if (_1.Length != 3)
		{
			CommandLineModule.PrintWarning("使用命令失败，参数须为：0或1");
			return;
		}
		string text = _1[2];
		if (text == "0")
		{
			TravelUIUtility.IsEnablePreviewBook = false;
			CommandLineModule.PrintSuccess("已关闭游记预览，未解锁的游记不再展示");
		}
		else if (text == "1")
		{
			TravelUIUtility.IsEnablePreviewBook = true;
			CommandLineModule.PrintSuccess("已开启游记预览，未解锁的游记允许展示");
		}
	}

	private void CheckHomeTravelAcv(string[] _1)
	{
		int num = 0;
		Dictionary<int, ConfigDataHomeTravelAchievementInfo> allConfigDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeTravelAchievementInfo();
		CommandLineModule.PrintSuccess($"开始检查，共{allConfigDataHomeTravelAchievementInfo.Count}项");
		foreach (KeyValuePair<int, ConfigDataHomeTravelAchievementInfo> item in allConfigDataHomeTravelAchievementInfo)
		{
			int key = item.Key;
			ConfigDataHomeTravelAchievementInfo value = item.Value;
			ConfigDataHomeTravelEventTextInfo configDataHomeTravelEventTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextInfo(value.EventTextId);
			if (configDataHomeTravelEventTextInfo == null)
			{
				num++;
				CommandLineModule.PrintWarning($"HomeTravelAchievementInfo ID '{key}'，EventTextId '{value.EventTextId}' 指向空！");
			}
			else if (configDataHomeTravelEventTextInfo.Drop > 0)
			{
				num++;
				CommandLineModule.PrintWarning($"HomeTravelAchievementInfo ID '{key}'，EventTextId '{value.EventTextId}'，Drop '{configDataHomeTravelEventTextInfo.Drop}'，成就和奖励同时存在！");
			}
		}
		CommandLineModule.PrintSuccess($"检查结束，需关注{num}项");
	}

	private void ShowHomeTravelEndUI(string[] _1)
	{
		TravelEndUITask.StartTask(new TravelEndUIParam
		{
			HistoryInfo = null,
			AutoCompleteNext = false
		});
	}

	private void OutputHomeTravelLocalData(string[] _1)
	{
		CommandLineModule.PrintSuccess(Singleton<TravelLocalSaveManager>.Instance.GetRealPrefKey());
		CommandLineModule.PrintSuccess(Singleton<TravelLocalSaveManager>.Instance.GetPrefValue(_1: false));
		CommandLineModule.PrintSuccess(Singleton<TravelLocalSaveManager>.Instance.GetPrefValue(_1: true));
	}

	private void DeleteHomeTravelLocalData(string[] _1)
	{
		Singleton<TravelLocalSaveManager>.Instance.Delete();
		CommandLineModule.PrintSuccess("已删除家园游历本地存储的数据！");
	}

	private void ShowItemTypes(string[] _1)
	{
		foreach (int value in Enum.GetValues(typeof(ItemType)))
		{
			string arg = Enum.GetName(typeof(ItemType), value);
			CommandLineModule.Print($"{value} {arg}");
		}
	}

	private void ShowItems(string[] _1)
	{
		if (_1.Length < 3)
		{
			CommandLineModule.PrintWarning("使用'items'命令失败，缺少参数'物品类型ID'");
			return;
		}
		string s = _1[2] ?? string.Empty;
		int itemTypeValue = -1;
		int.TryParse(s, out itemTypeValue);
		ConfigDataItemInfo[] array = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().Values.Where((ConfigDataItemInfo configDataItemInfo2) => itemTypeValue == (int)configDataItemInfo2.ItemType).ToArray();
		int num = array.Length;
		int num2 = 50;
		try
		{
			for (int num3 = 0; num3 < num; num3++)
			{
				ConfigDataItemInfo configDataItemInfo = array[num3];
				string text = string.Format("{0} {1} | {2} {3} | {4} {5} | Hidden {6} |", configDataItemInfo.ID, ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey), (int)configDataItemInfo.ItemType, configDataItemInfo.ItemType.ToString(), (int)configDataItemInfo.Rarity, configDataItemInfo.Rarity.ToString(), configDataItemInfo.Hidden ? "✔" : "✖");
				if (num3 < num2)
				{
					CommandLineModule.Print(text);
				}
				else
				{
					Debug.Log(text);
				}
			}
		}
		catch (Exception)
		{
		}
		if (num > num2)
		{
			CommandLineModule.Print($"Total: {num}, but only show {num2}, please see more in logs...");
		}
		else
		{
			CommandLineModule.Print($"Total: {num}");
		}
	}

	private void PlaySound(string[] _1)
	{
		if (_1.Length != 3)
		{
			CommandLineModule.PrintWarning("使用'PlaySound'命令失败，缺少参数'soundEventName'");
		}
		else
		{
			AudioPlayUtility.PlaySoundIndependently(_1[2] ?? string.Empty);
		}
	}

	private void PlayBGM(string[] _1)
	{
		if (_1.Length != 3)
		{
			CommandLineModule.PrintWarning("使用'PlayBGM'命令失败，缺少参数'backgroundMusicName'");
		}
		else
		{
			AudioPlayUtility.PlayBackGroundMusic(_1[2] ?? string.Empty);
		}
	}

	private void DelayWorldMapLoading(string[] _1)
	{
		if (_1.Length != 3)
		{
			CommandLineModule.PrintWarning("使用'delayworldmaploading'命令失败，参数：0关闭，1开启");
		}
		else
		{
			WorldMapLoadState.s_delayLoadWorldMap = _1[2] == "1";
		}
	}

	private void DelayClosePeakArenaPanel(string[] _1)
	{
		if (_1.Length < 3)
		{
			CommandLineModule.PrintWarning("使用'delayclosepeakarenapanel'命令失败，参数1：0关闭，1开启；参数2（可选）:notfix");
			return;
		}
		PeakArenaUITask.s_gmDelayClosePeakArenaPanel = ((_1[2] == "1") ? 1 : 0);
		if (_1.Length == 4 && _1[3] == "notfix")
		{
			PeakArenaUITask.s_gmDelayClosePeakArenaPanel |= 2;
		}
	}

	private void TianDiZhanJiResetPlayVideo(string[] _1)
	{
		int activityId = TianDiZhanJiUtils.GetActivityId();
		TianDiZhanJiUtils.ClearRecord(activityId);
		CommandLineModule.PrintSuccess(string.Format("[天地战纪]清除视频记录 ActivityId={0}, 当前记录：\n开场{1}={2},结尾{3}={4}", activityId, TianDiZhanJiUITask.m_openVideo, TianDiZhanJiUtils.HasRecord(activityId, TianDiZhanJiUITask.m_openVideo) ? "已播" : "未播", TianDiZhanJiUITask.m_closeVideo, TianDiZhanJiUtils.HasRecord(activityId, TianDiZhanJiUITask.m_closeVideo) ? "已播" : "未播"));
	}
}

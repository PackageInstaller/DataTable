using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class XiYouRogueEnterUIUtil
{
	private const int s_rogueSection = 2001;

	public static int GameId => ConfigDataXiyouConstInfo.ConstValue.GameConfID;

	public static int MaxUnlockDifficultID
	{
		get
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer == null)
			{
				return 0;
			}
			int num = gamePlayer._0024Lae(GameId)?.HighestPassedLevel ?? 0;
			Dictionary<int, ConfigDataXiyouDifficultyEffectInfo> allConfigDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetAllConfigDataXiyouDifficultyEffectInfo();
			int num2 = 0;
			foreach (KeyValuePair<int, ConfigDataXiyouDifficultyEffectInfo> item in allConfigDataXiyouDifficultyEffectInfo)
			{
				if (item.Value.PreDifficulty <= num)
				{
					num2 = Mathf.Max(num2, item.Key);
				}
			}
			return num2;
		}
	}

	public static bool IsMissionComplete()
	{
		return CommonActivityAchievementUITask.HasRedPoint(ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(GameId)?.MissionList);
	}

	public static void UpdateRedPoint()
	{
	}

	public static bool HavePlayPV()
	{
		return GetRedPointValue(1) != 0;
	}

	public static void SetPlayPVRedPoint()
	{
		SetRedPointValue(1, 1);
	}

	public static int GetLocalGameDifficult()
	{
		return Mathf.Max(GetRedPointValue(2), ConfigDataXiyouConstInfo.ConstValue.DefaultDifficultID);
	}

	public static void SetLocalGameDifficult(int _1)
	{
		SetRedPointValue(2, _1);
	}

	public static int GetRedpointMaxDifficult()
	{
		return GetRedPointValue(3);
	}

	public static void SetRedpointMaxDifficult(int _1)
	{
		if (GameStaticVar.gamePlayer != null)
		{
			SetRedPointValue(3, _1);
		}
	}

	private static int GetRedPointValue(int _1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return 0;
		}
		if (!GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_Xiyou, 2001, out var _2) || _2.Count < 1)
		{
			return 0;
		}
		if (_2.get_Item(0) != GameId)
		{
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_Xiyou, 2001);
			return 0;
		}
		if (_2.Count <= _1)
		{
			return 0;
		}
		return _2.get_Item(_1);
	}

	private static void SetRedPointValue(int _1, int _1 = 0)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return;
		}
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_Xiyou, 2001, out var _2);
		if (((_2 != null && _2.Count > 0) ? _2.get_Item(0) : (-1)) != GameId)
		{
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_Xiyou, 2001);
			_2?.Clear();
		}
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		for (int i = _2.Count; i <= _1; i++)
		{
			if (i == 0)
			{
				_2.Add(GameId);
			}
			else
			{
				_2.Add(0);
			}
		}
		bool flag = _2.get_Item(_1) != _1;
		_2.set_Item(_1, _1);
		if (flag)
		{
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_Xiyou, 2001);
			GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_Xiyou, 2001, _2);
		}
	}
}

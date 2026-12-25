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
			int num = gamePlayer._0024Nbe(GameId)?.HighestPassedLevel ?? 0;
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

	public static void SetLocalGameDifficult(int p1)
	{
		SetRedPointValue(2, p1);
	}

	public static int GetRedpointMaxDifficult()
	{
		return GetRedPointValue(3);
	}

	public static void SetRedpointMaxDifficult(int p1)
	{
		if (GameStaticVar.gamePlayer != null)
		{
			SetRedPointValue(3, p1);
		}
	}

	private static int GetRedPointValue(int p1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return 0;
		}
		if (!GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_Xiyou, 2001, out var p2) || p2.Count < 1)
		{
			return 0;
		}
		if (p2.get_Item(0) != GameId)
		{
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_Xiyou, 2001);
			return 0;
		}
		if (p2.Count <= p1)
		{
			return 0;
		}
		return p2.get_Item(p1);
	}

	private static void SetRedPointValue(int p1, int p2 = 0)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return;
		}
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_Xiyou, 2001, out var p3);
		if (((p3 != null && p3.Count > 0) ? p3.get_Item(0) : (-1)) != GameId)
		{
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_Xiyou, 2001);
			p3?.Clear();
		}
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		for (int i = p3.Count; i <= p1; i++)
		{
			if (i == 0)
			{
				p3.Add(GameId);
			}
			else
			{
				p3.Add(0);
			}
		}
		bool flag = p3.get_Item(p1) != p2;
		p3.set_Item(p1, p2);
		if (flag)
		{
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_Xiyou, 2001);
			GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_Xiyou, 2001, p3);
		}
	}
}

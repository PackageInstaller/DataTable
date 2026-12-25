using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Battle;

public static class BattleOperateLog
{
	private class OperateLogFightHeroInfo
	{
		public int heroid;

		public int level;

		public List<string> carryskill = new List<string>();

		public int killEnemies;

		public int deadTurn;

		public int killerId;
	}

	public const char OperateLogSeparator = '\u0001';

	public const string Null = "null";

	public const string Fight = "B4110";

	public const string OperateLogVersion = "1.1.5";

	public static string OutputFightOperateLog(BattleType p1, int p2, BattleRecord p3, BattleStatisticsInfo p4, int p5, string p6, DateTime p7)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildOperateLogParam(stringBuilder, p7.ToString("yyyy-MM-dd HH:mm:ss"));
		BuildOperateLogParam(stringBuilder, "1571725187985");
		BuildOperateLogParam(stringBuilder, GameStaticVar.playerContext.GetClientVersion());
		BuildOperateLogParam(stringBuilder, "fight");
		BuildOperateLogParam(stringBuilder, "1.1.5");
		BuildOperateLogParam(stringBuilder, "B4110");
		BuildServerId(stringBuilder);
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.GetChannelID());
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.UserId);
		BuildOperateLogParam(stringBuilder, GameStaticVar.gamePlayer._0024qkD());
		BuildPlayerLevel(stringBuilder);
		BuildOperateLogParam(stringBuilder, (int)p1);
		BuildOperateLogParam(stringBuilder, p2);
		BuildOperateLogParam(stringBuilder, (int)p3.m_controlTypes.GetValueSafely(0, BattleControlType.BattleControlType_Mone));
		BuildNull(stringBuilder);
		BuildOperateLogParam(stringBuilder, 0);
		BuildNull(stringBuilder);
		BuildOperateLogParam(stringBuilder, (p3.m_star <= 0) ? "null" : p3.m_star.ToString());
		int num = 0;
		int num2 = 0;
		if (p3 != null)
		{
			foreach (PlayerTeamBattleFormationInfo playerFormation in p3.m_playerFormationList)
			{
				if (ControllerIdHelper._0024iEb(BattleCamp.Attack).Contains(playerFormation.m_controllerId))
				{
					num++;
				}
				if (ControllerIdHelper._0024iEb(BattleCamp.Attack).Contains(playerFormation.m_controllerId))
				{
					num2++;
				}
			}
		}
		bool flag = num >= 2 || num2 >= 2;
		BuildOperateLogParam(stringBuilder, flag ? 1 : 0);
		if (flag)
		{
			List<string> list = new List<string>();
			foreach (PlayerTeamBattleFormationInfo playerFormation2 in p3.m_playerFormationList)
			{
				list.Add(playerFormation2.m_playerCtxKey);
			}
			string p8 = JsonConvert.SerializeObject(list);
			BuildOperateLogParam(stringBuilder, p8);
		}
		else
		{
			BuildNull(stringBuilder);
		}
		int num3 = 0;
		Dictionary<string, List<OperateLogFightHeroInfo>> dictionary = new Dictionary<string, List<OperateLogFightHeroInfo>>();
		foreach (PlayerTeamBattleFormationInfo playerFormation3 in p3.m_playerFormationList)
		{
			List<OperateLogFightHeroInfo> list2 = new List<OperateLogFightHeroInfo>();
			string playerCtxKey = playerFormation3.m_playerCtxKey;
			bool flag2 = playerCtxKey == GameStaticVar.gamePlayer._0024qkD();
			foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation3.m_members)
			{
				int charId = member.m_charIntanceInfo.m_charId;
				OperateLogFightHeroInfo operateLogFightHeroInfo = new OperateLogFightHeroInfo();
				CharacterBattleStatistics characterBattleStatistics = ((p4 == null) ? new CharacterBattleStatistics
				{
					CharId = charId
				} : p4._0024bfb(playerCtxKey, charId));
				operateLogFightHeroInfo.heroid = charId;
				operateLogFightHeroInfo.deadTurn = characterBattleStatistics.DeadTurn;
				operateLogFightHeroInfo.killEnemies = characterBattleStatistics.KillEnemies;
				operateLogFightHeroInfo.killerId = characterBattleStatistics.KillerId;
				if (flag2)
				{
					IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(charId);
					if (staticActor != null)
					{
						num3 += staticActor._0024AKC();
					}
				}
				foreach (int selectedSkillId in member.m_charIntanceInfo.m_selectedSkillIds)
				{
					operateLogFightHeroInfo.carryskill.Add(selectedSkillId.ToString());
				}
				foreach (int selectedPassiveSkillId in member.m_charIntanceInfo.m_selectedPassiveSkillIds)
				{
					operateLogFightHeroInfo.carryskill.Add(selectedPassiveSkillId.ToString());
				}
				operateLogFightHeroInfo.level = member.m_charIntanceInfo.m_level;
				list2.Add(operateLogFightHeroInfo);
			}
			if (GameStaticVar.gamePlayer._0024qkD() == playerFormation3.m_playerCtxKey)
			{
				dictionary.Add("own", list2);
			}
			if (p1 == BattleType.BattleType_ArenaAttack && GameStaticVar.gamePlayer._0024qkD() != playerFormation3.m_playerCtxKey)
			{
				dictionary.Add("opponent", list2);
			}
		}
		BuildOperateLogParam(stringBuilder, num3);
		BuildNull(stringBuilder);
		string p9 = JsonConvert.SerializeObject(dictionary);
		BuildOperateLogParam(stringBuilder, p9);
		BuildOperateLogParam(stringBuilder, p5);
		BuildOperateLogParam(stringBuilder, p6);
		BuildNull(stringBuilder);
		return stringBuilder.ToString();
	}

	public static string OutputReplayOperateLog(BattleReportInfoBase p1, BattleRecord p2, DateTime p3, int p4, int p5, int p6)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildOperateLogParam(stringBuilder, p3.ToString("yyyy-MM-dd HH:mm:ss"));
		BuildOperateLogParam(stringBuilder, "1571725187985");
		BuildOperateLogParam(stringBuilder, GameStaticVar.playerContext.GetClientVersion());
		BuildOperateLogParam(stringBuilder, "battlereport");
		BuildOperateLogParam(stringBuilder, "1.1.5");
		BuildOperateLogParam(stringBuilder, "D0022");
		BuildServerId(stringBuilder);
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.GetChannelID());
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.UserId);
		BuildOperateLogParam(stringBuilder, GameStaticVar.gamePlayer._0024qkD());
		BuildPlayerLevel(stringBuilder);
		BuildOperateLogParam(stringBuilder, GameStaticVar.gamePlayer._0024iKD());
		BuildOperateLogParam(stringBuilder, p4);
		BuildOperateLogParam(stringBuilder, p1.InstanceId);
		BuildOperateLogParam(stringBuilder, p5);
		BuildOperateLogParam(stringBuilder, p6);
		BuildOperateLogParam(stringBuilder, p6 - p5 + 1);
		BuildOperateLogParam(stringBuilder, BattleStaticVar.mainBattle._0024QWA());
		BuildNull(stringBuilder);
		return stringBuilder.ToString();
	}

	public static void BuildPlayerLevel(StringBuilder p1)
	{
		BuildOperateLogParam(p1, ((GameStaticVar.gamePlayer == null) ? 1 : GameStaticVar.gamePlayer._0024wjD()).ToString());
	}

	public static void BuildNull(StringBuilder p1)
	{
		BuildOperateLogParam(p1, "null");
	}

	public static void BuildServerId(StringBuilder p1)
	{
		BuildOperateLogParam(p1, GameStaticVar.playerContext.ChannelId);
	}

	public static void BuildOperateLogParam(StringBuilder p1, string p2)
	{
		p1.Append('\u0001');
		string value = p2 ?? "null";
		p1.Append(value);
	}

	public static void BuildOperateLogParam(StringBuilder p1, int p2)
	{
		p1.Append('\u0001');
		p1.Append(p2.ToString());
	}

	public static void BuildOperateLogParam(StringBuilder p1, long p2)
	{
		p1.Append('\u0001');
		p1.Append(p2.ToString());
	}

	public static void BuildOperateLogParam(StringBuilder p1, ulong p2)
	{
		p1.Append('\u0001');
		p1.Append(p2.ToString());
	}
}

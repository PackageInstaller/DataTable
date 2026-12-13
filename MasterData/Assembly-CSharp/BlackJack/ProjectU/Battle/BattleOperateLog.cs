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

	public static string OutputFightOperateLog(BattleType _1, int _1, BattleRecord _1, BattleStatisticsInfo _1, int _1, string _1, DateTime _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildOperateLogParam(stringBuilder, _1.ToString("yyyy-MM-dd HH:mm:ss"));
		BuildOperateLogParam(stringBuilder, "1571725187985");
		BuildOperateLogParam(stringBuilder, GameStaticVar.playerContext.GetClientVersion());
		BuildOperateLogParam(stringBuilder, "fight");
		BuildOperateLogParam(stringBuilder, "1.1.5");
		BuildOperateLogParam(stringBuilder, "B4110");
		BuildServerId(stringBuilder);
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.GetChannelID());
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.UserId);
		BuildOperateLogParam(stringBuilder, GameStaticVar.gamePlayer._0024ojD());
		BuildPlayerLevel(stringBuilder);
		BuildOperateLogParam(stringBuilder, (int)_1);
		BuildOperateLogParam(stringBuilder, _1);
		BuildOperateLogParam(stringBuilder, (int)_1.m_controlTypes.GetValueSafely(0, BattleControlType.BattleControlType_Mone));
		BuildNull(stringBuilder);
		BuildOperateLogParam(stringBuilder, 0);
		BuildNull(stringBuilder);
		BuildOperateLogParam(stringBuilder, (_1.m_star <= 0) ? "null" : _1.m_star.ToString());
		int num = 0;
		int num2 = 0;
		if (_1 != null)
		{
			foreach (PlayerTeamBattleFormationInfo playerFormation in _1.m_playerFormationList)
			{
				if (ControllerIdHelper._0024Ceb(BattleCamp.Attack).Contains(playerFormation.m_controllerId))
				{
					num++;
				}
				if (ControllerIdHelper._0024Ceb(BattleCamp.Attack).Contains(playerFormation.m_controllerId))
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
			foreach (PlayerTeamBattleFormationInfo playerFormation2 in _1.m_playerFormationList)
			{
				list.Add(playerFormation2.m_playerCtxKey);
			}
			string text = JsonConvert.SerializeObject(list);
			BuildOperateLogParam(stringBuilder, text);
		}
		else
		{
			BuildNull(stringBuilder);
		}
		int num3 = 0;
		Dictionary<string, List<OperateLogFightHeroInfo>> dictionary = new Dictionary<string, List<OperateLogFightHeroInfo>>();
		foreach (PlayerTeamBattleFormationInfo playerFormation3 in _1.m_playerFormationList)
		{
			List<OperateLogFightHeroInfo> list2 = new List<OperateLogFightHeroInfo>();
			string playerCtxKey = playerFormation3.m_playerCtxKey;
			bool flag2 = playerCtxKey == GameStaticVar.gamePlayer._0024ojD();
			foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation3.m_members)
			{
				int charId = member.m_charIntanceInfo.m_charId;
				OperateLogFightHeroInfo operateLogFightHeroInfo = new OperateLogFightHeroInfo();
				CharacterBattleStatistics characterBattleStatistics = ((_1 == null) ? new CharacterBattleStatistics
				{
					CharId = charId
				} : _1._0024veb(playerCtxKey, charId));
				operateLogFightHeroInfo.heroid = charId;
				operateLogFightHeroInfo.deadTurn = characterBattleStatistics.DeadTurn;
				operateLogFightHeroInfo.killEnemies = characterBattleStatistics.KillEnemies;
				operateLogFightHeroInfo.killerId = characterBattleStatistics.KillerId;
				if (flag2)
				{
					IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(charId);
					if (staticActor != null)
					{
						num3 += staticActor._0024dJC();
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
			if (GameStaticVar.gamePlayer._0024ojD() == playerFormation3.m_playerCtxKey)
			{
				dictionary.Add("own", list2);
			}
			if (_1 == BattleType.BattleType_ArenaAttack && GameStaticVar.gamePlayer._0024ojD() != playerFormation3.m_playerCtxKey)
			{
				dictionary.Add("opponent", list2);
			}
		}
		BuildOperateLogParam(stringBuilder, num3);
		BuildNull(stringBuilder);
		string text2 = JsonConvert.SerializeObject(dictionary);
		BuildOperateLogParam(stringBuilder, text2);
		BuildOperateLogParam(stringBuilder, _1);
		BuildOperateLogParam(stringBuilder, _1);
		BuildNull(stringBuilder);
		return stringBuilder.ToString();
	}

	public static string OutputReplayOperateLog(BattleReportInfoBase _1, BattleRecord _1, DateTime _1, int _1, int _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildOperateLogParam(stringBuilder, _1.ToString("yyyy-MM-dd HH:mm:ss"));
		BuildOperateLogParam(stringBuilder, "1571725187985");
		BuildOperateLogParam(stringBuilder, GameStaticVar.playerContext.GetClientVersion());
		BuildOperateLogParam(stringBuilder, "battlereport");
		BuildOperateLogParam(stringBuilder, "1.1.5");
		BuildOperateLogParam(stringBuilder, "D0022");
		BuildServerId(stringBuilder);
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.GetChannelID());
		BuildOperateLogParam(stringBuilder, Singleton<SDKProxy>.Instance.UserId);
		BuildOperateLogParam(stringBuilder, GameStaticVar.gamePlayer._0024ojD());
		BuildPlayerLevel(stringBuilder);
		BuildOperateLogParam(stringBuilder, GameStaticVar.gamePlayer._0024gJD());
		BuildOperateLogParam(stringBuilder, _1);
		BuildOperateLogParam(stringBuilder, _1.InstanceId);
		BuildOperateLogParam(stringBuilder, _1);
		BuildOperateLogParam(stringBuilder, _1);
		BuildOperateLogParam(stringBuilder, _1 - _1 + 1);
		BuildOperateLogParam(stringBuilder, BattleStaticVar.mainBattle._0024WwA());
		BuildNull(stringBuilder);
		return stringBuilder.ToString();
	}

	public static void BuildPlayerLevel(StringBuilder _1)
	{
		BuildOperateLogParam(_1, ((GameStaticVar.gamePlayer == null) ? 1 : GameStaticVar.gamePlayer._0024uiD()).ToString());
	}

	public static void BuildNull(StringBuilder _1)
	{
		BuildOperateLogParam(_1, "null");
	}

	public static void BuildServerId(StringBuilder _1)
	{
		BuildOperateLogParam(_1, GameStaticVar.playerContext.ChannelId);
	}

	public static void BuildOperateLogParam(StringBuilder _1, string _1)
	{
		_1.Append('\u0001');
		string value = _1 ?? "null";
		_1.Append(value);
	}

	public static void BuildOperateLogParam(StringBuilder _1, int _1)
	{
		_1.Append('\u0001');
		_1.Append(_1.ToString());
	}

	public static void BuildOperateLogParam(StringBuilder _1, long _1)
	{
		_1.Append('\u0001');
		_1.Append(_1.ToString());
	}

	public static void BuildOperateLogParam(StringBuilder _1, ulong _1)
	{
		_1.Append('\u0001');
		_1.Append(_1.ToString());
	}
}

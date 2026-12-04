using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class GamePlayerCondFetcher : Singleton<GamePlayerCondFetcher>, IConditionPlayerPropFetcher
{
	private GamePlayerCondFetcher()
	{
	}

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionCurPlayerPropType type, IReadOnlyList<int> curValueParams)
	{
		switch (type)
		{
		case ConditionCurPlayerPropType.Level:
			return GameDataCenter.PlayerData.level;
		case ConditionCurPlayerPropType.Energy:
			return Singleton<ItemModule>.Instance.GetNum(4);
		case ConditionCurPlayerPropType.RegistrationTime:
			return (int)GameDataCenter.PlayerData.createTime;
		case ConditionCurPlayerPropType.FunctionOpen:
			if (!GameDataCenter.PlayerData.functionTypes.Contains(curValueParams.FirstOrDefault()))
			{
				return 0;
			}
			return 1;
		case ConditionCurPlayerPropType.ItemCountByCid:
			return Singleton<ItemModule>.Instance.GetNum(curValueParams.get_Item(0));
		case ConditionCurPlayerPropType.ItemCountByType:
		{
			int type2 = curValueParams.get_Item(0);
			int subType = curValueParams.get_Item(1);
			int quality = curValueParams.get_Item(2);
			int star = curValueParams.get_Item(3);
			return Singleton<ItemModule>.Instance.CountItemByType(type2, subType, quality, star);
		}
		case ConditionCurPlayerPropType.QuestHasCommitted:
		{
			int cid5 = curValueParams.FirstOrDefault();
			if (Singleton<QuestModule>.Instance.GetQuestStatus(cid5) != QuestStatusAll.Committed)
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.QuestHasAccepted:
		{
			int cid4 = curValueParams.FirstOrDefault();
			if (Singleton<QuestModule>.Instance.GetQuestStatus(cid4) != QuestStatusAll.Accepted)
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.QuestHasFinished:
		{
			int cid2 = curValueParams.FirstOrDefault();
			if (Singleton<QuestModule>.Instance.GetQuestStatus(cid2) != QuestStatusAll.Finished)
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.QuestStatus:
		{
			int cid3 = curValueParams.FirstOrDefault();
			return (int)Singleton<QuestModule>.Instance.GetQuestStatus(cid3);
		}
		case ConditionCurPlayerPropType.HeroCountByCid:
		{
			int cid = curValueParams.get_Item(0);
			HeroData hero = Singleton<HeroModule>.Instance.GetHero(cid);
			if (hero == null)
			{
				return 0;
			}
			if (curValueParams.Count <= 1)
			{
				return 1;
			}
			int num = curValueParams.get_Item(1);
			int num2 = curValueParams.get_Item(2);
			int num3 = curValueParams.get_Item(3);
			int num4 = curValueParams.get_Item(4);
			if ((num != -1 && hero.awakenLevel < num) || (num2 != -1 && hero.level < num2) || (num3 != -1 && hero.star < num3) || (num4 != -1 && hero.fateTrajectoryStage < num4))
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.HeroCountByType:
		{
			int num6 = curValueParams.get_Item(0);
			int num7 = curValueParams.get_Item(1);
			int num8 = curValueParams.get_Item(2);
			int num9 = curValueParams.get_Item(3);
			int num10 = 0;
			List<HeroData> list = ListPool<HeroData>.Get();
			Singleton<HeroModule>.Instance.GetHeros(HeroClassType.None, list);
			foreach (HeroData item in list)
			{
				if ((num6 == -1 || item.awakenLevel >= num6) && (num7 == -1 || item.level >= num7) && (num8 == -1 || item.star >= num8) && (num9 == -1 || item.fateTrajectoryStage >= num9))
				{
					num10++;
				}
			}
			ListPool<HeroData>.Put(list);
			return num10;
		}
		case ConditionCurPlayerPropType.PLAYER_PARAMS:
		{
			int num5 = 0;
			for (int i = 0; i < curValueParams.Count; i++)
			{
				if (GameDataCenter.PlayerData.playerParams.TryGetValue(curValueParams.get_Item(i), out var value2))
				{
					num5 += value2;
				}
			}
			return num5;
		}
		case ConditionCurPlayerPropType.MALL_BUY_COUNT:
		{
			int key2 = curValueParams.get_Item(0);
			GameDataCenter.PlayerData.Mall.mallBuyCountRecords.TryGetValue(key2, out var value);
			return value;
		}
		case ConditionCurPlayerPropType.SUM_PAY:
			return GameDataCenter.PlayerData.sumPay;
		case ConditionCurPlayerPropType.SOUL_FAVOR_LEVEL:
		{
			GameDataCenter.PlayerData.soul.TryGetSoul(curValueParams.get_Item(0), out var soulData);
			return soulData?.favorLv ?? 0;
		}
		case ConditionCurPlayerPropType.GUIDE_STATUS:
		{
			int key = curValueParams.get_Item(0);
			if (GameDataCenter.PlayerData.guide.finishGuide.ContainsKey(key))
			{
				return 1;
			}
			if (GameDataCenter.PlayerData.guide.currentGuide.ContainsKey(key))
			{
				return 2;
			}
			return 0;
		}
		case ConditionCurPlayerPropType.HSA_SKIN:
			if (!GameDataCenter.PlayerData.skin.skins.ContainsKey(curValueParams.get_Item(0)))
			{
				return 0;
			}
			return 1;
		default:
			LogicLog.LogFatal($"不支持的条件类型：2 - {type}");
			return 0;
		}
	}
}

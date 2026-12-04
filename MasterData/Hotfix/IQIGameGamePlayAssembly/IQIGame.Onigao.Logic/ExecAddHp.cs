using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class ExecAddHp : BaseServiceExecution
{
	public enum TargetType
	{
		TeamLeader = 1,
		AllTeam,
		Max
	}

	public enum AddHpType
	{
		FixValue = 1,
		Percent,
		Max
	}

	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (player == null)
		{
			LogicLog.LogError("修改HP目前必须由玩家触发，而不能由关卡或实体自动触发。");
		}
		else
		{
			if (player.isTeamWipe)
			{
				return;
			}
			ExecParamAddHp execParamAddHp = _config as ExecParamAddHp;
			if (!isValidTargetType(execParamAddHp.targetType) || !isValidAddType(execParamAddHp.addType))
			{
				LogicLog.LogError("参数非法，目标类型错误或添加类型错误。");
				return;
			}
			List<LevelHero> list = ListPool<LevelHero>.Get();
			if (execParamAddHp.targetType == 1)
			{
				list.Add(player.leaderHero);
			}
			else
			{
				foreach (LevelHero formationHero in player.formationHeroes)
				{
					list.Add(formationHero);
				}
			}
			bool flag = false;
			bool flag2 = execParamAddHp.addType == 2;
			int minHp = ((!flag2 || execParamAddHp.addValue > -100) ? 1 : 0);
			foreach (LevelHero item in list)
			{
				if (item.AddHp(execParamAddHp.addValue, flag2, minHp))
				{
					flag = true;
				}
			}
			if (flag)
			{
				region.NotifyHeroesAttr(player, list, execParamAddHp.isPlayHit ? AttrChangeReason.UnderAttack : AttrChangeReason.Default);
				player.CheckTeamHP();
			}
			ListPool<LevelHero>.Put(list);
		}
	}

	private bool isValidTargetType(int value)
	{
		if (value <= 0)
		{
			return false;
		}
		if (value >= 3)
		{
			return false;
		}
		return true;
	}

	private bool isValidAddType(int value)
	{
		if (value <= 0)
		{
			return false;
		}
		if (value >= 3)
		{
			return false;
		}
		return true;
	}
}

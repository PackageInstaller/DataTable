using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class DungeonContext_dungeonStarModule : IDisposable
{
	private List<DungeonContext_dungeonStar> _listDungeonStar = new List<DungeonContext_dungeonStar>();

	public static readonly int MAX_LEVEL_CHALLENGE = 3;

	public DungeonContext_dungeonStarModule(DungeonContext in_lc, GameData_Dungeon in_leveData)
	{
		if (in_leveData == null || in_lc == null)
		{
			return;
		}
		if (in_lc.DungeonType == EnumDungeonType.Daily)
		{
			GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(in_leveData.ID);
			if (data == null || string.IsNullOrEmpty(data.starCondition))
			{
				return;
			}
			if (GLMisc.IsDailyBossDifficulty(data.type))
			{
				List<int> list = data.starCondition.ParseIntFromStr_noCache();
				for (int i = 0; i < list.Count; i++)
				{
					int num = list.get_Item(i);
					GameData_DungeonStar data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(num);
					if (data2 != null)
					{
						createDungeonStar(in_lc, num, data2.type, data2.parameter, data2.time);
					}
				}
				return;
			}
			string[] array = data.starCondition.Split('|');
			for (int j = 0; j < Mathf.Min(MAX_LEVEL_CHALLENGE, array.Length); j++)
			{
				int result = 0;
				int.TryParse(array[j], out result);
				if (!Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(in_leveData.ID).Contains(result))
				{
					GameData_DungeonStar data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(result);
					if (data3 != null)
					{
						createDungeonStar(in_lc, result, data3.type, data3.parameter, data3.time);
					}
				}
			}
		}
		else
		{
			if (in_lc.DungeonType != EnumDungeonType.Abyss)
			{
				return;
			}
			string[] array2 = DataMisc.GetAbyssStage(in_leveData.ID).StarCondition.Split('|');
			for (int k = 0; k < Mathf.Min(MAX_LEVEL_CHALLENGE, array2.Length); k++)
			{
				int.TryParse(array2[k], out var result2);
				if (!Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(in_leveData.ID).Contains(result2))
				{
					GameData_DungeonStar data4 = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(result2);
					if (data4 != null)
					{
						createDungeonStar(in_lc, result2, data4.type, data4.parameter, data4.time);
					}
				}
			}
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < _listDungeonStar.Count; i++)
		{
			_listDungeonStar.get_Item(i).Dispose();
		}
	}

	public void UpdateMe()
	{
		for (int i = 0; i < _listDungeonStar.Count; i++)
		{
			_listDungeonStar.get_Item(i).UpdateMe();
		}
	}

	public List<VecInt2> GetDungeonChallengeNeedReport()
	{
		List<VecInt2> list = new List<VecInt2>();
		for (int i = 0; i < _listDungeonStar.Count; i++)
		{
			list.Add(new VecInt2(_listDungeonStar.get_Item(i).Id, _listDungeonStar.get_Item(i).GetResult()));
		}
		return list;
	}

	private void createDungeonStar(DungeonContext in_lc, int in_id, int in_type, int in_param1, int in_param2)
	{
		DungeonContext_dungeonStar dungeonContext_dungeonStar = null;
		switch (in_type)
		{
		case 1:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerParry();
			break;
		case 2:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerTeamDead();
			break;
		case 3:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerBeHit();
			break;
		case 4:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerCombo();
			break;
		case 5:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__dungeonClearTime();
			break;
		case 6:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__dungeonRank();
			break;
		case 7:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerDamageInSec();
			break;
		case 8:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerBePunchBack();
			break;
		case 9:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__teamHasBuddy();
			break;
		case 10:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerUseOugiSkill();
			break;
		case 12:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerBeHitByTrap();
			break;
		case 13:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__playerHitWithFly();
			break;
		case 14:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__killEnemyInSec();
			break;
		case 15:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__teamHasCharacter();
			break;
		case 16:
			dungeonContext_dungeonStar = new DungeonContext_dungeonStar__abyssScore();
			break;
		}
		if (dungeonContext_dungeonStar != null)
		{
			dungeonContext_dungeonStar.LC = in_lc;
			dungeonContext_dungeonStar.Init(in_id, in_type, in_param1, in_param2);
			_listDungeonStar.Add(dungeonContext_dungeonStar);
		}
	}
}

using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.WorldModule;

public class DungeonResult
{
	public int[] newStarList;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_Item[] firstRewards;

	public ProtoData_Item[] items;

	public ProtoData_Item[] extra;

	public ProtoData_Item[] effect;

	public ProtoData_Item[] star;

	public ProtoData_DungeonActivityReward activityReward;

	public ProtoData_LikeResult[] likeInfo;

	public ProtoData_LikeResult[] likeInfoOri;

	public int scoreHistoryMax;

	public void RefreshData(ProtoData_Rogue_challengeStart__base protoData)
	{
		if (protoData != null)
		{
			newStarList = null;
			useItemList = null;
			items = protoData.extra_output;
			extra = null;
			effect = null;
			star = null;
			likeInfo = null;
			likeInfoOri = null;
		}
	}

	public void RefreshData(ProtoData_Tower__dungeonSettle protoData)
	{
		if (protoData != null)
		{
			newStarList = null;
			useItemList = null;
			firstRewards = protoData.reward;
			items = null;
			extra = null;
			effect = null;
			star = null;
			likeInfo = null;
			likeInfoOri = null;
		}
	}

	public void RefreshData(ProtoData_DungeonDramaResult protoData)
	{
		if (protoData != null)
		{
			newStarList = protoData.newStarList;
			useItemList = protoData.firstUseItems;
			firstRewards = protoData.firstRewards;
			items = null;
			extra = null;
			effect = null;
			star = null;
			likeInfo = protoData.likeInfo;
			likeInfoOri = GetOriLikeInfo();
		}
	}

	public void RefreshData(ProtoData_DungeonGeneralResult protoData)
	{
		if (protoData != null)
		{
			newStarList = protoData.newStarList;
			useItemList = protoData.useItemList;
			firstRewards = protoData.reward.first;
			items = protoData.reward.items;
			extra = protoData.reward.extra;
			effect = protoData.reward.effect;
			star = protoData.reward.star;
			likeInfo = protoData.likeInfo;
			likeInfoOri = GetOriLikeInfo();
			activityReward = protoData.reward.activity;
		}
	}

	public void RefreshData(ProtoData_BountyEvent_DungeonResult protoData)
	{
		if (protoData != null)
		{
			List<ProtoData_Item> list = new List<ProtoData_Item>();
			if (protoData.gradeAddItemList != null)
			{
				list.AddRange(protoData.gradeAddItemList);
			}
			if (protoData.starAddItemlist != null)
			{
				list.AddRange(protoData.starAddItemlist);
			}
			newStarList = null;
			useItemList = protoData.useItemList;
			firstRewards = null;
			items = list.ToArray();
			extra = null;
			effect = null;
			star = null;
			likeInfo = null;
			likeInfoOri = null;
		}
	}

	public void RefreshData(ProtoData_CharacterActivity_Boss_Result protoData)
	{
		if (protoData != null)
		{
			new List<ProtoData_Item>();
			if (protoData.reward != null)
			{
				firstRewards = protoData.reward.first;
				items = protoData.reward.items;
			}
			newStarList = null;
			useItemList = null;
			extra = null;
			effect = null;
			star = null;
			likeInfo = null;
			likeInfoOri = null;
			scoreHistoryMax = protoData.maxScore;
		}
	}

	private ProtoData_LikeResult[] GetOriLikeInfo()
	{
		GameData_Dungeon gameData_Dungeon = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext()?.DungeonGameData;
		Buddy[] standings = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(gameData_Dungeon.ID).Standings;
		ProtoData_LikeResult[] array = new ProtoData_LikeResult[standings.Length];
		for (int i = 0; i < standings.Length; i++)
		{
			if (standings[i] == null)
			{
				continue;
			}
			ProtoData_LikeResult protoData_LikeResult = new ProtoData_LikeResult();
			protoData_LikeResult.id = standings[i].ID;
			Archive archive = standings[i].Archive;
			protoData_LikeResult.newLevel = archive.Like;
			protoData_LikeResult.curExp = archive.LikeExp;
			protoData_LikeResult.addExp = 0;
			if (likeInfo != null)
			{
				for (int j = 0; j < likeInfo.Length; j++)
				{
					if (protoData_LikeResult.id == likeInfo[j].id)
					{
						protoData_LikeResult.addExp = likeInfo[j].addExp;
						break;
					}
				}
			}
			array[i] = protoData_LikeResult;
		}
		return array;
	}
}

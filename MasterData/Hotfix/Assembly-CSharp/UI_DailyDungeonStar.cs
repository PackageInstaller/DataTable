using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_DailyDungeonStar : UIBase
{
	private static readonly int MAX_GOALS_NUM = 3;

	[Header("关卡目标")]
	public GameObject[] arrObj_dungeonGoal = new GameObject[MAX_GOALS_NUM];

	public GameObject[] arrObj_reach = new GameObject[MAX_GOALS_NUM];

	public GameObject[] arrObj_unreach = new GameObject[MAX_GOALS_NUM];

	public UILabel[] arrLabel_goalContent = new UILabel[MAX_GOALS_NUM];

	public UIComponent_RewardItem[] arrCom_reward = new UIComponent_RewardItem[MAX_GOALS_NUM];

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_StarTip>(CallBack_RefreshData);
		SSReport.ssReportDungeon.viewDungeonStar = true;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_StarTip>(CallBack_RefreshData);
	}

	private void CallBack_RefreshData(GameData_Dungeon dungeonData, GameData_DungeonGeneral generalData)
	{
		string[] array = generalData.starCondition.Split('|');
		List<int> dungeonChallengeStar = Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(generalData.ID);
		for (int i = 0; i < arrObj_dungeonGoal.Length; i++)
		{
			if (i >= array.Length || !(array[i] != string.Empty))
			{
				continue;
			}
			GameData_DungeonStar data = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(Convert.ToInt32(array[i]));
			if (data == null)
			{
				continue;
			}
			arrLabel_goalContent[i].text = GLMisc.GetLevelStarDesc(data);
			string[] array2 = data.rewardItem.Split(';');
			if (array2.Length < 2)
			{
				continue;
			}
			GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(Convert.ToInt32(array2[0]));
			if (itemData != null)
			{
				int.TryParse(array2[1], out var result);
				arrCom_reward[i].RefreshData(itemData, result, () =>
				{
					CommonUI.ShowCommonItemTips(itemData);
				});
			}
		}
		for (int num = 0; num < MAX_GOALS_NUM; num++)
		{
			GLMisc.SetActive(arrObj_unreach[num], dungeonChallengeStar.Count < num + 1);
			GLMisc.SetActive(arrObj_reach[num], dungeonChallengeStar.Count >= num + 1);
		}
	}
}

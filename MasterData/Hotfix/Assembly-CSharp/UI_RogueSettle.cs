using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RogueSettle : UIBase
{
	[Header("标题")]
	public UILabel label_title;

	[Header("区域")]
	public UILabel label_areaName;

	[Header("模组")]
	public UILabel[] label_pluginTypeList = new UILabel[4];

	[Header("天赋")]
	public UILabel label_talent;

	public Transform trans_talentMax;

	[Header("扩展包")]
	public UIGrid grid_supply;

	public Transform trans_supplyItem;

	[Header("首通奖励")]
	public UIGrid grid_firstReward;

	[Header("积分")]
	public UILabel label_score;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueSettle_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueSettle_RefreshPanel>(CallBack_RefreshPanel);
	}

	public void CallBack_RefreshPanel(ProtoData_Rogue_challengeReward rewardData)
	{
		if (rewardData.isSuccess)
		{
			GLMisc.SetText(label_title, GLMisc.StringText("UI_RogueSettleText1"));
		}
		else
		{
			GLMisc.SetText(label_title, GLMisc.StringText("UI_RogueSettleText2"));
		}
		GLMisc.SetText(label_score, rewardData.score.ToString());
		GameData_Rogue rogueData = DataMisc.GetRogueData(rewardData.area, rewardData.difficulty);
		string text = string.Concat(str2: GLMisc.StringText("UI_RogueSettleText9", ((rewardData.difficulty == 0) ? 1 : rewardData.difficulty).ToString()), str0: rogueData.Name, str1: " ");
		GLMisc.SetText(label_areaName, text);
		GLMisc.SetText(label_talent, "x" + rewardData.talent);
		GLMisc.SetActive(trans_talentMax, IsTalentPointGetMax(rewardData.talent));
		List<int> getPluginCountList = GetGetPluginCountList(rewardData.plugin);
		for (int i = 0; i < label_pluginTypeList.Length; i++)
		{
			if (i < getPluginCountList.Count)
			{
				GLMisc.SetText(label_pluginTypeList[i], "X" + getPluginCountList.get_Item(i));
			}
		}
		GLMisc.HideAllChild(grid_supply.transform);
		for (int j = 0; j < rewardData.supply.Length; j++)
		{
			GameData_RogueSupply data = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(rewardData.supply[j]);
			if (data != null)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(grid_supply.transform, j.ToString(), trans_supplyItem);
				if (childWithClone != null)
				{
					GLMisc.SetUITexture(childWithClone.GetComponent<UITexture>(), GLMisc.LoadUITexture(data.Icon, "Rogue/supply"));
				}
			}
		}
		grid_supply.Reposition();
		GLMisc.HideAllChild(grid_firstReward.transform);
		GLMisc.ReleaseChildItems(grid_firstReward.transform);
		for (int k = 0; k < rewardData.firstReward.Length; k++)
		{
			UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, grid_firstReward.transform);
			if (uIComponent == null)
			{
				return;
			}
			CompItemData compItemData = new CompItemData(rewardData.firstReward[k]);
			uIComponent.RefreshData(compItemData, (GameObject a) =>
			{
				CommonUI.ShowCommonItemTips(compItemData.Proto, null, TipsType.RewardGet);
			});
		}
		grid_firstReward.Reposition();
	}

	public override void CB_BottomBack()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { "" });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Rogue });
	}

	public void CB_CheckStatistics()
	{
		List<DCombater> list = new List<DCombater>();
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam != null && manualCombatTeam.Members != null)
		{
			for (int i = 0; i < manualCombatTeam.Members.Count; i++)
			{
				list.Add(manualCombatTeam.Members.get_Item(i).combater);
			}
		}
		CommonUI.ShowStatistics(list);
	}

	private List<int> GetGetPluginCountList(int[] plugin)
	{
		List<int> list = new List<int> { 0, 0, 0, 0 };
		for (int i = 0; i < plugin.Length; i++)
		{
			GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(plugin[i]);
			if (data != null && data.Type - 1 >= 0 && data.Type - 1 < list.Count)
			{
				list.get_Item(data.Type - 1)++;
			}
		}
		return list;
	}

	private bool IsTalentPointGetMax(int newPoint)
	{
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		if (rogueBase != null && rogueBase.info != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_RogueTalent> dataList);
			int num = 0;
			for (int i = 0; i < dataList.Count; i++)
			{
				num += dataList.get_Item(i).cost;
			}
			return rogueBase.info.talentPoint + newPoint >= num;
		}
		return false;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}

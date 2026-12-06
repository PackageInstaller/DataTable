using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RogueReborn : UIBase
{
	public UILabel label_money;

	public UILabel label_costMoney;

	public UIGrid teammateGrid;

	public UIRebornItem[] teammates;

	public GameObject node_cost;

	private List<int> characterIds;

	private Dictionary<int, bool> aliveStates;

	private int _selectedCharacterId;

	private float _discount = 1f;

	public override void Init()
	{
		base.Init();
		InitData();
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_RogueRebron", PrefabName);
	}

	private void InitData()
	{
		_discount = Singleton<RogueManager>.Get().GetRoguePriceDiscount();
		characterIds = new List<int>();
		aliveStates = new Dictionary<int, bool>();
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase != null)
		{
			for (int i = 0; i < challengeBase.hpList.Length; i++)
			{
				if (challengeBase.hpList[i] == 0)
				{
					characterIds.Add(challengeBase.team[i]);
					aliveStates.Add(challengeBase.team[i], value: false);
				}
			}
		}
		int count = characterIds.Count;
		for (int j = 0; j < teammates.Length; j++)
		{
			if (j >= count)
			{
				GLMisc.SetActive(teammates[j], in_enable: false);
				continue;
			}
			GLMisc.SetActive(teammates[j], in_enable: true);
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(characterIds.get_Item(j));
			teammates[j].InitData(characterIds.get_Item(j), buddy.Level, aliveStates.get_Item(characterIds.get_Item(j)));
		}
		teammateGrid.Reposition();
		RefreshCost(allAlive: false);
	}

	public void ChangeSelect(int characterId)
	{
		for (int i = 0; i < teammates.Length; i++)
		{
			if (GLMisc.GetActive(teammates[i]))
			{
				_selectedCharacterId = characterId;
				teammates[i].RefreshSelect(teammates[i].CharacterId == characterId);
			}
		}
	}

	private bool RefreshAliveState(int choice)
	{
		bool flag = true;
		for (int i = 0; i < teammates.Length; i++)
		{
			if (choice == i)
			{
				teammates[i].PlayRebornAnim();
			}
			if (GLMisc.GetActive(teammates[i]))
			{
				bool flag2 = aliveStates.get_Item(characterIds.get_Item(i));
				flag &= flag2;
				teammates[i].RefreshAlive(aliveStates.get_Item(characterIds.get_Item(i)));
			}
		}
		return flag;
	}

	private void RefreshCost(bool allAlive)
	{
		GLMisc.SetActive(node_cost, !allAlive);
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		GLMisc.SetText(label_money, challengeBase.bag.money.ToString());
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_REVIVE_NEED);
		num = Convert.ToInt32((float)num * _discount);
		Color color = ((challengeBase.bag.money < num) ? Color.red : Color.white);
		GLMisc.SetText(label_costMoney, num.ToString(), color);
	}

	public void CB_ClickRebron()
	{
		if (_selectedCharacterId == 0)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_RogueReborn_TipNotSelect"));
			return;
		}
		if (aliveStates.get_Item(_selectedCharacterId))
		{
			CommonUI.ShowFloatText(Localization.Get("UI_RogueReborn_TipIsAlive"));
			return;
		}
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		int money = challengeBase.bag.money;
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_REVIVE_NEED);
		num = Convert.ToInt32((float)num * _discount);
		if (money < num)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_RogueReborn_TipNotEnough"));
			return;
		}
		int choice;
		for (choice = 0; choice < challengeBase.team.Length && challengeBase.team[choice] != _selectedCharacterId; choice++)
		{
		}
		Singleton<RogueManager>.Get().Proto_Rogue_rebron(choice, (ProtoData_Rogue_challengeStart__base _challengeBase) =>
		{
			aliveStates.set_Item(_selectedCharacterId, true);
			bool allAlive = RefreshAliveState(choice);
			RefreshCost(allAlive);
			CommonUI.ShowFloatText(Localization.Get("UI_RogueReborn_TipAliveSucceed"));
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueChooseRoom_RefreshTeamInfo>()?.Invoke(_challengeBase);
		});
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}

using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_Rogue : UIBase
{
	public static readonly int RANK_COUNT = 4;

	[Header("5号位道具")]
	public UILabel[] arrLabel_rankName = new UILabel[RANK_COUNT];

	[Header("5号位道具")]
	public UI2DSprite[] arrSprite_reward0 = new UI2DSprite[RANK_COUNT];

	[Header("6号位道具")]
	public UI2DSprite[] arrSprite_reward1 = new UI2DSprite[RANK_COUNT];

	[Header("锁定状态")]
	public GameObject[] arrObj_lockState = new GameObject[RANK_COUNT];

	public UILabel[] arrLabel_lockCond = new UILabel[RANK_COUNT];

	[Header("多倍掉落")]
	public GameObject[] uiObj_dungeonDrops = new GameObject[RANK_COUNT];

	public UILabel[] uiLabel_dungeonDrops = new UILabel[RANK_COUNT];

	public GameObject uiObj_extraDrop;

	[Header("剩余时间")]
	public UILabel uiLabel_restTime;

	public Transform trans_bonusRewardRed;

	public Transform trans_talentActiveRed;

	private Ctrl_Rogue _ctrl_rogue;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshRankName>(CallBack_SetRankName);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshReward>(CallBack_SetRankReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshLockState>(CallBack_SetRankState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshDungeonExtraDrop>(CallBack_RefreshExtraDrop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshRestTime>(CallBack_RefreshRestTime);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Rogue_BonusRewardRed>(CallBack_RefreshBonusRewardRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Rogue_TalentActiveRed>(CallBack_RefreshTalentActiveRed);
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_rogue.RP_RequestData_RogueMain();
		_ctrl_rogue.RP_CheckRougeReset();
		CallBack_RefreshBonusRewardRed();
		CallBack_RefreshTalentActiveRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshRankName>(CallBack_SetRankName);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshReward>(CallBack_SetRankReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshLockState>(CallBack_SetRankState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshDungeonExtraDrop>(CallBack_RefreshExtraDrop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshRestTime>(CallBack_RefreshRestTime);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Rogue_BonusRewardRed>(CallBack_RefreshBonusRewardRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Rogue_TalentActiveRed>(CallBack_RefreshTalentActiveRed);
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		_ctrl_rogue.RP_CheckRougeReset();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Rogue_Title", PrefabName);
	}

	public void CB_EnterRogueArea1()
	{
		_ctrl_rogue.RP_EnterRogueArea(1);
	}

	public void CB_EnterRogueArea2()
	{
		_ctrl_rogue.RP_EnterRogueArea(2);
	}

	public void CB_EnterRogueArea3()
	{
		_ctrl_rogue.RP_EnterRogueArea(3);
	}

	public void CB_EnterRogueArea4()
	{
		_ctrl_rogue.RP_EnterRogueArea(4);
	}

	public void CB_CheckReward1_0()
	{
		_ctrl_rogue.RP_CheckReward(1, 0);
	}

	public void CB_CheckReward1_1()
	{
		_ctrl_rogue.RP_CheckReward(1, 1);
	}

	public void CB_CheckReward2_0()
	{
		_ctrl_rogue.RP_CheckReward(2, 0);
	}

	public void CB_CheckReward2_1()
	{
		_ctrl_rogue.RP_CheckReward(2, 1);
	}

	public void CB_CheckReward3_0()
	{
		_ctrl_rogue.RP_CheckReward(3, 0);
	}

	public void CB_CheckReward3_1()
	{
		_ctrl_rogue.RP_CheckReward(3, 1);
	}

	public void CB_CheckReward4_0()
	{
		_ctrl_rogue.RP_CheckReward(4, 0);
	}

	public void CB_CheckReward4_1()
	{
		_ctrl_rogue.RP_CheckReward(4, 1);
	}

	public void CB_GotoShop()
	{
		HelperGotoUI.Go(3 + ";2;1");
	}

	public void CB_Talent()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueTalent });
	}

	public void CB_PointReward()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueBonusReward });
	}

	private void CallBack_RefreshBonusRewardRed()
	{
		bool active = Singleton<RedManager>.Get().CheckRogueBonusRewardCanGet();
		GLMisc.SetRedPoint(trans_bonusRewardRed, active, 60, 60);
	}

	private void CallBack_RefreshTalentActiveRed()
	{
		bool active = Singleton<RedManager>.Get().CheckRogueTalentActiveRed();
		GLMisc.SetRedPoint(trans_talentActiveRed, active, 60, 60);
	}

	private void CallBack_SetRankName(List<string> rankName)
	{
		for (int i = 0; i < arrLabel_rankName.Length; i++)
		{
			if (i < rankName.Count)
			{
				arrLabel_rankName[i].text = rankName.get_Item(i);
			}
			else
			{
				arrLabel_rankName[i].text = string.Empty;
			}
		}
	}

	private void CallBack_SetRankReward(List<VecInt2> rewards)
	{
		if (rewards != null)
		{
			for (int i = 0; i < arrObj_lockState.Length; i++)
			{
				if (i < rewards.Count)
				{
					GameData_EquipSuitGroup data = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(rewards.get_Item(i).x);
					if (data != null)
					{
						arrSprite_reward0[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(data.icon);
					}
					else
					{
						arrSprite_reward0[i].sprite2D = null;
					}
					GameData_EquipSuitGroup data2 = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(rewards.get_Item(i).y);
					if (data2 != null)
					{
						arrSprite_reward1[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(data2.icon);
					}
					else
					{
						arrSprite_reward1[i].sprite2D = null;
					}
				}
				else
				{
					arrSprite_reward0[i].sprite2D = null;
					arrSprite_reward1[i].sprite2D = null;
				}
			}
		}
		else
		{
			for (int j = 0; j < arrObj_lockState.Length; j++)
			{
				arrSprite_reward0[j].sprite2D = null;
				arrSprite_reward1[j].sprite2D = null;
			}
		}
	}

	private void CallBack_SetRankState(List<bool> data)
	{
		if (data != null)
		{
			for (int i = 0; i < arrObj_lockState.Length; i++)
			{
				if (i < data.Count)
				{
					GLMisc.SetActive(arrObj_lockState[i], !data.get_Item(i));
				}
				else
				{
					GLMisc.SetActive(arrObj_lockState[i], in_enable: true);
				}
			}
		}
		else
		{
			for (int j = 0; j < arrObj_lockState.Length; j++)
			{
				GLMisc.SetActive(arrObj_lockState[j], in_enable: true);
			}
		}
		int level = Singleton<PlayerManager>.Get().Master.Level;
		for (int k = 0; k < arrLabel_lockCond.Length; k++)
		{
			GameData_Rogue areaFirstRogueData = DataMisc.GetAreaFirstRogueData(k + 1);
			if (areaFirstRogueData == null)
			{
				continue;
			}
			if (level < areaFirstRogueData.unlockLevel)
			{
				arrLabel_lockCond[k].text = GLMisc.StringText("Common_DungeonLock_Tip2", areaFirstRogueData.unlockLevel.ToString());
				continue;
			}
			string[] array = areaFirstRogueData.preCondition.Split('|');
			if (array.Length >= 2)
			{
				int.TryParse(array[0], out var result);
				int.TryParse(array[1], out var result2);
				if (result2 == 0)
				{
					arrLabel_lockCond[k].text = GLMisc.StringText("UI_RogueTeachLock3", result.ToString());
				}
				else
				{
					arrLabel_lockCond[k].text = GLMisc.StringText("UI_Rogue_RankLockBrief", result.ToString(), result2.ToString());
				}
			}
		}
	}

	private void CallBack_RefreshRestTime(long tick)
	{
		GLMisc.SetText(uiLabel_restTime, GLMisc.GetRemainDay(tick / 1000));
	}

	private void CallBack_RefreshDungeonDrop(int times, List<bool> lockState)
	{
		for (int i = 0; i < lockState.Count; i++)
		{
			if (i < uiObj_dungeonDrops.Length && lockState.get_Item(i) && times > 0)
			{
				GLMisc.SetActive(uiObj_dungeonDrops[i], in_enable: true);
				GLMisc.SetText(uiLabel_dungeonDrops[i], GLMisc.StringText("UI_AcitityDungeonDropTimes_" + times));
			}
			else
			{
				GLMisc.SetActive(uiObj_dungeonDrops[i], in_enable: false);
			}
		}
	}

	private void CallBack_RefreshExtraDrop(bool isExtra)
	{
		GLMisc.SetActive(uiObj_extraDrop, isExtra);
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

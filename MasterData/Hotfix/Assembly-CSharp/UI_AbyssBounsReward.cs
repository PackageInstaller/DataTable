using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class UI_AbyssBounsReward : UIBase
{
	public DEffect_Toggle dEffect_Toggle;

	public UILabel label_tips;

	public UILabel label_noReward;

	public Transform trans_oneKey;

	public NewCommonLoopScrollList loopScrollList;

	public Transform trans_dungeonPassRed;

	public Transform trans_bounsRewardRed;

	public UIController uIController_oneKeyBtn;

	public BoxCollider boxCollider_oneKeyBtn;

	[Header("顶部按钮组")]
	public UIGrid grid_btn;

	public GameObject uiObj_honor;

	public UI2DSprite sprite_bg;

	private List<GameData_AbyssRankReward> rankRewardList = new List<GameData_AbyssRankReward>();

	private List<AbyssRweardData> rewardList = new List<AbyssRweardData>();

	private Ctrl_AbyssReward ctrl_AbyssReward;

	private int _myRanking = -1;

	public override void Init()
	{
		base.Init();
		ctrl_AbyssReward = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssReward>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssBounsReward_RefreshRewardList>(CallBack_RefreshRewardList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssBounsReward_RefreshRankRewardList>(CallBack_RefreshRankRewardList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssBounsReward_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssBounsReward_RefreshTopBtn>(CallBack_RefreshTopBtn);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshDungeonPassRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshBounsRewardRed);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssBounsReward_RefreshRewardList>(CallBack_RefreshRewardList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssBounsReward_RefreshRankRewardList>(CallBack_RefreshRankRewardList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssBounsReward_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssBounsReward_RefreshTopBtn>(CallBack_RefreshTopBtn);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshDungeonPassRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshBounsRewardRed);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_AbyssReward.RequestData();
		CallBack_RefreshDungeonPassRed();
		CallBack_RefreshBounsRewardRed();
	}

	private void CallBack_RefreshRewardList(List<AbyssRweardData> rewards)
	{
		rewardList = rewards;
		loopScrollList.refreshFunc = RefreshAbyssRewardItem;
		loopScrollList.RefreshList(rewardList.Count);
		GLMisc.SetActive(trans_oneKey, in_enable: true);
		GLMisc.SetText(label_tips, GLMisc.StringText("UI_AbyssBounsRewardText5"));
		RefreshOneKeyGetBtn();
	}

	private void CallBack_RefreshRankRewardList(List<GameData_AbyssRankReward> rankRewards, int myRanking)
	{
		rankRewardList = rankRewards;
		_myRanking = myRanking;
		loopScrollList.refreshFunc = RefreshAbyssRankRewardItem;
		loopScrollList.RefreshList(rankRewardList.Count);
		GLMisc.SetActive(trans_oneKey, in_enable: false);
		GLMisc.SetText(label_tips, GLMisc.StringText("UI_AbyssBounsRewardText6"));
	}

	private void RefreshAbyssRewardItem(int dataIndex, Transform trans)
	{
		GLMisc.SetActive(label_noReward.gameObject, rewardList.Count == 0);
		if (dataIndex >= rewardList.Count)
		{
			return;
		}
		AbyssRweardData data = rewardList.get_Item(dataIndex);
		AbyssRewardItem component = trans.GetComponent<AbyssRewardItem>();
		if (!(component == null))
		{
			component.RefreshData_Type1((int)ctrl_AbyssReward.GetPageType(), data.abyssReward, data.rewardState, () =>
			{
				CB_ClickGetReward(data.abyssReward.ID);
			});
		}
	}

	private void RefreshAbyssRankRewardItem(int dataIndex, Transform trans)
	{
		GLMisc.SetActive(label_noReward.gameObject, rewardList.Count == 0);
		if (dataIndex < rankRewardList.Count)
		{
			GameData_AbyssRankReward rewardData = rankRewardList.get_Item(dataIndex);
			AbyssRewardItem component = trans.GetComponent<AbyssRewardItem>();
			if (!(component == null))
			{
				component.RefreshData_Type2(rewardData, _myRanking);
			}
		}
	}

	private void CallBack_SwitchPage(AbyssRankRewardType type)
	{
		dEffect_Toggle.SwitchTo((int)type, () =>
		{
			ctrl_AbyssReward.RP_SwitchPage(type);
		}, noSlideAnim: true);
	}

	private void CallBack_RefreshTopBtn(bool showHonor)
	{
		if (showHonor)
		{
			GLMisc.SetActive(uiObj_honor, in_enable: true);
			grid_btn.Reposition();
			sprite_bg.width = 928;
		}
		else
		{
			GLMisc.SetActive(uiObj_honor, in_enable: false);
			grid_btn.Reposition();
			sprite_bg.width = 696;
		}
		dEffect_Toggle.ResetSliderPos();
	}

	private void CallBack_RefreshDungeonPassRed()
	{
		bool active = Singleton<RedManager>.Get().CheckHaveAbyssRewardCanGet(AbyssRankRewardType.DungeonPass);
		GLMisc.SetRedPoint(trans_dungeonPassRed, active, 140, 55);
	}

	private void CallBack_RefreshBounsRewardRed()
	{
		bool active = Singleton<RedManager>.Get().CheckHaveAbyssRewardCanGet(AbyssRankRewardType.BonusReward);
		GLMisc.SetRedPoint(trans_bounsRewardRed, active, 140, 55);
	}

	private void RefreshOneKeyGetBtn()
	{
		bool flag = false;
		for (int i = 0; i < rewardList.Count; i++)
		{
			if (rewardList.get_Item(i).rewardState == RewardState.CanGet)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			uIController_oneKeyBtn.Switch(0);
			boxCollider_oneKeyBtn.enabled = true;
		}
		else
		{
			uIController_oneKeyBtn.Switch(1);
			boxCollider_oneKeyBtn.enabled = false;
		}
	}

	public void CB_ClickPassRewardBtn()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			ctrl_AbyssReward.RP_SwitchPage(AbyssRankRewardType.DungeonPass);
		});
	}

	public void CB_ClickBonusRewardBtn()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			ctrl_AbyssReward.RP_SwitchPage(AbyssRankRewardType.BonusReward);
		});
	}

	public void CB_ClickRankRewardBtn()
	{
		dEffect_Toggle.SwitchTo(2, () =>
		{
			ctrl_AbyssReward.RP_SwitchPage(AbyssRankRewardType.RankReward);
		});
	}

	public void CB_ClickHonorRewardBtn()
	{
		dEffect_Toggle.SwitchTo(3, () =>
		{
			ctrl_AbyssReward.RP_SwitchPage(AbyssRankRewardType.HonorRewad);
		});
	}

	public void CB_ClickOneKeyRewardBtn()
	{
		ctrl_AbyssReward.RP_OneKeyGetReward();
	}

	public void CB_ClickGetReward(int id)
	{
		ctrl_AbyssReward.RP_GetReward(id);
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

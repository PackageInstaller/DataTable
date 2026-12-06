using System;
using System.Collections.Generic;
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

public class UI_RotateActivtyReward : UIBase
{
	public UILabel label_left_select;

	public UILabel label_right_select;

	public UILabel label_left_unselect;

	public UILabel label_right_unselect;

	public GameObject uiObj_lock;

	public DEffect_Toggle dEffect_Toggle;

	public UIScrollView scrollView_dungeon;

	public NewCommonLoopScrollList loopScrollList;

	public UINode_RotateRewardDungeon[] uINode_RotateRewardDungeons;

	private Ctrl_RotateActivtyReward ctrl_RotateActivtyReward;

	private List<CommonRotateReawrdData> _showRewardList = new List<CommonRotateReawrdData>();

	public override void Init()
	{
		base.Init();
		loopScrollList.refreshFunc = RefreshRewardItem;
		ctrl_RotateActivtyReward = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RotateActivtyReward>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivtyReward_RefreshDungeonList>(CallBack_RefreshDungeonList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivtyReward_UpdateSelectDungeon>(CallBack_UpdateSelectDungeon);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivtyReward_RefreshRewardList>(CallBack_RefreshRewardList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivtyReward_SwitchMode>(CallBack_SwitchMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivtyReward_RefreskLockState>(CallBack_RefreskLockState);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivtyReward_RefreshDungeonList>(CallBack_RefreshDungeonList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivtyReward_UpdateSelectDungeon>(CallBack_UpdateSelectDungeon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivtyReward_RefreshRewardList>(CallBack_RefreshRewardList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivtyReward_SwitchMode>(CallBack_SwitchMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivtyReward_RefreskLockState>(CallBack_RefreskLockState);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_RotateActivtyReward.RequestData();
	}

	public void CallBack_RefreshDungeonList(int mode, List<CommonRotateActivityData> activityDatas)
	{
		for (int i = 0; i < uINode_RotateRewardDungeons.Length; i++)
		{
			if (i < activityDatas.Count)
			{
				GLMisc.SetActive(uINode_RotateRewardDungeons[i], in_enable: true);
				CommonRotateActivityData data = activityDatas.get_Item(i);
				uINode_RotateRewardDungeons[i].RefreshData(data, () =>
				{
					ctrl_RotateActivtyReward.RP_ClickDungeon(data);
				});
				uINode_RotateRewardDungeons[i].RefreshBg(mode);
			}
			else
			{
				GLMisc.SetActive(uINode_RotateRewardDungeons[i], in_enable: false);
			}
		}
	}

	private void CallBack_UpdateSelectDungeon(int select, bool isMove)
	{
		for (int i = 0; i < uINode_RotateRewardDungeons.Length; i++)
		{
			uINode_RotateRewardDungeons[i].RefreshSelect(select == i);
		}
		if (isMove)
		{
			int num = Math.Min(select, 3);
			scrollView_dungeon.MoveTo(new Vector3(-330 * num, 0f, 0f));
		}
	}

	public void CallBack_RefreshRewardList(List<CommonRotateReawrdData> rewards)
	{
		if (rewards != null)
		{
			_showRewardList = rewards;
			loopScrollList.RefreshList(_showRewardList.Count);
		}
	}

	private void RefreshRewardItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _showRewardList.Count)
		{
			return;
		}
		CommonRotateReawrdData data = _showRewardList.get_Item(dataIndex);
		if (data.rotationReward == null)
		{
			return;
		}
		UINode_RotateTaskItem component = trans.GetComponent<UINode_RotateTaskItem>();
		if (!(component == null))
		{
			component.RefreshData(data.rotationReward, () =>
			{
				ctrl_RotateActivtyReward.RP_GetReward(data.rotationReward.ID);
			});
			component.RefreshState(data.state);
		}
	}

	private void CallBack_SwitchMode(int mode)
	{
		dEffect_Toggle.SwitchTo(mode);
	}

	private void CallBack_RefreskLockState(GameData_Rotation left, GameData_Rotation right)
	{
		if (left != null)
		{
			GLMisc.SetText(label_left_select, left.Name);
			GLMisc.SetText(label_left_unselect, left.Name);
		}
		if (right != null)
		{
			DateTime dateTime = Misc.TimeStringDataTime(right.StartDate);
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			GLMisc.SetActive(uiObj_lock, serverTime_dt < dateTime);
			GLMisc.SetText(label_right_select, right.Name);
			GLMisc.SetText(label_right_unselect, right.Name);
		}
	}

	public void CB_ClickUpperBtn()
	{
		ctrl_RotateActivtyReward.RP_SwitchMode(0);
	}

	public void CB_ClickLowerBtn()
	{
		ctrl_RotateActivtyReward.RP_SwitchMode(1);
	}

	public void CB_ClickOneKeyRewardBtn()
	{
		ctrl_RotateActivtyReward.RP_OneKeyReward();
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

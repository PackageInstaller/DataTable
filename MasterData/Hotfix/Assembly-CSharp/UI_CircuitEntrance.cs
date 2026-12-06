using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CircuitEntrance : UIBase
{
	[Header("关卡列表")]
	public NewCommonLoopScrollList loopScrollList;

	[Header("关卡奖励")]
	public UIGrid grid_reward;

	[Header("关卡目标")]
	public GameObject uiObj_condition2;

	public UILabel label_targetDesc;

	public GameObject uiObj_lock;

	public GameObject uiObj_btnChallenge;

	private Ctrl_CircuitActivity ctrl_CircuitActivity;

	private List<GameData_CircuitDungeon> _circuitDungeonList = new List<GameData_CircuitDungeon>();

	private UIComponent_DailyBossItem _currSelectItem;

	private int _selectIndex;

	public override void Init()
	{
		base.Init();
		ctrl_CircuitActivity = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CircuitActivity>();
		loopScrollList.refreshFunc = RefreshBossItem;
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CircuitEntrance_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CircuitEntrance_RefreshPanel>(CallBack_RefreshPanel);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CircuitActivityTitle", PrefabName);
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		RefreshPanel();
	}

	private void CallBack_RefreshPanel(List<GameData_CircuitDungeon> circuitDungeons)
	{
		if (circuitDungeons != null)
		{
			_circuitDungeonList = circuitDungeons;
			RefreshPanel();
		}
	}

	private void RefreshPanel()
	{
		for (int i = 0; i < _circuitDungeonList.Count; i++)
		{
			int iD = _circuitDungeonList.get_Item(i).ID;
			if (!Singleton<ActivityManager>.Get().CheckCircuitDungeonRewardGot(iD))
			{
				_selectIndex = i;
				break;
			}
		}
		loopScrollList.RefreshList(_circuitDungeonList.Count);
	}

	private void RefreshBossItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _circuitDungeonList.Count)
		{
			return;
		}
		UIComponent_DailyBossItem compBossItem = trans.GetComponent<UIComponent_DailyBossItem>();
		if (!(compBossItem == null) && _circuitDungeonList.get_Item(dataIndex) != null)
		{
			bool flag = CheckPreviewDungeonPass(dataIndex);
			bool flag2 = dataIndex == _selectIndex;
			compBossItem.RefreshData(!flag, dataIndex, flag2, () =>
			{
				_selectIndex = dataIndex;
				_currSelectItem?.RefreshSelect(isSelect: false);
				_currSelectItem = compBossItem;
				_currSelectItem.RefreshSelect(isSelect: true);
				RefreshDungeonInfo();
			});
			if (flag2)
			{
				_currSelectItem = compBossItem;
				RefreshDungeonInfo();
			}
		}
	}

	private void RefreshDungeonInfo()
	{
		if (_selectIndex >= 0 && _circuitDungeonList.Count > _selectIndex)
		{
			GameData_CircuitDungeon gameData_CircuitDungeon = _circuitDungeonList.get_Item(_selectIndex);
			if (gameData_CircuitDungeon != null)
			{
				bool flag = CheckPreviewDungeonPass(_selectIndex);
				bool isGot = Singleton<ActivityManager>.Get().CheckCircuitDungeonRewardGot(gameData_CircuitDungeon.ID);
				RefreshReward(gameData_CircuitDungeon.Reward, isGot);
				RefreshCondition(gameData_CircuitDungeon.StepCondition);
				GLMisc.SetActive(uiObj_lock, !flag);
				GLMisc.SetActive(uiObj_btnChallenge, flag);
			}
		}
	}

	private void RefreshReward(string reward, bool isGot)
	{
		Transform transform = grid_reward.transform;
		GLMisc.HideAllChild(transform);
		GLMisc.ReleaseChildItems(transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(reward);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, transform);
				uIComponent.RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				uIComponent.RefreshGained(isGot);
			}
		}
		grid_reward.Reposition();
	}

	private void RefreshCondition(int condition)
	{
		if (condition > 0)
		{
			GLMisc.SetActive(uiObj_condition2, in_enable: true);
			GLMisc.SetText(label_targetDesc, GLMisc.StringText("UI_CircuitActivityText13", condition.ToString()));
		}
		else
		{
			GLMisc.SetActive(uiObj_condition2, in_enable: false);
		}
	}

	private bool CheckPreviewDungeonPass(int dataIndex)
	{
		int num = dataIndex - 1;
		if (num < 0)
		{
			return true;
		}
		if (_circuitDungeonList.Count > num)
		{
			GameData_CircuitDungeon gameData_CircuitDungeon = _circuitDungeonList.get_Item(num);
			return Singleton<ActivityManager>.Get().CheckCircuitDungeonRewardGot(gameData_CircuitDungeon.ID);
		}
		return true;
	}

	public void CB_ClickChallenge()
	{
		if (_selectIndex >= 0 && _circuitDungeonList.Count > _selectIndex)
		{
			GameData_CircuitDungeon gameData_CircuitDungeon = _circuitDungeonList.get_Item(_selectIndex);
			if (gameData_CircuitDungeon != null)
			{
				ctrl_CircuitActivity.RP_EnterCircuitDungeon(gameData_CircuitDungeon);
			}
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_dex)
	{
	}

	protected override void callBack_Release_B(int in_dex)
	{
	}
}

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
using HttpProto;
using UnityEngine;

public class UIPop_RogueChooseMarvel : UIBase
{
	private enum RefreshState
	{
		NoTimes,
		NoMoney,
		Free,
		Default
	}

	public UIComponent_RogueShopItem[] rogueMarvels = new UIComponent_RogueShopItem[3];

	public UILabel label_title;

	private Ctrl_Rogue _ctrl_rogue;

	private int _chooseIndex = -1;

	private bool _isChooseMagical;

	private bool _isChoosed;

	public Transform trans_group;

	public UILabel[] label_groupLevels = new UILabel[4];

	public UILabel[] label_groupProgesses = new UILabel[4];

	public UIController uIController;

	public UILabel label_costNum;

	public UILabel label_refresh;

	public UILabel label_coin;

	private RefreshState _refreshState = RefreshState.Default;

	private int _refreshCost;

	private int[] _currentOptions;

	private int _chooseId;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueChooseMarvel_RefreshMarvels>(CallBack_RefreshMarvels);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueChooseMarvel_RefreshMagical>(CallBack_RefreshMagical);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueChooseMarvel_RefreshTitle>(CallBack_RefreshTitle);
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
		_refreshCost = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_PLUGIN_FRESH_COST);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueChooseMarvel_RefreshMarvels>(CallBack_RefreshMarvels);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueChooseMarvel_RefreshMagical>(CallBack_RefreshMagical);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueChooseMarvel_RefreshTitle>(CallBack_RefreshTitle);
	}

	public void CallBack_RefreshTitle(bool isPlugin)
	{
		if (isPlugin)
		{
			GLMisc.SetText(label_title, GLMisc.StringText("UI_RogueChoose_PluginAgain"));
		}
		else
		{
			GLMisc.SetText(label_title, GLMisc.StringText("UI_RogueChoose_SullpyAgain"));
		}
	}

	public void CallBack_RefreshMarvels(int[] options)
	{
		ProtoData_Rogue_challengeStart__baseBag bag = Singleton<RogueManager>.Get().GetChallengeBase().bag;
		int[] plugin = bag.plugin;
		label_title.text = Localization.Get((plugin.Length != 0) ? "UI_RogueChoose_Plugin" : "UI_RogueBeginChoose_Plugin");
		_isChooseMagical = false;
		_isChoosed = false;
		UIComponent_RogueShopItem[] array = rogueMarvels;
		for (int i = 0; i < array.Length; i++)
		{
			GLMisc.SetActive(array[i], in_enable: false);
		}
		_currentOptions = options;
		for (int j = 0; j < options.Length; j++)
		{
			if (j < rogueMarvels.Length)
			{
				GLMisc.SetActive(rogueMarvels[j], in_enable: true);
				int index = j;
				GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(options[j]);
				if (data != null)
				{
					rogueMarvels[j].transform.name = data.ID.ToString();
				}
				rogueMarvels[j].RefreshShopData(data, () =>
				{
					ChooseMarvel(index);
				});
				rogueMarvels[j].ResetScale();
			}
		}
		GLMisc.SetActive(trans_group, in_enable: true);
		RefreshPluginGroup();
		RefreshButtonState();
		RefreshCoin(bag.money);
	}

	public void CallBack_RefreshMagical(int[] options)
	{
		ProtoData_Rogue_challengeStart__baseBag bag = Singleton<RogueManager>.Get().GetChallengeBase().bag;
		int[] supply = bag.supply;
		label_title.text = Localization.Get((supply.Length != 0) ? "UI_RogueChoose_Sullpy" : "UI_RogueBeginChoose_Sullpy");
		_isChooseMagical = true;
		_isChoosed = false;
		UIComponent_RogueShopItem[] array = rogueMarvels;
		for (int i = 0; i < array.Length; i++)
		{
			GLMisc.SetActive(array[i], in_enable: false);
		}
		_currentOptions = options;
		for (int j = 0; j < options.Length; j++)
		{
			if (j < rogueMarvels.Length)
			{
				GLMisc.SetActive(rogueMarvels[j], in_enable: true);
				int index = j;
				GameData_RogueSupply data = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(options[j]);
				if (data != null)
				{
					rogueMarvels[j].transform.name = data.ID.ToString();
				}
				rogueMarvels[j].RefreshShopData(data, () =>
				{
					ChooseMarvel(index);
				});
				rogueMarvels[j].ResetScale();
			}
		}
		GLMisc.SetActive(trans_group, in_enable: false);
		RefreshButtonState();
		RefreshCoin(bag.money);
	}

	private void RefreshPluginGroup()
	{
		for (int i = 0; i < 4; i++)
		{
			int type = i + 1;
			int pluginSuitLevel = Singleton<RogueManager>.Get().GetPluginSuitLevel(type);
			GLMisc.SetText(label_groupLevels[i], $"lv.{pluginSuitLevel}");
			int val = GetNextLevelNeedNum(type, pluginSuitLevel) + Singleton<RogueManager>.Get().GetPluginSuitActivateNumDelta(type);
			val = Math.Max(0, val);
			int pluginNum = Singleton<RogueManager>.Get().GetPluginNum(type);
			GLMisc.SetText(label_groupProgesses[i], $"{pluginNum}/{val}");
		}
	}

	private void RefreshButtonState()
	{
		_refreshState = RefreshState.Default;
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (!_isChooseMagical && challengeBase != null)
		{
			int rollTimes = challengeBase.refresh.rollTimes;
			int freeRollTimesMax = challengeBase.refresh.freeRollTimesMax;
			int payRollTimesMax = challengeBase.refresh.payRollTimesMax;
			int num = freeRollTimesMax + payRollTimesMax;
			int money = challengeBase.bag.money;
			if (num > 0)
			{
				GLMisc.SetText(label_refresh, GLMisc.StringText("UI_RogueChoose_Refresh", (num - rollTimes).ToString(), num.ToString()));
				if (rollTimes < freeRollTimesMax)
				{
					_refreshState = RefreshState.Free;
					uIController.Switch(2);
					return;
				}
				if (money >= _refreshCost)
				{
					GLMisc.SetText(label_costNum, _refreshCost.ToString());
				}
				else
				{
					_refreshState = RefreshState.NoMoney;
					GLMisc.SetText(label_costNum, CommonColor.WRed(_refreshCost.ToString()));
				}
				if (rollTimes >= num)
				{
					_refreshState = RefreshState.NoTimes;
				}
				uIController.Switch(1);
			}
			else
			{
				uIController.Switch(0);
			}
		}
		else
		{
			uIController.Switch(0);
		}
	}

	private void RefreshCoin(int coin)
	{
		GLMisc.SetText(label_coin, coin.ToString());
	}

	private int GetNextLevelNeedNum(int type, int level)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RoguePluginSuit> dataList);
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			if (dataList.get_Item(num).Type == type && dataList.get_Item(num).Level == level + 1)
			{
				return dataList.get_Item(num).Num;
			}
		}
		return 12;
	}

	private void ChooseMarvel(int index)
	{
		_chooseIndex = index;
		for (int i = 0; i < rogueMarvels.Length; i++)
		{
			int num = i;
			int selectState = rogueMarvels[num].GetSelectState();
			if (_chooseIndex == num)
			{
				switch (selectState)
				{
				case 0:
					GLMisc.PlayAnimation(rogueMarvels[num].transform, "UIPop_RogueChooseMarvel_Selected");
					break;
				case 1:
					GLMisc.PlayAnimation(rogueMarvels[num].transform, "UIPop_RogueChooseMarvel_Selected_max");
					break;
				}
				rogueMarvels[num].RefreshSelect(isSelect: true);
			}
			else
			{
				switch (selectState)
				{
				case 0:
					GLMisc.PlayAnimation(rogueMarvels[num].transform, "UIPop_RogueChooseMarvel_Uncheck");
					break;
				case 2:
					GLMisc.PlayAnimation(rogueMarvels[num].transform, "UIPop_RogueChooseMarvel_Uncheck_max");
					break;
				}
				rogueMarvels[i].RefreshSelect(isSelect: false);
			}
		}
	}

	private void ShowMarvelDisappear()
	{
		for (int i = 0; i < rogueMarvels.Length; i++)
		{
			if (_chooseIndex != i)
			{
				GLMisc.PlayAnimation(rogueMarvels[i].transform, "UIPop_RogueChooseMarvel_Uncheck_Disappear");
			}
		}
	}

	public void CB_ClickSure()
	{
		if (_chooseIndex == -1)
		{
			if (_isChooseMagical)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_RogueChoose_Sullpy"));
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("UI_RogueChoose_Plugin"));
			}
			return;
		}
		_isChoosed = true;
		if (_currentOptions == null || _currentOptions.Length == 0 || _chooseIndex >= _currentOptions.Length || _chooseIndex < 0)
		{
			return;
		}
		_chooseId = _currentOptions[_chooseIndex];
		ShowMarvelDisappear();
		ClearDelayFunc();
		DelayInvoke(1f, () =>
		{
			closeMe();
			if (_isChooseMagical)
			{
				_ctrl_rogue.RP_ChooseMagical(_chooseIndex, ReportRogueSelectRogueBuff);
			}
			else
			{
				_ctrl_rogue.RP_ChooseMarvel(_chooseIndex, ReportRogueSelectRogueBuff);
			}
		});
	}

	private void ReportRogueSelectRogueBuff()
	{
		if (_chooseId == 0)
		{
			return;
		}
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (!_isChooseMagical)
		{
			GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(_chooseId);
			if (data != null)
			{
				SSReport.RogueSelectRogueBuff(challengeBase, data.ID, data.Name, data.Quality, "战斗后选择");
			}
		}
		else
		{
			GameData_RogueSupply data2 = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(_chooseId);
			if (data2 != null)
			{
				SSReport.RogueSelectRogueBuff(challengeBase, data2.ID, data2.Name, data2.Quality, "战斗后选择");
			}
		}
	}

	public void CB_ClickRefresh()
	{
		if (!_isChoosed)
		{
			switch (_refreshState)
			{
			case RefreshState.NoTimes:
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RogueChoose_NoTimes"));
				break;
			case RefreshState.NoMoney:
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RogueChoose_NoMoney"));
				break;
			case RefreshState.Free:
				_ctrl_rogue.RP_RefreshPlugin(null);
				break;
			case RefreshState.Default:
				_ctrl_rogue.RP_RefreshPlugin(null);
				break;
			}
		}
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

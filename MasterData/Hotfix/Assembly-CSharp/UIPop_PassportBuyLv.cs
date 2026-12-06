using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_PassportBuyLv : UIBase
{
	public UILabel label_desc;

	public UILabel label_level;

	public UI2DSprite sprite_coin;

	public UILabel label_cost;

	public UIGrid grid_reward;

	private int _level;

	private int _buyLevel = 1;

	private int _maxBuyLevel;

	private bool _isAdvance;

	private Ctrl_Passport ctrl_Passport;

	private Dictionary<int, int> _showRewards = new Dictionary<int, int>();

	public override void Init()
	{
		base.Init();
		ctrl_Passport = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Passport>();
	}

	public override void Term()
	{
		base.Term();
	}

	public override void RequestData()
	{
		base.RequestData();
		_level = ctrl_Passport.GetPassportLevel();
		_maxBuyLevel = ctrl_Passport.GetMaxLevel() - _level;
		_isAdvance = ctrl_Passport.IsAdvance();
		RefreshLevelInfo();
		RefreshReward();
	}

	public void RefreshReward()
	{
		List<GameData_PassportReward> passportRewardData = ctrl_Passport.GetPassportRewardData();
		_showRewards.Clear();
		for (int i = 0; i < passportRewardData.Count; i++)
		{
			GameData_PassportReward gameData_PassportReward = passportRewardData.get_Item(i);
			if (gameData_PassportReward.Level > _level && gameData_PassportReward.Level <= _level + _buyLevel)
			{
				List<VecInt2> rewards = GLMisc.ParseMultiVec2FromStr_noCache(gameData_PassportReward.RewardsFree);
				AddShowRewards(rewards);
				if (_isAdvance)
				{
					List<VecInt2> rewards2 = GLMisc.ParseMultiVec2FromStr_noCache(gameData_PassportReward.RewardsPay);
					AddShowRewards(rewards2);
				}
			}
		}
		GLMisc.ReleaseChildItems(grid_reward.transform);
		foreach (KeyValuePair<int, int> showReward in _showRewards)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(showReward.Key);
			if (data != null)
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform).RefreshData(data, showReward.Value, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
			}
		}
		grid_reward.Reposition();
	}

	private void RefreshLevelInfo()
	{
		GLMisc.SetText(label_level, _buyLevel.ToString());
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(5);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_coin, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
		}
		GLMisc.SetText(label_cost, GetBuyLevelCost().ToString());
		GLMisc.SetText(label_desc, GLMisc.StringText("UI_PassportText19", (_level + _buyLevel).ToString()));
	}

	public void CB_ClickAddBtn()
	{
		_buyLevel++;
		_buyLevel = Mathf.Min(_buyLevel, _maxBuyLevel);
		RefreshReward();
		RefreshLevelInfo();
	}

	public void CB_ClickReduceBtn()
	{
		_buyLevel--;
		_buyLevel = Mathf.Max(_buyLevel, 1);
		RefreshReward();
		RefreshLevelInfo();
	}

	public void CB_ClickMinBtn()
	{
		_buyLevel = 1;
		RefreshReward();
		RefreshLevelInfo();
	}

	public void CB_ClickMaxBtn()
	{
		_buyLevel = _maxBuyLevel;
		RefreshReward();
		RefreshLevelInfo();
	}

	public void CB_ClickBuyLevelBtn()
	{
		int buyLevelCost = GetBuyLevelCost();
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(5);
		if (itemNumber < buyLevelCost)
		{
			EasyBuy.QuickExchange(5, buyLevelCost - itemNumber, () =>
			{
				ctrl_Passport.RP_BuyPassportLv(_buyLevel);
				closeMe();
			});
		}
		else
		{
			ctrl_Passport.RP_BuyPassportLv(_buyLevel);
			closeMe();
		}
	}

	private int GetBuyLevelCost()
	{
		int num = 0;
		for (int i = _level; i < _level + _buyLevel; i++)
		{
			GameData_PassportLevel passportExpData = DataMisc.GetPassportExpData(i);
			if (passportExpData != null)
			{
				num += passportExpData.NeedDiamod;
			}
		}
		return num;
	}

	private void AddShowRewards(List<VecInt2> rewards)
	{
		for (int i = 0; i < rewards.Count; i++)
		{
			if (!_showRewards.ContainsKey(rewards.get_Item(i).x))
			{
				_showRewards.Add(rewards.get_Item(i).x, 0);
			}
			_showRewards.get_Item(rewards.get_Item(i).x) += rewards.get_Item(i).y;
		}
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

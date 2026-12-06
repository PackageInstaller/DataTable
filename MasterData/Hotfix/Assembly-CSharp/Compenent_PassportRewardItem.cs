using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Compenent_PassportRewardItem : MonoBehaviour
{
	[Header("等级相关")]
	public UILabel label_level;

	public GameObject uiObj_infinite;

	public UI2DSprite sprite_levelBg;

	[Header("普通奖励")]
	public GameObject uiObj_normalMask;

	public UIGrid grid_normal;

	public UI2DSprite sprite_normalBg;

	[Header("进阶奖励")]
	public GameObject uiObj_advanceMask;

	public UIGrid grid_advance;

	public UI2DSprite sprite_advanceBg;

	private Action _clickAction;

	public void RefreshData(GameData_PassportReward gameData_PassportReward, int level, bool free_getted, bool pay_getted, bool isAdvance, Action action)
	{
		_clickAction = action;
		if (gameData_PassportReward != null)
		{
			GameData_PassportRewardEx data = Singleton<DataHub>.Get().GetData<GameData_PassportRewardEx>(gameData_PassportReward.ID);
			if (data != null)
			{
				RefreshLevel(gameData_PassportReward.Level, level >= gameData_PassportReward.Level, gameData_PassportReward.Target == 1, data.Stage == 1);
				RefreshBg(gameData_PassportReward.Target == 1);
				RefreshNormalReward(gameData_PassportReward.RewardsFree, free_getted, level < gameData_PassportReward.Level);
				RefreshAdvanceReward(gameData_PassportReward.RewardsPay, pay_getted, level < gameData_PassportReward.Level, isAdvance);
			}
		}
	}

	public void RefreshLevel(int level, bool isReach, bool isTarget, bool isInfinite)
	{
		if (isTarget)
		{
			GLMisc.SetText(label_level, level.ToString(), CommonColor.C_D0FF95);
			GLMisc.SetUI2DSprite(sprite_levelBg, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite("icon_levelBg_2"));
		}
		else
		{
			GLMisc.SetText(label_level, level.ToString(), CommonColor.C_D0FF95);
			GLMisc.SetUI2DSprite(sprite_levelBg, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite("icon_levelBg_1"));
		}
		GLMisc.SetActive(uiObj_infinite, isInfinite);
		GLMisc.SetActive(label_level.gameObject, !isInfinite);
	}

	public void RefreshBg(bool isTarget)
	{
		if (isTarget)
		{
			GLMisc.SetUI2DSprite(sprite_normalBg, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite("pic_rewardBg_1"));
			GLMisc.SetUI2DSprite(sprite_advanceBg, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite("pic_rewardAdvanceBg_1"));
		}
		else
		{
			GLMisc.SetUI2DSprite(sprite_normalBg, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite("pic_rewardBg"));
			GLMisc.SetUI2DSprite(sprite_advanceBg, MonoSingleton<UIAtlasMgr>.Get().Passport.GetSprite("pic_rewardAdvanceBg"));
		}
	}

	private void RefreshNormalReward(string items, bool isGetted, bool isLock)
	{
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(items);
		GLMisc.HideAllChild(grid_normal.transform);
		GLMisc.ReleaseChildItems(grid_normal.transform);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_normal.transform);
			uIComponent.RefreshData(data, list.get_Item(i).y, () =>
			{
				if (!isGetted && !isLock)
				{
					_clickAction?.Invoke();
				}
				else
				{
					CommonUI.ShowCommonItemTips(data);
				}
			});
			uIComponent.ResetTransfrom();
			uIComponent.RefreshLock(isLock);
			uIComponent.RefreshGained(isGetted);
			uIComponent.SetRedPoint(!isGetted && !isLock);
		}
		grid_normal.Reposition();
		GLMisc.SetActive(uiObj_normalMask, isGetted);
	}

	private void RefreshAdvanceReward(string items, bool isGetted, bool isLock, bool isAdvance)
	{
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(items);
		GLMisc.HideAllChild(grid_advance.transform);
		GLMisc.ReleaseChildItems(grid_advance.transform);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_advance.transform);
			uIComponent.RefreshData(data, list.get_Item(i).y, () =>
			{
				if (isAdvance && !isGetted && !isLock)
				{
					_clickAction?.Invoke();
				}
				else
				{
					CommonUI.ShowCommonItemTips(data);
				}
			});
			uIComponent.ResetTransfrom();
			if (isAdvance)
			{
				uIComponent.RefreshLock(isLock);
				uIComponent.RefreshGained(isGetted);
				uIComponent.SetRedPoint(!isGetted && !isLock);
			}
			else
			{
				uIComponent.RefreshLock(islock: true);
				uIComponent.RefreshGained(gained: false);
				uIComponent.SetRedPoint(isRed: false);
			}
		}
		grid_advance.Reposition();
		GLMisc.SetActive(uiObj_advanceMask, isGetted & isAdvance);
	}
}

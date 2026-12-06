using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class Page_Passport : PageBase
{
	public UIGrid grid_rewards;

	public override void PlayCloseAnim()
	{
		_anim.Play("UI_Mall_Passport_Close");
	}

	public override void PlayOpenAnim()
	{
		_anim.Play("UI_Mall_Passport_Open");
		_anim.PlayQueued("UI_Mall_Passport_Loop");
	}

	public override bool IsActive()
	{
		PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
		model.InitSeasonData();
		if (!model.IsPassportOpen())
		{
			return false;
		}
		return model.Advance < 2;
	}

	public override void RefreshData()
	{
		RefreshPassPortRewards();
	}

	public void CB_ClickGotoBtn()
	{
		PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
		model.InitSeasonData();
		if (model.IsPassportOpen())
		{
			Action action = () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_PassportAdvance });
			};
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
			{
				UIOpenOption.Complete,
				action,
				new string[1] { Name_UI.UI_Passport }
			});
		}
	}

	public void RefreshPassPortRewards()
	{
		GLMisc.HideAllChild(grid_rewards.transform);
		PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
		model.InitSeasonData();
		if (!model.IsPassportOpen())
		{
			return;
		}
		GameData_PassportAdvance passportAdvance = DataMisc.GetPassportAdvance(model.SeasonData.ID, 2);
		if (passportAdvance == null)
		{
			return;
		}
		GLMisc.ReleaseChildItems(grid_rewards.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(passportAdvance.RewardShow);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			int y = list.get_Item(i).y;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data == null)
			{
				return;
			}
			UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, grid_rewards.transform);
			uIComponent.RefreshData(data, (GameObject a) =>
			{
				CommonUI.ShowCommonItemTips(data);
			});
			uIComponent.RefreshCount(y);
		}
		grid_rewards.Reposition();
	}
}

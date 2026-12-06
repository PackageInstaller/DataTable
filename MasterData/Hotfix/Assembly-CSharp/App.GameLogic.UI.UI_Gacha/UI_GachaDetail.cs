using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace App.GameLogic.UI.UI_Gacha;

public class UI_GachaDetail : UIBase
{
	public UILabel uilabel_poolName;

	public UILabel uilabel_poolName2;

	[Header("切页")]
	public DEffect_Toggle dEffect_Toggle;

	public GameObject uiObj_pageProbability;

	public UILayoutTable layoutTable;

	public UIScrollView uIScrollView_probability;

	public GameObject uiObj_pageRule;

	public UIScrollView uIScrollView_rule;

	[Header("概率描述")]
	public UILabel label_fiveStarPercent;

	public UILabel label_fourStarPercent;

	public UILabel label_threeStarPercent;

	[Header("成员概率")]
	public UICtrl_gachaDetailList uiCtrl_fiveStarCharacter;

	public UICtrl_gachaDetailList uiCtrl_fourStarCharacter;

	public UICtrl_gachaDetailList uiCtrl_threeStarCharacter;

	[Header("记忆概率")]
	public UICtrl_gachaDetailList uiCtrl_fiveStarCore;

	public UICtrl_gachaDetailList uiCtrl_fourStarCore;

	public UICtrl_gachaDetailList uiCtrl_threeStarCore;

	[Header("Up池")]
	public GameObject uiObj_up;

	public UICtrl_gachaDetailList uiCtrl_up;

	public UILayoutTable layoutTable_up;

	public UILabel label_upTitle;

	[Header("卡池规则")]
	public UILabel uiLabel_rule;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_InitDetailData>(CallBack_InitDetail);
		dEffect_Toggle.SwitchTo(0, () =>
		{
			GLMisc.SetActive(uiObj_pageProbability, in_enable: true);
			GLMisc.SetActive(uiObj_pageRule, in_enable: false);
		}, noSlideAnim: true);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_InitDetailData>(CallBack_InitDetail);
	}

	private void CallBack_InitDetail(GameData_GachaDetail gachaDetail)
	{
		if (gachaDetail == null)
		{
			return;
		}
		GLMisc.SetText(uilabel_poolName, gachaDetail.name);
		GLMisc.SetText(uilabel_poolName2, gachaDetail.name);
		RefreshUpContent(gachaDetail);
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(gachaDetail.detailId);
		if (data == null)
		{
			return;
		}
		string[] array = data.lotteryShow.Split('|');
		for (int num = array.Length - 1; num >= 0; num--)
		{
			string[] array2 = array[num].Split(';');
			switch (num)
			{
			case 2:
			{
				int num4 = Convert.ToInt32(array2[1]);
				uiCtrl_fiveStarCharacter.RefreshData(DataMisc.GetDataGachaItems(Convert.ToInt32(array2[0]), 5, 1), num4, 5);
				uiCtrl_fiveStarCore.RefreshData(DataMisc.GetDataGachaItems(Convert.ToInt32(array2[0]), 5, 2), num4, 5);
				GLMisc.SetText(label_fiveStarPercent, GetPercentText(num4, 5));
				break;
			}
			case 1:
			{
				int num3 = Convert.ToInt32(array2[1]);
				uiCtrl_fourStarCharacter.RefreshData(DataMisc.GetDataGachaItems(Convert.ToInt32(array2[0]), 4, 1), num3, 4);
				uiCtrl_fourStarCore.RefreshData(DataMisc.GetDataGachaItems(Convert.ToInt32(array2[0]), 4, 2), num3, 4);
				GLMisc.SetText(label_fourStarPercent, GetPercentText(num3, 4));
				break;
			}
			case 0:
			{
				int num2 = Convert.ToInt32(array2[1]);
				uiCtrl_threeStarCharacter.RefreshData(DataMisc.GetDataGachaItems(Convert.ToInt32(array2[0]), 3, 1), num2, 3);
				uiCtrl_threeStarCore.RefreshData(DataMisc.GetDataGachaItems(Convert.ToInt32(array2[0]), 3, 2), num2, 3);
				GLMisc.SetText(label_threeStarPercent, GetPercentText(num2, 3));
				break;
			}
			}
		}
		GLMisc.SetText(uiLabel_rule, GLMisc.ReplaceSpace(gachaDetail.content));
		layoutTable.Reposition();
		uIScrollView_probability.ResetPosition();
		uIScrollView_rule.ResetPosition();
	}

	private void RefreshUpContent(GameData_GachaDetail gachaDetail)
	{
		if (gachaDetail.flag == 3 || gachaDetail.flag == 5)
		{
			GLMisc.SetActive(uiObj_up, in_enable: true);
			GLMisc.SetText(label_upTitle, GLMisc.StringText("UI_Gacha_Role_Des_" + gachaDetail.flag));
			uiCtrl_up.RefreshUpData(gachaDetail.characterFive, isCharacter: true);
			layoutTable_up.Reposition();
		}
		else if (gachaDetail.flag == 4)
		{
			GLMisc.SetActive(uiObj_up, in_enable: true);
			GLMisc.SetText(label_upTitle, GLMisc.StringText("UI_Gacha_Memory_Des"));
			uiCtrl_up.RefreshUpData(gachaDetail.characterFive, isCharacter: false);
			layoutTable_up.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_up, in_enable: false);
		}
	}

	public void CB_ClickProbability()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			GLMisc.SetActive(uiObj_pageProbability, in_enable: true);
			GLMisc.SetActive(uiObj_pageRule, in_enable: false);
		});
	}

	public void CB_ClickRule()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			GLMisc.SetActive(uiObj_pageProbability, in_enable: false);
			GLMisc.SetActive(uiObj_pageRule, in_enable: true);
		});
	}

	private string GetPercentText(int in_percent, int star)
	{
		string result = GLMisc.StringText("UI_GachaDetailText11", star.ToString(), ((float)in_percent / 100f).ToString("f2"));
		if (star == 5)
		{
			result = GLMisc.StringText("UI_GachaDetailText14", ((float)in_percent / 100f).ToString("f2"));
		}
		return result;
	}
}

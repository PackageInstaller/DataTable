using System;
using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PopVIPCardShowPanelController : APanelController
{
	private enum LanguageID
	{
		WeekTimeDesc = 8193,
		MoonTimeDesc = 8192
	}

	private ModelVIP _modelVIP;

	private MonoPopVIPCardShowPanelController monoData;

	protected override void OnOpen()
	{
		if (_modelVIP == null)
		{
			_modelVIP = ModelFacade4All.GetModel<ModelVIP>();
		}
		_modelVIP.Req_SetWeekMonthCardInfo();
		RefreshUI();
	}

	private void RefreshUI()
	{
		bool flag = false;
		bool flag2 = false;
		long vIPEndTimeDiff = GetVIPEndTimeDiff(VIPCardIds.Weekly);
		if (vIPEndTimeDiff > 0)
		{
			flag = true;
			string text = string.Format(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageID.WeekTimeDesc)), "<color=#00ffd8>" + UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(vIPEndTimeDiff)) + "</color>");
			monoData.txtWeekDesc.SetText(text);
		}
		UIUtils.SetActive(monoData.txtWeekDesc.gameObject, flag);
		long vIPEndTimeDiff2 = GetVIPEndTimeDiff(VIPCardIds.Monthly);
		if (vIPEndTimeDiff2 > 0)
		{
			flag2 = true;
			string text2 = string.Format(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageID.MoonTimeDesc)), "<color=#ff89f8>" + UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(vIPEndTimeDiff2)) + "</color>");
			monoData.txtMoonDesc.SetText(text2);
		}
		UIUtils.SetActive(monoData.txtMoonDesc.gameObject, flag2);
		Animation component = monoData.Root.GetComponent<Animation>();
		if (flag & flag2)
		{
			component.Play("Ani_PopVIPCardShowPanelController_WeekMoonShow");
		}
		else if (flag)
		{
			component.Play("Ani_PopVIPCardShowPanelController_WeekShow");
		}
		else if (flag2)
		{
			component.Play("Ani_PopVIPCardShowPanelController_MoonShow");
		}
	}

	private long GetVIPEndTimeDiff(VIPCardIds id)
	{
		long vIPEndTime = _modelVIP.GetVIPEndTime(id);
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		return vIPEndTime - serverTimeStampMs;
	}

	private void OnBtnReceiveClick()
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (GetVIPEndTimeDiff(VIPCardIds.Weekly) > 0)
		{
			MonthlyWeeklyCard monthlyWeeklyCard = PbConfigManager.GetTables().TbMonthlyWeeklyCard.Get(2);
			if (monthlyWeeklyCard != null)
			{
				foreach (KeyValuePair<int, int> everdayreward in monthlyWeeklyCard.Everdayrewards)
				{
					model.AddItemPopShow(everdayreward.Key, everdayreward.Value);
				}
			}
		}
		if (GetVIPEndTimeDiff(VIPCardIds.Monthly) > 0)
		{
			MonthlyWeeklyCard monthlyWeeklyCard2 = PbConfigManager.GetTables().TbMonthlyWeeklyCard.Get(1);
			if (monthlyWeeklyCard2 != null)
			{
				foreach (KeyValuePair<int, int> everdayreward2 in monthlyWeeklyCard2.Everdayrewards)
				{
					model.AddItemPopShow(everdayreward2.Key, everdayreward2.Value);
				}
			}
		}
		model.CheckQueuePopShow();
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPopVIPCardShowPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnReceive.onClick.AddListener(OnBtnReceiveClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnReceive.onClick.RemoveListener(OnBtnReceiveClick);
	}
}

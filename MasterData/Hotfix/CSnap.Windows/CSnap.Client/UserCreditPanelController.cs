using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserCreditPanelController : APanelController
{
	private enum LanguageId
	{
		NotEnough = 110183,
		LowLevel = 110181,
		HighLevel = 110182
	}

	private MonoUserCreditPanelController monoData;

	private ModelReputation modelReputation;

	private int lowlevelLanguageId = 33492;

	protected override void OnOpen()
	{
		modelReputation = ModelFacade4Lobby.GetModel<ModelReputation>();
		RefreshUI();
		modelReputation.ReqQueryFirst();
		Signals.Get<UpdateUserCreditPanel>().AddListener(RefreshUI);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateUserCreditPanel>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI()
	{
		monoData.btnTask.gameObject.SetActive(value: false);
		monoData.listRewardInfo.IdleAll();
		List<CreditReward> dataList = PbConfigManager.GetTables().TbCreditReward.DataList;
		int num = 80;
		int num2 = modelReputation.GetUserReputationScore() / 100;
		monoData.goCreditGood.SetActive(num2 >= num);
		monoData.goCreditLow.SetActive(num2 < num);
		monoData.txtGoodLevel.SetText(num2.ToString());
		monoData.txtLowLevel.SetText(num2.ToString());
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).Reward.Count == 0)
			{
				continue;
			}
			GameObject gameObject = monoData.listRewardInfo.AddListItem();
			List<RewardData> list = new List<RewardData>();
			foreach (KeyValuePair<int, int> item2 in dataList.get_Item(i).Reward)
			{
				RewardData item = new RewardData((uint)item2.Key, item2.Value);
				list.Add(item);
			}
			gameObject.GetComponent<UserCreditItem>().SetData(dataList.get_Item(i).Id, list, i != dataList.Count - 1);
		}
		CheckUserLimit();
	}

	private void CheckUserLimit()
	{
		int userReputationScore = modelReputation.GetUserReputationScore();
		monoData.txtCreditInfo.gameObject.SetActive(value: false);
		foreach (CreditReward data in PbConfigManager.GetTables().TbCreditReward.DataList)
		{
			if (userReputationScore > data.ScoreRange.get_Item(1) || data.Limit.Count <= 0)
			{
				continue;
			}
			monoData.txtCreditInfo.gameObject.SetActive(value: true);
			CreditBehaviorLimit creditBehaviorLimit = PbConfigManager.GetTables().TbCreditBehaviorLimit.Get(data.Limit.get_Item(0));
			string language = LocalizationManager.Instance.GetLanguage((ulong)lowlevelLanguageId);
			string text = LocalizationManager.Instance.GetLanguage((ulong)creditBehaviorLimit.Describe);
			if (data.Limit.Count > 1)
			{
				for (int i = 1; i < data.Limit.Count; i++)
				{
					CreditBehaviorLimit creditBehaviorLimit2 = PbConfigManager.GetTables().TbCreditBehaviorLimit.Get(data.Limit.get_Item(i));
					string language2 = LocalizationManager.Instance.GetLanguage((ulong)creditBehaviorLimit2.Describe);
					text = text + "," + language2;
				}
			}
			monoData.txtCreditInfo.text = string.Format(language, data.ScoreRange.get_Item(1) / 100, text);
			break;
		}
	}

	private void OnBtnRulesClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowFunctionDescribe(101);
	}

	private void OnBtnDetailClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("UserCreditQueryPopPanelController");
	}

	private void OnBtnTaskClick()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserCreditPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnRules.onClick.AddListener(OnBtnRulesClick);
		monoData.btnDetail.onClick.AddListener(OnBtnDetailClick);
		monoData.btnTask.onClick.AddListener(OnBtnTaskClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnRules.onClick.RemoveListener(OnBtnRulesClick);
		monoData.btnDetail.onClick.RemoveListener(OnBtnDetailClick);
		monoData.btnTask.onClick.RemoveListener(OnBtnTaskClick);
	}
}

using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserCreditItem : AUIItemView
{
	private MonoUserCreditItem monoData;

	private int _curId;

	private List<GameObject> exReward = new List<GameObject>();

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserCreditItem>();
		}
		GetComponent<UIButton>().onClick.AddListener(ClickEvent);
	}

	protected override void OnClose()
	{
		base.OnClose();
		GetComponent<UIButton>().onClick.RemoveListener(ClickEvent);
	}

	public void SetData(int id, List<RewardData> rewardList, bool showLine)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserCreditItem>();
		}
		foreach (GameObject item in exReward)
		{
			AssetFacade4Lobby.DestroyGameObject(item);
		}
		exReward.Clear();
		monoData.imgLine.gameObject.SetActive(showLine);
		_curId = id;
		int userReputationScore = ModelFacade4Lobby.GetModel<ModelReputation>().GetUserReputationScore();
		CreditReward creditReward = PbConfigManager.GetTables().TbCreditReward.Get(id);
		if (creditReward != null)
		{
			int num = creditReward.ScoreRange.get_Item(0) / 100;
			monoData.goLow.SetActive(userReputationScore / 100 < num);
			string text = $"{num}-{creditReward.ScoreRange.get_Item(1) / 100}";
			monoData.txtLevelGood.SetText(text);
			monoData.txtLevelLow.SetText(text);
			monoData.goLevelGood.SetActive(num >= 80);
			monoData.goLevelLow.SetActive(num < 79);
		}
		if (rewardList.Count > 0)
		{
			monoData.transComItem.GetComponent<ComItem>().ShowItemView((int)rewardList.get_Item(0).id, rewardList.get_Item(0).count);
			ComItem.ItemState itemState = GetItemState();
			monoData.transComItem.GetComponent<ComItem>().SetState(itemState);
			monoData.transComItem.GetComponent<ComItem>().SetClickItemAction(ClickEvent);
			for (int i = 1; i < rewardList.Count; i++)
			{
				GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("ComItem", monoData.transRewardItemList);
				gameObject.GetComponent<ComItem>().ShowItemView((int)rewardList.get_Item(i).id, rewardList.get_Item(i).count);
				ComItem.ItemState itemState2 = GetItemState();
				gameObject.GetComponent<ComItem>().SetState(itemState2);
				gameObject.GetComponent<ComItem>().SetClickItemAction(ClickEvent);
				exReward.Add(gameObject);
			}
		}
	}

	private ComItem.ItemState GetItemState()
	{
		ModelReputation model = ModelFacade4Lobby.GetModel<ModelReputation>();
		int userReputationScore = model.GetUserReputationScore();
		int num = PbConfigManager.GetTables().TbCreditReward.Get(_curId).ScoreRange.get_Item(0);
		if (!model.CheckCanGetReward(_curId))
		{
			return ComItem.ItemState.Received;
		}
		if (userReputationScore < num)
		{
			return ComItem.ItemState.Normal;
		}
		return ComItem.ItemState.CanReceive;
	}

	private void ClickEvent()
	{
		ModelReputation model = ModelFacade4Lobby.GetModel<ModelReputation>();
		int userReputationScore = model.GetUserReputationScore();
		CreditReward creditReward = PbConfigManager.GetTables().TbCreditReward.Get(_curId);
		if (creditReward != null)
		{
			int num = creditReward.ScoreRange.get_Item(0);
			if (userReputationScore >= num && model.CheckCanGetReward(_curId))
			{
				model.Req_GainReward(_curId);
			}
			else
			{
				monoData.transComItem.GetComponent<ComItem>().DefaultCallback();
			}
		}
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RechargeRebateSelectUIController : UIControllerBase
{
	public Action<int> ActionOnSelectReward;

	public Action ActionOnCancel;

	private bool m_missionComplete;

	private int m_selectedRewardId = -1;

	private readonly List<RechargeRebateItemUIController> m_itemIconUICtrls = new List<RechargeRebateItemUIController>();

	private readonly GameObjectPool<RechargeRebateItemUIController> m_itemPool = new GameObjectPool<RechargeRebateItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCancel;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnConfirm;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_btnConfirmState;

	[AutoBind("./Detail/ItemInfo/ScrollRect/ViewPort/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemProto;

	[AutoBind("./Detail/ItemInfo/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProtoRoot;

	[AutoBind("./Detail/ItemInfo/TopUpText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./Detail/BGImages/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnCancel.AddClickListener(OnCancel);
		m_btnConfirm.AddClickListener(OnConfirm);
		m_itemPool.Setup(m_itemProto, m_itemProtoRoot);
	}

	public void Show(int _1, EmbedMissionInfoForClient _1)
	{
		ConfigDataRechargeRebatesMultiRewardsInfo configDataRechargeRebatesMultiRewardsInfo = ConfigDataLoader.Instance.GetConfigDataRechargeRebatesMultiRewardsInfo(_1);
		if (configDataRechargeRebatesMultiRewardsInfo == null)
		{
			Debug.LogError("RechargeRebatesMultiRewardsInfo is null: " + _1);
			return;
		}
		m_itemIconUICtrls.Clear();
		m_selectedRewardId = (configDataRechargeRebatesMultiRewardsInfo.MultiRewards.Contains(m_selectedRewardId) ? m_selectedRewardId : (-1));
		string[] array = configDataRechargeRebatesMultiRewardsInfo.RewardTitles.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		m_itemPool.Deactive();
		for (int i = 0; i < configDataRechargeRebatesMultiRewardsInfo.MultiRewards.Count; i++)
		{
			int num = configDataRechargeRebatesMultiRewardsInfo.MultiRewards.get_Item(i);
			RechargeRebateItemUIController rechargeRebateItemUIController = m_itemPool.Allocate();
			string text = ((i < array.Length) ? array[i] : string.Empty);
			rechargeRebateItemUIController.FillInfo(num, text);
			bool flag = CanSelfSkinBoxOpen(rechargeRebateItemUIController.RewardBagItem);
			rechargeRebateItemUIController.UpdateSelectedState(m_selectedRewardId == rechargeRebateItemUIController.DropId, flag);
			rechargeRebateItemUIController.ActionOnRewardSelect = OnRewardClicked;
			m_itemIconUICtrls.Add(rechargeRebateItemUIController);
		}
		string text2 = string.Format(StringTableId.StringTableId_RechargeRebatesProgress.GetString(), (float)_1.Progress / 100f, (float)_1.MaxProgress / 100f);
		m_progressText.SetTextSafely(text2);
		m_missionComplete = _1.Status == OperationalActivityMissionStatus.Completed;
		if (m_btnConfirmState != null)
		{
			bool flag2 = m_missionComplete && configDataRechargeRebatesMultiRewardsInfo.MultiRewards.Contains(m_selectedRewardId);
			m_btnConfirmState.SetToUIStateExtra(flag2 ? "Normal" : "Grey");
		}
		m_titleText.SetTextSafely(configDataRechargeRebatesMultiRewardsInfo.Title);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void Close(Action _1)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private bool CanSelfSkinBoxOpen(BagItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.ItemConfig.FunType == ItemFunType.ItemFunType_SelfTreasureBox || _1.ItemConfig.FunType == ItemFunType.ItemFunType_SelfSkinBox)
		{
			ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(_1.m_itemId);
			if (configDataTreasureBoxItemInfo == null || configDataTreasureBoxItemInfo.Items.IsNullOrEmpty())
			{
				return true;
			}
			return HaveUnGetSkin(configDataTreasureBoxItemInfo.Items, configDataTreasureBoxItemInfo.SelectCount);
		}
		if (_1.ItemConfig.FunType == ItemFunType.ItemFunType_TreasureBox)
		{
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(_1.ItemConfig.FunParams.get_Item(0), list);
			return HaveUnGetSkin(list);
		}
		return true;
	}

	private static bool HaveUnGetSkin(IEnumerable<ItemInfo> _1, int _1 = 1)
	{
		int num = 0;
		int num2 = 0;
		foreach (ItemInfo item in _1)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.ItemId);
			if (configDataItemInfo == null)
			{
				continue;
			}
			if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
			{
				return true;
			}
			if (configDataItemInfo.ItemType != ItemType.ItemType_CharacterSkin || configDataItemInfo.FunType != ItemFunType.ItemFunType_AddCharacterSkin)
			{
				continue;
			}
			ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataItemInfo.FunParams.get_Item(0));
			if (configDataCharacterSkinInfo != null)
			{
				num++;
				if (GameStaticVar.gamePlayer._0024CMD(configDataCharacterSkinInfo.ID))
				{
					num2++;
				}
			}
		}
		return num - num2 >= _1;
	}

	private void OnConfirm()
	{
		if (m_missionComplete && m_selectedRewardId > 0 && ActionOnSelectReward != null)
		{
			ActionOnSelectReward(m_selectedRewardId);
		}
	}

	private void OnCancel()
	{
		if (ActionOnCancel != null)
		{
			ActionOnCancel();
		}
	}

	private void OnRewardClicked(RechargeRebateItemUIController _1)
	{
		if (!_1.CanSelect)
		{
			if (_1.RewardBagItem.ItemConfig.FunType == ItemFunType.ItemFunType_SelfTreasureBox || _1.RewardBagItem.ItemConfig.FunType == ItemFunType.ItemFunType_SelfSkinBox)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SelfSkinBoxAlreadyGetTip);
			}
			else if (_1.RewardBagItem.ItemConfig.FunType == ItemFunType.ItemFunType_TreasureBox)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SelectBoxSkinNotGetTip);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyGetTip);
			}
			return;
		}
		foreach (RechargeRebateItemUIController itemIconUICtrl in m_itemIconUICtrls)
		{
			itemIconUICtrl.UpdateSelectedState(itemIconUICtrl.DropId == _1.DropId, itemIconUICtrl.CanSelect);
		}
		m_selectedRewardId = _1.DropId;
		m_btnConfirmState.SetToUIStateExtra(m_missionComplete ? "Normal" : "Grey");
	}
}

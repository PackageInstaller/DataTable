using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassPurchaseAdvanceItemUIController : BattlePassPurchaseItemUIController
{
	protected GameObjectPool<BattlePassRewardPreviewItemUIController> m_advanceObjectPool = new GameObjectPool<BattlePassRewardPreviewItemUIController>();

	[AutoBind("./Detail/GetPanelScrollView/Viewport/Content/GetGoods01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_advanceItemContent;

	[AutoBind("./Detail/GetPanelScrollView/Viewport/Content/GetGoods01/Item01", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_advanceItem;

	[AutoBind("./Detail/GetPanelScrollView/Viewport/Content/GetPanel_02/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalItemContent;

	[AutoBind("./Detail/GetPanelScrollView/Viewport/Content/GetPanel_02/Content/Item01", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_normalItem;

	[AutoBind("./Detail/OldValueBar/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_originalCost;

	[AutoBind("./Detail/OldValueBar", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_originalCostRoot;

	[AutoBind("./Detail/TipsGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_tipsButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<BattlePassRewardPreviewItemUIController>(m_normalItem);
		m_objectPool.Setup(m_normalItem, m_normalItemContent);
		GameObjectUtility.AddControllerToGameObject<BattlePassRewardPreviewItemUIController>(m_advanceItem);
		m_advanceObjectPool.Setup(m_advanceItem, m_advanceItemContent);
	}

	protected override void UpdateBoughtGroup()
	{
		if (!BattlePassUtil.IsActivationBought(m_giftId) && !BattlePassUtil.IsAdvancePassActivated(BattlePassUtil.GetCurBattlePassId()))
		{
			string realMoneySymbol = BattlePassUtil.GetRealMoneySymbol(m_giftId);
			double showPrice = BattlePassUtil.GetShowPrice(m_giftId);
			m_gottenGroup.SetActiveSafely(p2: false);
			m_purchaseButton.SetActiveSafely(p2: true);
			m_purchaseButtonStateCtrl.SetToUIStateExtra("Cash");
			m_valueText.text = string.Format("{0}{1}", realMoneySymbol, showPrice.ToString("0.##"));
			double advanceOrginalPrice = BattlePassUtil.GetAdvanceOrginalPrice();
			if (m_isAdvanceActivation && showPrice < advanceOrginalPrice)
			{
				m_originalCostRoot.SetActiveSafely(p2: true);
				m_originalCost.text = string.Format("{0}{1}", realMoneySymbol, advanceOrginalPrice.ToString("0.##"));
			}
			else
			{
				m_originalCostRoot.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_gottenGroup.SetActiveSafely(p2: true);
			m_purchaseButton.SetActiveSafely(p2: false);
			m_originalCostRoot.SetActiveSafely(p2: false);
		}
	}

	protected override void UpdateShowItems()
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(m_battlePassId);
		ConfigDataBattlePassActivationShowInfo configDataBattlePassActivationShowInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(configDataBattlePassInfo.NormalActivationShowID);
		List<ItemInfo> list = new List<ItemInfo>();
		list.AddRange(configDataBattlePassActivationShowInfo.AdvanceActivitionReward);
		m_objectPool.Deactive();
		for (int i = 0; i < list.Count; i++)
		{
			bool p = false;
			BattlePassRewardPreviewItemUIController battlePassRewardPreviewItemUIController = m_objectPool.Allocate(out p);
			if (p)
			{
				battlePassRewardPreviewItemUIController.Init();
			}
			battlePassRewardPreviewItemUIController.UpdateItem(list.get_Item(i));
		}
		list.Clear();
		list.AddRange(m_giftShowInfo.AdvanceActivitionReward);
		m_advanceObjectPool.Deactive();
		for (int j = 0; j < list.Count; j++)
		{
			bool p2 = false;
			BattlePassRewardPreviewItemUIController battlePassRewardPreviewItemUIController2 = m_advanceObjectPool.Allocate(out p2);
			if (p2)
			{
				battlePassRewardPreviewItemUIController2.Init();
			}
			battlePassRewardPreviewItemUIController2.UpdateItem(list.get_Item(j));
		}
		m_tipsButton.SetActiveSafely(p2: false);
		if (BattlePassUtil.CanShowBugLevelTip())
		{
			m_tipsButton.SetActiveSafely(p2: true);
		}
	}
}

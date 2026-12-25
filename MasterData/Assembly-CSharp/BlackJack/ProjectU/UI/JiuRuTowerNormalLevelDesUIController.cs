using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerNormalLevelDesUIController : JiuRuTowerLevelDescBaseUIController
{
	private GameObjectPool<RewardPreviewPanelItemUIController> m_gameObjectPool = new GameObjectPool<RewardPreviewPanelItemUIController>();

	[AutoBind("./Detail/ItemGetGroup/ScrollView/Viewport/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemContent;

	[AutoBind("./Detail/ItemGetGroup/ScrollView/Viewport/IconGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/ItemGetGroup/TongGuanImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clearTip;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<RewardPreviewPanelItemUIController>(m_itemDummy);
		m_gameObjectPool.Setup(m_itemDummy, m_itemContent);
		m_itemDummy.SetActiveSafely(p2: false);
	}

	public void UpdatePanel(int p1, JiuruTowerType p2)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p1);
		UpdatePanel(p1, configDataJiuruTowerLevelInfo.NameStrKey, configDataJiuruTowerLevelInfo.BattleSceneId, p2, JiuRuTowerUtil.GetVisibleAffixIdList(configDataJiuruTowerLevelInfo.AffixIdList), configDataJiuruTowerLevelInfo.EnergyCost);
		m_gameObjectPool.Deactive();
		if (!JiuRuTowerUtil.IsLevelClear(p1))
		{
			foreach (ItemInfo item in JiuRuTowerUtil.GetLevelReward(p1))
			{
				RewardPreviewPanelItemUIController rewardPreviewPanelItemUIController = m_gameObjectPool.Allocate(out var p3);
				if (p3)
				{
					rewardPreviewPanelItemUIController.RegisterDefaultItemClick();
				}
				rewardPreviewPanelItemUIController.SetItemInfo(item);
			}
			foreach (ItemInfo item2 in JiuRuTowerUtil.GetLevelRandomReward(p1))
			{
				RewardPreviewPanelItemUIController rewardPreviewPanelItemUIController2 = m_gameObjectPool.Allocate(out var p4);
				if (p4)
				{
					rewardPreviewPanelItemUIController2.RegisterDefaultItemClick();
				}
				rewardPreviewPanelItemUIController2.SetItemInfo(item2, p2: false);
			}
			m_clearTip.SetActiveSafely(p2: false);
		}
		else
		{
			m_clearTip.SetActiveSafely(p2: true);
		}
	}
}

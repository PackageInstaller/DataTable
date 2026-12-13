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
		m_itemDummy.SetActiveSafely(_1: false);
	}

	public void UpdatePanel(int _1, JiuruTowerType _1)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		UpdatePanel(_1, configDataJiuruTowerLevelInfo.NameStrKey, configDataJiuruTowerLevelInfo.BattleSceneId, _1, JiuRuTowerUtil.GetVisibleAffixIdList(configDataJiuruTowerLevelInfo.AffixIdList), configDataJiuruTowerLevelInfo.EnergyCost);
		m_gameObjectPool.Deactive();
		if (!JiuRuTowerUtil.IsLevelClear(_1))
		{
			foreach (ItemInfo item in JiuRuTowerUtil.GetLevelReward(_1))
			{
				RewardPreviewPanelItemUIController rewardPreviewPanelItemUIController = m_gameObjectPool.Allocate(out var _2);
				if (_2)
				{
					rewardPreviewPanelItemUIController.RegisterDefaultItemClick();
				}
				rewardPreviewPanelItemUIController.SetItemInfo(item);
			}
			foreach (ItemInfo item2 in JiuRuTowerUtil.GetLevelRandomReward(_1))
			{
				RewardPreviewPanelItemUIController rewardPreviewPanelItemUIController2 = m_gameObjectPool.Allocate(out var _3);
				if (_3)
				{
					rewardPreviewPanelItemUIController2.RegisterDefaultItemClick();
				}
				rewardPreviewPanelItemUIController2.SetItemInfo(item2, _1: false);
			}
			m_clearTip.SetActiveSafely(_1: false);
		}
		else
		{
			m_clearTip.SetActiveSafely(_1: true);
		}
	}
}

using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationResidentRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_rewardItemCtrl;

	private CommonUIStateController m_rewardStateCtrl;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bubbleStateCtrl;

	[AutoBind("./BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./BubbleGroup/OneItem/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_singleBossImage;

	[AutoBind("./BubbleGroup/OneItem/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_singleBossLevelText;

	[AutoBind("./BubbleGroup/ItemGroup/Group1/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_multiBossImage1;

	[AutoBind("./BubbleGroup/ItemGroup/Group2/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_multiBossImage2;

	[AutoBind("./BubbleGroup/ItemGroup/Group3/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_multiBossImage3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController.CreateItemIcon(m_itemRoot.transform, null);
	}

	public void Init()
	{
		m_rewardItemCtrl = m_itemRoot.GetComponentInChildren<CommonItemIconUIController>();
		m_rewardItemCtrl.RegisterDefaultItemClick();
		if (m_rewardItemCtrl != null)
		{
			m_rewardStateCtrl = m_rewardItemCtrl.gameObject.GetComponent<CommonUIStateController>();
		}
	}

	public void UpdateItem(int p1, int p2)
	{
		ConfigDataGDTribulationResidentRewardInfo configDataGDTribulationResidentRewardInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationResidentRewardInfo(p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationResidentRewardInfo.RewardItemId);
		m_rewardItemCtrl.SetItemInfo(configDataItemInfo);
		if (m_rewardStateCtrl != null)
		{
			m_rewardStateCtrl.SetToUIStateExtra(GDTribulationMainUtil.IsResidentRewardGet(p1, p2) ? "Complete" : "Normal");
		}
		m_nameText.SetTextSafely(configDataItemInfo.ItemName);
		m_descText.SetTextSafely(configDataGDTribulationResidentRewardInfo.Desc);
		if (configDataGDTribulationResidentRewardInfo.BindLevelList.Count > 0)
		{
			m_bubbleStateCtrl.SetActiveSafely(p2: true);
			m_bubbleStateCtrl.SetToUIStateExtra((configDataGDTribulationResidentRewardInfo.BindLevelList.Count > 1) ? "Group" : "One");
			m_bgStateCtrl.SetToUIStateExtra((configDataGDTribulationResidentRewardInfo.BindLevelList.Count > 1) ? "Pink" : "Common");
			if (configDataGDTribulationResidentRewardInfo.BindLevelList.Count > 1)
			{
				List<Image> list = new List<Image>();
				list.Add(m_multiBossImage1);
				list.Add(m_multiBossImage2);
				list.Add(m_multiBossImage3);
				for (int i = 0; i < list.Count; i++)
				{
					if (i < configDataGDTribulationResidentRewardInfo.BindLevelList.Count)
					{
						list.get_Item(i).SetActiveSafely(p2: true);
						list.get_Item(i).sprite = GetBossImage(configDataGDTribulationResidentRewardInfo.BindLevelList.get_Item(i));
					}
					else
					{
						list.get_Item(i).SetActiveSafely(p2: false);
					}
				}
			}
			else
			{
				m_singleBossImage.sprite = GetBossImage(configDataGDTribulationResidentRewardInfo.BindLevelList.GetValueSafely(0, 0));
				m_singleBossLevelText.SetTextSafely(configDataGDTribulationResidentRewardInfo.Level);
			}
		}
		else
		{
			m_bgStateCtrl.SetToUIStateExtra("Common");
			m_bubbleStateCtrl.SetActiveSafely(p2: false);
		}
	}

	private Sprite GetBossImage(int p1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1);
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			return AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeBattleInfo(p1).CricleResPath);
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			return AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(p1).CricleResPath);
		}
		return null;
	}
}

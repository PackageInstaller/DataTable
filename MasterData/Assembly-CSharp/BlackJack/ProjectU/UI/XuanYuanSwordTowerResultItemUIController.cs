using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerResultItemUIController : UIControllerBase
{
	public enum EState
	{

	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numText;

	[AutoBind("./Quailty", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_qualityImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView()
	{
	}

	public void UpdateViewByLimiterId(int p1)
	{
		bool flag = false;
		ConfigDataClimbTowerLimitatorInfo configDataClimbTowerLimitatorInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerLimitatorInfo(p1);
		if (configDataClimbTowerLimitatorInfo != null)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataClimbTowerLimitatorInfo.Param);
			if (configDataBattleAssistInfo != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
				flag = m_iconImage.sprite != null;
			}
		}
		m_iconImage.enabled = flag;
		m_numText.enabled = false;
	}

	public void UpdateViewByTreasure(ClimbTowerTreasureCardInfo p1)
	{
		bool flag = false;
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(p1.TreasureId);
		if (configDataClimbTowerTreasureCardInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataClimbTowerTreasureCardInfo.Icon);
			m_numText.text = p1.TreasureCount.ToString();
			flag = m_iconImage.sprite != null;
			Rarity rarity = GetRarity(configDataClimbTowerTreasureCardInfo);
			ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)rarity);
			if (configDataRarityInfo != null)
			{
				m_qualityImage.sprite = AssetUtility.GetSprite(configDataRarityInfo.CirclePath);
			}
		}
		m_iconImage.enabled = flag;
		m_numText.enabled = true;
	}

	public void UpdateViewByTalent(int p1)
	{
		bool flag = false;
		int p2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ClimbTowerTalentItemID);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		if (configDataItemInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_numText.text = p1.ToString();
			flag = m_iconImage.sprite != null;
			ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)configDataItemInfo.Rarity);
			if (configDataRarityInfo != null)
			{
				m_qualityImage.sprite = AssetUtility.GetSprite(configDataRarityInfo.CirclePath);
			}
		}
		m_iconImage.enabled = flag;
		m_numText.enabled = true;
	}

	public void SetState(EState p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1), p2, p3, p4);
	}

	private Rarity GetRarity(ConfigDataClimbTowerTreasureCardInfo p1)
	{
		return p1.Rarity switch
		{
			1 => Rarity.Rarity_R, 
			2 => Rarity.Rarity_SR, 
			3 => Rarity.Rarity_SSR, 
			_ => Rarity.Rarity_None, 
		};
	}

	private string GetStateName(EState p1)
	{
		return string.Empty;
	}
}

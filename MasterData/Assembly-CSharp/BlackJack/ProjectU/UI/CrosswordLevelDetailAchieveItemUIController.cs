using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordLevelDetailAchieveItemUIController : UIControllerBase
{
	private int m_levelId;

	private int m_achievementId;

	private List<ItemInfo> m_rewardIList = new List<ItemInfo>();

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TextScroll/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ItemGroup/Item1/FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wordText1;

	[AutoBind("./ItemGroup/Item2/FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wordText2;

	[AutoBind("./ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wordStateCtrl1;

	[AutoBind("./ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wordStateCtrl2;

	[AutoBind("./ItemGroup/Item3/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./ItemGroup/Item3/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCounText;

	[AutoBind("./ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemStateCtrl;

	[AutoBind("./ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	public void Init()
	{
		m_rewardButton.onClick.RemoveListener(OnRewardButtonClick);
		m_rewardButton.onClick.AddListener(OnRewardButtonClick);
	}

	public void UpdateItem(int _1, CrosswordUnlockInfo _1)
	{
		m_levelId = _1;
		m_achievementId = _1.AchieveId;
		m_rewardIList.Clear();
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(m_achievementId);
		ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(_1);
		UIUtility.AddItemInfoToListByDropGroup(configDataBattleAchievementInfo.Reward, m_rewardIList);
		m_titleText.SetTextSafely(configDataBattleAchievementInfo.Name);
		m_descText.SetTextSafely(configDataBattleAchievementInfo.Desc);
		ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(_1.Word1);
		ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo2 = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(_1.Word2);
		if (configDataCrosswordDictionaryInfo != null)
		{
			m_wordText1.SetTextSafely(configDataCrosswordDictionaryInfo.WordStr);
		}
		if (configDataCrosswordDictionaryInfo2 != null)
		{
			m_wordText2.SetTextSafely(configDataCrosswordDictionaryInfo2.WordStr);
		}
		if (m_rewardIList != null && m_rewardIList.Count > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_rewardIList.get_Item(0).ItemId);
			m_itemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_itemCounText.SetTextSafely(m_rewardIList.get_Item(0).Count);
		}
		bool flag = AchievementUtility.IsAchievementCompleted(m_achievementId);
		m_wordStateCtrl1.SetToUIStateExtra(flag ? "Got" : "Normal");
		m_wordStateCtrl2.SetToUIStateExtra(flag ? "Got" : "Normal");
		m_itemStateCtrl.SetToUIStateExtra(flag ? "Got" : "Normal");
	}

	private void OnRewardButtonClick()
	{
		if (m_rewardIList != null && m_rewardIList.Count > 0)
		{
			CommonUITask.Instance.ShowItemDescView(m_rewardIList.get_Item(0).ItemType, m_rewardIList.get_Item(0).ItemId, m_rewardButton.gameObject);
		}
	}
}

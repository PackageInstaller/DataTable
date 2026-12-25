using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BotGamePopularityWinnerPageUIController : UIControllerBase
{
	[AutoBind("./Season", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonRoot;

	[AutoBind("./Season/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_seasonText;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardText;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_getPathText;

	[AutoBind("./Detail/State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_winnerState;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Detail/Ways", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_getPath;

	[AutoBind("./Detail/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_nameplateRoot;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_avatar;

	[AutoBind("./Detail/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_headFrameRoot;

	private Sprite m_blankAvatar;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blankAvatar = m_avatar.sprite;
	}

	public void ShowPage(BotGamePopularityWinnerInfo p1, bool p2)
	{
		m_seasonRoot.SetActiveSafely(p1 != null);
		m_content.SetActiveSafely(p1 != null);
		if (p1 != null)
		{
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p1.EntryId);
			ConfigDataItemInfo popularityRewardItem = BotGameUtility.GetPopularityRewardItem(configDataBotGameEntryInfo);
			bool flag = !p2 && !string.IsNullOrEmpty(p1.UserId);
			m_seasonText.SetTextSafely(configDataBotGameEntryInfo.DisplaySeasonId);
			StringTableId p3 = ((configDataBotGameEntryInfo.GameModeType == BotGameGameModeType.BotGameGameModeType_OldWorld) ? StringTableId.StringTableId_BotGameBetRewardTip1 : StringTableId.StringTableId_BotGameBetRewardTip0);
			m_getPathText.SetTextSafely(string.Format(p3.GetString(), UIUtility.GetChineseNumbers(configDataBotGameEntryInfo.DisplaySeasonId)));
			m_rewardText.SetTextSafely(UIUtility.GetItemName(popularityRewardItem.ID, ItemType.ItemType_Item));
			m_nameText.SetTextSafely(flag ? p1.Name : string.Empty);
			m_winnerState.SetToUIStateExtra(flag ? "NameTag" : "None");
			m_getPath.SetActiveSafely(p2);
			int p4 = ((popularityRewardItem.FunType == ItemFunType.ItemFunType_AddFrame && popularityRewardItem.FunParams.Count > 0) ? popularityRewardItem.FunParams.get_Item(0) : 0);
			m_avatar.sprite = (flag ? (AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(p1.HeadIcon)) ?? m_blankAvatar) : m_blankAvatar);
			UIUtility.SetPlayerHeadFrame(m_headFrameRoot, p4);
			UIUtility.SetPlayerNameplate(m_nameplateRoot, flag ? p1.EquipTitleId : 0);
		}
	}
}

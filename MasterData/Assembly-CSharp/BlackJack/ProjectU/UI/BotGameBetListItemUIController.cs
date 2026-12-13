using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBetListItemUIController : UIControllerBase
{
	private string m_userId;

	private GameObjectPool<BotGameBetListBadgeSimpleItemUIController> m_badgeItemPool = new GameObjectPool<BotGameBetListBadgeSimpleItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./HeadGroup/CharBgImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_rarityImage;

	[AutoBind("./Detail/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./Detail/Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_botText;

	[AutoBind("./Detail/Force", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_botRoot;

	[AutoBind("./Detail/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_missionImage;

	[AutoBind("./Detail/DeatilButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailButton;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeRoot;

	[AutoBind("./Detail/ScrollView/Viewport/Content/Badge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeItem;

	public event Action<string> EventOnDetailButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_detailButton", OnDetailButtonClick);
		GameObjectUtility.AddControllerToGameObject<BotGameBetListBadgeSimpleItemUIController>(m_badgeItem);
		m_badgeItemPool.Setup(m_badgeItem, m_badgeRoot);
		m_badgeItem.SetActiveSafely(_1: false);
	}

	public void UpdateItem(int _1, string _1, UserSummary _1, BotGameDisplayInfo _1, int _1)
	{
		m_userId = _1;
		UIUtility.SetPlayerHead(_1, m_charImage, m_rarityImage, m_frameImage, _1: false);
		m_nameText.text = _1.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.EquipTitleId);
		m_levelText.SetTextSafely(_1.Level);
		m_botRoot.SetActiveSafely(_1 > 0);
		m_botText.SetTextSafely(_1);
		List<int> botGameDisPlayJoinModeSortIdList = BotGameUtility.GetBotGameDisPlayJoinModeSortIdList(_1);
		m_badgeItemPool.Deactive();
		int num = 0;
		foreach (int item in botGameDisPlayJoinModeSortIdList)
		{
			ConfigDataLoader.Instance.GetConfigDataBotGameJoinModeInfo(item);
			List<int> botGameJoinModeInfoRankKeyList = BotGameUtility.GetBotGameJoinModeInfoRankKeyList(_1.JoinModeInfos.get_Item(item));
			for (int i = 0; i < botGameJoinModeInfoRankKeyList.Count; i++)
			{
				if (num >= 16)
				{
					break;
				}
				int botGameJoinModeResId = BotGameUtility.GetBotGameJoinModeResId(item, botGameJoinModeInfoRankKeyList.get_Item(i));
				m_badgeItemPool.Allocate().UpdateItem(botGameJoinModeResId);
				num++;
			}
			if (num >= 16)
			{
				break;
			}
		}
		m_stateCtrl.SetToUIStateExtra((num > 0) ? "Normal" : "None");
		List<int> list = new List<int>();
		list.AddRange(_1.MissionTitles);
		list.Sort((int num2, int num3) =>
		{
			ConfigDataBotGameMissionInfo configDataBotGameMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(num2);
			return ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(num3).TitleWeight - configDataBotGameMissionInfo2.TitleWeight;
		});
		ConfigDataBotGameMissionInfo configDataBotGameMissionInfo = ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(list.GetValueSafely(0, 0));
		m_missionImage.SetActiveSafely(configDataBotGameMissionInfo != null);
		if (configDataBotGameMissionInfo != null)
		{
			m_missionImage.sprite = AssetUtility.GetSprite(configDataBotGameMissionInfo.Icon);
		}
		if (GMManager.Instance != null && GMManager.Instance._0024ZNb())
		{
			ShowJoinModeInfoToLog(_1, _1, _1);
		}
	}

	public static void ShowJoinModeInfoToLog(int _1, UserSummary _1, BotGameDisplayInfo _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("下注玩法投注列表信息:  UserId:");
		stringBuilder.Append(_1.UserId);
		stringBuilder.Append(" 用户名:");
		stringBuilder.Append(_1.Name);
		stringBuilder.Append(" 名次:");
		stringBuilder.Append((_1 + 1).ToString());
		stringBuilder.Append(" ");
		List<int> botGameDisPlayJoinModeSortIdList = BotGameUtility.GetBotGameDisPlayJoinModeSortIdList(_1);
		float num = 0f;
		foreach (int item in botGameDisPlayJoinModeSortIdList)
		{
			float num2 = 0f;
			BotGameJoinModeInfo botGameJoinModeInfo = _1.JoinModeInfos.get_Item(item);
			List<int> botGameJoinModeInfoRankKeyList = BotGameUtility.GetBotGameJoinModeInfoRankKeyList(botGameJoinModeInfo, _1: false);
			if (botGameJoinModeInfoRankKeyList.Count <= 0)
			{
				continue;
			}
			stringBuilder.Append("\n             ");
			stringBuilder.Append(" JoinModeId:");
			stringBuilder.Append(item);
			for (int i = 0; i < botGameJoinModeInfoRankKeyList.Count; i++)
			{
				stringBuilder.Append("\n                             ");
				if (botGameJoinModeInfo.P0Rank.ContainsKey(botGameJoinModeInfoRankKeyList.get_Item(i)))
				{
					float num3 = botGameJoinModeInfo.P0Weight.get_Item(botGameJoinModeInfoRankKeyList.get_Item(i));
					num2 += num3;
					num += num3;
					stringBuilder.Append(" RankP0/MultiRankTypes:");
					stringBuilder.Append(botGameJoinModeInfoRankKeyList.get_Item(i));
					stringBuilder.Append(" 排名:");
					stringBuilder.Append(botGameJoinModeInfo.P0Rank.get_Item(botGameJoinModeInfoRankKeyList.get_Item(i)));
					stringBuilder.Append(" 权重:");
					stringBuilder.Append(num3);
				}
			}
			stringBuilder.Append("\n             ");
			stringBuilder.Append(" JoinMode 权重总和:");
			stringBuilder.Append(num2);
		}
		stringBuilder.Append("\n             ");
		stringBuilder.Append(" 全部权重总和:");
		stringBuilder.Append(num);
		Debug.Log(stringBuilder.ToString());
	}

	private void OnDetailButtonClick(UIControllerBase _1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(m_userId);
		}
	}
}

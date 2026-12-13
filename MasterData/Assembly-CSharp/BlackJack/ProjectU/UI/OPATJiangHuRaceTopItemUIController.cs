using System;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJiangHuRaceTopItemUIController : UIControllerBase
{
	private RankingListType m_rankType;

	private int m_param;

	private RankingListPlayerInfo m_playerInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./HeadDummy/HeasdImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./HeadDummy/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Image01/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_serverText;

	[AutoBind("./NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./HeadDummy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_strongCharBtn;

	[AutoBind("./LevelNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	public event Action<RankingListPlayerInfo> EventOnUpdateInfo;

	public void Init(RankingListType _1, int _1)
	{
		m_rankType = _1;
		m_param = _1;
		m_strongCharBtn.onClick.RemoveListener(OnPlayerStrongCharClickCb);
		m_strongCharBtn.onClick.AddListener(OnPlayerStrongCharClickCb);
	}

	public void UpdateItem()
	{
		if (m_rankType == RankingListType.RankingListType_None)
		{
			UpdateLevelName();
			if (EventOnUpdateInfo != null)
			{
				EventOnUpdateInfo(null);
			}
			return;
		}
		UpdateInfo();
		CommonActivityRankUITask.SendRankingListReq(m_rankType, m_param, (bool flag) =>
		{
			if (flag)
			{
				RankingListInfo rankingListInfo = null;
				string text = RankingListHelper._0024vkb(m_rankType, m_param);
				rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
				if (rankingListInfo != null)
				{
					UpdateInfo(rankingListInfo.PlayerList.FirstOrDefault());
				}
			}
		});
	}

	private void UpdateInfo(RankingListPlayerInfo _1 = null)
	{
		m_playerInfo = _1;
		UpdateLevelName();
		if (_1 == null)
		{
			m_stateCtrl.SetToUIStateExtra("Empty");
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Normal");
		UIUtility.SetPlayerHead(_1.UserSummary, m_charImage, m_rarityImage, m_frameImage, _1: false);
		m_levelText.text = _1.UserSummary.Level.ToString();
		m_nameText.text = _1.UserSummary.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.UserSummary.EquipTitleId);
		int currChannelIdFromUserId = CommonUtility.GetCurrChannelIdFromUserId(_1.UserSummary.UserId);
		foreach (LoginUIServerInfo.ServerInfo server in LoginUITask.ServerList)
		{
			if (server.m_bornChannelId == currChannelIdFromUserId)
			{
				m_serverText.text = server.m_serverName;
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(99999 - _1.Score);
		stringBuilder.Append(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip));
		m_scoreText.SetTextSafely(stringBuilder.ToString());
		if (EventOnUpdateInfo != null)
		{
			EventOnUpdateInfo(_1);
		}
	}

	private void UpdateLevelName()
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(m_param);
		m_levelNameText.SetTextSafely((configDataCliqueChallengeLevelInfo != null) ? configDataCliqueChallengeLevelInfo.Name : string.Empty);
	}

	private void OnPlayerStrongCharClickCb()
	{
		if (EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(m_playerInfo.UserSummary);
		}
	}
}

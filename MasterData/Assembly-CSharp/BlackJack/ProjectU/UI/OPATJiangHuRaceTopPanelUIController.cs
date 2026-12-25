using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJiangHuRaceTopPanelUIController : UIControllerBase
{
	private ConfigDataCliqueChallengeSMatchInfo m_sMatchInfo;

	private List<OPATJiangHuRaceTopItemUIController> m_topItemList = new List<OPATJiangHuRaceTopItemUIController>();

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	[AutoBind("./NameGroup/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Map/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	public bool IsRankEmpty => m_stateCtrl.CheckCurrentUIState("Empty");

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	public event Action<RankingListPlayerInfo> EventOnTopRankItemUpdate;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_topItemList.Clear();
		foreach (GameObject child in m_rankItemRoot.GetChildren())
		{
			OPATJiangHuRaceTopItemUIController oPATJiangHuRaceTopItemUIController = GameObjectUtility.AddControllerToGameObject<OPATJiangHuRaceTopItemUIController>(child);
			oPATJiangHuRaceTopItemUIController.EventOnUpdateInfo += OnRankItemUpdate;
			oPATJiangHuRaceTopItemUIController.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
			m_topItemList.Add(oPATJiangHuRaceTopItemUIController);
		}
	}

	public void InitPanel(ConfigDataCliqueChallengeSMatchInfo p1)
	{
		m_sMatchInfo = p1;
		if (m_sMatchInfo == null)
		{
			return;
		}
		m_bgImage.sprite = AssetUtility.GetSprite(p1.BgImage);
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)m_sMatchInfo.RacingCliqueType);
		m_titleText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OPATJianghuRaceRankTip), configDataCliqueChallengeCliqueInfo.Name));
		m_titleText2.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OPATJianghuRaceRankDescTip), configDataCliqueChallengeCliqueInfo.Name));
		RankingListType fastRankType = JianghuPracticeUtil.GetFastRankType(m_sMatchInfo.RacingCliqueType);
		List<int> levelListByStoryId = JianghuPracticeUtil.GetLevelListByStoryId((int)m_sMatchInfo.RacingCliqueType, CliqueChallengeMode.CliqueChallengeMode_Challenge);
		for (int i = 0; i < m_topItemList.Count; i++)
		{
			if (levelListByStoryId.Count > i)
			{
				m_topItemList.get_Item(i).Init(fastRankType, levelListByStoryId.get_Item(i));
				m_topItemList.get_Item(i).SetActiveSafely(p2: true);
			}
			else
			{
				m_topItemList.get_Item(i).Init(RankingListType.RankingListType_None, 0);
				m_topItemList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdatePanel()
	{
		m_stateCtrl.SetToUIStateExtra("Empty");
		foreach (OPATJiangHuRaceTopItemUIController topItem in m_topItemList)
		{
			topItem.UpdateItem();
		}
	}

	private void OnRankItemUpdate(RankingListPlayerInfo p1)
	{
		if (p1 != null)
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
		if (EventOnTopRankItemUpdate != null)
		{
			EventOnTopRankItemUpdate(p1);
		}
	}

	private void OnPlayerStrongCharClickCb(UserSummary p1)
	{
		if (EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(p1);
		}
	}
}

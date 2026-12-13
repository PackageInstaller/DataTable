using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeRewardPanelUIController : UIControllerBase
{
	private GameObjectPool<GDTribulationBossChallengeRewardItemUIController> m_rewardItemPool = new GameObjectPool<GDTribulationBossChallengeRewardItemUIController>();

	[AutoBind("./PlayerInfo/ScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./RewardPanel/Prefabs/RewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardObj;

	[AutoBind("./RewardPanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./PlayerInfo/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./PlayerInfo/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./PlayerInfo/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./PlayerInfo/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	public event Action<int> EventOnRewardItemGetButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<GDTribulationBossChallengeRewardItemUIController>(m_rewardObj);
		m_rewardItemPool.Setup(m_rewardObj, m_rewardRoot);
		m_rewardObj.SetActiveSafely(_1: false);
	}

	private void ResetPos()
	{
		Vector3 localPosition = m_rewardRoot.transform.localPosition;
		localPosition.y = 0f;
		m_rewardRoot.transform.localPosition = localPosition;
	}

	public void UpdatePanel(int _1, List<int> _1, bool _1 = false)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(_1);
		UpdatePlayerIcon();
		m_scoreText.SetTextSafely(gDTribulationEntryInfo.BossBattleTotalScoreMax);
		m_rewardItemPool.Deactive();
		int num = 0;
		foreach (int item in _1)
		{
			bool _2 = false;
			GDTribulationBossChallengeRewardItemUIController gDTribulationBossChallengeRewardItemUIController = m_rewardItemPool.Allocate(out _2);
			if (_2)
			{
				gDTribulationBossChallengeRewardItemUIController.Init();
				gDTribulationBossChallengeRewardItemUIController.EventOnGetButtonClick += OnRewardItemGetButtonClick;
			}
			gDTribulationBossChallengeRewardItemUIController.UpdateItem(_1, item, num);
			num++;
		}
		if (_1)
		{
			ResetPos();
		}
	}

	private void UpdatePlayerIcon()
	{
		UserSummary userSummary = GameStaticVar.gamePlayer._0024OSD();
		UIUtility.SetPlayerHead(userSummary, m_charImage, m_rarityImage, m_frameImage, _1: false);
		m_levelText.text = userSummary.Level.ToString();
	}

	private void OnRewardItemGetButtonClick(int _1)
	{
		if (EventOnRewardItemGetButtonClick != null)
		{
			EventOnRewardItemGetButtonClick(_1);
		}
	}
}

using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianChallengeSimpleUIController : XianJianChallengeUIController
{
	private GameObjectPool<XianJianChallengeItemSimpleUIController> m_itemPool = new GameObjectPool<XianJianChallengeItemSimpleUIController>();

	[AutoBind("./ScrollViewList/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_natureContents;

	[AutoBind("./ScrollViewList/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_stageItem;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/CountGroup/Count1/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText5;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/CountGroup/Count2/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText4;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/CountGroup/Count3/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText3;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/CountGroup/Count4/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText2;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/CountGroup/Count5/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText1;

	[AutoBind("./LeftRoot/ButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_storeButton;

	protected override void OnBindFiledsCompleted()
	{
		m_stageItem.SetActiveSafely(p2: false);
		m_itemPool.Setup(m_stageItem.gameObject, m_natureContents);
		m_scoreTextList.Add(m_scoreText1);
		m_scoreTextList.Add(m_scoreText2);
		m_scoreTextList.Add(m_scoreText3);
		m_scoreTextList.Add(m_scoreText4);
		m_scoreTextList.Add(m_scoreText5);
	}

	protected override void ShowViewByModel(int p1)
	{
		ShowList();
		UpdateTimeText();
		ShowScores("#D8C6A0", "#FFF9CD");
	}

	private void ShowList()
	{
		m_itemPool.Deactive();
		foreach (KeyValuePair<int, BossChallengeNodeInfo> challengeInfo in ChallengeInfos)
		{
			bool p = false;
			XianJianChallengeItemSimpleUIController xianJianChallengeItemSimpleUIController = m_itemPool.Allocate(out p);
			if (p)
			{
				xianJianChallengeItemSimpleUIController.EventOnSelect += OnStartBattle;
			}
			xianJianChallengeItemSimpleUIController.ShowItem(ChallengeEntryInfo.EntryId, challengeInfo.Value);
		}
	}

	private void OnStartBattle(XianJianChallengeItemUIController p1)
	{
		if (p1.ChallengeInfoConf.LevelList.Count >= 1)
		{
			ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(p1.ChallengeInfoConf.LevelList.get_Item(0));
			OnEnterCb(configDataBossChallengeLevelInfo);
		}
	}
}

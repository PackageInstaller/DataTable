using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeLevelPassItemUIController : UIControllerBase
{
	private int m_entryId;

	private int m_levelId;

	private int m_index;

	private GameObjectPool<GDTribulationBossChallengeHeroItemUIController> m_heroItemPool = new GameObjectPool<GDTribulationBossChallengeHeroItemUIController>();

	[AutoBind("./ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Tittle/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./Tittle/RoundGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_turnText;

	[AutoBind("./ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetButton;

	[AutoBind("./Tittle/TagState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyStateCtrl;

	[AutoBind("./HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRoot;

	public event Action<int, int> EventOnResetButtonClick;

	public void Init(GameObject p1)
	{
		m_resetButton.onClick.RemoveListener(OnResetButtonClick);
		m_resetButton.onClick.AddListener(OnResetButtonClick);
		GameObjectUtility.AddControllerToGameObject<GDTribulationBossChallengeHeroItemUIController>(p1);
		m_heroItemPool.Setup(p1, m_heroRoot);
		p1.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateItem(int p1, int p2, int p3, GDTribulationBattleRecordInfo p4)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_index = p3;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		m_difficultyStateCtrl.SetToUIStateExtra((p4.Difficulty == 1) ? "Normal" : "Hard");
		m_scoreText.SetTextSafely(p4.Score);
		m_turnText.SetTextSafely($"{p4.TurnCount}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}");
		m_heroItemPool.Deactive();
		foreach (CharSimpleInfo charInfo in p4.CharInfos)
		{
			bool p5 = false;
			m_heroItemPool.Allocate(out p5).UpdateItem(charInfo.CharId, configDataGDTribulationEntryInfo.SPCharSetupCfg.SPCharIds.Contains(charInfo.CharId));
		}
	}

	private void OnResetButtonClick()
	{
		if (EventOnResetButtonClick != null)
		{
			EventOnResetButtonClick(m_levelId, m_index);
		}
	}
}

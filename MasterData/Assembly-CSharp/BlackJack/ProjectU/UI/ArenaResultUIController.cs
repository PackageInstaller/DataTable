using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaResultUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/ReputationGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_reputationAddText;

	[AutoBind("./Detail/WinPointGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_winPointAddText;

	[AutoBind("./Detail/ReputationGroup/AutoText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_autoRoot;

	[AutoBind("./Detail/ReputationGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_reputationValueText;

	[AutoBind("./Detail/HeroGroup/Viewport/Group", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./Detail/ArenaLvGroup", AutoBindAttribute.InitState.NotInit, false)]
	private FillAmountController m_fillCtrl;

	[AutoBind("./Detail/ArenaLvGroup/NowLevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_preLevelIcon;

	[AutoBind("./Detail/ArenaLvGroup/NowLevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_preLevelText;

	[AutoBind("./Detail/ArenaLvGroup/NextLevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_nextLevelIcon;

	[AutoBind("./Detail/ArenaLvGroup/NextLevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nextLevelText;

	[AutoBind("./Detail/ArenaLvGroup/StarText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainTimeText;

	[AutoBind("./Detail/LevelUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_levelUpCtrl;

	public Action actionOnCloseStateEnded;

	private int m_preLevel;

	private int m_postLevel;

	private bool m_canClickBtn;

	private bool m_needShowLevelUp;

	private bool m_levelUpEnd;

	private int m_seasonId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_pool.Init(OnItemInit);
		gameObject.SetActive(value: false);
		m_fillCtrl.funcOnGetMaxValue = OnGetMaxValue;
		m_fillCtrl.actionOnIdChanged = OnLevelChanged;
		m_fillCtrl.actionOnEnd = OnExpChangeEnd;
		ArenaPlayerInfo arenaPlayerInfo = GameStaticVar.gamePlayer._0024lHD();
		if (arenaPlayerInfo != null)
		{
			m_seasonId = arenaPlayerInfo.Season;
		}
	}

	private int OnGetMaxValue(int p1)
	{
		return LevelExpUtility.GetArenaLevelExp(m_seasonId, p1);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		p1.AddComponent(GameObjectUtility.AddControllerToGameObject<ArenaResultActorItemUIController>(p1.obj));
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, OnShowStateEnded);
	}

	private void OnLevelChanged(bool p1)
	{
		SetLevel(m_preLevelIcon, m_preLevelText, m_seasonId, m_fillCtrl.curId - 1);
		SetLevel(m_nextLevelIcon, m_nextLevelText, m_seasonId, m_fillCtrl.curId);
		m_levelUpCtrl.SetToUIStateExtra("Show");
		m_needShowLevelUp = true;
	}

	private void OnExpChangeEnd()
	{
		if (m_needShowLevelUp)
		{
			ArenaLevelUpUITask.StartTask(m_seasonId, m_preLevel, m_postLevel, OnLevelUpEnd);
		}
		TryExpChangeEnd();
	}

	private void OnLevelUpEnd()
	{
		m_levelUpEnd = true;
		TryExpChangeEnd();
	}

	private void TryExpChangeEnd()
	{
		if (!m_needShowLevelUp || m_levelUpEnd)
		{
			m_canClickBtn = true;
		}
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_canClickBtn = true;
		m_preLevel = p1.preArenaLevel;
		m_postLevel = GameStaticVar.gamePlayer._0024mud();
		m_remainTimeText.text = ArenaHelper._0024Meb(m_seasonId);
		SetLevel(m_preLevelIcon, m_preLevelText, m_seasonId, m_preLevel);
		m_fillCtrl.Ready(m_preLevel, p1.preArenaExp, m_postLevel, GameStaticVar.gamePlayer._0024lud(), LevelExpUtility.GetMaxArenaLevel(m_seasonId));
		int num = GameStaticVar.gamePlayer._0024kud() - p1.preVictoryPoint;
		m_winPointAddText.text = ((num >= 0) ? ("+" + num) : num.ToString());
		int num2 = p1.reputationValue - p1.preReputationValue;
		string text;
		if (num2 < 0)
		{
			m_reputationAddText.color = Color.red;
			text = $"({num2})";
		}
		else
		{
			text = $"(+{num2})";
		}
		m_reputationAddText.text = text;
		m_reputationValueText.text = p1.reputationValue.ToString();
		m_autoRoot.SetActiveSafely(p1.isAuto);
		m_pool.ReleaseAll();
		for (int i = 0; i < p1.actorInfoList.Count; i++)
		{
			m_pool.FetchComponent<ArenaResultActorItemUIController>().SetInfo(p1.actorInfoList.get_Item(i));
		}
	}

	private void OnShowStateEnded(bool p1)
	{
		m_fillCtrl.Play(1f);
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClickBtn)
		{
			m_canClickBtn = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				End();
			});
		}
	}

	private void SetLevel(Image p1, Text p2, int p3, int p4)
	{
		ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo = null;
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == p3 && item.Value.Level == p4)
			{
				configDataArenaSeasonLevelInfo = item.Value;
				break;
			}
		}
		if (configDataArenaSeasonLevelInfo != null)
		{
			p2.text = ConfigDataUtils._0024Shb(configDataArenaSeasonLevelInfo.LevelTextStrKey);
			p1.sprite = AssetUtility.GetSprite(configDataArenaSeasonLevelInfo.Icon);
		}
		else
		{
			p2.text = string.Empty;
			p1.sprite = null;
		}
	}
}

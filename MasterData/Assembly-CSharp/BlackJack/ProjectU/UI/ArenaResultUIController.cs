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
		ArenaPlayerInfo arenaPlayerInfo = GameStaticVar.gamePlayer._0024KBD();
		if (arenaPlayerInfo != null)
		{
			m_seasonId = arenaPlayerInfo.Season;
		}
	}

	private int OnGetMaxValue(int _1)
	{
		return LevelExpUtility.GetArenaLevelExp(m_seasonId, _1);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		_1.AddComponent(GameObjectUtility.AddControllerToGameObject<ArenaResultActorItemUIController>(_1.obj));
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, OnShowStateEnded);
	}

	private void OnLevelChanged(bool _1)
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

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_canClickBtn = true;
		m_preLevel = _1.preArenaLevel;
		m_postLevel = GameStaticVar.gamePlayer._0024gOd();
		m_remainTimeText.text = ArenaHelper._0024FDb(m_seasonId);
		SetLevel(m_preLevelIcon, m_preLevelText, m_seasonId, m_preLevel);
		m_fillCtrl.Ready(m_preLevel, _1.preArenaExp, m_postLevel, GameStaticVar.gamePlayer._0024fOd(), LevelExpUtility.GetMaxArenaLevel(m_seasonId));
		int num = GameStaticVar.gamePlayer._0024eOd() - _1.preVictoryPoint;
		m_winPointAddText.text = ((num >= 0) ? ("+" + num) : num.ToString());
		int num2 = _1.reputationValue - _1.preReputationValue;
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
		m_reputationValueText.text = _1.reputationValue.ToString();
		m_autoRoot.SetActiveSafely(_1.isAuto);
		m_pool.ReleaseAll();
		for (int i = 0; i < _1.actorInfoList.Count; i++)
		{
			m_pool.FetchComponent<ArenaResultActorItemUIController>().SetInfo(_1.actorInfoList.get_Item(i));
		}
	}

	private void OnShowStateEnded(bool _1)
	{
		m_fillCtrl.Play(1f);
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClickBtn)
		{
			m_canClickBtn = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				End();
			});
		}
	}

	private void SetLevel(Image _1, Text _1, int _1, int _1)
	{
		ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo = null;
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == _1 && item.Value.Level == _1)
			{
				configDataArenaSeasonLevelInfo = item.Value;
				break;
			}
		}
		if (configDataArenaSeasonLevelInfo != null)
		{
			_1.text = ConfigDataUtils._0024kGb(configDataArenaSeasonLevelInfo.LevelTextStrKey);
			_1.sprite = AssetUtility.GetSprite(configDataArenaSeasonLevelInfo.Icon);
		}
		else
		{
			_1.text = string.Empty;
			_1.sprite = null;
		}
	}
}

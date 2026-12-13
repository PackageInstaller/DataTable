using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaSweepResultUIController : BattleResultProcessUIController
{
	public Action actionOnCloseBtnClicked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./SweepState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_sweepState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/Detail1/ArenaLvGroup", AutoBindAttribute.InitState.NotInit, false)]
	private FillAmountController m_fillCtrl;

	[AutoBind("./Detail/Detail1/ArenaLvGroup/NowLevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_preLevelIcon;

	[AutoBind("./Detail/Detail1/ArenaLvGroup/NowLevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_preLevelText;

	[AutoBind("./Detail/Detail1/ArenaLvGroup/NextLevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_nextLevelIcon;

	[AutoBind("./Detail/Detail1/ArenaLvGroup/NextLevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nextLevelText;

	[AutoBind("./Detail/Detail1/ArenaLvGroup/StarText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainTimeText;

	[AutoBind("./Detail/LevelUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_levelUpCtrl;

	[AutoBind("./Detail/Detail1/ReputationGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_reputationValueText;

	[AutoBind("./Detail/Detail1/ReputationGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_reputationAddText;

	[AutoBind("./Detail/Detail1/ReputationGroup/AutoText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_autoRoot;

	[AutoBind("./Detail/Detail1/WinPointGroup/ExpGroup/NowExp", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_winPointValueText;

	[AutoBind("./Detail/Detail1/WinPointGroup/ExpGroup/AddExp", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_winPointAddText;

	[AutoBind("./Detail/ButtonGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sweepBtn;

	[AutoBind("./Detail/Detail1/WinPointGroup/WinPoint/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_winPointProgressBar;

	[AutoBind("./Detail/Detail1/ItemGetGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./Detail/TitleText2/ItemImage/MoneyValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_currencyCountText;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buttonGroup;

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
		gameObject.SetActive(value: false);
		m_fillCtrl.funcOnGetMaxValue = OnGetMaxValue;
		m_fillCtrl.actionOnIdChanged = OnLevelChanged;
		m_fillCtrl.actionOnEnd = OnExpChangeEnd;
		ArenaPlayerInfo arenaPlayerInfo = GameStaticVar.gamePlayer._0024jGD();
		if (arenaPlayerInfo != null)
		{
			m_seasonId = arenaPlayerInfo.Season;
		}
		m_sweepBtn.onClick.AddListener(OnSweepBtnClicked);
		m_itemPool.Init(OnItemInit);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		ArenaSweepResultRewardItemUIController arenaSweepResultRewardItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaSweepResultRewardItemUIController>(_1.obj);
		_1.AddComponent(arenaSweepResultRewardItemUIController);
	}

	private void OnSweepBtnClicked()
	{
		ArenaBattleReportInfo arenaBattleReportInfo = ArenaHelper._0024PDb();
		if (arenaBattleReportInfo == null)
		{
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		ArenaBattleSweepReqNetTask arenaBattleSweepReqNetTask = new ArenaBattleSweepReqNetTask(arenaBattleReportInfo.InstanceId);
		arenaBattleSweepReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is ArenaBattleSweepReqNetTask arenaBattleSweepReqNetTask2)
			{
				if (arenaBattleSweepReqNetTask2.Result == 0)
				{
					collection.CollectFromTaskAfterReceive(task);
					UpdateView(collection);
					m_sweepState.SetToUIStateExtra("Sweep", _1: false, _1: true, delegate
					{
						OnShowStateEnded();
					});
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(arenaBattleSweepReqNetTask2.Result);
				}
			}
		};
		arenaBattleSweepReqNetTask.Start();
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_canClickBtn = true;
		m_needShowLevelUp = false;
		m_preLevel = _1.preArenaLevel;
		m_postLevel = GameStaticVar.gamePlayer._0024ktd();
		m_remainTimeText.text = ArenaHelper._0024hDb(m_seasonId);
		SetLevel(m_nextLevelIcon, m_nextLevelText, m_seasonId, m_preLevel);
		m_fillCtrl.Ready(m_preLevel, _1.preArenaExp, m_postLevel, GameStaticVar.gamePlayer._0024jtd(), LevelExpUtility.GetMaxArenaLevel(m_seasonId));
		int num = GameStaticVar.gamePlayer._0024itd() - _1.preVictoryPoint;
		m_winPointAddText.text = string.Format((num >= 0) ? "(+{0})" : "({0})", num);
		int num2 = GameStaticVar.gamePlayer._0024itd();
		m_winPointValueText.text = num2.ToString();
		m_winPointProgressBar.fillAmount = (float)num2 / (float)GetMaxWinPoint();
		m_currencyCountText.text = GameStaticVar.gamePlayer._0024MGD().ToString();
		int num3 = _1.reputationValue - _1.preReputationValue;
		string text;
		if (num3 < 0)
		{
			m_reputationAddText.color = Color.red;
			text = $"({num3})";
		}
		else
		{
			text = $"(+{num3})";
		}
		m_reputationAddText.text = text;
		m_reputationValueText.text = _1.reputationValue.ToString();
		m_autoRoot.SetActiveSafely(_1.isAuto);
		m_itemPool.ReleaseAll();
		_1.normalRewardList.Sort(UIUtility.OnBagItemSort);
		for (int i = 0; i < _1.normalRewardList.Count; i++)
		{
			m_itemPool.FetchComponent<ArenaSweepResultRewardItemUIController>().UpdateView(_1.normalRewardList.get_Item(i));
		}
		ArenaBattleReportInfo arenaBattleReportInfo = ArenaHelper._0024PDb();
		m_buttonGroup.SetActiveSafely(_1.needShowArenaSweep && arenaBattleReportInfo != null && GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_ArenaSweep, out var _));
		Singleton<EventManager>.Instance._0024vNb(EventID.Arena_SweepResultUpdate);
	}

	public void PlayShow(Action _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void PlayClose(Action _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void PlayShowAndStartProcess()
	{
		PlayShow(OnShowStateEnded);
	}

	public void PlayCloseAndEnd()
	{
		PlayClose(End);
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		PlayShow(OnShowStateEnded);
	}

	private void OnShowStateEnded()
	{
		m_fillCtrl.Play(1f);
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClickBtn)
		{
			m_canClickBtn = false;
			if (actionOnCloseBtnClicked != null)
			{
				actionOnCloseBtnClicked();
			}
		}
	}

	private int OnGetMaxValue(int _1)
	{
		return LevelExpUtility.GetArenaLevelExp(m_seasonId, _1);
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
			_1.text = ConfigDataUtils._0024MGb(configDataArenaSeasonLevelInfo.LevelTextStrKey);
			_1.sprite = AssetUtility.GetSprite(configDataArenaSeasonLevelInfo.Icon);
		}
		else
		{
			_1.text = string.Empty;
			_1.sprite = null;
		}
	}

	private int GetMaxWinPoint()
	{
		int num = int.MinValue;
		foreach (KeyValuePair<int, ConfigDataArenaVictoryPointsRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaVictoryPointsRewardInfo())
		{
			if (item.Value.VictoryPoints > num)
			{
				num = item.Value.VictoryPoints;
			}
		}
		return num;
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeBigLevelBottomUIController : UIControllerBase
{
	public enum Mode
	{
		Detail,
		Record
	}

	private int m_levelId;

	private int m_level;

	private readonly List<int> m_affixIdList = new List<int>();

	private Mode m_mode;

	private TianDiZhanJiChallengeLevelDescUIController m_levelDescUICtrl;

	private TianDiZhanJiChallengeRecordScoreUIController m_recordScoreUICtrl;

	private readonly List<TianDiZhanJiChallengeAffixItemUIController> m_affixItemList = new List<TianDiZhanJiChallengeAffixItemUIController>();

	private readonly List<TianDiZhanJiChallengeLevelItemUIController> m_levelItemList = new List<TianDiZhanJiChallengeLevelItemUIController>();

	private readonly GameObjectPool<TianDiZhanJiChallengeAffixItemUIController> m_affixItemPool = new GameObjectPool<TianDiZhanJiChallengeAffixItemUIController>();

	private readonly GameObjectPool<TianDiZhanJiChallengeAffixDescItemUIController> m_affixDescItemPool = new GameObjectPool<TianDiZhanJiChallengeAffixDescItemUIController>();

	private readonly GameObjectPool<TianDiZhanJiChallengeLevelItemUIController> m_levelItemPool = new GameObjectPool<TianDiZhanJiChallengeLevelItemUIController>();

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelGroup;

	[AutoBind("./LevelGroup/Level20", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItem;

	[AutoBind("./VocabularyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixGroup;

	[AutoBind("./VocabularyGroup/VocabularyButton1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixItem;

	[AutoBind("./ChapterPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixDescPanel;

	[AutoBind("./ChapterPanel/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixDescGroup;

	[AutoBind("./ChapterPanel/Scroll View/Viewport/Content/InfoLayout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixDescItem;

	[AutoBind("./ChapterPanel/ChooseVocabularyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixEmptyTip;

	[AutoBind("./TopGroup/ChallengeScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalScoreText;

	[AutoBind("./TopGroup/ChapterDetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelDetailBtn;

	[AutoBind("./TopGroup/ChapterDetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelDetailBtnStateCtrl;

	[AutoBind("./TopGroup/ChallengeRecordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelRecordBtn;

	[AutoBind("./TopGroup/ChallengeRecordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelRecordBtnStateCtrl;

	[AutoBind("./TipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelDescGroup;

	[AutoBind("./ChallengeRecordPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreGroup;

	private const string SelectedStateName = "Selected";

	private const string UnselectedStateName = "Unselected";

	public event Action EventOnClickDetailTab;

	public event Action EventOnClickRecordTab;

	public event Action<int> EventOnClickLevel;

	public event Action<int> EventOnClickAffix;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelItem.SetActiveSafely(_1: false);
		m_levelItemPool.Setup(m_levelItem, m_levelGroup);
		m_affixItem.SetActiveSafely(_1: false);
		m_affixItemPool.Setup(m_affixItem, m_affixGroup);
		m_affixDescItem.SetActiveSafely(_1: false);
		m_affixDescItemPool.Setup(m_affixDescItem, m_affixDescGroup);
		m_levelDescUICtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiChallengeLevelDescUIController>(m_levelDescGroup);
		m_recordScoreUICtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiChallengeRecordScoreUIController>(m_scoreGroup);
		SetButtonClickListener("m_levelDetailBtn", OnClickDetailTab);
		SetButtonClickListener("m_levelRecordBtn", OnClickRecordTab);
	}

	public void SetToDetailMode()
	{
		m_mode = Mode.Detail;
		UpdateView4ModeChange();
		UpdateSelectedAffix();
		UpdateSelectedLevel();
		UpdateTotalScore();
	}

	public void SetToRecordMode()
	{
		m_mode = Mode.Record;
		UpdateView4ModeChange();
		UpdateSelectedAffix();
		UpdateSelectedLevel();
		UpdateRecordPanel();
		UpdateTotalScore();
	}

	public void Refresh4SelectNewLevel(int _1, int _1)
	{
		m_mode = Mode.Detail;
		UpdateView4ModeChange();
		m_affixIdList.Clear();
		m_levelId = _1;
		m_level = _1;
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		UpdateLevelOption(configDataTianDiZhanJiChallengeLevelInfo);
		UpdateAffixOption(configDataTianDiZhanJiChallengeLevelInfo);
		UpdateSelectedAffix();
		UpdateSelectedLevel();
		UpdateAffixDesc();
		UpdateLevelDesc();
		UpdateTotalScore();
		(m_affixDescGroup.transform as RectTransform).SetAnchoredPositionY(0f);
	}

	public void SelectLevel(int _1)
	{
		if (_1 != m_level)
		{
			m_level = _1;
			UpdateSelectedLevel();
			UpdateLevelDesc();
			UpdateTotalScore();
		}
	}

	public void SelectAffix(int _1)
	{
		if (!m_affixIdList.Contains(_1))
		{
			m_affixIdList.Add(_1);
			UpdateAffixDesc();
			UpdateSelectedAffix();
			UpdateTotalScore();
		}
	}

	public void UnselectAffix(int _1)
	{
		if (m_affixIdList.Contains(_1))
		{
			m_affixIdList.Remove(_1);
			UpdateAffixDesc();
			UpdateSelectedAffix();
			UpdateTotalScore();
		}
	}

	public void SetSelectedAffix(IEnumerable<int> _1)
	{
		m_affixIdList.Clear();
		m_affixIdList.AddRange(_1);
		UpdateAffixDesc();
		UpdateSelectedAffix();
		UpdateTotalScore();
	}

	private void UpdateLevelOption(ConfigDataTianDiZhanJiChallengeLevelInfo _1)
	{
		m_levelItemList.Clear();
		m_levelItemPool.Deactive();
		foreach (IntPair item in _1.Battle)
		{
			int key = item.Key;
			TianDiZhanJiChallengeLevelItemUIController tianDiZhanJiChallengeLevelItemUIController = m_levelItemPool.Allocate(out var _2);
			if (_2)
			{
				tianDiZhanJiChallengeLevelItemUIController.SetButtonClickListener("m_selectBtn", OnClickLevel);
			}
			tianDiZhanJiChallengeLevelItemUIController.RefreshView(key);
			tianDiZhanJiChallengeLevelItemUIController.SetSelected(m_level == key);
			m_levelItemList.Add(tianDiZhanJiChallengeLevelItemUIController);
		}
	}

	private void UpdateSelectedLevel()
	{
		int num = 0;
		if (m_mode == Mode.Detail)
		{
			num = m_level;
		}
		else if (m_mode == Mode.Record)
		{
			num = GameStaticVar.gamePlayer._0024WBe(m_levelId).BattleSceneLevel;
		}
		foreach (TianDiZhanJiChallengeLevelItemUIController levelItem in m_levelItemList)
		{
			levelItem.SetSelected(levelItem.GetLevel() == num);
		}
	}

	private void UpdateLevelDesc()
	{
		m_levelDescUICtrl.RefreshView(m_level);
	}

	private void UpdateAffixOption(ConfigDataTianDiZhanJiChallengeLevelInfo _1)
	{
		m_affixItemList.Clear();
		m_affixItemPool.Deactive();
		foreach (int item in _1.AffixIdPool)
		{
			TianDiZhanJiChallengeAffixItemUIController tianDiZhanJiChallengeAffixItemUIController = m_affixItemPool.Allocate(out var _2);
			if (_2)
			{
				tianDiZhanJiChallengeAffixItemUIController.SetButtonClickListener("m_selectBtn", OnClickAffix);
			}
			tianDiZhanJiChallengeAffixItemUIController.RefreshView(item);
			tianDiZhanJiChallengeAffixItemUIController.SetSelected(m_affixIdList.Contains(item));
			m_affixItemList.Add(tianDiZhanJiChallengeAffixItemUIController);
		}
	}

	private void UpdateSelectedAffix()
	{
		List<int> list = null;
		if (m_mode == Mode.Detail)
		{
			list = m_affixIdList;
		}
		else if (m_mode == Mode.Record)
		{
			list = GameStaticVar.gamePlayer._0024WBe(m_levelId).AffixIds;
		}
		if (list == null)
		{
			return;
		}
		foreach (TianDiZhanJiChallengeAffixItemUIController affixItem in m_affixItemList)
		{
			affixItem.SetSelected(list.Contains(affixItem.GetAffixId()));
		}
	}

	private void UpdateAffixDesc()
	{
		m_affixDescItemPool.Deactive();
		foreach (int affixId in m_affixIdList)
		{
			m_affixDescItemPool.Allocate().RefreshView(affixId);
		}
		m_affixEmptyTip.SetActiveSafely(m_affixIdList.Count == 0);
	}

	private void UpdateRecordPanel()
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = GameStaticVar.gamePlayer._0024WBe(m_levelId);
		m_recordScoreUICtrl.RefreshView(tianDiZhanJiChallengeLevelInfo);
	}

	private void UpdateView4ModeChange()
	{
		m_scoreGroup.SetActiveSafely(m_mode == Mode.Record);
		m_affixDescPanel.SetActiveSafely(m_mode == Mode.Detail);
		m_levelDescGroup.SetActiveSafely(m_mode == Mode.Detail);
		m_levelDetailBtnStateCtrl.SetToUIStateExtra((m_mode == Mode.Detail) ? "Selected" : "Unselected");
		m_levelRecordBtnStateCtrl.SetToUIStateExtra((m_mode == Mode.Record) ? "Selected" : "Unselected");
	}

	private void UpdateTotalScore()
	{
		if (m_mode == Mode.Detail)
		{
			int num = 0;
			foreach (int affixId in m_affixIdList)
			{
				num += ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiAffixScoreInfo(affixId).ScoreMulti / 100;
			}
			num += ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiLevelScoreInfo(m_level).ScoreMulti / 100;
			m_totalScoreText.text = $"+{num}%";
		}
		else
		{
			if (m_mode != Mode.Record)
			{
				return;
			}
			int num2 = 0;
			foreach (int affixId2 in GameStaticVar.gamePlayer._0024WBe(m_levelId).AffixIds)
			{
				num2 += ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiAffixScoreInfo(affixId2).ScoreMulti / 100;
			}
			int battleSceneLevel = GameStaticVar.gamePlayer._0024WBe(m_levelId).BattleSceneLevel;
			num2 += ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiLevelScoreInfo(battleSceneLevel).ScoreMulti / 100;
			m_totalScoreText.text = $"+{num2}%";
		}
	}

	private void OnClickDetailTab(UIControllerBase _1)
	{
		if (EventOnClickDetailTab != null)
		{
			EventOnClickDetailTab();
		}
	}

	private void OnClickRecordTab(UIControllerBase _1)
	{
		if (EventOnClickRecordTab != null)
		{
			EventOnClickRecordTab();
		}
	}

	private void OnClickLevel(UIControllerBase _1)
	{
		if (m_mode != Mode.Record)
		{
			TianDiZhanJiChallengeLevelItemUIController tianDiZhanJiChallengeLevelItemUIController = _1 as TianDiZhanJiChallengeLevelItemUIController;
			if (EventOnClickLevel != null)
			{
				EventOnClickLevel(tianDiZhanJiChallengeLevelItemUIController.GetLevel());
			}
		}
	}

	private void OnClickAffix(UIControllerBase _1)
	{
		if (m_mode != Mode.Record)
		{
			TianDiZhanJiChallengeAffixItemUIController tianDiZhanJiChallengeAffixItemUIController = _1 as TianDiZhanJiChallengeAffixItemUIController;
			if (EventOnClickAffix != null)
			{
				EventOnClickAffix(tianDiZhanJiChallengeAffixItemUIController.GetAffixId());
			}
		}
	}
}

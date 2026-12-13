using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaRewardUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBgBtn;

	[AutoBind("./Detail/ScoreResult/ArenaLvGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelRoot;

	[AutoBind("./Detail/ScoreResult/ArenaLvGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scrollRoot;

	[AutoBind("./Detail/ScoreResult/State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_streakState;

	[AutoBind("./Detail/ScoreResult/State/StreakObject/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_streakText;

	[AutoBind("./Detail/ScoreResult/ArenaLvGroup/DeclineFx", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_levelDownState;

	[AutoBind("./Detail/ScoreResult/ArenaLvGroup/TextGroup/PortectText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_portectText;

	[AutoBind("./Detail/ScoreResult/ArenaLvGroup/TextGroup/PortectText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_extraScoreText;

	private BattleResultDataCollection m_collection;

	private BattleResultPeakArenaHotScrollUIController m_scrollCtrl;

	private BattleResultPeakArenaLevelUIController m_levelCtrl;

	private bool m_canClick;

	private bool m_isScrolling;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBgBtn.onClick.AddListener(OnCloseBtnClicked);
		m_levelCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaLevelUIController>(m_levelRoot);
		m_levelCtrl.actionOnEnd = OnLevelCtrlEnd;
		m_levelCtrl.actionOnGradeChange = OnGradeChange;
		m_scrollCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaHotScrollUIController>(m_scrollRoot);
		m_scrollCtrl.actionOnLevelUp = OnScrollCtrlLevelUp;
		m_scrollCtrl.actionOnEnd = OnScrollCtrlEnd;
		this.SetActiveSafely(_1: false);
	}

	protected override void OnStartProcess()
	{
		this.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			OnShowEnd();
		});
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_isScrolling = false;
		m_collection = _1;
		m_levelCtrl.Ready(_1.peakArenaResultFeatureData.prePeakArenaGrade, _1.peakArenaResultFeatureData.prePeakArenaStar, _1.peakArenaResultFeatureData.prePeakArenaScore);
		m_scrollCtrl.Ready(_1.peakArenaResultFeatureData.prePeakArenaGrade, _1.peakArenaResultFeatureData.prePeakArenaHotExp, _1.peakArenaResultFeatureData.curPeakArenaHotExp, _1.peakArenaResultFeatureData.deltaPeakArenaHotExp, _1.peakArenaResultFeatureData.peakArenaHotExpLevelUp);
		RefreshRankProtectUI(_1);
		if (_1.isWin && _1.continueWinCount > 1)
		{
			m_streakState.SetActiveSafely(_1: true);
			m_streakState.SetToUIStateExtra("Steak");
			m_streakText.text = _1.continueWinCount.ToString();
		}
		else
		{
			m_streakState.SetActiveSafely(_1: false);
		}
		m_extraScoreText.SetActiveSafely(_1: false);
		if (_1.GetIntParam("extraScore", out var _2) && _2 > 0)
		{
			m_extraScoreText.SetActiveSafely(_1: true);
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TopArenaExtraScoreContent);
			format = string.Format(format, _2);
			m_extraScoreText.SetTextSafely(format);
		}
	}

	private void OnShowEnd()
	{
		m_levelCtrl.Play(m_collection.peakArenaResultFeatureData.peakArenaWinGrade, m_collection.peakArenaResultFeatureData.peakArenaWinStar, m_collection.peakArenaResultFeatureData.curPeakArenaScore);
	}

	private void OnCloseBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				End();
			});
		}
	}

	private void OnLevelCtrlEnd(bool _1)
	{
		if (m_isScrolling & _1)
		{
			m_scrollCtrl.Resume();
		}
		else if (_1)
		{
			m_isScrolling = true;
			m_scrollCtrl.Play();
		}
		else
		{
			m_canClick = true;
		}
	}

	private void OnGradeChange(int _1, int _1)
	{
		if (_1 > _1)
		{
			PeakArenaGradeUpUITask.StartTask(_1, () =>
			{
				m_levelCtrl.Continue();
			});
			return;
		}
		m_streakState.SetActiveSafely(_1: true);
		m_streakState.SetToUIStateExtra("Decline");
		m_levelDownState.SetToUIStateExtra("Show");
		m_levelCtrl.Continue();
	}

	private void OnScrollCtrlLevelUp()
	{
		m_levelCtrl.Play(m_collection.peakArenaResultFeatureData.curPeakArenaGrade, m_collection.peakArenaResultFeatureData.curPeakArenaStar, m_collection.peakArenaResultFeatureData.curPeakArenaScore);
	}

	private void OnScrollCtrlEnd()
	{
		m_canClick = true;
	}

	private void RefreshRankProtectUI(BattleResultDataCollection _1)
	{
		if (_1.isWin || GameStaticVar.gamePlayer._0024JsD() == 0)
		{
			m_portectText.SetActiveSafely(_1: false);
			return;
		}
		m_portectText.text = StringTableId.StringTableId_CourseArenaCardProtected.GetString();
		m_portectText.SetActiveSafely(_1: true);
	}
}

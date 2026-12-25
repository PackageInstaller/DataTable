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
		this.SetActiveSafely(p2: false);
	}

	protected override void OnStartProcess()
	{
		this.SetActiveSafely(p2: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			OnShowEnd();
		});
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_isScrolling = false;
		m_collection = p1;
		m_levelCtrl.Ready(p1.peakArenaResultFeatureData.prePeakArenaGrade, p1.peakArenaResultFeatureData.prePeakArenaStar, p1.peakArenaResultFeatureData.prePeakArenaScore);
		m_scrollCtrl.Ready(p1.peakArenaResultFeatureData.prePeakArenaGrade, p1.peakArenaResultFeatureData.prePeakArenaHotExp, p1.peakArenaResultFeatureData.curPeakArenaHotExp, p1.peakArenaResultFeatureData.deltaPeakArenaHotExp, p1.peakArenaResultFeatureData.peakArenaHotExpLevelUp);
		RefreshRankProtectUI(p1);
		if (p1.isWin && p1.continueWinCount > 1)
		{
			m_streakState.SetActiveSafely(p2: true);
			m_streakState.SetToUIStateExtra("Steak");
			m_streakText.text = p1.continueWinCount.ToString();
		}
		else
		{
			m_streakState.SetActiveSafely(p2: false);
		}
		m_extraScoreText.SetActiveSafely(p2: false);
		if (p1.GetIntParam("extraScore", out var p2) && p2 > 0)
		{
			m_extraScoreText.SetActiveSafely(p2: true);
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_TopArenaExtraScoreContent);
			format = string.Format(format, p2);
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
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				End();
			});
		}
	}

	private void OnLevelCtrlEnd(bool p1)
	{
		if (m_isScrolling & p1)
		{
			m_scrollCtrl.Resume();
		}
		else if (p1)
		{
			m_isScrolling = true;
			m_scrollCtrl.Play();
		}
		else
		{
			m_canClick = true;
		}
	}

	private void OnGradeChange(int p1, int p2)
	{
		if (p2 > p1)
		{
			PeakArenaGradeUpUITask.StartTask(p2, () =>
			{
				m_levelCtrl.Continue();
			});
			return;
		}
		m_streakState.SetActiveSafely(p2: true);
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

	private void RefreshRankProtectUI(BattleResultDataCollection p1)
	{
		if (p1.isWin || GameStaticVar.gamePlayer._0024dYD() == 0)
		{
			m_portectText.SetActiveSafely(p2: false);
			return;
		}
		m_portectText.text = StringTableId.StringTableId_CourseArenaCardProtected.GetString();
		m_portectText.SetActiveSafely(p2: true);
	}
}

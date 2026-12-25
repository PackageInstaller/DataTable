using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaLevelUIController : UIControllerBase
{
	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchStateCtrl;

	[AutoBind("./LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./AttachRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_attachRoot;

	[AutoBind("./ScoreGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scoreGroup;

	[AutoBind("./LevelGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_starGroup;

	public Action<bool> actionOnEnd;

	public Action<int, int> actionOnGradeChange;

	private BattleResultPeakArenaStarGroupUIController m_starGroupCtrl;

	private BattleResultPeakArenaScoreUIController m_scoreCtrl;

	private PeakArenaGradeIconUIController m_gradeCtrl;

	private int m_curStarCount;

	private int m_curGrade;

	private int m_curScore;

	private int m_tarStarCount;

	private int m_tarGrade;

	private int m_tarScore;

	private bool m_needSkipScoreProcess;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_starGroupCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaStarGroupUIController>(m_starGroup);
		m_starGroupCtrl.actionOnLevelUpEnd = OnStarGroupLevelUpEnd;
		m_starGroupCtrl.actionOnLevelDownEnd = OnStarGroupLevelDownEnd;
		m_scoreCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaScoreUIController>(m_scoreGroup);
		m_scoreCtrl.actionOnEnd = OnScoreEnd;
	}

	public void Ready(int p1, int p2, int p3)
	{
		m_needSkipScoreProcess = false;
		m_curGrade = p1;
		m_curStarCount = p2;
		m_curScore = p3;
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1);
		if (configDataPeakArenaDanInfo != null)
		{
			m_starGroupCtrl.Ready(p2, configDataPeakArenaDanInfo.BaselineStar);
			m_nameText.text = configDataPeakArenaDanInfo.Name;
			SetGradeObj(p1);
			RefreshScoreState(m_curGrade);
		}
		m_scoreCtrl.Ready(p3);
	}

	public void Play(int p1, int p2, int p3)
	{
		m_tarGrade = p1;
		m_tarStarCount = p2;
		m_tarScore = p3;
		PlayInternal();
	}

	public void Continue()
	{
		PlayInternal();
	}

	private void PlayInternal()
	{
		if (NeedShowStars(m_curGrade))
		{
			int differenceTotalExp = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.PeakArenaStar, m_tarGrade, m_tarStarCount, m_curGrade, m_curStarCount);
			if (differenceTotalExp == 0)
			{
				NotifyEnd();
			}
			else if (differenceTotalExp > 0)
			{
				m_starGroupCtrl.LevelUp();
			}
			else
			{
				m_starGroupCtrl.LevelDown();
			}
		}
		else if (m_tarScore == m_curScore)
		{
			NotifyEnd();
		}
		else if (m_needSkipScoreProcess)
		{
			NotifyEnd();
		}
		else
		{
			m_scoreCtrl.Play(m_tarScore);
		}
	}

	private void SetGradeObj(int p1)
	{
		PeakArenaUtils.AttachGradeIcon(p1, m_attachRoot.transform);
	}

	private void NotifyEnd()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd(NeedShowStars(m_curGrade));
		}
	}

	private void NotifyGradeChange(int p1, int p2)
	{
		if (actionOnGradeChange != null)
		{
			actionOnGradeChange(p1, p2);
		}
	}

	private void OnStarGroupLevelUpEnd()
	{
		if (!m_needSkipScoreProcess)
		{
			m_needSkipScoreProcess = true;
			m_scoreCtrl.SetScoreText(m_tarScore);
		}
		m_curStarCount++;
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(m_curGrade);
		if (configDataPeakArenaDanInfo == null)
		{
			return;
		}
		if (m_curStarCount >= configDataPeakArenaDanInfo.BaselineStar)
		{
			m_curStarCount = 0;
			int curGrade = m_curGrade;
			m_curGrade++;
			SetGradeObj(m_curGrade);
			RefreshScoreState(m_curGrade);
			configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(m_curGrade);
			if (configDataPeakArenaDanInfo != null)
			{
				m_nameText.text = configDataPeakArenaDanInfo.Name;
				m_starGroupCtrl.Ready(m_curStarCount, configDataPeakArenaDanInfo.BaselineStar);
			}
			NotifyGradeChange(curGrade, m_curGrade);
		}
		else
		{
			m_starGroupCtrl.Ready(m_curStarCount, configDataPeakArenaDanInfo.BaselineStar);
			PlayInternal();
		}
	}

	private void OnStarGroupLevelDownEnd()
	{
		m_curStarCount--;
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(m_curGrade);
		if (configDataPeakArenaDanInfo == null)
		{
			return;
		}
		if (m_curStarCount < 0)
		{
			int curGrade = m_curGrade;
			m_curGrade--;
			SetGradeObj(m_curGrade);
			RefreshScoreState(m_curGrade);
			configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(m_curGrade);
			if (configDataPeakArenaDanInfo != null)
			{
				m_nameText.text = configDataPeakArenaDanInfo.Name;
				m_curStarCount = configDataPeakArenaDanInfo.BaselineStar;
				m_starGroupCtrl.Ready(m_curStarCount, configDataPeakArenaDanInfo.BaselineStar);
			}
			NotifyGradeChange(curGrade, m_curGrade);
		}
		else
		{
			m_starGroupCtrl.Ready(m_curStarCount, configDataPeakArenaDanInfo.BaselineStar);
			PlayInternal();
		}
	}

	private void OnScoreEnd()
	{
		NotifyEnd();
	}

	private void RefreshScoreState(int p1)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1);
		if (configDataPeakArenaDanInfo != null)
		{
			string p2 = (configDataPeakArenaDanInfo.NeedShowStars() ? "Level" : "Score");
			m_switchStateCtrl.SetToUIStateExtra(p2, p2: false, p3: false);
		}
	}

	private bool NeedShowStars(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1)?.NeedShowStars() ?? false;
	}
}

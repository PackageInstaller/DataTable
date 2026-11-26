using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.MusicGame;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageMusicGameResult")]
public class PageMusicGameResult : Page, IUpdateSystem, IEscSystem, IUISystem
{
	private const string TXT_HISTORY_HIGHEST_SCORE = "txtHistoryHighestScore";

	private const string TXT_PERFECT_INFO = "txtPerfectInfo";

	private const string TXT_GOOD_INFO = "txtGoodInfo";

	private const string TXT_BAD_INFO = "txtBadInfo";

	private const string TXT_COMBO_INFO = "txtComboInfo";

	private const string TXT_MISS_INFO = "txtMissInfo";

	private const string TXT_WRONG_INFO = "txtWrongInfo";

	private const string BTN_EXIT = "btnExit";

	private const string BTN_RETRY = "btnRetry";

	private const string TXT_SSS = "txtSSS";

	private const string GO_S = "goS";

	private const string GO_AB = "goAB";

	private const string GO_CD = "goCD";

	private const string TXT_LABEL_HISTORY_HIGHEST = "txtLabelHistoryHighest";

	private const string TXT_LABEL_SCORE = "txtLabelScore";

	private const string TXT_LABEL_BACK_TO_WORLD = "txtLabelBackToWorld";

	private const string TXT_LABEL_RETRY = "txtLabelRetry";

	private const string TXT_LABEL_PERFECT = "txtLabelPerfect";

	private const string TXT_LABEL_GOOD = "txtLabelGood";

	private const string TXT_LABEL_NORMAL = "txtLabelNormal";

	private const string TXT_LABEL_MISS = "txtLabelMiss";

	private const string TXT_LABEL_WRONG = "txtLabelWrong";

	private const string TXT_LABEL_COMBO = "txtLabelCombo";

	private const string IMG_SCORE_FILL_AMOUNT = "imgScoreFillAmount";

	private LTextMeshProUGUIBinderWrap<string> m_txtHistoryHighestScore;

	private LTextMeshProUGUIBinderWrap<string> m_txtPerfectInfo;

	private LTextMeshProUGUIBinderWrap<string> m_txtGoodInfo;

	private LTextMeshProUGUIBinderWrap<string> m_txtBadInfo;

	private LTextMeshProUGUIBinderWrap<string> m_txtComboInfo;

	private LTextMeshProUGUIBinderWrap<string> m_txtMissInfo;

	private LTextMeshProUGUIBinderWrap<string> m_txtWrongInfo;

	private LButtonBinderWrap<UnityAction> m_btnExit;

	private LButtonBinderWrap<UnityAction> m_btnRetry;

	private LTextMeshProUGUIBinderWrap<string> m_txtSSS;

	private GameObjectBinderWrapBool m_goS;

	private GameObjectBinderWrapBool m_goAB;

	private GameObjectBinderWrapBool m_goCD;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelHistoryHighest;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelScore;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelBackToWorld;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelRetry;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPerfect;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelGood;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelNormal;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelMiss;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelWrong;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelCombo;

	private LImageBinderWrapFloat m_imgScoreFillAmount;

	private const string SCORE_RATE = "scoreRate";

	private const string CURRENT_SCORE = "currentScore";

	private LImage m_scoreRate;

	private LTMPNumberGraduallyChange m_currentScore;

	private const string SINGLE_SCORE_FORMAT = "{0} ({1:P0})";

	private const float SCORE_PERCENTAGE_CHANGE_START = 0.2f;

	private const float SCORE_PERCENTAGE_CHANGE_END = 1.2f;

	private const string SCORE_PERCENTAGE_CHANGE_SFX = "Play_SFX_System_UI_RhythmGame_Number";

	private TimerComponent m_TimerComponent;

	private const string MUSIC_GAME_RESULT_HISTORY_HIGHEST = "music_game_result_history_highest";

	private const string MUSIC_GAME_RESULT_SCORE = "music_game_result_score";

	private const string MUSIC_GAME_RESULT_BACK_TO_WORLD = "music_game_result_back_to_world";

	private const string MUSIC_GAME_RESULT_RETRY = "music_game_result_retry";

	private const string MUSIC_GAME_RESULT_PERFECT = "music_game_result_perfect";

	private const string MUSIC_GAME_RESULT_GOOD = "music_game_result_good";

	private const string MUSIC_GAME_RESULT_NORMAL = "music_game_result_normal";

	private const string MUSIC_GAME_RESULT_MISS = "music_game_result_miss";

	private const string MUSIC_GAME_RESULT_WRONG = "music_game_result_wrong";

	private const string MUSIC_GAME_RESULT_COMBO = "music_game_result_combo";

	public override void BindComponent()
	{
		base.BindComponent();
		m_scoreRate = bind.GetComponent<LImage>("scoreRate");
		m_currentScore = bind.GetComponent<LTMPNumberGraduallyChange>("currentScore");
		m_txtHistoryHighestScore = new LTextMeshProUGUIBinderWrap<string>("txtHistoryHighestScore", bind);
		m_txtPerfectInfo = new LTextMeshProUGUIBinderWrap<string>("txtPerfectInfo", bind);
		m_txtGoodInfo = new LTextMeshProUGUIBinderWrap<string>("txtGoodInfo", bind);
		m_txtBadInfo = new LTextMeshProUGUIBinderWrap<string>("txtBadInfo", bind);
		m_txtComboInfo = new LTextMeshProUGUIBinderWrap<string>("txtComboInfo", bind);
		m_txtMissInfo = new LTextMeshProUGUIBinderWrap<string>("txtMissInfo", bind);
		m_txtWrongInfo = new LTextMeshProUGUIBinderWrap<string>("txtWrongInfo", bind);
		m_btnExit = new LButtonBinderWrap<UnityAction>("btnExit", bind);
		m_btnRetry = new LButtonBinderWrap<UnityAction>("btnRetry", bind);
		m_txtSSS = new LTextMeshProUGUIBinderWrap<string>("txtSSS", bind);
		m_goS = new GameObjectBinderWrapBool("goS", bind);
		m_goAB = new GameObjectBinderWrapBool("goAB", bind);
		m_goCD = new GameObjectBinderWrapBool("goCD", bind);
		m_txtLabelHistoryHighest = new LTextMeshProUGUIBinderWrap<string>("txtLabelHistoryHighest", bind);
		m_txtLabelScore = new LTextMeshProUGUIBinderWrap<string>("txtLabelScore", bind);
		m_txtLabelBackToWorld = new LTextMeshProUGUIBinderWrap<string>("txtLabelBackToWorld", bind);
		m_txtLabelRetry = new LTextMeshProUGUIBinderWrap<string>("txtLabelRetry", bind);
		m_txtLabelPerfect = new LTextMeshProUGUIBinderWrap<string>("txtLabelPerfect", bind);
		m_txtLabelGood = new LTextMeshProUGUIBinderWrap<string>("txtLabelGood", bind);
		m_txtLabelNormal = new LTextMeshProUGUIBinderWrap<string>("txtLabelNormal", bind);
		m_txtLabelMiss = new LTextMeshProUGUIBinderWrap<string>("txtLabelMiss", bind);
		m_txtLabelWrong = new LTextMeshProUGUIBinderWrap<string>("txtLabelWrong", bind);
		m_txtLabelCombo = new LTextMeshProUGUIBinderWrap<string>("txtLabelCombo", bind);
		m_imgScoreFillAmount = new LImageBinderWrapFloat("imgScoreFillAmount", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		UIManager.Close("pageMusicGame");
		InitWordsText();
		SetAllContents();
		SetButtonsCallback();
	}

	public override void OnOpen()
	{
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.ResultUIOpen);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_TimerComponent.ClearTimer();
	}

	public void OnUpdate(float time)
	{
		if ((bool)m_currentScore)
		{
			m_currentScore.UpdateView(time);
		}
	}

	private void SetAllContents()
	{
		if (!(options is PageMusicGameResultOptions pageMusicGameResultOptions))
		{
			MJLog.LogError("PageMusicGameResult | UI Options类型错误");
			return;
		}
		m_imgScoreFillAmount.Value = pageMusicGameResultOptions.scorePercentage;
		m_currentScore.SetNumber(0f, pageMusicGameResultOptions.scorePercentage, 0.2f, 1.2f);
		m_TimerComponent.AddTimerOnce("scorePercentageChange", PlayScoreChangeSFX, 0.2f);
		float historyHighestScorePercentage = pageMusicGameResultOptions.historyHighestScorePercentage;
		m_txtSSS.Value = GetScoreRateText(AzurWorld.MusicGameMgr.GetScoreRate(historyHighestScorePercentage));
		m_txtHistoryHighestScore.Value = ZString.Format("{0:P2}", historyHighestScorePercentage);
		float num = pageMusicGameResultOptions.perfectCount + pageMusicGameResultOptions.goodCount + pageMusicGameResultOptions.badCount + pageMusicGameResultOptions.missCount + pageMusicGameResultOptions.wrongCount;
		float num2 = 1f / num;
		m_txtPerfectInfo.Value = ZString.Format("{0} ({1:P0})", pageMusicGameResultOptions.perfectCount, (float)pageMusicGameResultOptions.perfectCount * num2);
		m_txtGoodInfo.Value = ZString.Format("{0} ({1:P0})", pageMusicGameResultOptions.goodCount, (float)pageMusicGameResultOptions.goodCount * num2);
		m_txtBadInfo.Value = ZString.Format("{0} ({1:P0})", pageMusicGameResultOptions.badCount, (float)pageMusicGameResultOptions.badCount * num2);
		m_txtMissInfo.Value = ZString.Format("{0} ({1:P0})", pageMusicGameResultOptions.missCount, (float)pageMusicGameResultOptions.missCount * num2);
		m_txtWrongInfo.Value = ZString.Format("{0} ({1:P0})", pageMusicGameResultOptions.wrongCount, (float)pageMusicGameResultOptions.wrongCount * num2);
		m_txtComboInfo.Value = ZString.Format("{0}", pageMusicGameResultOptions.maxComboCount);
		EMusicGameScoreRate scoreRate = AzurWorld.MusicGameMgr.GetScoreRate(pageMusicGameResultOptions.scorePercentage);
		string path = ZString.Format("UI/Atlas/MusicGame/tex_kiborhythmgame1_word_{0}.png", GetScoreRateSpritePostfix(scoreRate));
		m_scoreRate.LoadSprite(path);
		if (GetScoreRateSpritePostfix(scoreRate) == "06" || GetScoreRateSpritePostfix(scoreRate) == "07" || GetScoreRateSpritePostfix(scoreRate) == "08")
		{
			m_TimerComponent.AddTimer("perfect", (float t) =>
			{
				m_goS.Value = true;
			}, 0.23f);
		}
		else if (GetScoreRateSpritePostfix(scoreRate) == "09" || GetScoreRateSpritePostfix(scoreRate) == "10")
		{
			m_TimerComponent.AddTimer("perfect", (float t) =>
			{
				m_goAB.Value = true;
			}, 0.23f);
		}
		else if (GetScoreRateSpritePostfix(scoreRate) == "11" || GetScoreRateSpritePostfix(scoreRate) == "12")
		{
			m_TimerComponent.AddTimer("perfect", (float t) =>
			{
				m_goCD.Value = true;
			}, 0.23f);
		}
	}

	private void SetButtonsCallback()
	{
		m_btnExit.Add = Exit;
		m_btnRetry.Add = Retry;
	}

	private void Exit()
	{
		AzurWorld.MusicGameMgr.StopMusicGame();
		UIManager.Close(name);
	}

	private void Retry()
	{
		AzurWorld.MusicGameMgr.RetryMusicGameFromResultUI();
	}

	private string GetScoreRateSpritePostfix(EMusicGameScoreRate rate)
	{
		return rate switch
		{
			EMusicGameScoreRate.SSS => "06", 
			EMusicGameScoreRate.SS => "07", 
			EMusicGameScoreRate.S => "08", 
			EMusicGameScoreRate.A => "09", 
			EMusicGameScoreRate.B => "10", 
			EMusicGameScoreRate.C => "11", 
			EMusicGameScoreRate.D => "12", 
			_ => "12", 
		};
	}

	private string GetScoreRateText(EMusicGameScoreRate rate)
	{
		return rate switch
		{
			EMusicGameScoreRate.SSS => "SSS", 
			EMusicGameScoreRate.SS => "SS", 
			EMusicGameScoreRate.S => "S", 
			EMusicGameScoreRate.A => "A", 
			EMusicGameScoreRate.B => "B", 
			EMusicGameScoreRate.C => "C", 
			EMusicGameScoreRate.D => "D", 
			_ => null, 
		};
	}

	private void PlayScoreChangeSFX(float dt)
	{
		AudioManager.Play("Play_SFX_System_UI_RhythmGame_Number", null, null, loadAsync: false);
	}

	public void OnEsc()
	{
		Exit();
	}

	private void InitWordsText()
	{
		SetTextInternal(m_txtLabelHistoryHighest, "music_game_result_history_highest");
		SetTextInternal(m_txtLabelScore, "music_game_result_score");
		SetTextInternal(m_txtLabelBackToWorld, "music_game_result_back_to_world");
		SetTextInternal(m_txtLabelRetry, "music_game_result_retry");
		SetTextInternal(m_txtLabelPerfect, "music_game_result_perfect");
		SetTextInternal(m_txtLabelGood, "music_game_result_good");
		SetTextInternal(m_txtLabelNormal, "music_game_result_normal");
		SetTextInternal(m_txtLabelMiss, "music_game_result_miss");
		SetTextInternal(m_txtLabelWrong, "music_game_result_wrong");
		SetTextInternal(m_txtLabelCombo, "music_game_result_combo");
	}

	private void SetTextInternal(LTextMeshProUGUIBinderWrap<string> text, string key)
	{
		string value = TDWordsTable.Get(key);
		if (!string.IsNullOrEmpty(value))
		{
			text.Value = value;
		}
	}
}

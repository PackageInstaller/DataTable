using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameEntranceUIController : UIControllerBase
{
	private Vector2 m_scoreTextAnchorPos;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./StatusSwitching", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateSwitchCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./BottomGroup/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveBtn;

	[AutoBind("./BottomGroup/RewardButton/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_achieveRedMark;

	[AutoBind("./BottomGroup/AtlasButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_atlasBtn;

	[AutoBind("./PlayerScorePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreStateCtrl;

	[AutoBind("./PlayerScorePanel/TextMask/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./ChapterList", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_poolParent;

	public event Action EventOnUpdatePopMsg;

	public event Action<int> EventOnLevelBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_poolParent.childCount; i++)
		{
			GameObjectUtility.AddControllerToGameObject<MiniFishGameEntrancePoolItemUIController>(m_poolParent.GetChild(i).gameObject).EventOnLevelBtnClick += OnLevenBtnClick;
		}
		m_scoreTextAnchorPos = m_scoreText.GetComponent<RectTransform>().anchoredPosition;
	}

	public UIProcess CreateProcess(string _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_uiStateCtrl, _1));
	}

	public UIProcess CreateOpenProcess(int _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_uiStateCtrl, "Show", false, true), new UIPlayingEffectInfo(m_uiStateSwitchCtrl, (_1 == 0) ? "Start" : "List", false, true));
	}

	public UIProcess CreateListProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_uiStateSwitchCtrl, "List"));
	}

	public void UpdateView()
	{
		ConfigDataFishGameInfo configDataFishGameInfo = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(FishGameUtils.GetCurrentGameId());
		int num = configDataFishGameInfo?.InitGroupInfoId.Count ?? 0;
		UpdateRedPoint();
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_poolParent.gameObject, num);
		for (int i = 0; i < num && i < m_poolParent.childCount; i++)
		{
			m_poolParent.GetChild(i).GetComponent<MiniFishGameEntrancePoolItemUIController>().UpdateView(configDataFishGameInfo.InitGroupInfoId.get_Item(i));
		}
	}

	public void UpdateRedPoint()
	{
		m_achieveRedMark.SetActiveSafely(FishGameUtils.IsActivityAchievementShowRedPoint());
	}

	public void StartPopMsg()
	{
		m_scoreStateCtrl.SetActiveSafely(_1: false);
		CancelInvoke("ShowPopMsg");
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024xwd())
		{
			InvokeRepeating("ShowPopMsg", 0f, 6f);
		}
	}

	private void ShowPopMsg()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (projectUPlayerContext.GamePlayer._0024xwd())
		{
			FishScoreInfo fishScoreInfo = projectUPlayerContext.GamePlayer._0024Xwd();
			m_scoreText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FishGamePopMsg), fishScoreInfo.Name, fishScoreInfo.Score);
			m_scoreText.rectTransform.anchoredPosition = m_scoreTextAnchorPos;
			m_scoreStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, (bool flag) =>
			{
				float width = m_scoreText.transform.parent.GetComponent<RectTransform>().rect.width;
				if (flag && m_scoreText.preferredWidth > width)
				{
					m_scoreText.rectTransform.DOAnchorPosX(m_scoreTextAnchorPos.x + width - m_scoreText.preferredWidth, 3f);
				}
			});
		}
		else
		{
			m_scoreStateCtrl.SetActiveSafely(_1: false);
		}
	}

	private void OnLevenBtnClick(int _1)
	{
		if (EventOnLevelBtnClick != null)
		{
			EventOnLevelBtnClick(_1);
		}
	}
}

using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStoryUIController : UIControllerBase
{
	protected JianghuPracticeStoryMapUIController m_mapCtrl;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	protected GameObject m_bgSpine;

	protected GameObject m_challengeBGSpine;

	public Button m_rankButton;

	public Button m_juHuaRankBtn;

	public Button m_eventDetailButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyRoot;

	[AutoBind("./PlayerCurrency/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeTimeText;

	[AutoBind("./PlayerCurrency/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_challengeTimeRoot;

	[AutoBind("./LeftGroup/RankButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_aotorankButton;

	[AutoBind("./LeftGroup/JuLinRankButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_autoJuHuaRankBtn;

	[AutoBind("./LeftGroup/EventDetailButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_aotoEventDetailButton;

	[AutoBind("./RightBottomButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightButtonStateCtrl;

	[AutoBind("./RightBottomButtonGroup/EventButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_eventButton;

	[AutoBind("./RightBottomButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeButton;

	[AutoBind("./RightBottomButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeButtonStateCtrl;

	[AutoBind("./RightBottomButtonGroup/ChallengeButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeEnergyText;

	[AutoBind("./RightBottomButtonGroup/RechallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reChallengeButton;

	[AutoBind("./RightBottomButtonGroup/RechallengeButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_reChallengeEnergyText;

	[AutoBind("./DifficultChangeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_changeGroup;

	[AutoBind("./DifficultChangeGroup/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normalLevelButton;

	[AutoBind("./DifficultChangeGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeLevelButton;

	[AutoBind("./DifficultChangeGroup/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_normalLevelButtonStateCtrl;

	[AutoBind("./DifficultChangeGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeLevelButtonStateCtrl;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgSpineRoot;

	[AutoBind("./MapGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./RightBottomButtonGroup/AssembleButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./RightBottomButtonGroup/FanBaoEnergyOpenGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoEnergyRoot;

	[AutoBind("./RightBottomButtonGroup/FanBaoEnergyOpenGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_faBaoEnergyText;

	[AutoBind("./RightBottomButtonGroup/FanBaoEnergyOpenGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_faBaoEnergyDetailButton;

	protected virtual GameObject BgSpineRoot => m_bgSpineRoot;

	protected virtual GameObject MapRoot => m_mapRoot;

	public event Action EventOnAchievementButtonClick;

	public event Action<int> EventOnPathPointClick;

	public event Action EventOnDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyRoot);
		m_currencyCtrl.Init(0, null);
		m_rankButton = m_aotorankButton;
		m_juHuaRankBtn = m_autoJuHuaRankBtn;
		m_eventDetailButton = m_aotoEventDetailButton;
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
		ClearRes();
	}

	public void HideBG()
	{
		m_bgSpineRoot.SetActiveSafely(p2: false);
		m_mapRoot.SetActiveSafely(p2: false);
	}

	public RectTransform GetPathPoint(int p1)
	{
		if (m_mapCtrl != null)
		{
			return m_mapCtrl.GetPathPoint(p1);
		}
		return null;
	}

	public void CreateMap(string p1, string p2, string p3)
	{
		if (!(m_mapCtrl != null) || !(m_mapCtrl.ResPath == p1))
		{
			ClearRes();
			GameObject asset = AssetUtility.GetAsset<GameObject>(p1);
			if (asset != null)
			{
				GameObject p4 = GameObjectInstanteUtil.Instantiate(asset, MapRoot.transform);
				m_mapCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeStoryMapUIController>(p4);
				m_mapCtrl.ResPath = p1;
				m_mapCtrl.EventOnPathPointClick += OnPathPointClick;
				m_mapCtrl.EventOnAchievementButtonClick += OnAchievementButtonClick;
				m_mapCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			}
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(p2);
			if (asset2 != null)
			{
				m_bgSpine = UnityEngine.Object.Instantiate(asset2, BgSpineRoot.transform);
				m_bgSpine.transform.localPosition = Vector3.zero;
			}
			GameObject asset3 = AssetUtility.GetAsset<GameObject>(p3);
			if (asset3 != null)
			{
				m_challengeBGSpine = UnityEngine.Object.Instantiate(asset3, BgSpineRoot.transform);
				m_challengeBGSpine.transform.localPosition = Vector3.zero;
			}
		}
	}

	public void ClearMoveState()
	{
		if (m_mapCtrl != null)
		{
			m_mapCtrl.ClearMoveState();
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public virtual void UpdatePanel(CliqueChallengeMode p1, int p2, int p3)
	{
		m_bgSpineRoot.SetActiveSafely(p2: true);
		m_mapRoot.SetActiveSafely(p2: true);
		m_challengeTimeRoot.SetActiveSafely(JianghuPracticeUtil.IsShowChallengeTime(p1));
		m_currencyCtrl.Refresh();
		m_eventDetailButton.SetActiveSafely(p1 == CliqueChallengeMode.CliqueChallengeMode_Normal && JianghuPracticeUtil.HasEventPass(p2));
		m_rankButton.SetActiveSafely(JianghuPracticeUtil.SwitchCliqueChallengeTypeToRankType(p2) != RankingListType.RankingListType_None && JianghuPracticeUtil.IsRankShow(p2));
		m_juHuaRankBtn.SetActiveSafely(JianghuPracticeUtil.SwitchCliqueChallengeTypeToRankType(p2) != RankingListType.RankingListType_None && (JianghuPracticeUtil.GetFaBaoEnergyActivityId(CliqueChallengeMode.CliqueChallengeMode_Normal, p2) != 0 || JianghuPracticeUtil.GetFaBaoEnergyActivityId(CliqueChallengeMode.CliqueChallengeMode_Challenge, p2) != 0));
		m_normalLevelButtonStateCtrl.SetToUIStateExtra((p1 == CliqueChallengeMode.CliqueChallengeMode_Normal) ? "Active" : "Inactive", p2: false, p3: false);
		m_challengeLevelButtonStateCtrl.SetToUIStateExtra((p1 == CliqueChallengeMode.CliqueChallengeMode_Challenge) ? "Active" : "Inactive", p2: false, p3: false);
		m_changeGroup.SetActiveSafely(JianghuPracticeUtil.HasChallengeMode(p2));
		UpdateEventOrBattleButton(p1, p3);
		m_bgSpine.SetActiveSafely(p1 == CliqueChallengeMode.CliqueChallengeMode_Normal);
		m_challengeBGSpine.SetActiveSafely(p1 == CliqueChallengeMode.CliqueChallengeMode_Challenge);
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p2);
		m_equipSeparatorButton.SetActiveSafely(configDataCliqueChallengeCliqueInfo.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow);
		UpdateFaBaoEnergyActivityInfo(p1, p2);
	}

	public void UpdateFaBaoEnergyActivityInfo(CliqueChallengeMode p1, int p2)
	{
		int faBaoEnergyActivityId = JianghuPracticeUtil.GetFaBaoEnergyActivityId(p1, p2);
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(faBaoEnergyActivityId);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		m_faBaoEnergyRoot.SetActiveSafely(faBaoEnergyActivityId != 0);
		if (faBaoEnergyActivityId != 0 && iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hke() > currServerTime)
		{
			m_faBaoEnergyRoot.SetActiveSafely(p2: true);
			m_faBaoEnergyText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_JianghuFaBaoTimeTip), UIUtility.TimeSpanToString(iLBOperationalActivityBase._0024hke() - currServerTime)));
		}
		else
		{
			m_faBaoEnergyRoot.SetActiveSafely(p2: false);
		}
	}

	public void UpdateMap(CliqueChallengeMode p1, int p2, int p3)
	{
		m_mapCtrl.UpdateMap(p2, p3, p1);
	}

	public void SetPathPointSelect(CliqueChallengeMode p1, int p2)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p2);
		m_mapCtrl.ShowOrHidePathPointDesc(configDataCliqueChallengeLevelInfo != null, p2);
	}

	public void SwitchPathPointDescState(int p1)
	{
		m_mapCtrl.SwitchPathPointDescState(p1);
	}

	private void UpdateEventOrBattleButton(CliqueChallengeMode p1, int p2)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p2);
		if (configDataCliqueChallengeLevelInfo != null)
		{
			int num = ((!JianghuPracticeUtil.IsLevelPass(p2)) ? configDataCliqueChallengeLevelInfo.EnergyCost : 0);
			m_rightButtonStateCtrl.SetToUIStateExtra("Close");
			if (JianghuPracticeUtil.IsLevelPass(p2) && (configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle || configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle))
			{
				m_rightButtonStateCtrl.SetToUIStateExtra("RechallengeButton");
				m_reChallengeEnergyText.text = num.ToString();
			}
			else if (!JianghuPracticeUtil.IsLevelPass(p2) && configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent)
			{
				m_rightButtonStateCtrl.SetToUIStateExtra("EventButton");
			}
			else if (!JianghuPracticeUtil.IsLevelPass(p2) && (configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle || configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle))
			{
				m_rightButtonStateCtrl.SetToUIStateExtra("ChallengeButton");
				m_challengeButtonStateCtrl.SetToUIStateExtra((p1 == CliqueChallengeMode.CliqueChallengeMode_Challenge) ? "Challenge" : "Normal");
				m_challengeEnergyText.text = num.ToString();
			}
		}
		else
		{
			m_rightButtonStateCtrl.SetToUIStateExtra("Close");
		}
	}

	public void PlayActorMove(int p1, Action p2 = null)
	{
		m_mapCtrl.PlayActorMove(p1, p2);
	}

	public virtual void ClearRes()
	{
		m_mapCtrl = null;
		foreach (GameObject child in m_mapRoot.GetChildren())
		{
			UnityEngine.Object.Destroy(child);
		}
		if (m_bgSpine != null)
		{
			UnityEngine.Object.Destroy(m_bgSpine);
			m_bgSpine = null;
		}
		if (m_challengeBGSpine != null)
		{
			UnityEngine.Object.Destroy(m_challengeBGSpine);
			m_challengeBGSpine = null;
		}
	}

	private void OnPathPointClick(int p1)
	{
		if (EventOnPathPointClick != null)
		{
			EventOnPathPointClick(p1);
		}
	}

	private void OnAchievementButtonClick()
	{
		if (EventOnAchievementButtonClick != null)
		{
			EventOnAchievementButtonClick();
		}
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick();
		}
	}
}

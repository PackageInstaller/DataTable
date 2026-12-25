using System;
using System.Collections;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectHomeUIController : UIControllerBase
{
	public Action EventPlaqueButtonClick;

	private int m_lastPlaqueId = -1;

	private float m_initContentX;

	private Coroutine m_challengeCoroutine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/UpperGroup/ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/UpperGroup/InformationButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_infoBtn;

	[AutoBind("./Root/UpperGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/NoticTipsGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainInstructBtn;

	[AutoBind("./Root/UpperGroup/PrestigeUpperLimitGroup/PrestigeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_prestigeTxt;

	[AutoBind("./Root/UpperGroup/PowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceTxt;

	[AutoBind("./Root/UpperGroup/PrestigeGroup/PrestigeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_reputationTxt;

	[AutoBind("./Root/ButtonFightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_qiecuoBtn;

	[AutoBind("./Root/ButtonFightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qiecuoGray;

	[AutoBind("./Root/ButtonFightGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_qiecuoEndTimeText;

	[AutoBind("./Root/TopLayerGroup/TopLayerScrollView/Viewport/Content/TopLayerUI/ButtonArrangementGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buzhenBtn;

	[AutoBind("./Root/TopLayerGroup/TopLayerScrollView/Viewport/Content/TopLayerUI/ButtonArrangementGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buzhenGray;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/ButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reputationBtn;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/ButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reputationGray;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/RankingListGroup/RankingList/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/BattleReportUIgroup/BattleReport", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reportBtn;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/ReputationPavilionGroup/ReputationPavilion", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chuangongBtn;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/ReputationPavilionGroup/ReputationPavilion", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_chuangongGray;

	[AutoBind("./Root/BackLayerGroup/BackLayerScrollView/Viewport/Content/BackLayer/TempleOfDivineBeastsGroup/TempleOfDivineBeasts", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shenshouBtn;

	[AutoBind("./Root/BackLayerGroup/BackLayerScrollView/Viewport/Content/BackLayer/TempleOfDivineBeastsGroup/BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shenshouGuajiBtn;

	[AutoBind("./Root/BackLayerGroup/BackLayerScrollView/Viewport/Content/BackLayer/TempleOfDivineBeastsGroup/BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shenshouGuajiBtnStateCtrl;

	[AutoBind("./Root/BackLayerGroup/BackLayerScrollView/Viewport/Content/BackLayer/JiGuanFangGroup/JiGuanFangUI", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jiguanBtn;

	[AutoBind("./Root/BackLayerGroup/BackLayerScrollView/Viewport/Content/BackLayer/JiGuanFangGroup/JiGuanFangUI", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_jiguanGray;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/MainHallDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hallDummy;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_plaqueDummy;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView/Viewport/Content/MiddleLayer/PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_plaqueBtn;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_controlScroll;

	[AutoBind("./Root/MiddleLayerGroup/MiddleLayerScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_middleScroll;

	[AutoBind("./Root/BackLayerGroup/BackLayerScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_backScroll;

	[AutoBind("./Root/TopLayerGroup/TopLayerScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_topScroll;

	[AutoBind("./Root/TopLayerGroup/TopLayerScrollView/Viewport/Content/TopLayerUI", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_gotDefenseRewardRdComp;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ScrollRect backScroll = m_backScroll;
		ScrollRect middleScroll = m_middleScroll;
		bool flag = (m_topScroll.enabled = false);
		bool flag3 = (middleScroll.enabled = flag);
		backScroll.enabled = flag3;
		m_controlScroll.onValueChanged.AddListener(OnMiddleScroll);
		m_initContentX = m_controlScroll.content.anchoredPosition.x;
		m_plaqueBtn.OnClick.AddListener(OnPlaqueButtonClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1)
	{
		if (p1)
		{
			m_controlScroll.content.anchoredPosition = new Vector2(m_initContentX, m_controlScroll.content.anchoredPosition.y);
			OnMiddleScroll(Vector2.zero);
		}
		UpdateGrayMaterial();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
		m_forceTxt.text = projectUPlayerContext.GamePlayer._0024yEe().ToString();
		m_prestigeTxt.text = projectUPlayerContext.GamePlayer._0024Ffe() + "/" + projectUPlayerContext.GamePlayer._0024ffe();
		SBSectHomeUIUtil.GetReputationInfo(out var p2, out var _, out var _);
		ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = SBSectHomeUIUtil.LevelToReputationCnf(p2);
		m_reputationTxt.text = string.Format("{0}·{1}", (configDataSBSectReputationInfo != null) ? ConfigDataUtils._0024Shb(configDataSBSectReputationInfo.NameStrKey) : string.Empty, (configDataSBSectReputationInfo != null) ? ConfigDataUtils._0024Shb(configDataSBSectReputationInfo.LevelNameStrKey) : "n");
		m_forceTxt.transform.parent.SetActiveSafely(!SBSectHomeUIUtil.IsOffSeason() && projectUPlayerContext.GamePlayer._0024VEe());
		m_prestigeTxt.transform.parent.SetActiveSafely(!SBSectHomeUIUtil.IsOffSeason());
		m_shenshouGuajiBtn.SetActiveSafely(HuanShouHangUpUtil.CanTakeResourcePoint(p1: true));
		if (m_shenshouGuajiBtn.gameObject.activeSelf)
		{
			HuanShouHangUpUtil.SetHangUpRewardProcessState(m_shenshouGuajiBtnStateCtrl);
		}
		SBSectHomeUIUtil.AttachHallPrefab(m_hallDummy);
		GameObject gameObject = SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy);
		int num = projectUPlayerContext.GamePlayer._0024QEe();
		if (m_lastPlaqueId != num && null != gameObject)
		{
			m_lastPlaqueId = num;
			Image componentInChildren = gameObject.GetComponentInChildren<Image>(includeInactive: false);
			if (null != m_plaqueBtn)
			{
				m_plaqueBtn.targetGraphic = componentInChildren;
			}
		}
		if (m_gotDefenseRewardRdComp is SBSectDefenseRedPointComponent)
		{
			BagItem sBSectDefenseRewardItem = SBSectAttackDefenseUtility.GetSBSectDefenseRewardItem();
			if (sBSectDefenseRewardItem != null)
			{
				((SBSectDefenseRedPointComponent)m_gotDefenseRewardRdComp).SetRewardItemInfo(sBSectDefenseRewardItem);
			}
		}
		m_gotDefenseRewardRdComp._0024nPb();
	}

	private void UpdateGrayMaterial()
	{
		UpdateQieCuoBtnState();
		if (null != m_buzhenGray)
		{
			m_buzhenGray.SetToUIStateExtra((!SBSectHomeUIUtil.CheckFunctionOnSeason(GameFunctionType.GameFunctionType_SelfBuildSect, p2: false)) ? "Grey" : "Common");
		}
		if (null != m_jiguanGray)
		{
			m_jiguanGray.SetToUIStateExtra((!SBSectHomeUIUtil.CheckFunctionOnSeason(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, p2: false)) ? "Grey" : "Common");
		}
		if (null != m_reputationGray)
		{
			m_reputationGray.SetToUIStateExtra(SBSectHomeUIUtil.CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect, p2: false) ? "Grey" : "Common");
		}
		if (null != m_chuangongGray)
		{
			m_chuangongGray.SetToUIStateExtra((!SBSectHomeUIUtil.CheckChuanGongOpen(p1: false)) ? "Grey" : "Common");
		}
	}

	private void UpdateQieCuoBtnState()
	{
		if (m_qiecuoGray == null)
		{
			return;
		}
		if (!SBSectHomeUIUtil.CheckQiecuoOpen(p1: false))
		{
			m_qiecuoGray.SetToUIStateExtra("Grey");
			return;
		}
		SBSectChallengeInfo matchedValidChallenge = SBSectAttackDefenseUtility.GetMatchedValidChallenge();
		m_qiecuoGray.SetToUIStateExtra((matchedValidChallenge == null) ? "Common" : "Discussing");
		if (m_challengeCoroutine != null)
		{
			StopCoroutine(m_challengeCoroutine);
		}
		if (matchedValidChallenge != null)
		{
			m_challengeCoroutine = StartCoroutine(ChallengeEndEnumerator());
		}
	}

	private void OnMiddleScroll(Vector2 p1)
	{
		float horizontalNormalizedPosition = m_controlScroll.horizontalNormalizedPosition;
		ScrollRect topScroll = m_topScroll;
		ScrollRect middleScroll = m_middleScroll;
		float num = (m_backScroll.horizontalNormalizedPosition = horizontalNormalizedPosition);
		float horizontalNormalizedPosition2 = (middleScroll.horizontalNormalizedPosition = num);
		topScroll.horizontalNormalizedPosition = horizontalNormalizedPosition2;
	}

	private void OnPlaqueButtonClick()
	{
		if (EventPlaqueButtonClick != null)
		{
			EventPlaqueButtonClick();
		}
	}

	private IEnumerator ChallengeEndEnumerator()
	{
		for (SBSectChallengeInfo matchedValidChallenge = SBSectAttackDefenseUtility.GetMatchedValidChallenge(); matchedValidChallenge != null; matchedValidChallenge = SBSectAttackDefenseUtility.GetMatchedValidChallenge())
		{
			TimeSpan timeSpan = matchedValidChallenge.StatusTimeoutTime - GameStaticVar.playerContext.GetCurrServerTime();
			string format = StringTableId.StringTableId_SBSectQieCuoTimeOutTip1.GetString();
			if (timeSpan <= TimeSpan.Zero)
			{
				format = StringTableId.StringTableId_SBSectQieCuoTimeOutTip2.GetString();
			}
			string p = string.Format(format, UIUtility.TimeSpanToStringHMS(timeSpan, p2: true));
			m_qiecuoEndTimeText.SetTextSafely(p);
			yield return new WaitForSeconds(1f);
		}
	}
}

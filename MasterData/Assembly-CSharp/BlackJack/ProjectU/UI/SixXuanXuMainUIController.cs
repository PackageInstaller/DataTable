using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuMainUIController : UIControllerBase
{
	private readonly List<SixXuanXuMainRankSummaryItemUIController> m_rankSummaryCtrls = new List<SixXuanXuMainRankSummaryItemUIController>();

	[AutoBind("./Detail/BottomGroup/EntryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_entryButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Root/Ta", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_taStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_backButton;

	[AutoBind("./Detail/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_helpButton;

	[AutoBind("./Detail/BottomGroup/XuanJiFuButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_talismanButton;

	[AutoBind("./Detail/BottomGroup/TaskButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_taskButton;

	[AutoBind("./Detail/BottomGroup/XuanJiFuButton/XianShi", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_talismanTimeLimitTag;

	[AutoBind("./Detail/BottomGroup/TaskButton/XianShi", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_taskTimeLimitTag;

	[AutoBind("./Detail/BottomGroup/TaskButton/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_taskRedPoint;

	[AutoBind("./Detail/Root/RankGroup/BG/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankButton;

	[AutoBind("./Detail/BottomGroup/EnterButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_enterButton;

	[AutoBind("./Detail/PanelTitle/TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText0;

	[AutoBind("./Detail/PanelTitle/TitleText1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText1;

	[AutoBind("./Detail/PanelTitle/TitleText2", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText2;

	[AutoBind("./Detail/PanelTitle/TitleText3", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText3;

	[AutoBind("./Detail/Root/TipGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_descText;

	[AutoBind("./Detail/BottomGroup/TimeText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_activityTimeText;

	[AutoBind("./Detail/Root/RankGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rankRoot;

	[AutoBind("./Detail/Root/RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankRootCtrl;

	[AutoBind("./Detail/Root/RankGroup/Item_01", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rankItem1;

	[AutoBind("./Detail/Root/RankGroup/Item_02", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rankItem2;

	[AutoBind("./Detail/Root/RankGroup/Item_03", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rankItem3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rankSummaryCtrls.Clear();
		AddRankSummaryCtrl(m_rankItem1);
		AddRankSummaryCtrl(m_rankItem2);
		AddRankSummaryCtrl(m_rankItem3);
	}

	public void UpdateEntryButton(bool p1)
	{
		m_entryButton.SetActiveSafely(p1);
	}

	public override void Clear()
	{
		m_rankSummaryCtrls.Clear();
		base.Clear();
	}

	public void UpdateEntryView(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (p1 != null)
		{
			SetTitle(p1.Name);
			ActorSign p2 = ((p1.ActorSignList.Count > 0) ? p1.ActorSignList.get_Item(0) : ActorSign.ActorSign_None);
			m_taStateCtrl.SetToUIStateExtra(GetActorSignStateName(p2));
			m_descText.SetTextSafely(p1.EffectDesc);
			bool flag = SixXuanXuUtil.HasLimitedMission(p1);
			m_taskButton.SetActiveSafely(flag);
			m_talismanTimeLimitTag.SetActiveSafely(flag);
			m_taskTimeLimitTag.SetActiveSafely(flag);
			UpdateTaskRedPoint(p1);
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1.ActivityId);
			string text = ((activityInfo != null) ? OperateActivityUIUtil.GetTimeStr(activityInfo) : string.Empty);
			m_activityTimeText.SetTextSafely(text);
			m_activityTimeText.SetActiveSafely(flag && !string.IsNullOrEmpty(text));
			m_rankRoot.SetActiveSafely(SixXuanXuUtil.IsChallengeLevelTimeUnlock(p1.ID));
		}
	}

	public void UpdateTaskRedPoint(ConfigDataSixXuanXuEntryInfo p1)
	{
		bool flag = SixXuanXuUtil.HasLimitedMission(p1);
		m_taskRedPoint.SetActiveSafely(flag && SixXuanXuUtil.HasMissionRedPoint(p1));
	}

	public void UpdateRankSummary(IList<RankingListPlayerInfo> p1)
	{
		for (int i = 0; i < m_rankSummaryCtrls.Count; i++)
		{
			SixXuanXuRankSummaryViewData p2 = ((p1 != null && i < p1.Count) ? new SixXuanXuRankSummaryViewData
			{
				Rank = i + 1,
				RankingInfo = p1.get_Item(i)
			} : null);
			m_rankSummaryCtrls.get_Item(i).UpdateView(p2);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(int p1, bool p2)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p2 ? "Show" : "Close", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = null;
		if (p2 && SixXuanXuUtil.IsChallengeLevelTimeUnlock(p1))
		{
			uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_rankRootCtrl, "Show", p3: false, p4: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	private void AddRankSummaryCtrl(GameObject p1)
	{
		if (!(p1 == null))
		{
			SixXuanXuMainRankSummaryItemUIController item = GameObjectUtility.AddControllerToGameObject<SixXuanXuMainRankSummaryItemUIController>(p1);
			m_rankSummaryCtrls.Add(item);
		}
	}

	private static string GetActorSignStateName(ActorSign p1)
	{
		switch (p1)
		{
		case ActorSign.ActorSign_Fire:
			return "Orange";
		case ActorSign.ActorSign_Electricity:
			return "Green";
		case ActorSign.ActorSign_Light:
			return "Yellow";
		case ActorSign.ActorSign_Shadow:
			return "Purple";
		case ActorSign.ActorSign_God:
		case ActorSign.ActorSign_Demon:
			return "ShenMo";
		case ActorSign.ActorSign_Dusk:
			return "Greyblue";
		default:
			return "Blue";
		}
	}

	private void SetTitle(string p1)
	{
		SetTitleText(m_titleText0, p1, 0);
		SetTitleText(m_titleText1, p1, 1);
		SetTitleText(m_titleText2, p1, 2);
		SetTitleText(m_titleText3, p1, 3);
	}

	private void SetTitleText(Text p1, string p2, int p3)
	{
		p1.SetTextSafely((!string.IsNullOrEmpty(p2) && p3 < p2.Length) ? p2.get_Chars(p3).ToString() : string.Empty);
	}
}

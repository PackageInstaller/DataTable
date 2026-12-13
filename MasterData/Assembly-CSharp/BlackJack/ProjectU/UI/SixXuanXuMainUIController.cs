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

	public override void Clear()
	{
		m_rankSummaryCtrls.Clear();
		base.Clear();
	}

	public void UpdateEntryView(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 != null)
		{
			SetTitle(_1.Name);
			m_taStateCtrl.SetToUIStateExtra(GetActorSignStateName(_1.ActorSign));
			m_descText.SetTextSafely(_1.EffectDesc);
			bool flag = SixXuanXuUtil.HasLimitedMission(_1);
			m_taskButton.SetActiveSafely(flag);
			m_talismanTimeLimitTag.SetActiveSafely(flag);
			m_taskTimeLimitTag.SetActiveSafely(flag);
			UpdateTaskRedPoint(_1);
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1.ActivityId);
			string text = ((activityInfo != null) ? OperateActivityUIUtil.GetTimeStr(activityInfo) : string.Empty);
			m_activityTimeText.SetTextSafely(text);
			m_activityTimeText.SetActiveSafely(flag && !string.IsNullOrEmpty(text));
			m_rankRoot.SetActiveSafely(SixXuanXuUtil.IsChallengeLevelTimeUnlock(_1.ID));
		}
	}

	public void UpdateTaskRedPoint(ConfigDataSixXuanXuEntryInfo _1)
	{
		bool flag = SixXuanXuUtil.HasLimitedMission(_1);
		m_taskRedPoint.SetActiveSafely(flag && SixXuanXuUtil.HasMissionRedPoint(_1));
	}

	public void UpdateRankSummary(IList<RankingListPlayerInfo> _1)
	{
		for (int i = 0; i < m_rankSummaryCtrls.Count; i++)
		{
			SixXuanXuRankSummaryViewData sixXuanXuRankSummaryViewData = ((_1 != null && i < _1.Count) ? new SixXuanXuRankSummaryViewData
			{
				Rank = i + 1,
				RankingInfo = _1.get_Item(i)
			} : null);
			m_rankSummaryCtrls.get_Item(i).UpdateView(sixXuanXuRankSummaryViewData);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(int _1, bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = null;
		if (_1 && SixXuanXuUtil.IsChallengeLevelTimeUnlock(_1))
		{
			uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_rankRootCtrl, "Show", false, true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	private void AddRankSummaryCtrl(GameObject _1)
	{
		if (!(_1 == null))
		{
			SixXuanXuMainRankSummaryItemUIController item = GameObjectUtility.AddControllerToGameObject<SixXuanXuMainRankSummaryItemUIController>(_1);
			m_rankSummaryCtrls.Add(item);
		}
	}

	private static string GetActorSignStateName(ActorSign _1)
	{
		return _1 switch
		{
			ActorSign.ActorSign_Fire => "Orange", 
			ActorSign.ActorSign_Electricity => "Green", 
			ActorSign.ActorSign_Light => "Yellow", 
			ActorSign.ActorSign_Shadow => "Purple", 
			ActorSign.ActorSign_Dusk => "Greyblue", 
			_ => "Blue", 
		};
	}

	private void SetTitle(string _1)
	{
		SetTitleText(m_titleText0, _1, 0);
		SetTitleText(m_titleText1, _1, 1);
		SetTitleText(m_titleText2, _1, 2);
		SetTitleText(m_titleText3, _1, 3);
	}

	private void SetTitleText(Text _1, string _1, int _1)
	{
		_1.SetTextSafely((!string.IsNullOrEmpty(_1) && _1 < _1.Length) ? _1.get_Chars(_1).ToString() : string.Empty);
	}
}

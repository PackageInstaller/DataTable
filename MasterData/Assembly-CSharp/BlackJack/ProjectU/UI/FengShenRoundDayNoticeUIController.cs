using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenRoundDayNoticeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./HeroState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroState;

	[AutoBind("./AniState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_aniState;

	[AutoBind("./Panel/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Panel/Detail/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./Panel/Detail/ProgressGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_progressStateCtrl;

	[AutoBind("./Panel/Detail/ProgressGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slider;

	[AutoBind("./Panel/Detail/ProgressGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "ShowWhole" : "Show"), new UIPlayingEffectInfo(m_aniState, _1 ? "ShowWhole" : "Show"));
	}

	public void UpdatePanel()
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		ConfigDataFengShenEntryInfo entryInfo = FengShenGameUtil.GetEntryInfo();
		if (roundInfo == null || entryInfo == null)
		{
			Debug.LogError("FengShenDayNotice error: null roundinfo or entryInfo");
			return;
		}
		bool flag = roundInfo.ChiefId == entryInfo.OptionalChiefs.get_Item(0);
		m_heroState.SetToUIStateExtra(flag ? "NeZha" : "YangJian");
		int num = Mathf.Max(FengShenGameUtil.GetServerTotalDay(), 0);
		bool flag2 = FengShenGameUtil.IsNextDayBattleDay();
		string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FengShenTip7), UIUtility.GetSingleChineseNumber(FengShenGameUtil.GetClientLoop(1)));
		string text2 = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FengShenTip3), FengShenGameUtil.GetBattleDayTimer(1), UIUtility.GetSingleChineseNumber(FengShenGameUtil.GetClientLoop(1)));
		m_timeTxt.text = (flag2 ? text : text2);
		int totalDayOfRound = GetTotalDayOfRound(roundInfo.Round);
		CommonUIStateController progressStateCtrl = m_progressStateCtrl;
		string text3;
		if (totalDayOfRound > 10)
		{
			text3 = "15";
		}
		else
		{
			text3 = ((totalDayOfRound > 5) ? "10" : "5");
		}
		progressStateCtrl.SetToUIStateExtra(text3);
		m_slider.value = Mathf.Max((float)(num - 1) * 1f / (float)(totalDayOfRound - 1), 0f);
		for (int i = 1; i <= totalDayOfRound; i++)
		{
			m_iconGroup.transform.GetChild(i - 1).GetComponent<CommonUIStateController>().SetToUIStateExtra((i > num) ? "UnFinished" : "Finished");
		}
	}

	public void ProgressTween()
	{
		int targetDay = Mathf.Max(FengShenGameUtil.GetServerTotalDay(), 0);
		int totalDayOfRound = GetTotalDayOfRound(FengShenGameUtil.GetRoundInfo().Round);
		float num = Mathf.Max((float)targetDay * 1f / (float)(totalDayOfRound - 1), 0f);
		float num2 = ((num > 0f) ? 0.3f : 0f);
		if (num2 < float.Epsilon)
		{
			m_iconGroup.transform.GetChild(targetDay).GetComponent<CommonUIStateController>().SetToUIStateExtra("Now", true);
			return;
		}
		DOTween.To(() => m_slider.value, (float value) =>
		{
			m_slider.value = value;
		}, num, num2).OnComplete(() =>
		{
			if (targetDay < m_iconGroup.transform.childCount)
			{
				m_iconGroup.transform.GetChild(targetDay).GetComponent<CommonUIStateController>().SetToUIStateExtra("Now", true);
			}
		});
	}

	private int GetTotalDayOfRound(int _1)
	{
		int count = ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo().Count;
		return ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1).MaxLoopCount * count;
	}
}

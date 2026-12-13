using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGradeSettleUIController : UIControllerBase
{
	private bool m_isSkipShow;

	private bool m_isPlayingGradeChange;

	private int m_preScore;

	private int m_curScore;

	private GuildBattleGrade m_preGrade;

	private GuildBattleGrade m_curGrade;

	private int m_preStarCount;

	private int m_curStarCount;

	private int m_starShouldChangeCount;

	private int m_leftProtectTimes;

	private GuildBattleGradeSettleStarGroupUIController m_starCtrl;

	private List<UIProcess> m_gradeChangeProcessList = new List<UIProcess>();

	private const int m_peakMaxStarCount = 5;

	[AutoBind("./Detail/DetailGroup/CenterGroup/IconImage/CloseIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_preGradeImage;

	[AutoBind("./Detail/DetailGroup/CenterGroup/IconImage/ShowIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_curGradeImage;

	[AutoBind("./Detail/FontGroup/Yi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./Detail/DetailGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starRoot;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ClickButton/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_clickTip;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/DetailGroup/CenterGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gradeChangeStateCtrl;

	[AutoBind("./Detail/DetailGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gradeLevelStateCtrl;

	[AutoBind("./Detail/LevelProtectionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gradeProtectStateCtrl;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_showEndButton;

	[AutoBind("./Detail/LevelProtectionGroup/RemainNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_protectRemainTimeText;

	[AutoBind("./Detail/RankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_starCanNotChangeTip;

	[AutoBind("./Detail/PlusGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_plusStarCtrl;

	[AutoBind("./Detail/PlusGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_plusStarText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_starCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleGradeSettleStarGroupUIController>(m_starRoot);
	}

	public void SetShowEndButtonShowOrHide(bool _1)
	{
		m_showEndButton.SetActiveSafely(_1);
	}

	public UIProcess GetShowOrHideUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close"));
	}

	public void StartGradeChangeAni(Action _1)
	{
		if (m_curGrade == m_preGrade && m_preStarCount == m_curStarCount)
		{
			if (IsProtectGrade())
			{
				m_gradeChangeProcessList.Clear();
				m_gradeChangeProcessList.AddRange(GetGradeProtectUIProcess());
				StartCoroutine(PlayGradeChangeProcess(_1));
			}
			else
			{
				_1?.Invoke();
			}
			return;
		}
		m_isSkipShow = false;
		m_gradeChangeProcessList.Clear();
		int num = 0;
		num = ((m_curGrade == m_preGrade) ? m_curStarCount : ((m_curGrade > m_preGrade) ? GuildBattleUtil.GetGradeMaxStarCount(m_preGrade) : 0));
		m_gradeChangeProcessList.AddRange(m_starCtrl.GetStarChangeProcess(num, m_preStarCount, m_preScore < m_curScore));
		if (m_curGrade == m_preGrade)
		{
			if (IsProtectGrade())
			{
				m_gradeChangeProcessList.AddRange(GetGradeProtectUIProcess());
			}
			StartCoroutine(PlayGradeChangeProcess(_1));
		}
		else
		{
			m_gradeChangeProcessList.Add(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_gradeLevelStateCtrl, (m_curGrade > m_preGrade) ? "LevelUp" : "LevelDown")));
			m_gradeChangeProcessList.AddRange(GetGradeIconChangeUIProcess());
			int num2 = ((m_preGrade >= m_curGrade) ? ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)m_curGrade).StarLimit : 0);
			m_gradeChangeProcessList.AddRange(m_starCtrl.GetStarChangeProcess(m_curStarCount, num2, m_preScore < m_curScore));
			StartCoroutine(PlayGradeChangeProcess(_1));
		}
	}

	public void StopAni()
	{
		m_isSkipShow = true;
		if (!m_isPlayingGradeChange)
		{
			RefreshGradeInfo();
		}
	}

	public void SetMainState(bool _1, Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1: false, _1: true, delegate
		{
			_1();
		});
	}

	public void SetShowEndState(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: true, _1: false, delegate
		{
			_1();
		});
	}

	public void UpdatePanel(int _1, int _1, int _1, GuildBattleGetRewardState _1, int _1)
	{
		m_leftProtectTimes = _1;
		m_gradeProtectStateCtrl.SetToUIStateExtra("Close", true);
		m_gradeLevelStateCtrl.SetToUIStateExtra("Empty", true);
		m_preScore = _1;
		m_curScore = _1;
		GuildBattleUtil.ParseGradeScore(_1, out m_preGrade, out m_preStarCount);
		GuildBattleUtil.ParseGradeScore(_1, out m_curGrade, out m_curStarCount);
		m_rankText.text = UIUtility.GetComplexChineseNumber(_1 + 1);
		m_preGradeImage.sprite = AssetUtility.GetSprite(GuildBattleUtil.GetGradeIconResPath(m_preGrade));
		m_curGradeImage.sprite = AssetUtility.GetSprite(GuildBattleUtil.GetGradeIconResPath(m_curGrade));
		m_preGradeImage.SetActiveSafely(_1: true);
		m_preGradeImage.gameObject.GetComponent<RectTransform>().localScale = Vector3.one;
		m_curGradeImage.SetActiveSafely(_1: false);
		UpdateStar(m_preGrade, m_preStarCount);
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)m_preGrade);
		if (configDataGuildBattleGradeInfo != null && configDataGuildBattleGradeInfo.BalanceList != null && configDataGuildBattleGradeInfo.BalanceList.Count > _1)
		{
			m_starShouldChangeCount = configDataGuildBattleGradeInfo.BalanceList.get_Item(_1);
		}
		m_protectRemainTimeText.text = (_1 + 1).ToString();
		if (m_preGrade == GuildBattleGrade.GuildBattleGrade_Bronze && m_preStarCount <= 0 && m_starShouldChangeCount < 0)
		{
			m_starCanNotChangeTip.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleGradeCanNotDownTip);
		}
		else if (m_preGrade == GuildBattleGrade.GuildBattleGrade_Peak && m_preStarCount >= 5 && m_starShouldChangeCount > 0)
		{
			m_starCanNotChangeTip.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleGradeCanNotUpTip);
		}
		m_plusStarText.text = string.Format((m_starShouldChangeCount >= 0) ? "+{0}" : "{0}", m_starShouldChangeCount);
		m_plusStarCtrl.SetToUIStateExtra("Show", true);
		m_clickTip.text = _1 switch
		{
			GuildBattleGetRewardState.AlreadyGet => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleGottenSeasonRewardTip), 
			GuildBattleGetRewardState.CanGet => ConfigDataUtils._0024KGb(StringTableId.StringTableId_ClickAndGetRewardTip), 
			_ => ConfigDataUtils._0024KGb(StringTableId.StringTableId_ClickAndContinueTip), 
		};
	}

	private IEnumerator PlayGradeChangeProcess(Action _1)
	{
		m_isPlayingGradeChange = true;
		int i = 0;
		DateTime curTime = Timer.m_currTime;
		bool canPush = true;
		while (i < m_gradeChangeProcessList.Count && (Timer.m_currTime - curTime).TotalSeconds < 120.0)
		{
			if (m_isSkipShow)
			{
				if (i < m_gradeChangeProcessList.Count)
				{
					m_gradeChangeProcessList.get_Item(i).Stop();
				}
				RefreshGradeInfo();
				_1?.Invoke();
				yield break;
			}
			if (canPush)
			{
				canPush = false;
				m_gradeChangeProcessList.get_Item(i).Start(delegate
				{
					canPush = true;
					i++;
				});
			}
			yield return null;
		}
		m_isPlayingGradeChange = false;
		_1?.Invoke();
	}

	private List<UIProcess> GetGradeIconChangeUIProcess()
	{
		List<UIProcess> list = new List<UIProcess>();
		list.Add(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_gradeChangeStateCtrl, "Close")));
		list.Add(UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, OnGuildChangeCloseAniEnd));
		list.Add(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_gradeChangeStateCtrl, "Show")));
		return list;
	}

	private List<UIProcess> GetGradeProtectUIProcess()
	{
		List<UIProcess> list = new List<UIProcess>();
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_gradeProtectStateCtrl, "Show"));
		commonUIStateEffectProcess.AddChild(UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			m_plusStarCtrl.SetToUIStateExtra("Down", true);
			action?.Invoke(obj: true);
		}));
		list.Add(commonUIStateEffectProcess);
		list.Add(UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			m_protectRemainTimeText.text = m_leftProtectTimes.ToString();
			action?.Invoke(obj: true);
		}));
		return list;
	}

	private void OnGuildChangeCloseAniEnd(Action<bool> _1)
	{
		UpdateStar(m_curGrade, (m_curGrade <= m_preGrade) ? GuildBattleUtil.GetGradeMaxStarCount(m_curGrade) : 0, _1: true);
		_1?.Invoke(obj: true);
	}

	private void RefreshGradeInfo()
	{
		m_gradeChangeStateCtrl.SetToUIStateExtra("Show", true);
		UpdateStar(m_curGrade, m_curStarCount, _1: true);
		CommonUIStateController gradeLevelStateCtrl = m_gradeLevelStateCtrl;
		string text;
		if (m_preGrade == m_curGrade)
		{
			text = "Empty";
		}
		else
		{
			text = ((m_preGrade < m_curGrade) ? "LevelUp" : "LevelDown");
		}
		gradeLevelStateCtrl.SetToUIStateExtra(text, true);
		bool flag = IsProtectGrade();
		m_gradeProtectStateCtrl.SetToUIStateExtra(flag ? "Show" : "Close", true);
		m_plusStarCtrl.SetToUIStateExtra((!flag) ? "Show" : "Down", true);
		m_protectRemainTimeText.text = m_leftProtectTimes.ToString();
	}

	private void UpdateStar(GuildBattleGrade _1, int _1, bool _1 = false)
	{
		m_starCtrl.UpdateStar(_1, GuildBattleUtil.GetGradeMaxStarCount(_1), _1);
	}

	private bool IsProtectGrade()
	{
		if (m_preGrade != GuildBattleGrade.GuildBattleGrade_Bronze && m_curGrade == m_preGrade && m_preStarCount >= m_curStarCount)
		{
			return m_starShouldChangeCount < m_curStarCount - m_preStarCount;
		}
		return false;
	}
}

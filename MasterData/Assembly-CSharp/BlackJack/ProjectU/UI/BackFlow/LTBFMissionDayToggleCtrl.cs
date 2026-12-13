using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFMissionDayToggleCtrl : UIControllerBase
{
	public Action<int> ActionOnDayBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dayBtn;

	[AutoBind("./DayText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dayText;

	[AutoBind("./RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_dayRedComp;

	public int Day { get; private set; }

	public bool IsUnlock { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dayBtn.AddClickListener(OnDayBtnClick);
	}

	public void InitInfo(ConfigDataBackFlowActivity _1, int _1)
	{
		Day = _1;
		m_dayText.SetTextSafely(string.Format(StringTableId.StringTableId_TheDayth.GetString(), UIUtility.GetChineseNumbers(_1)));
		m_dayRedComp._0024dpb(0, _1.ID.ToString(), _1: false);
		m_dayRedComp._0024dpb(1, _1.ToString());
		m_dayRedComp._0024cpb();
	}

	public void UpdateInfo(bool _1)
	{
		int missionDay = OperateBackFlowUtil.GetMissionDay();
		IsUnlock = missionDay >= Day;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (_1)
		{
			text = "Activate";
		}
		else
		{
			text = (IsUnlock ? "Inactivate" : "Lock");
		}
		stateCtrl.SetToUIStateExtra(text, true, false);
	}

	private void OnDayBtnClick()
	{
		if (ActionOnDayBtnClick != null)
		{
			ActionOnDayBtnClick(Day);
		}
	}
}

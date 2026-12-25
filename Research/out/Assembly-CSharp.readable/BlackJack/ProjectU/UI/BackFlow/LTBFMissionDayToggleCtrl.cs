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

	public void InitInfo(ConfigDataBackFlowActivity p1, int p2)
	{
		Day = p2;
		m_dayText.SetTextSafely(string.Format(StringTableId.StringTableId_TheDayth.GetString(), UIUtility.GetChineseNumbers(p2)));
		m_dayRedComp._0024oPb(0, p1.ID.ToString(), p3: false);
		m_dayRedComp._0024oPb(1, p2.ToString());
		m_dayRedComp._0024nPb();
	}

	public void UpdateInfo(bool p1)
	{
		int missionDay = OperateBackFlowUtil.GetMissionDay();
		IsUnlock = missionDay >= Day;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p2;
		if (p1)
		{
			p2 = "Activate";
		}
		else
		{
			p2 = (IsUnlock ? "Inactivate" : "Lock");
		}
		stateCtrl.SetToUIStateExtra(p2, p2: true, p3: false);
	}

	private void OnDayBtnClick()
	{
		if (ActionOnDayBtnClick != null)
		{
			ActionOnDayBtnClick(Day);
		}
	}
}

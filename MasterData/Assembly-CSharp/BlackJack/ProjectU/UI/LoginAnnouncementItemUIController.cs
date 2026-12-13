using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LoginAnnouncementItemUIController : UIControllerBase
{
	private static string[] mcsMonth;

	public int miIndex;

	public LoginAnnouncementUIController m_announcementUIController;

	public LoginAnnouncementUIController.LoginAnnouncement mData;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_toggle;

	[AutoBind("./Detail/DateGroup/MonthText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_month;

	[AutoBind("./Detail/DateGroup/DayText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_day;

	[AutoBind("./Detail/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_name;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetToggleValueChangedListener("m_toggle", OnToggle);
		InitMonthStrings();
	}

	private void InitMonthStrings()
	{
		if (mcsMonth == null)
		{
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_January);
			string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_February);
			string text3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_March);
			string text4 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_April);
			string text5 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_May);
			string text6 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_June);
			string text7 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_July);
			string text8 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_August);
			string text9 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_September);
			string text10 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_October);
			string text11 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_November);
			string text12 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_December);
			mcsMonth = new string[12]
			{
				text, text2, text3, text4, text5, text6, text7, text8, text9, text10,
				text11, text12
			};
		}
	}

	public void UpdateInfo(int _1, LoginAnnouncementUIController.LoginAnnouncement _1)
	{
		mData = _1;
		miIndex = _1;
		m_month.text = Month2String(mData.Month);
		m_day.text = mData.Day.ToString();
		m_name.text = mData.Name;
	}

	private void OnToggle(UIControllerBase _1, bool _1)
	{
		if ((m_announcementUIController != null) & _1)
		{
			m_announcementUIController.ChangeAnnouncementContent(this);
		}
	}

	private string Month2String(int _1)
	{
		if (_1 > 0 && _1 < 13)
		{
			return mcsMonth[_1 - 1];
		}
		return mcsMonth[0];
	}
}

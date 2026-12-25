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
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_January);
			string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_February);
			string text3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_March);
			string text4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_April);
			string text5 = ConfigDataUtils._0024thb(StringTableId.StringTableId_May);
			string text6 = ConfigDataUtils._0024thb(StringTableId.StringTableId_June);
			string text7 = ConfigDataUtils._0024thb(StringTableId.StringTableId_July);
			string text8 = ConfigDataUtils._0024thb(StringTableId.StringTableId_August);
			string text9 = ConfigDataUtils._0024thb(StringTableId.StringTableId_September);
			string text10 = ConfigDataUtils._0024thb(StringTableId.StringTableId_October);
			string text11 = ConfigDataUtils._0024thb(StringTableId.StringTableId_November);
			string text12 = ConfigDataUtils._0024thb(StringTableId.StringTableId_December);
			mcsMonth = new string[12]
			{
				text, text2, text3, text4, text5, text6, text7, text8, text9, text10,
				text11, text12
			};
		}
	}

	public void UpdateInfo(int p1, LoginAnnouncementUIController.LoginAnnouncement p2)
	{
		mData = p2;
		miIndex = p1;
		m_month.text = Month2String(mData.Month);
		m_day.text = mData.Day.ToString();
		m_name.text = mData.Name;
	}

	private void OnToggle(UIControllerBase p1, bool p2)
	{
		if ((m_announcementUIController != null) & p2)
		{
			m_announcementUIController.ChangeAnnouncementContent(this);
		}
	}

	private string Month2String(int p1)
	{
		if (p1 > 0 && p1 < 13)
		{
			return mcsMonth[p1 - 1];
		}
		return mcsMonth[0];
	}
}

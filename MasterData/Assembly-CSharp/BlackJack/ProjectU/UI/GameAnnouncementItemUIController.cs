using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GameAnnouncementItemUIController : UIControllerBase
{
	public enum E_TYPE
	{
		E_BIG,
		E_SMALL,
		E_NOTICE
	}

	public int miIndex;

	public GameAnnouncementUIController m_announcementUIController;

	public E_TYPE meType;

	public GameAnnouncementUIController.LoginAnnouncement mData;

	public GameAnnouncementUIController.LoginAnnouncement.AnnounceType meAnnouncementType = GameAnnouncementUIController.LoginAnnouncement.AnnounceType.Notice;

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
	}

	public void UpdateInfo(GameAnnouncementUIController.LoginAnnouncement.AnnounceType _1, int _1, GameAnnouncementUIController.LoginAnnouncement _1)
	{
		mData = _1;
		meAnnouncementType = _1;
		meType = ((meAnnouncementType != GameAnnouncementUIController.LoginAnnouncement.AnnounceType.Notice) ? E_TYPE.E_SMALL : E_TYPE.E_NOTICE);
		miIndex = _1;
		m_month.text = mData.Month.ToString();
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
}

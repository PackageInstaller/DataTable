using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class moduleLimitTime : UIModule
{
	private const string TXT_LIMIT_TIME = "txt_limitTime";

	private const string IMG_ICON = "img_icon";

	private const string TIMER_LIMIT_TIME = "LimitTimeTimer";

	private const float TIMER_INTERVAL = 1f;

	private const string ICON_COUNTDOWN_SOLID = "Assets/Arts/UI/Page/Common/icon/tex_common_icon_countdown_02.png";

	private const string ICON_COUNTDOWN_TRANSPARENT = "Assets/Arts/UI/Page/Common/icon/tex_common_icon_countdown_03.png";

	private LTextMeshProUGUIBinderWrap<string> m_txtLimitTime;

	private LImageBinderWrap<string> m_imgIcon;

	private TimerComponent m_timer;

	private double m_countdownDeadTime;

	private moduleLimitTimeOptions m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLimitTime = new LTextMeshProUGUIBinderWrap<string>("txt_limitTime", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void Destroy()
	{
		StopLimitTimeTimer();
		base.Destroy();
	}

	public void refreshView(moduleLimitTimeOptions data)
	{
		m_data = data;
		StopLimitTimeTimer();
		m_countdownDeadTime = 0.0;
		m_txtLimitTime.Value = string.Empty;
		m_imgIcon.Value = (data.bShowLimitTxt ? "Assets/Arts/UI/Page/Common/icon/tex_common_icon_countdown_03.png" : "Assets/Arts/UI/Page/Common/icon/tex_common_icon_countdown_02.png");
		if (data.bShowLimitTxt)
		{
			if (data.deadTime > 0.0)
			{
				RefreshOwnedLimitTime(data.deadTime);
			}
			else if (data.guid != 0)
			{
				BagManager.BagItemData itemByGuid = AzurWorld.BagMgr.getItemByGuid(data.guid);
				int num = ((itemByGuid != null && itemByGuid.deadTime > 0) ? itemByGuid.deadTime : 0);
				RefreshOwnedLimitTime(num);
			}
			else
			{
				m_txtLimitTime.Value = TDWordsTable.GetValue("limit_time_use");
			}
		}
	}

	public void RefreshViewFromLua(bool bShowLimitTxt, double deadTime, ulong guid, int itemId)
	{
		moduleLimitTimeOptions moduleLimitTimeOptions2 = ClassManager.Get<moduleLimitTimeOptions>();
		moduleLimitTimeOptions2.bShowLimitTxt = bShowLimitTxt;
		moduleLimitTimeOptions2.deadTime = deadTime;
		moduleLimitTimeOptions2.guid = guid;
		moduleLimitTimeOptions2.itemId = itemId;
		refreshView(moduleLimitTimeOptions2);
	}

	private void RefreshOwnedLimitTime(double deadTime)
	{
		if (deadTime <= 0.0)
		{
			m_txtLimitTime.Value = TDWordsTable.GetValue("item_expired");
			return;
		}
		m_countdownDeadTime = deadTime;
		UpdateOwnedLimitTimeText();
		if (deadTime > TimeUtility.NowServer)
		{
			m_timer.AddTimer("LimitTimeTimer", OnLimitTimeTimerTick, 1f);
		}
	}

	private void OnLimitTimeTimerTick(float _)
	{
		UpdateOwnedLimitTimeText();
		if (m_countdownDeadTime <= TimeUtility.NowServer)
		{
			StopLimitTimeTimer();
		}
	}

	private void UpdateOwnedLimitTimeText()
	{
		if (m_countdownDeadTime <= TimeUtility.NowServer)
		{
			m_txtLimitTime.Value = TDWordsTable.GetValue("item_expired");
			m_data.bExpiredCallback?.Invoke();
		}
		else
		{
			m_txtLimitTime.Value = TimeUtility.GetLeftTimeString2(m_countdownDeadTime);
		}
	}

	private void StopLimitTimeTimer()
	{
		m_timer?.RemoveTimer("LimitTimeTimer");
	}

	public void StartDeadlineCountdown(double deadlineTimestamp)
	{
		m_timer?.RemoveTimer("LimitTimeTimer");
		m_imgIcon.Value = "Assets/Arts/UI/Page/Common/icon/tex_common_icon_countdown_03.png";
		m_txtLimitTime.Value = TimeUtility.GetDeadlineLeftTimeString(deadlineTimestamp);
		m_timer.AddTimer("LimitTimeTimer", (float f) =>
		{
			m_txtLimitTime.Value = TimeUtility.GetDeadlineLeftTimeString(deadlineTimestamp);
		}, 1f);
	}
}

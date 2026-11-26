using System;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageWeeklyBossAddCount")]
public class PageWeeklyBossAddCount : Page, ICheckable
{
	private const string ON_CLICK_CLOSE = "on_click_close";

	private const string ON_CLICK_CANCEL = "on_click_cancel";

	private const string ON_CLICK_CONFIRM = "on_click_confirm";

	private const string ON_CLICK_BG = "on_click_bg";

	private const string TXT_TIME = "txt_time";

	private const string CELL_ENTRUST_TASK_REWARD = "cell_entrust_task_reward";

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LButtonBinderWrap<UnityAction> m_onClickCancel;

	private LButtonBinderWrap<UnityAction> m_onClickConfirm;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private UIBindingBinderWrap<CellEntrustTaskReward> m_cellReward;

	private int _timerId;

	private PageWeeklyBossAddCountParam m_param;

	private int _itemId;

	private int _itemType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickClose = new LButtonBinderWrap<UnityAction>("on_click_close", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("on_click_cancel", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("on_click_confirm", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("on_click_bg", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_cellReward = new UIBindingBinderWrap<CellEntrustTaskReward>("cell_entrust_task_reward", bind, this);
	}

	public override void Created()
	{
		m_onClickClose.Add = _OnClickClose;
		m_onClickConfirm.Add = _OnClickConfirm;
		m_onClickCancel.Add = _OnClickClose;
		m_onClickBg.Add = _OnClickClose;
		_OnTimer(0f);
		_timerId = TimerMgr.instance.Repeat(_OnTimer, 1f);
		m_param = (PageWeeklyBossAddCountParam)options;
		if (m_param != null)
		{
			_itemId = m_param.itemId;
			_itemType = m_param.itemType;
			_RefreshCellReward();
		}
	}

	public override void OnClose()
	{
		m_onClickClose.Remove = _OnClickClose;
		m_onClickConfirm.Remove = _OnClickConfirm;
		m_onClickCancel.Remove = _OnClickClose;
		m_onClickBg.Remove = _OnClickClose;
		TimerMgr.instance.Stop(_timerId);
		base.OnClose();
	}

	public void _OnClickConfirm()
	{
		_OnClickClose();
	}

	public void _OnClickClose()
	{
		UIManager.Close(name);
	}

	public bool Check(UIOptions options)
	{
		if (options is PageWeeklyBossEntrustParam)
		{
			if (UIManager.GetTopPage(EUIGroup.Stack).name != "pageMainCity")
			{
				return false;
			}
			if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
			{
				return false;
			}
		}
		return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
	}

	private void _OnTimer(float _)
	{
		string value = TDWordsTable.GetData("ui_pageStamina_02").words.value;
		DateTime dateTime = TimeUtility.TimestampToDateTime(TimeUtility.NowServer);
		string text = TimeUtility.SecondToString((float)(GetNextMonday4AM(dateTime) - dateTime).TotalSeconds, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_txtTime.Value = StringTool.Format(value, text, text);
	}

	private void _RefreshCellReward()
	{
		int itemNum = AzurWorld.DungeonEntrustManager.GetItemNum(_itemType, _itemId);
		m_cellReward.Value.SetRewardData(_itemType, _itemId, itemNum, $"{itemNum}/1");
	}

	private static DateTime GetNextMonday4AM(DateTime now)
	{
		int num = (int)(7 + (now.DayOfWeek - 1)) % 7;
		DateTime dateTime = now.Date.AddDays(-num).AddHours(4.0);
		if (now >= dateTime)
		{
			return dateTime.AddDays(7.0);
		}
		return dateTime;
	}
}

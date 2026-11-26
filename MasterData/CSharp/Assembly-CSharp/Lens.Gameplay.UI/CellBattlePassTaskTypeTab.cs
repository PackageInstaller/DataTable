using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattlePassTaskTypeTab : UIModule
{
	private const string TXT_SELECT_NAME = "txtSelectName";

	private const string TXT_UN_SELECT_NAME = "txtUnSelectName";

	private const string TAB_ID = "tabId";

	private const string TXT_REMAIN_TIME = "txtRemainTime";

	private const string ACTIVE_REMAIN_TIME = "activeRemainTime";

	private const string TXT_SELECT_EN = "txtSelectEn";

	private const string TXT_UN_SELECT_EN = "txtUnSelectEn";

	private const string TXT_UN_SELECT_REMAIN_TIME = "txtUnSelectRemainTime";

	private const string ACTIVE_UN_SELECT_REMAIN_TIME = "activeUnSelectRemainTime";

	private LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnSelectName;

	private LTabItemBinderWrapInt m_tabId;

	private LTextMeshProUGUIBinderWrap<string> m_txtRemainTime;

	private GameObjectBinderWrapBool m_activeRemainTime;

	private LStaticDecorateTxtBinderWrap<string> m_txtSelectEn;

	private LStaticDecorateTxtBinderWrap<string> m_txtUnSelectEn;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnSelectRemainTime;

	private GameObjectBinderWrapBool m_activeUnSelectRemainTime;

	private const string RECT_OFF_TXT = "rectOffTxt";

	private const string RECT_ON_TXT = "rectOnTxt";

	private const string RECT_RED_DOT = "rectRedDot";

	private const string TAB_ITEM = "tabItem";

	private RectTransform m_rectOffTxt;

	private RectTransform m_rectOnTxt;

	private RectTransform m_rectRedDot;

	private LTabItem m_tabItem;

	private TimerComponent timerComp;

	private int m_cacheTaskType;

	private string m_cacheRedDotStr;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectOffTxt = bind.GetComponent<RectTransform>("rectOffTxt");
		m_rectOnTxt = bind.GetComponent<RectTransform>("rectOnTxt");
		m_rectRedDot = bind.GetComponent<RectTransform>("rectRedDot");
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txtSelectName", bind);
		m_txtUnSelectName = new LTextMeshProUGUIBinderWrap<string>("txtUnSelectName", bind);
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_txtRemainTime = new LTextMeshProUGUIBinderWrap<string>("txtRemainTime", bind);
		m_activeRemainTime = new GameObjectBinderWrapBool("activeRemainTime", bind);
		m_txtSelectEn = new LStaticDecorateTxtBinderWrap<string>("txtSelectEn", bind);
		m_txtUnSelectEn = new LStaticDecorateTxtBinderWrap<string>("txtUnSelectEn", bind);
		m_txtUnSelectRemainTime = new LTextMeshProUGUIBinderWrap<string>("txtUnSelectRemainTime", bind);
		m_activeUnSelectRemainTime = new GameObjectBinderWrapBool("activeUnSelectRemainTime", bind);
	}

	public override void Created()
	{
		timerComp = AddComponent<TimerComponent>();
	}

	public void InitData(int taskType)
	{
		m_cacheTaskType = taskType;
		m_tabId.Value = taskType;
		RegisterRedDot();
		string value;
		string value2;
		switch (taskType)
		{
		case 1:
			value = TDWordsTable.GetValue("ui_battlepass_task_type_01");
			value2 = "art_battlepass_10";
			break;
		case 2:
			value = TDWordsTable.GetValue("ui_battlepass_task_type_02");
			value2 = "art_battlepass_11";
			break;
		case 3:
			value = TDWordsTable.GetValue("ui_battlepass_task_type_03");
			value2 = "art_battlepass_12";
			break;
		default:
			value = "";
			value2 = "";
			break;
		}
		m_txtSelectName.Value = value;
		m_txtUnSelectName.Value = value;
		m_txtSelectEn.Value = value2;
		m_txtUnSelectEn.Value = value2;
		UpdateCountDown();
	}

	public override void OnClose()
	{
		timerComp.ClearTimer();
		UnRegisterRedDot();
		base.OnClose();
	}

	private void UpdateCountDown()
	{
		bool flag = false;
		switch (m_cacheTaskType)
		{
		case 1:
			flag = false;
			break;
		case 2:
			flag = true;
			break;
		case 3:
			flag = true;
			break;
		}
		m_activeRemainTime.Value = flag;
		m_activeUnSelectRemainTime.Value = flag;
		float num = 0f;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			num = (flag ? 19.6f : 4.6f);
		}
		else
		{
			num = (flag ? 18.1f : 2.4f);
		}
		m_rectOnTxt.GetLocalPosition(out var x, out var y, out var z);
		m_rectOnTxt.SetLocalPosition(x, num, z);
		m_rectOffTxt.GetLocalPosition(out x, out y, out z);
		m_rectOffTxt.SetLocalPosition(x, num, z);
		timerComp.ClearTimer();
		if (flag)
		{
			timerComp.AddTimer("BattlePassTaskType", UpdateRemainTime, 1f);
			UpdateRemainTime(0f);
		}
	}

	private void UpdateRemainTime(float delta)
	{
		double nowServer = TimeUtility.NowServer;
		if (m_cacheTaskType == 2)
		{
			int remainTime = (int)math.floor(store.GetWeeklyTaskEndTimeStamp() - nowServer);
			string value = store.FormatTimeStr(remainTime);
			m_txtRemainTime.Value = value;
			m_txtUnSelectRemainTime.Value = value;
		}
		else if (m_cacheTaskType == 3)
		{
			int remainTime2 = (int)math.floor(store.GetCurBattlePassTaskEndTimeStamp() - nowServer);
			string value2 = store.FormatTimeStr(remainTime2);
			m_txtRemainTime.Value = value2;
			m_txtUnSelectRemainTime.Value = value2;
		}
	}

	private void RegisterRedDot()
	{
		UnRegisterRedDot();
		m_cacheRedDotStr = store.GetTaskTypeRedDotName(m_cacheTaskType);
		if (m_cacheRedDotStr != null)
		{
			m_rectRedDot.gameObject.SetActive(value: true);
			AzurWorld.RedDotMgr.BindRedDotRenderer(m_cacheRedDotStr, m_rectRedDot.gameObject);
		}
		else
		{
			m_rectRedDot.gameObject.SetActive(value: false);
		}
	}

	private void UnRegisterRedDot()
	{
		if (m_cacheRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cacheRedDotStr);
			m_cacheRedDotStr = null;
		}
	}
}

using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleActivityVersionSign : ModuleGameEvent_Base
{
	protected const string TEXT_TIME = "text_time";

	protected const string TEXT_DESC = "text_desc";

	protected const string BUTTON_HELP = "button_help";

	protected LTextMeshProUGUIBinderWrap<string> m_textTime;

	protected LTextMeshProUGUIBinderWrap<string> m_textDesc;

	protected LButtonBinderWrap<UnityAction> m_buttonHelp;

	protected const string ANIMATION = "animation";

	protected const string SIGN_LIST_NODE = "signListNode";

	protected const string IMG_BG = "img_bg";

	protected const string IMAGE_ACTIVITY_TITLE = "image_activityTitle";

	protected Animation m_animation;

	protected RectTransform m_signListNode;

	protected LImage m_imgBg;

	protected LImage m_imageActivityTitle;

	private int m_actId;

	private double m_endTime;

	private string m_backgroundPath;

	private TDGameEvents m_activityConfig;

	private List<TDGameEventsDayAttendance2d> m_configList;

	private GameActivityVersionSignStore m_store;

	private TableComponent<CellItemVersionSign> m_cellItems;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_signListNode = bind.GetComponent<RectTransform>("signListNode");
		m_imgBg = bind.GetComponent<LImage>("img_bg");
		m_imageActivityTitle = bind.GetComponent<LImage>("image_activityTitle");
		m_textTime = new LTextMeshProUGUIBinderWrap<string>("text_time", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("text_desc", bind);
		m_buttonHelp = new LButtonBinderWrap<UnityAction>("button_help", bind);
	}

	public override void Created()
	{
		m_cellItems = AddComponent<TableComponent<CellItemVersionSign>>();
		m_store = StoreManager.GetStore<GameActivityVersionSignStore>();
		m_buttonHelp.Add = OnClickHelp;
		EventAdapter<EGameActivityVersionSignEvent>.GetInstance().RegisterEvent(EGameActivityVersionSignEvent.CheckSignRewardTip, OnCheckSignRewardTip);
		EventAdapter<EGameActivityVersionSignEvent>.GetInstance().RegisterEvent(EGameActivityVersionSignEvent.SignDataChanged, OnSignDataChanged);
		AzurWorld.SettingManager?.RegisterEvent(ESettingEvent.ResolutionChanged, OnResolutionChanged);
	}

	public override void OnClose()
	{
		ClearTimer();
		EventAdapter<EGameActivityVersionSignEvent>.GetInstance().UnregisterEvent(EGameActivityVersionSignEvent.CheckSignRewardTip, OnCheckSignRewardTip);
		EventAdapter<EGameActivityVersionSignEvent>.GetInstance().UnregisterEvent(EGameActivityVersionSignEvent.SignDataChanged, OnSignDataChanged);
		m_buttonHelp.Remove = OnClickHelp;
		m_cellItems.Clear();
	}

	public override void Destroy()
	{
		AzurWorld.SettingManager?.UnregisterEvent(ESettingEvent.ResolutionChanged, OnResolutionChanged);
		base.Destroy();
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		m_activityConfig = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		m_configList = TDGameEventsDayAttendance2dTable.GetEventTplConfigsByEventIdSorted(m_activityConfig.systemId);
		InitView();
		if (!isRefresh)
		{
			AudioManager.Play("Play_SFX_System_UI_Event_VersionSignIn_Open");
		}
	}

	private void OnClickHelp()
	{
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = m_activityConfig.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void OnSignDataChanged(EGameActivityVersionSignEvent signEvent, VarList varList)
	{
		int num = varList.GetInt(0);
		if (m_actId == num)
		{
			RefreshSignList();
		}
	}

	private void OnCheckSignRewardTip(EGameActivityVersionSignEvent signEvent, VarList varList)
	{
		int dayId = varList.GetInt(0);
		int t = varList.GetInt(1);
		int t2 = varList.GetInt(2);
		if (m_store.GetSignState(m_actId, dayId) == EGameActivityVersionSignState.Unlock)
		{
			m_store.ReqCsProtoDoSign(m_actId, OnSignComplete);
		}
		else
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", t, t2);
		}
	}

	private void OnSignComplete()
	{
		RefreshSignList();
	}

	private void InitView()
	{
		TDGameEventsDayAttendanceGroup2d data = TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>.GetData(m_activityConfig.systemId);
		if (data == null)
		{
			MJLog.LogError("TDGameEventsDayAttendanceGroup2dTable is null, m_systemId:{0}", m_activityConfig.systemId, ELogModule.Activity);
			return;
		}
		m_textDesc.Value = m_activityConfig.desc.value;
		string text = m_imgBg.GetResourcePath();
		string text2 = ((data.backgroundui.Length != 0) ? data.backgroundui.SafeGetData(0) : null);
		if (!string.IsNullOrEmpty(text2))
		{
			text = text2;
			m_imgBg.LoadSprite(text, isAtlas: false);
		}
		m_backgroundPath = text;
		RefreshBackgroundOffset();
		if (data.backgroundTittle.Length != 0)
		{
			string path = data.backgroundTittle.SafeGetData(0);
			m_imageActivityTitle.LoadSprite(path, isAtlas: false);
		}
		InitEndCountDownTimer();
		RefreshSignList();
	}

	private void RefreshBackgroundOffset()
	{
		if (!m_imgBg)
		{
			return;
		}
		m_imgBg.rectTransform.anchoredPosition = Vector2.zero;
		if (!string.IsNullOrEmpty(m_backgroundPath))
		{
			string parentPageName = GetParentPageName();
			if (AppConfigManager.IsPcPlatformForUI && ResolutionUtility.CheckSuperWidthScreen())
			{
				m_imgBg.rectTransform.anchoredPosition = TDArtScreenOffsetTable.GetScreenOffset(m_backgroundPath, parentPageName, 1);
			}
			else if (ResolutionUtility.CheckFoldScreen())
			{
				m_imgBg.rectTransform.anchoredPosition = TDArtScreenOffsetTable.GetScreenOffset(m_backgroundPath, parentPageName, 0);
			}
		}
	}

	private void OnResolutionChanged(ESettingEvent eventType, VarList varList)
	{
		RefreshBackgroundOffset();
	}

	private void InitEndCountDownTimer()
	{
		if (AzurWorld.CommonTimeManager.TryGetEndTime(m_activityConfig.timelimit, out var endTime))
		{
			m_endTime = endTime;
		}
		UpdateEndCountDownTimer(0f);
		NewOrResetTimer("ModuleActivityVersionSignTimer", UpdateEndCountDownTimer, 1f, -1);
	}

	private void UpdateEndCountDownTimer(float deltaTime)
	{
		double nowServer = TimeUtility.NowServer;
		if (!(m_endTime - nowServer < 0.0))
		{
			m_textTime.Value = TimeUtility.LeftCountdownShow(m_endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		}
	}

	private void RefreshSignList()
	{
		int childCount = m_signListNode.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = m_signListNode.GetChild(i);
			CellItemVersionSign cellItemVersionSign = m_cellItems.Spawn(child.gameObject, i);
			if (m_configList != null && i < m_configList.Count)
			{
				TDGameEventsDayAttendance2d config = m_configList.get_Item(i);
				EGameActivityVersionSignState signState = m_store.GetSignState(m_actId, config.date);
				cellItemVersionSign.SetData(config, signState);
			}
		}
	}
}

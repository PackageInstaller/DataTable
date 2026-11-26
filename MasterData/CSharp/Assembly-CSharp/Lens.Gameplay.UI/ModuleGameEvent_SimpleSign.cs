using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_SimpleSign : ModuleGameEvent_Base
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

	private TableComponent<CellItemSimpleSign> m_cellItems;

	private GameEventData m_gameEventData;

	private List<GameEventRewardState> m_rewardStateList;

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
		m_cellItems = AddComponent<TableComponent<CellItemSimpleSign>>();
		m_buttonHelp.Add = OnClickHelp;
	}

	public override void OnClose()
	{
		ClearTimer();
		m_buttonHelp.Remove = OnClickHelp;
		m_cellItems.Clear();
		base.OnClose();
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		m_textDesc.Value = data.desc.value;
		if (AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime))
		{
			m_endTime = endTime;
		}
		UpdateEndCountDownTimer(0f);
		ClearTimer();
		NewOrResetTimer("ModuleActivityVersionSignTimer", UpdateEndCountDownTimer, 1f, -1);
		m_gameEventData = StoreManager.GetStore<GameEventStore>().GetHistoryGameEventData(m_actId);
		if (m_gameEventData != null)
		{
			m_rewardStateList = m_gameEventData.GetAllRewardStates();
			RefreshSignList();
			if (!isRefresh)
			{
				AudioManager.Play("Play_SFX_System_UI_Event_VersionSignIn_Open");
			}
		}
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
			CellItemSimpleSign cellItemSimpleSign = m_cellItems.Spawn(child.gameObject, i);
			if (m_rewardStateList != null && i < m_rewardStateList.Count)
			{
				cellItemSimpleSign.SetData(m_rewardStateList.get_Item(i));
			}
		}
	}

	private void OnClickHelp()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = data.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}
}

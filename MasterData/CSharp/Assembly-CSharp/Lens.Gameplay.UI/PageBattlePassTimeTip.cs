using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.BattlePass;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassTimeTip")]
public class PageBattlePassTimeTip : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected const string TXT_DESC = "txtDesc";

	protected const string TXT_REMAIN_TIME = "txtRemainTime";

	protected const string TXT_OLD_DAY = "txtOldDay";

	protected const string TXT_NEW_DAY = "txtNewDay";

	protected const string TXT_OLD_EXP = "txtOldExp";

	protected const string TXT_NEW_EXP = "txtNewExp";

	protected const string TXT_TIME_TITLE = "txtTimeTitle";

	protected const string TXT_EXP_TITLE = "txtExpTitle";

	protected const string TXT_TIP = "txtTip";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOldDay;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNewDay;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOldExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNewExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTimeTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExpTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTip;

	protected const string RECT_MODULE_COMMON_TIP_SMALL = "rect_moduleCommonTipSmall";

	protected RectTransform m_rectModuleCommonTipSmall;

	private TimerComponent timerComp;

	private ModuleCommonTip moduleCommonTip;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModuleCommonTipSmall = bind.GetComponent<RectTransform>("rect_moduleCommonTipSmall");
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_txtRemainTime = new LTextMeshProUGUIBinderWrap<string>("txtRemainTime", bind);
		m_txtOldDay = new LTextMeshProUGUIBinderWrap<string>("txtOldDay", bind);
		m_txtNewDay = new LTextMeshProUGUIBinderWrap<string>("txtNewDay", bind);
		m_txtOldExp = new LTextMeshProUGUIBinderWrap<string>("txtOldExp", bind);
		m_txtNewExp = new LTextMeshProUGUIBinderWrap<string>("txtNewExp", bind);
		m_txtTimeTitle = new LTextMeshProUGUIBinderWrap<string>("txtTimeTitle", bind);
		m_txtExpTitle = new LTextMeshProUGUIBinderWrap<string>("txtExpTitle", bind);
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("txtTip", bind);
	}

	public override void Created()
	{
		moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_rectModuleCommonTipSmall.gameObject);
		timerComp = AddComponent<TimerComponent>();
		m_txtTimeTitle.Value = TDWordsTable.GetValue("Battle_Pass_Shortterm_Tip_Desc1");
		m_txtExpTitle.Value = TDWordsTable.GetValue("Battle_Pass_Shortterm_Tip_Desc3");
		m_txtTip.Value = TDWordsTable.GetValue("ui_pass_temporary_tote");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("Battle_Pass_Shortterm_Tip_Title");
		pageCommonTipParams.hideCancel = false;
		pageCommonTipParams.hideConfirm = false;
		moduleCommonTip.InitModule(pageCommonTipParams);
		store.SetShorttermTipShown();
		RefreshView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		timerComp.AddTimer("TimeTipRemainTime", UpdateRemainTime, 1f);
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		timerComp.ClearTimer();
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	private void RefreshView()
	{
		m_txtDesc.Value = TDWordsTable.GetValue("Battle_Pass_Shortterm_Tip_Desc");
		int intVal = TDMallGameTable.GetData("BATTLE_PASS_SHORTTERM_OLDDAY").intVal;
		int intVal2 = TDMallGameTable.GetData("BATTLE_PASS_SHORTTERM_NEWDAY").intVal;
		int intVal3 = TDMallGameTable.GetData("BATTLE_PASS_LEVEL_UP_EXP").intVal;
		int intVal4 = TDMallGameTable.GetData("BATTLE_PASS_LEVEL_UP_SHORTTERM_EXP").intVal;
		m_txtOldDay.Value = TDWordsTable.Get("Battle_Pass_Shortterm_Tip_Desc2", intVal);
		m_txtNewDay.Value = TDWordsTable.Get("Battle_Pass_Shortterm_Tip_Desc2", intVal2);
		m_txtOldExp.Value = $"{intVal3}";
		m_txtNewExp.Value = $"{intVal4}";
		UpdateRemainTime(0f);
	}

	private void UpdateRemainTime(float delta)
	{
		double nowServer = TimeUtility.NowServer;
		int num = (int)math.floor(store.GetCurBattlePassTaskEndTimeStamp() - nowServer);
		if (num <= 0)
		{
			UIManager.Close(name);
			return;
		}
		string arg = store.FormatTimeStr(num);
		m_txtRemainTime.Value = TDWordsTable.Get("Battle_Pass_Shortterm_Tip_time", arg);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		if ((uint)eventId <= 3u)
		{
			OnClickClose();
		}
	}
}

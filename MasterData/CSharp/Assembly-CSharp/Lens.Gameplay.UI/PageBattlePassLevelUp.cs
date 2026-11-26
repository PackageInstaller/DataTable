using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.BattlePass;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassLevelUp")]
public class PageBattlePassLevelUp : Page, IEscSystem, IUISystem, ICheckable
{
	private const string TXT_LEVEL_UP_TIPS = "txtLevelUpTips";

	private const string TXT_OLD_LEVEL = "txtOldLevel";

	private const string TXT_NEW_LEVEL = "txtNewLevel";

	private const string ON_CLICK_BG = "onClickBg";

	private LTextMeshProUGUIBinderWrap<string> m_txtLevelUpTips;

	private LTextMeshProUGUIBinderWrap<string> m_txtOldLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtNewLevel;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevelUpTips = new LTextMeshProUGUIBinderWrap<string>("txtLevelUpTips", bind);
		m_txtOldLevel = new LTextMeshProUGUIBinderWrap<string>("txtOldLevel", bind);
		m_txtNewLevel = new LTextMeshProUGUIBinderWrap<string>("txtNewLevel", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClickBg", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickBg.Add = OnClickBg;
		m_txtLevelUpTips.Value = TDWordsTable.GetValue("ui_battlepass_levelup");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is BattlePassLevelUpOptions battlePassLevelUpOptions)
		{
			SetLevelInfo(battlePassLevelUpOptions.oldLevel, battlePassLevelUpOptions.newLevel);
		}
		AudioManager.Play("Play_SFX_System_UI_SeasonPass_GetReward");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public bool Check(UIOptions options)
	{
		if (options is BattlePassLevelUpOptions)
		{
			return BattlePassStore.CheckShowBattlePass();
		}
		return false;
	}

	public void SetLevelInfo(int oldLevel, int newLevel)
	{
		m_txtOldLevel.Value = oldLevel.ToString();
		m_txtNewLevel.Value = newLevel.ToString();
	}

	private void OnClickBg()
	{
		UIManager.Close(name);
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		m_timer.ClearTimer();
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

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}
}

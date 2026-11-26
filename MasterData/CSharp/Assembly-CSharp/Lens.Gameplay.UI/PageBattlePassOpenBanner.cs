using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassOpenBanner")]
public class PageBattlePassOpenBanner : Page, IEscSystem, IUISystem, ICheckable
{
	private const string TXT_NAME = "txtName";

	private const string TXT_OPEN_TIPS = "txtOpenTips";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtOpenTips;

	private TimerComponent m_timer;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtOpenTips = new LTextMeshProUGUIBinderWrap<string>("txtOpenTips", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_txtName.Value = TDWordsTable.GetValue("ui_battlepass_title");
		m_txtOpenTips.Value = TDWordsTable.GetValue("ui_battlepass_unlock_1");
	}

	public bool Check(UIOptions options)
	{
		return BattlePassStore.CheckShowBattlePass();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange);
		StoreManager.GetStore<ShopStore>().EnterPassportStaticPoint();
		AudioManager.Play("Play_SFX_System_UI_SeasonPass_Intro_01");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		PlayOpenAnim();
	}

	private void PlayOpenAnim()
	{
		m_timer.AddTimerOnce("openBannerClose", (float _) =>
		{
			UIManager.Close(name);
			UIManager.Open("pageBattlePassOpenShow");
		}, 2f);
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
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}
}

using Azur.Gameplay.UI;
using Lens.Gameplay.UI.MainCity;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMenuBgChangeDefalt : UIModule, IModuleMenuBgChangeMainUiVisibility
{
	private const string ON_CLICK_CHANGE = "onClick_change";

	private const string ACTIVE_CHANGE = "activeChange";

	private const string ACTIVE_USED = "activeUsed";

	private const string ACTIVE_UI_ROOT = "activeUIRoot";

	private LButtonBinderWrap<UnityAction> m_onClickChange;

	private GameObjectBinderWrapBool m_activeChange;

	private GameObjectBinderWrapBool m_activeUsed;

	private GameObjectBinderWrapBool m_activeUIRoot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickChange = new LButtonBinderWrap<UnityAction>("onClick_change", bind);
		m_activeChange = new GameObjectBinderWrapBool("activeChange", bind);
		m_activeUsed = new GameObjectBinderWrapBool("activeUsed", bind);
		m_activeUIRoot = new GameObjectBinderWrapBool("activeUIRoot", bind);
	}

	public override void Created()
	{
		m_onClickChange.Add = OnClickChange;
		MainMenuStore.EscBackgroundSyncedFromServer += OnEscBackgroundSyncedFromServer;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshActiveState();
	}

	public override void OnClose()
	{
		m_onClickChange.Remove = OnClickChange;
		MainMenuStore.EscBackgroundSyncedFromServer -= OnEscBackgroundSyncedFromServer;
		base.OnClose();
	}

	private void OnEscBackgroundSyncedFromServer(EMainMenuBgTabType tab)
	{
		if (tab == EMainMenuBgTabType.Default)
		{
			RefreshActiveState();
		}
	}

	private void OnClickChange()
	{
		MainMenuStore.RequestSaveEscBackgroundDraft(EMainMenuBgTabType.Default);
	}

	private void RefreshActiveState()
	{
		bool flag = MainMenuBgChangeState.CurrentTab == EMainMenuBgTabType.Default;
		m_activeChange.Value = !flag;
		m_activeUsed.Value = flag;
	}

	public void RefreshActiveStateAfterPageOpen()
	{
		RefreshActiveState();
	}

	public void SetMainUiContentVisible(bool mainVisible)
	{
		m_activeUIRoot.Value = mainVisible;
	}
}

using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMainCarrierPigeons : UIModule
{
	private const string BTN_PIGEON = "btn_carrierPigeon";

	private const string RED_DOT = "redDot";

	protected ActionBinderWrap p_btnPigeon;

	protected BinderWrap<bool> p_redDot;

	public override void BindComponent()
	{
		base.BindComponent();
		p_btnPigeon = new ActionBinderWrap("btn_carrierPigeon", bind);
		p_redDot = new BinderWrap<bool>("redDot", bind);
	}

	public override void Created()
	{
		p_btnPigeon += new UnityAction(OnClickCarrierPigeon);
		RefreshRedDot(EPamiStoreEvent.PamiLetterSync, null);
		EventAdapter<EPamiStoreEvent>.instance.RegisterEvent(EPamiStoreEvent.PamiLetterSync, RefreshRedDot);
	}

	public override void Destroy()
	{
		EventAdapter<EPamiStoreEvent>.instance.UnregisterEvent(EPamiStoreEvent.PamiLetterSync, RefreshRedDot);
		base.Destroy();
	}

	public void RefreshRedDot(EPamiStoreEvent eventName, VarList data)
	{
		bool value = false;
		SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
		foreach (KeyValuePair<int, TDPamiLetterCategory> item in TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance())
		{
			TDPamiLetterCategory value2 = item.Value;
			if (store.GetSystemIsOpen(value2.systemId) && PamiMailManager.ShowCategoryRedDot(value2.id))
			{
				value = true;
				break;
			}
		}
		p_redDot.value = value;
	}

	public void OnClickCarrierPigeon()
	{
		UIManager.Open<PagePamiMailbox>();
	}
}

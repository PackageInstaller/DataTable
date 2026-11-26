using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PetDuelArena;

public class CellKiboArenaInitPickCard : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string MODULE_KIBO_CARD_DISPLAY = "ModuleKiboCardDisplay";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected UIBindingBinderWrap<ModuleKiboCardDisplay> m_moduleKiboCardDisplay;

	private KiboDuelFormationPetInfo petInfo;

	public List<int> tagIDs = new List<int>();

	public int index;

	public Action<ulong> clickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_moduleKiboCardDisplay = new UIBindingBinderWrap<ModuleKiboCardDisplay>("ModuleKiboCardDisplay", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleKiboCardDisplay.Dispose();
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public void SetData(KiboDuelFormationPetInfo petInfo, int index, Action<ulong> clickCallback)
	{
		this.index = index;
		this.petInfo = petInfo;
		m_moduleKiboCardDisplay.Value.SetData(petInfo);
		this.clickCallback = clickCallback;
	}

	public void RefreshSelect(ulong guid)
	{
		m_moduleKiboCardDisplay.Value.RefreshSelectByGuid(guid);
	}

	public void OnClick()
	{
		clickCallback?.Invoke(petInfo.guid);
	}
}

using System;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using UnityEngine;

namespace Azur.Gameplay.UI.Simulator;

[CSPage("PageCreateTestTeam")]
public class PageCreateTestTeam : Page, IEscSystem, IUISystem
{
	private const string SCROLL_HERO = "scrollHero";

	private const string SCROLL_PET = "scrollPet";

	private const string BTN_CLOSE = "btn_close";

	private LList m_scrollHero;

	private LList m_scrollPet;

	private LButton m_btnClose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollHero = bind.GetComponent<LList>("scrollHero");
		m_scrollPet = bind.GetComponent<LList>("scrollPet");
		m_btnClose = bind.GetComponent<LButton>("btn_close");
	}

	public override void Created()
	{
		BindComponent();
		AddUIListeners();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_scrollHero.totalCount = 3;
		m_scrollHero.ReloadData(isReload: true);
		m_scrollPet.totalCount = 3;
		m_scrollPet.ReloadData(isReload: true);
	}

	public override void OnClose()
	{
		m_scrollHero.totalCount = 0;
		m_scrollHero.ReloadData(isReload: true);
		m_scrollPet.totalCount = 0;
		m_scrollPet.ReloadData(isReload: true);
		base.OnClose();
	}

	public override void Destroy()
	{
		RemoveUIListeners();
		base.Destroy();
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void AddUIListeners()
	{
		RemoveUIListeners();
		m_btnClose.onClick.AddListener(OnEsc);
		LList scrollHero = m_scrollHero;
		scrollHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollHero.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroSlot));
		LList scrollPet = m_scrollPet;
		scrollPet.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollPet.onAddHandler, new Action<GameObject, int, bool>(OnAddPetSlot));
	}

	private void RemoveUIListeners()
	{
		m_btnClose.onClick.RemoveAllListeners();
		m_scrollHero.onAddHandler = null;
		m_scrollPet.onAddHandler = null;
	}

	private void OnAddPetSlot(GameObject arg1, int arg2, bool arg3)
	{
		CellSlot.CellSlotData data = new CellSlot.CellSlotData
		{
			slotIndex = arg2,
			cellSLotType = CellSlot.CellSLotType.Pet,
			id = BattleSimulatorManager.instance.battleTeam.GetPetIdByTeamIndex(arg2)
		};
		arg1.GetComponentInChildren<CellSlot>().SetData(data);
	}

	private void OnAddHeroSlot(GameObject arg1, int arg2, bool arg3)
	{
		CellSlot.CellSlotData data = new CellSlot.CellSlotData
		{
			slotIndex = arg2,
			cellSLotType = CellSlot.CellSLotType.Hero,
			id = BattleSimulatorManager.instance.battleTeam.GetHeroIdByTeamIndex(arg2)
		};
		arg1.GetComponentInChildren<CellSlot>().SetData(data);
	}
}

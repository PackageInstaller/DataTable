using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRealTimeCatchControlPC : UIModule
{
	protected const string ON_PET_CATCH = "onPetCatch";

	protected const string ON_UP_PET_CATCH = "onUp_petCatch";

	protected const string ON_DOWN_PET_CATCH = "onDown_petCatch";

	protected LButtonBinderWrap<UnityAction> m_onPetCatch;

	protected LButtonBinderWrap<UnityAction> m_onUpPetCatch;

	protected LButtonBinderWrap<UnityAction> m_onDownPetCatch;

	protected const string TRANS_COUNTER = "transCounter";

	protected const string TRANS_DODGE = "transDodge";

	protected RectTransform m_transCounter;

	protected RectTransform m_transDodge;

	private const int CountermeasuresSkillSystemId = 3002;

	private SystemUnlockStore m_systemUnlockStore;

	private bool m_systemUnlockEventRegistered;

	private SkillCdTimer cdTimer = new SkillCdTimer();

	public override void BindComponent()
	{
		base.BindComponent();
		m_transCounter = bind.GetComponent<RectTransform>("transCounter");
		m_transDodge = bind.GetComponent<RectTransform>("transDodge");
		m_onPetCatch = new LButtonBinderWrap<UnityAction>("onPetCatch", bind);
		m_onUpPetCatch = new LButtonBinderWrap<UnityAction>("onUp_petCatch", bind);
		m_onDownPetCatch = new LButtonBinderWrap<UnityAction>("onDown_petCatch", bind);
	}

	public override void Created()
	{
		m_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		AddModule<ModuleBattleDodgeSkillBtn, GameObject>(this, m_transDodge.gameObject);
		AddModule<ModuleBattleCountermeasuresSkillBtn, GameObject>(this, m_transCounter.gameObject);
		m_onPetCatch.Add = OnPetCatchClick;
		m_onDownPetCatch.Add = OnDown_PetCatchMobile;
		m_onUpPetCatch.Add = OnUp_PetCatchMobile;
	}

	public override void OnOpen()
	{
		RegisterSystemUnlockEvent();
		RefreshCountermeasuresSkillSystem();
		BindTimer();
		cdTimer.StartTimer();
	}

	private void OnDown_PetCatchMobile()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: true);
	}

	private void OnUp_PetCatchMobile()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: false);
	}

	private void OnPetCatchClick()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.Shoot();
	}

	public override void OnClose()
	{
		UnregisterSystemUnlockEvent();
		cdTimer.StopTimer();
	}

	private void RegisterSystemUnlockEvent()
	{
		if (!m_systemUnlockEventRegistered && EventAdapter<ESystemUnlockEvent>.instance != null)
		{
			EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
			m_systemUnlockEventRegistered = true;
		}
	}

	private void UnregisterSystemUnlockEvent()
	{
		if (m_systemUnlockEventRegistered)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.UnregisterEvent(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
			m_systemUnlockEventRegistered = false;
		}
	}

	private void OnSystemUnlockUpdate(ESystemUnlockEvent id, VarList args)
	{
		if (args != null && args.GetInt(0) == 3002)
		{
			RefreshCountermeasuresSkillSystem();
		}
	}

	private void RefreshCountermeasuresSkillSystem()
	{
		if (!(m_transCounter == null))
		{
			if (m_systemUnlockStore == null)
			{
				m_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
			}
			if (m_systemUnlockStore != null && AzurWorld.IntegrateMgr?.SystemUnlockModule != null)
			{
				bool systemIsOpen = m_systemUnlockStore.GetSystemIsOpen(3002);
				AzurWorld.IntegrateMgr.SystemUnlockModule.TryShowOrHide(3002, m_transCounter, systemIsOpen);
			}
		}
	}

	private void BindTimer()
	{
		foreach (UIEntity value in modules.Values)
		{
			if (value is ISkillCdTimerListener skillCdTimerListener)
			{
				skillCdTimerListener.BindTimer(cdTimer);
			}
		}
	}
}

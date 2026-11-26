using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.KiboDuelArena;

public class CellKiboArenaSwapSummon : UIModule
{
	private const string FILL_HP = "fillHp";

	private const string TXT_INDEX = "txt_index";

	private const string ICON_PET = "iconPet";

	private const string ACTIVE_NUM = "activeNum";

	private const string ON_CLICK = "onClick";

	private const string ACTIVE_BAN = "activeBan";

	private const string TXT_BAN_TIME = "txt_banTime";

	private LImageBinderWrapFloat m_fillHp;

	private LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	private LImageBinderWrap<string> m_iconPet;

	private GameObjectBinderWrapBool m_activeNum;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private GameObjectBinderWrapBool m_activeBan;

	private LTextMeshProUGUIBinderWrap<string> m_txtBanTime;

	private const string ANI = "ani";

	private Animation m_ani;

	private AliveEntity entity;

	private TimerComponent m_timer;

	private ulong guid;

	private int entityID;

	private float maxHp;

	private Action<ulong> onClickCallback;

	private bool inSwap;

	private float banEndTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ani = bind.GetComponent<Animation>("ani");
		m_fillHp = new LImageBinderWrapFloat("fillHp", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_iconPet = new LImageBinderWrap<string>("iconPet", bind);
		m_activeNum = new GameObjectBinderWrapBool("activeNum", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_activeBan = new GameObjectBinderWrapBool("activeBan", bind);
		m_txtBanTime = new LTextMeshProUGUIBinderWrap<string>("txt_banTime", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClick.Add = () =>
		{
			onClickCallback?.Invoke(guid);
		};
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.RefreshDiableSwapState, OnRefreshDisableSwapState);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.EndSwapSummon, OnExitSwap);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.ClickConfirmSwapSummon, OnSwapEnd);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.RefreshDiableSwapState, OnRefreshDisableSwapState);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.EndSwapSummon, OnExitSwap);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public void SetData(ulong guid, int entityId, int index, Action<ulong> onClick)
	{
		inSwap = true;
		this.guid = guid;
		entityID = entityId;
		onClickCallback = onClick;
		entity = EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
		if (entity != null)
		{
			maxHp = entity.data.aliveProperty.maxHp;
		}
		PetData nestPet = StoreManager.GetStore<KiBoDuelStore>().GetNestPet(guid);
		string petIcon = TDBaseTable<TDPetTable, TDPet, int>.GetData(nestPet.configId).GetPetIcon((int)nestPet.IsSpecialPet());
		m_iconPet.Value = petIcon;
		m_txtIndex.Value = index.ToString();
		m_timer.AddTimer(Update, 1f);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.ClickConfirmSwapSummon, OnSwapEnd);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.ClickConfirmSwapSummon, OnSwapEnd);
		m_activeNum.Value = AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad;
		Update(0f);
		OnRefreshDisableSwapState();
	}

	private void OnSwapEnd(EKiboArenaSystemEvent e, VarList v)
	{
		ulong num = v.GetUlong(0);
		if (guid == num)
		{
			m_ani.Rewind();
			m_ani.Play("anim_KiboDuelInsideCard_selected");
		}
	}

	private void Update(float f)
	{
		if (inSwap)
		{
			if (entity != null && entity.IsValid() && maxHp != 0f)
			{
				float hp = entity.data.aliveProperty.hp;
				m_fillHp.Value = hp / maxHp;
			}
			else
			{
				m_fillHp.Value = 0f;
			}
			if (m_activeBan.Value)
			{
				double num = Math.Max(0.0, Math.Floor(banEndTime - TimeManager.localTime));
				m_txtBanTime.Value = $"{num}";
			}
		}
	}

	private void OnExitSwap(EKiboArenaSystemEvent e = EKiboArenaSystemEvent.None, VarList v = null)
	{
		guid = 0uL;
		inSwap = false;
	}

	private void OnRefreshDisableSwapState(EKiboArenaSystemEvent e = EKiboArenaSystemEvent.None, VarList v = null)
	{
		if (guid != 0L && (v == null || v.GetUlong(0) == guid))
		{
			bool flag = AzurWorld.KiboArenaSystemMgr.CheckCanSwap(guid, out var endTime);
			m_activeBan.Value = !flag;
			banEndTime = endTime;
			double num = Math.Max(0.0, Math.Floor(banEndTime - TimeManager.localTime));
			m_txtBanTime.Value = $"{num}";
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		m_activeNum.Value = AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad;
	}
}

using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Nest.Inside;

public class CellNestSwapSummon : UIModule
{
	private const string FILL_HP = "fillHp";

	private const string TXT_INDEX = "txt_index";

	private const string ICON_PET = "iconPet";

	private const string ACTIVE_NUM = "activeNum";

	private const string ON_CLICK = "onClick";

	private LImageBinderWrapFloat m_fillHp;

	private LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	private LImageBinderWrap<string> m_iconPet;

	private GameObjectBinderWrapBool m_activeNum;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private const string ANI = "ani";

	private Animation m_ani;

	private AliveEntity entity;

	private TimerComponent m_timer;

	private ulong guid;

	private int entityID;

	private float maxHp;

	private Action<ulong> onClickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ani = bind.GetComponent<Animation>("ani");
		m_fillHp = new LImageBinderWrapFloat("fillHp", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_iconPet = new LImageBinderWrap<string>("iconPet", bind);
		m_activeNum = new GameObjectBinderWrapBool("activeNum", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClick.Add = () =>
		{
			onClickCallback?.Invoke(guid);
		};
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.ClickConfirmSwapSummon, OnSwapEnd);
	}

	public void SetData(ulong guid, int entityId, int index, Action<ulong> onClick)
	{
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
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.ClickConfirmSwapSummon, OnSwapEnd);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.ClickConfirmSwapSummon, OnSwapEnd);
		m_activeNum.Value = AppConfigManager.IsPcPlatformForUI;
		Update(0f);
	}

	private void OnSwapEnd(EKiboDuelEvent e, VarList v)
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
		if (entity != null && entity.IsValid() && maxHp != 0f)
		{
			float hp = entity.data.aliveProperty.hp;
			m_fillHp.Value = hp / maxHp;
		}
		else
		{
			m_fillHp.Value = 0f;
		}
	}
}

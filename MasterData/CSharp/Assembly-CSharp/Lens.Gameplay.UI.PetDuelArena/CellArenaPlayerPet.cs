using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class CellArenaPlayerPet : UIModule
{
	protected const string FILL_HP = "fillHp";

	protected const string ICON_PET = "iconPet";

	protected const string ACTIVE_EMPTY = "activeEmpty";

	protected const string ACTIVE_PET = "activePet";

	protected RectTransformBinderWrapVector2 m_fillHp;

	protected LImageBinderWrap<string> m_iconPet;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activePet;

	protected const string FILL_MASK_MP = "FillMaskMp";

	protected const string ANI = "ani";

	protected const string FILL_MASK = "FillMask";

	protected RectTransform m_fillMaskMp;

	protected Animator m_ani;

	protected RectTransform m_fillMask;

	protected int lastEntityId;

	public int entityId;

	protected KiBoEntity entity;

	protected float maxHp;

	protected float maxSp;

	protected TimerComponent m_timer;

	protected bool isEmpty;

	private GameObject m_cellGo;

	private Vector2 OriSize;

	private Vector2 OriSizeMp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_fillMaskMp = bind.GetComponent<RectTransform>("FillMaskMp");
		m_ani = bind.GetComponent<Animator>("ani");
		m_fillMask = bind.GetComponent<RectTransform>("FillMask");
		m_fillHp = new RectTransformBinderWrapVector2("fillHp", bind);
		m_iconPet = new LImageBinderWrap<string>("iconPet", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_activePet = new GameObjectBinderWrapBool("activePet", bind);
	}

	public override void Created()
	{
		isEmpty = true;
		m_timer = AddComponent<TimerComponent>();
		OriSize = m_fillMask.sizeDelta;
		OriSizeMp = m_fillMaskMp.sizeDelta;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
	}

	public void SetCellGo(GameObject go)
	{
		m_cellGo = go;
	}

	public void Init()
	{
		isEmpty = true;
	}

	public void SetDead(bool dead)
	{
		m_ani?.SetBool("Dead", dead);
	}

	public void OnEnter(int entityId)
	{
		lastEntityId = 0;
		this.entityId = entityId;
		entity = EntityManager.GetEntity(entityId)?.GetEntity<KiBoEntity>();
		if (entity != null)
		{
			ShowPetIcon();
			m_activeEmpty.Value = false;
			m_activePet.Value = true;
			isEmpty = false;
			m_timer.ClearTimer();
			m_timer.AddTimer("update", ArenaUpdate, 0.6f);
		}
	}

	public void OnDeath()
	{
		if (entityId != 0 || entity != null)
		{
			entityId = 0;
			lastEntityId = 0;
			entity = null;
			isEmpty = true;
			m_timer.ClearTimer();
			SetDead(dead: true);
		}
	}

	public void OnReplace(int newEntityId)
	{
		SetDead(dead: false);
		lastEntityId = entityId;
		entityId = newEntityId;
		entity = EntityManager.GetEntity(newEntityId)?.GetEntity<KiBoEntity>();
		if (entity == null)
		{
			return;
		}
		m_activeEmpty.Value = false;
		m_activePet.Value = true;
		isEmpty = false;
		m_ani?.Play("Switch");
		m_timer.ClearTimer();
		m_timer.AddTimer("update", ArenaUpdate, 0.6f);
		m_timer.AddTimerOnce("replace_refresh", (float f) =>
		{
			ShowPetIcon();
			if (entity != null && maxHp > 0f)
			{
				float num = entity.data.aliveProperty.hp / maxHp;
				m_fillMask.sizeDelta = new Vector2(num * OriSize.x, OriSize.y);
			}
			if (entity != null && maxSp > 0f)
			{
				float num2 = entity.data.aliveProperty.sp / maxSp;
				m_fillMaskMp.sizeDelta = new Vector2(num2 * OriSizeMp.x, OriSizeMp.y);
			}
		}, 0.1f);
	}

	protected void ShowPetIcon()
	{
		string petIcon = TDBaseTable<TDPetTable, TDPet, int>.GetData(entity.config.id).GetPetIcon(entity.data.specialParam);
		m_iconPet.Value = petIcon;
		maxHp = entity.data.aliveProperty.maxHp;
		maxSp = entity.data.aliveProperty.maxSp;
	}

	private void ArenaUpdate(float f)
	{
		if (entity != null && maxHp != 0f)
		{
			float hp = entity.data.aliveProperty.hp;
			float sp = entity.data.aliveProperty.sp;
			if (hp <= 0f)
			{
				OnDeath();
				return;
			}
			float num = hp / maxHp;
			m_fillMask.sizeDelta = new Vector2(num * OriSize.x, OriSize.y);
			float num2 = sp / maxSp;
			m_fillMaskMp.sizeDelta = new Vector2(num2 * OriSizeMp.x, OriSizeMp.y);
		}
		else
		{
			OnDeath();
		}
	}

	public void SetShow(bool isShow)
	{
		m_ani?.SetBool("Show", isShow);
	}
}

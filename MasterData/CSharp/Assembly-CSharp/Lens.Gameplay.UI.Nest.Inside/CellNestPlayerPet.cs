using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.Nest.Inside;

public class CellNestPlayerPet : UIModule
{
	private const string FILL_HP = "fillHp";

	private const string ICON_PET = "iconPet";

	private const string ACTIVE_EMPTY = "activeEmpty";

	private const string ACTIVE_PET = "activePet";

	protected LImageBinderWrapFloat m_fillHp;

	protected LImageBinderWrap<string> m_iconPet;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activePet;

	private const string ANI = "ani";

	private Animation m_ani;

	protected int lastEntityId;

	public int entityId;

	protected KiBoEntity entity;

	protected float maxHp;

	protected TimerComponent m_timer;

	protected bool isEmpty;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ani = bind.GetComponent<Animation>("ani");
		m_fillHp = new LImageBinderWrapFloat("fillHp", bind);
		m_iconPet = new LImageBinderWrap<string>("iconPet", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_activePet = new GameObjectBinderWrapBool("activePet", bind);
	}

	public override void Created()
	{
		isEmpty = true;
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
	}

	public void Init()
	{
		m_activePet.Value = false;
		m_activeEmpty.Value = true;
		m_timer.AddTimer("update", Update, 0.6f);
	}

	public void SetData(int entityId)
	{
		lastEntityId = entityId;
		this.entityId = entityId;
		entity = EntityManager.GetEntity(entityId)?.GetEntity<KiBoEntity>();
		if (entity != null)
		{
			ShowPetIcon();
		}
	}

	private void Update(float f)
	{
		if (entityId != 0 && entity == null)
		{
			entity = EntityManager.GetEntity(entityId)?.GetEntity<KiBoEntity>();
			if (entity != null)
			{
				ShowPetIcon();
			}
		}
		if (entity != null && maxHp != 0f)
		{
			float hp = entity.data.aliveProperty.hp;
			if (hp <= 0f)
			{
				entityId = 0;
				entity = null;
				ShowEmpty();
			}
			else
			{
				ShowPet();
			}
			float value = hp / maxHp;
			m_fillHp.Value = value;
		}
		else
		{
			ShowEmpty();
			m_fillHp.Value = 0f;
		}
	}

	protected void ShowPetIcon()
	{
		string petIcon = TDBaseTable<TDPetTable, TDPet, int>.GetData(entity.config.id).GetPetIcon(entity.data.specialParam);
		m_iconPet.Value = petIcon;
		maxHp = entity.data.aliveProperty.maxHp;
	}

	protected void ShowPet()
	{
		m_activeEmpty.Value = false;
		m_activePet.Value = true;
		if (lastEntityId != entityId && !isEmpty)
		{
			if (m_ani != null)
			{
				m_ani.Rewind();
				m_ani.Play("anim_KiboDuelState_change");
			}
			lastEntityId = entityId;
		}
		if (isEmpty && m_ani != null)
		{
			m_ani.Rewind();
			m_ani.Play("anim_KiboDuelState_in");
		}
		lastEntityId = entityId;
		isEmpty = false;
	}

	protected void ShowEmpty()
	{
		m_activeEmpty.Value = true;
		if (m_activePet.Value && !isEmpty)
		{
			if (m_ani != null)
			{
				m_ani.Rewind();
				m_ani.Play("anim_KiboDuelState_out");
			}
			isEmpty = true;
			m_timer.AddTimerOnce((float f) =>
			{
				m_activePet.Value = false;
			}, 0.2f);
		}
	}
}

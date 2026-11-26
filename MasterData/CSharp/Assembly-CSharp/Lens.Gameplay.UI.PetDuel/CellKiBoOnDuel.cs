using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class CellKiBoOnDuel : UIModule, IUpdateSystem
{
	private const string PET_ICON = "petIcon";

	private const string HEALTH_AMOUNT = "healthAmount";

	private const string DEAD_MASK_ACTIVE = "deadMaskActive";

	private const string COLOR_HEALTH = "color_health";

	private const string ACTIVE_CELL = "active_cell";

	private LImageBinderWrap<string> m_petIcon;

	private LImageBinderWrapFloat m_healthAmount;

	private GameObjectBinderWrapBool m_deadMaskActive;

	private LImageBinderWrapColor m_colorHealth;

	private GameObjectBinderWrapBool m_activeCell;

	private ulong guid;

	private int entityId;

	private int petConfigId;

	private bool isPlayerPet;

	private Color playerColor;

	private Color enemyColor;

	private AliveEntity petEntity;

	public override void BindComponent()
	{
		base.BindComponent();
		m_petIcon = new LImageBinderWrap<string>("petIcon", bind);
		m_healthAmount = new LImageBinderWrapFloat("healthAmount", bind);
		m_deadMaskActive = new GameObjectBinderWrapBool("deadMaskActive", bind);
		m_colorHealth = new LImageBinderWrapColor("color_health", bind);
		m_activeCell = new GameObjectBinderWrapBool("active_cell", bind);
	}

	public override void Created()
	{
		ColorUtility.TryParseHtmlString("#4c9aff", out playerColor);
		ColorUtility.TryParseHtmlString("#ff5b5c", out enemyColor);
	}

	public void SetData(RuntimeKiboduelPetData data, bool isPlayerPet)
	{
		guid = data.guid;
		entityId = data.entityId;
		petConfigId = data.petConfigId;
		this.isPlayerPet = isPlayerPet;
		m_colorHealth.Value = (isPlayerPet ? playerColor : enemyColor);
		SetIcon();
		petEntity = EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
	}

	public void SetIcon()
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		int isSpecial = 0;
		if (guid != 0L)
		{
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(guid);
			if (pet != null)
			{
				isSpecial = (int)pet.IsSpecialPet();
			}
		}
		string petIcon = data.GetPetIcon(isSpecial);
		if (m_petIcon.Value != petIcon)
		{
			m_petIcon.Value = petIcon;
		}
	}

	public void OnUpdate(float time)
	{
		if (entityId == 0 || petEntity == null || !petEntity.IsValid())
		{
			m_healthAmount.Value = 1f;
			return;
		}
		int luaHp = petEntity.data.aliveProperty.luaHp;
		int luaMaxHp = petEntity.data.aliveProperty.luaMaxHp;
		m_healthAmount.Value = (float)luaHp / (float)luaMaxHp;
	}
}

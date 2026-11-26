using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Hero;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroData : AliveData
{
	public bool isPhotoHero;

	public bool isPhantomHero;

	public ECreateModule createModule;

	public static readonly HashSet<ECreateModule> clientOnlyHeroCreateModule = new HashSet<ECreateModule> { ECreateModule.Playable };

	public bool IsInTimelineBehavior;

	public uint PlayerUUID;

	public int objID;

	private EntityHandle m_entity;

	public bool hidePet;

	private readonly EventListHandler<EntityHandle, EntityHandle> m_petEntityChangeEvent = new EventListHandler<EntityHandle, EntityHandle>();

	private Dictionary<int, int> m_underControlWarningList = new Dictionary<int, int>();

	public InjectData.ChampionFormationData championData { get; private set; }

	public AvatarData avatarData { get; set; }

	public AvatarController avatarController { get; set; }

	public bool isAvatorEntity => avatarData != null;

	public TDHero heroConfig { get; private set; }

	public bool isClientOnly => clientOnlyHeroCreateModule.Contains(createModule);

	public bool HasAppeared { get; private set; }

	public int guid { get; private set; }

	public int playerIndex { get; private set; }

	public int star { get; private set; }

	public EntityHandle petEntity { get; private set; }

	public EntityHandle mountPetEntity => GetMountEntityHandle();

	public string leaveBehaviorPath { get; private set; }

	public bool IsUnderControlWarning => m_underControlWarningList.Count > 0;

	public EntityHandle combineBreakTarget { get; private set; }

	public HeroCatchProperty catchProperty { get; private set; }

	public HeroInteractProperty interactProperty { get; private set; }

	public int SwitchEffectId { get; private set; }

	public bool IsInSwitch { get; private set; }

	public bool IsAIControl { get; private set; }

	public bool IsWorldAI { get; private set; }

	public void SetCombineBreakTarget(EntityHandle combineBreakTarget)
	{
		this.combineBreakTarget = combineBreakTarget;
	}

	public void SetPetEntity(EntityHandle _pet)
	{
		EntityHandle entityHandle = petEntity;
		petEntity = _pet;
		if (entityHandle != _pet)
		{
			m_petEntityChangeEvent.Invoke(entityHandle, _pet);
		}
	}

	public void RegisterPetEntityChangeEvent(Action<EntityHandle, EntityHandle> action)
	{
		m_petEntityChangeEvent.Add(action);
	}

	public void RemovePetEntityChangeEvent(Action<EntityHandle, EntityHandle> action)
	{
		m_petEntityChangeEvent.Remove(action);
	}

	public void SetEntity(EntityHandle _entity)
	{
		m_entity = _entity;
	}

	private EntityHandle GetMountEntityHandle()
	{
		return m_entity.GetEntity<HeroEntity>().GetPlayer().GetEntity<PlayerEntity>()
			.data.mountEntity;
	}

	public void SetMountPetEntity(EntityHandle _pet)
	{
		m_entity.GetEntity<HeroEntity>().GetPlayer().GetEntity<PlayerEntity>()
			.data.SetMountEntity(_pet);
	}

	public HeroData()
	{
		dataType = EDataType.Persistent;
		catchProperty = new HeroCatchProperty();
		interactProperty = new HeroInteractProperty();
	}

	public void SetChampionData(InjectData.ChampionFormationData data)
	{
		championData = data;
	}

	public void SetHeroConfig(TDHero heroConfig)
	{
		this.heroConfig = heroConfig;
		elementProperty.SetElementType(heroConfig.element);
		elementProperty.SetElementType(heroConfig.subElement);
	}

	public void SetStar(int s)
	{
		star = s;
	}

	public void SetAvatarData(AvatarData avatarData)
	{
		this.avatarData = avatarData;
	}

	public void SetAvatarController(AvatarController avatarController)
	{
		this.avatarController = avatarController;
	}

	public void SetGuid(int guid)
	{
		this.guid = guid;
	}

	public void SetPlayerIndex(int id)
	{
		playerIndex = id;
	}

	public void SetLeaveBehaviorPath(string leaveBehaviorId)
	{
		leaveBehaviorPath = leaveBehaviorPath;
	}

	public void SetUnderControlWarningState(EUnderControlWarningType type, bool isAdd)
	{
		if (!isMainControl)
		{
			return;
		}
		bool isUnderControlWarning = IsUnderControlWarning;
		if (isAdd)
		{
			if (m_underControlWarningList.ContainsKey((int)type))
			{
				m_underControlWarningList.get_Item((int)type)++;
			}
			else
			{
				m_underControlWarningList.Add((int)type, 1);
			}
		}
		else if (m_underControlWarningList.ContainsKey((int)type))
		{
			m_underControlWarningList.get_Item((int)type)--;
			if (m_underControlWarningList.get_Item((int)type) <= 0)
			{
				m_underControlWarningList.Remove((int)type);
			}
		}
		bool isUnderControlWarning2 = IsUnderControlWarning;
		if (isUnderControlWarning != isUnderControlWarning2)
		{
			UnderControlWarningArgs underControlWarningArgs = ClassManager.Get<UnderControlWarningArgs>();
			underControlWarningArgs.entityId = entityId;
			underControlWarningArgs.isControled = isUnderControlWarning2;
			EntityManager.MainPlayer.GetEntity<PlayerEntity>().DispatchUIEvent(EUIEventType.UnderControlWarning, underControlWarningArgs);
		}
	}

	public void SetHasAppeared(bool value)
	{
		HasAppeared = value;
	}

	public void SetSwitchEffectId(int effectId)
	{
		SwitchEffectId = effectId;
	}

	public void SetIsInSwitch(bool value)
	{
		IsInSwitch = value;
	}

	public void SetIsAIControl(bool value)
	{
		IsAIControl = value;
	}

	public void SetIsWorldAI(bool value)
	{
		IsWorldAI = value;
	}

	public override bool CheckMask(CollisionDefinitionData collisionData, ECollisionDefinitionType type, int passiveType)
	{
		if (type == ECollisionDefinitionType.Ignore)
		{
			if (collisionType == 1024)
			{
				return passiveType switch
				{
					2097152 => false, 
					1048576 => true, 
					8388608 => false, 
					_ => (int)((uint)collisionData.Ignore & (uint)passiveType) > 0, 
				};
			}
			if (collisionType == 16384)
			{
				return passiveType switch
				{
					2097152 => false, 
					1048576 => true, 
					8388608 => false, 
					_ => (int)((uint)collisionData.Ignore & (uint)passiveType) > 0, 
				};
			}
			if (collisionType == 8192)
			{
				return passiveType switch
				{
					2097152 => false, 
					1048576 => true, 
					8388608 => false, 
					_ => (int)((uint)collisionData.Ignore & (uint)passiveType) > 0, 
				};
			}
		}
		return base.CheckMask(collisionData, type, passiveType);
	}

	public override void OnReset()
	{
		combineBreakTarget = null;
		star = 0;
		guid = 0;
		playerIndex = 0;
		petEntity = null;
		avatarData = null;
		avatarController = null;
		heroConfig = default;
		HasAppeared = false;
		IsAIControl = false;
		IsWorldAI = false;
		createModule = ECreateModule.None;
		isPhotoHero = false;
		isPhantomHero = false;
		IsInTimelineBehavior = false;
		PlayerUUID = 0u;
		objID = 0;
		hidePet = false;
		m_entity = null;
		leaveBehaviorPath = null;
		m_underControlWarningList.Clear();
		SwitchEffectId = 0;
		IsInSwitch = false;
		championData = null;
		base.OnReset();
		m_petEntityChangeEvent.Clear();
		catchProperty.OnReset();
		interactProperty.OnReset();
	}

	public override void OnReborn()
	{
		base.OnReborn();
		combineBreakTarget = null;
		star = 0;
		guid = 0;
		playerIndex = 0;
		avatarData = null;
		avatarController = null;
		heroConfig = default;
		m_petEntityChangeEvent.Clear();
		catchProperty.OnReset();
	}
}

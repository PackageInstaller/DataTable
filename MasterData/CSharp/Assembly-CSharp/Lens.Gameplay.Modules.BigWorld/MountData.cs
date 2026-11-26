using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountData : AliveData
{
	public EntityHandle heroEntity;

	private bool isStay = true;

	private float m_hideShowCdTime;

	private bool m_hideShowIsDisable;

	private readonly EventListHandler<EPetJoinStrikeType, EPetJoinStrikeType> m_jointStrikeTypeChangeEvent = new EventListHandler<EPetJoinStrikeType, EPetJoinStrikeType>();

	public bool isPreloadMount;

	public bool rideForce;

	public Action readyCallback;

	public Action outCallback;

	public Transform mountPoint;

	private WorldMapPlayerMountStatusType m_mountStatus;

	public bool remoteSwitch;

	public List<WorldMapPlayerMountStatusType> skillMountStatus = new List<WorldMapPlayerMountStatusType>();

	public EntityManager.CreateMountData createMountData { get; private set; }

	public EMountType mountType => createMountData.mountType;

	public EPetCreateType petType => (EPetCreateType)createMountData.petType;

	public BaseMountProperty mountProperty { get; private set; }

	public Dictionary<int, int> mountSkill { get; private set; }

	public int baseAttributeId { get; private set; }

	public EntityHandle heroLastTarget { get; private set; }

	public EntityHandle rider
	{
		get
		{
			if (entityType != EEntityType.Mount)
			{
				return null;
			}
			return heroEntity;
		}
	}

	public MountControlConfig mountControlConfig { get; set; }

	public IModel saddle { get; set; }

	public CoolDown dodgeCoolDown { get; set; } = new CoolDown();

	public float paragliderStamina { get; private set; }

	public WorldMapPlayerMountStatusType mountStatus
	{
		get
		{
			return m_mountStatus;
		}
		set
		{
			m_mountStatus = value;
		}
	}

	public int flashParamMediaPackId { get; set; }

	public int canOperateJumpState => Mathf.FloorToInt(aliveProperty.GetBattlePropertyCurrentValue(43));

	public bool canOperateDodge => aliveProperty.GetBattlePropertyCurrentValue(44) == 1f;

	public string GetControllerPath(AnimatorControllerType controllerType)
	{
		return unitConfig.GetControllerPath((int)controllerType, createMountData.wearSkinId);
	}

	public string GetModelPath()
	{
		return unitConfig.GetModelPath(createMountData.specialColorParam, createMountData.wearSkinId);
	}

	public void SetMountProperty()
	{
		if (createMountData.mountType == EMountType.Kibo)
		{
			mountProperty = ClassManager.Get<MountPetProperty>();
		}
		else if (createMountData.mountType == EMountType.Vehicle)
		{
			mountProperty = ClassManager.Get<MountVehicleProperty>();
		}
		mountProperty.Initialize(this);
	}

	public void SetMountSkill(Dictionary<int, int> skill)
	{
		mountSkill = skill;
	}

	public void RegisterJointStrikeTypeChangeEvent(Action<EPetJoinStrikeType, EPetJoinStrikeType> action)
	{
		m_jointStrikeTypeChangeEvent.Add(action);
	}

	public void RemoveJointStrikeTypeChangeEvent(Action<EPetJoinStrikeType, EPetJoinStrikeType> action)
	{
		m_jointStrikeTypeChangeEvent.Remove(action);
	}

	public void SetParagliderStamina(float stamina)
	{
		paragliderStamina = stamina;
	}

	public void SetBaseAttributeId(int attributeId)
	{
		baseAttributeId = attributeId;
	}

	public void SetHeroLastTarget(EntityHandle _heroLastTarget)
	{
		heroLastTarget = _heroLastTarget;
	}

	public void SetHeroEntity(EntityHandle heroEntityHandle)
	{
		heroEntity = heroEntityHandle;
	}

	public override void SetLockTarget(EntityHandle entity)
	{
		lockTarget = entity;
		rider?.entity.data.SetLockTarget(entity);
	}

	public void SetCreatePetData(EntityManager.CreateMountData data)
	{
		createMountData = data;
	}

	public void FreeSaddle()
	{
		if (saddle != null)
		{
			ModelManager.Free(saddle);
			saddle = null;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		FreeSaddle();
		heroEntity = null;
		heroLastTarget = null;
		isStay = true;
		m_mountStatus = WorldMapPlayerMountStatusType.WmpmstDefault;
		flashParamMediaPackId = 0;
		remoteSwitch = false;
		isPreloadMount = false;
		m_jointStrikeTypeChangeEvent.Clear();
		createMountData = default;
		dodgeCoolDown?.OnReset();
		skillMountStatus?.Clear();
		mountControlConfig = null;
		mountPoint = null;
		readyCallback = null;
		outCallback = null;
		rideForce = false;
		mountSkill = null;
		paragliderStamina = 0f;
		ClassManager.Free(mountProperty);
	}

	public override void OnReborn()
	{
		base.OnReborn();
		base.OnReset();
		heroLastTarget = null;
		flashParamMediaPackId = 0;
		m_jointStrikeTypeChangeEvent.Clear();
	}

	public MountData()
	{
		dataType = EDataType.Persistent;
	}
}

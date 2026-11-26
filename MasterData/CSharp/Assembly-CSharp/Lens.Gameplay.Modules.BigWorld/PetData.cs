using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetData : AliveData
{
	public EntityHandle heroEntity;

	private bool isStay = true;

	private float m_hideShowCdTime;

	private bool m_hideShowIsDisable;

	private readonly EventListHandler m_petStateChangeEvent = new EventListHandler();

	private readonly EventListHandler m_hideShowStateChangeEvent = new EventListHandler();

	private readonly EventListHandler<bool> m_petBreakTargetChangeEvent = new EventListHandler<bool>();

	private readonly EventListHandler<EPetJoinStrikeType, EPetJoinStrikeType> m_jointStrikeTypeChangeEvent = new EventListHandler<EPetJoinStrikeType, EPetJoinStrikeType>();

	public bool isPreloadMount;

	private float m_RebornTime;

	private string m_PetName;

	private int m_PetType;

	private int m_EnemyType;

	private int m_PetState;

	private bool m_ExistPetBreakTarget;

	private EPetJoinStrikeType m_JointStrikeType;

	private float m_JointStrikeCoolDownTime;

	private int m_PuzzleTargetId;

	private WorldMapPlayerMountStatusType m_mountStatus;

	private Vector3 m_caressPoint;

	public bool remoteSwitch;

	public bool remoteSwitchInterrupted;

	public List<WorldMapPlayerMountStatusType> skillMountStatus = new List<WorldMapPlayerMountStatusType>();

	public bool puzzleVisibilityOwned;

	public bool puzzleFinishPending;

	public EntityManager.CreatePetData createPetData { get; private set; }

	public int StarColorId => createPetData.GetStarColorId();

	public EntityHandle heroLastTarget { get; private set; }

	public bool isTempStay { get; private set; }

	public float hideShowCdTime
	{
		get
		{
			return m_hideShowCdTime;
		}
		set
		{
			bool flag = m_hideShowCdTime > 0.001f;
			bool flag2 = value > 0.001f;
			m_hideShowCdTime = value;
			if (!flag & flag2)
			{
				m_hideShowStateChangeEvent.Invoke();
			}
			else if (flag && !flag2)
			{
				m_hideShowStateChangeEvent.Invoke();
			}
		}
	}

	public bool hideShowIsDisable
	{
		get
		{
			return m_hideShowIsDisable;
		}
		set
		{
			if (m_hideShowIsDisable != value)
			{
				m_hideShowIsDisable = value;
				m_hideShowStateChangeEvent.Invoke();
			}
		}
	}

	public bool isManualStopBT { get; private set; }

	public bool isManualAi { get; set; }

	public bool isHenshinSource { get; set; }

	public bool isHenshinTarget { get; set; }

	public TDPet config { get; private set; }

	public PetUltimateCfgProperty petUltimateCfgProperty { get; private set; }

	public bool petPuzzleStayState { get; set; } = true;

	public WorldProperty worldProperty { get; private set; }

	public CoolDown dodgeCoolDown { get; set; } = new CoolDown();

	public string PetName
	{
		get
		{
			return m_PetName;
		}
		set
		{
			m_PetName = value;
		}
	}

	public float paragliderStamina { get; private set; }

	public float RebornTime
	{
		get
		{
			return m_RebornTime;
		}
		set
		{
			m_RebornTime = value;
		}
	}

	public int PetType
	{
		get
		{
			return m_PetType;
		}
		set
		{
			m_PetType = value;
		}
	}

	public int EnemyType
	{
		get
		{
			return m_EnemyType;
		}
		set
		{
			m_EnemyType = value;
		}
	}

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

	public int petState
	{
		get
		{
			return m_PetState;
		}
		set
		{
			if (m_PetState != value)
			{
				m_PetState = value;
				m_petStateChangeEvent.Invoke();
			}
		}
	}

	public int puzzleTargetId
	{
		get
		{
			return m_PuzzleTargetId;
		}
		set
		{
			if (m_PuzzleTargetId != value)
			{
				m_PuzzleTargetId = value;
				m_petStateChangeEvent.Invoke();
			}
		}
	}

	public bool existPetBreakTarget
	{
		get
		{
			return m_ExistPetBreakTarget;
		}
		set
		{
			if (m_ExistPetBreakTarget != value)
			{
				m_ExistPetBreakTarget = value;
				m_petBreakTargetChangeEvent.Invoke(value);
			}
		}
	}

	public EPetJoinStrikeType jointStrikeType
	{
		get
		{
			return m_JointStrikeType;
		}
		set
		{
			if (m_JointStrikeType != value)
			{
				EPetJoinStrikeType value2 = m_JointStrikeType;
				m_JointStrikeType = value;
				m_jointStrikeTypeChangeEvent.Invoke(value2, value);
			}
		}
	}

	public float jointStrikeCoolDownTime
	{
		get
		{
			return m_JointStrikeCoolDownTime;
		}
		set
		{
			m_JointStrikeCoolDownTime = value;
		}
	}

	public int flashParamMediaPackId { get; set; }

	public int canOperateJumpState => Mathf.FloorToInt(aliveProperty.GetBattlePropertyCurrentValue(43));

	public bool canOperateDodge => aliveProperty.GetBattlePropertyCurrentValue(44) == 1f;

	public string GetModelPath()
	{
		return unitConfig.GetModelPath(createPetData.GetSpecialColorParam(), createPetData.GetWearSkinId());
	}

	public string GetControllerPath(AnimatorControllerType controllerType)
	{
		return unitConfig.GetControllerPath((int)controllerType, createPetData.GetWearSkinId());
	}

	public void RegisterPetStateChangeEvent(Action action)
	{
		m_petStateChangeEvent.Add(action);
	}

	public void RemovePetStateChangeEvent(Action action)
	{
		m_petStateChangeEvent.Remove(action);
	}

	public void RegisterHideShowStateChangeEvent(Action action)
	{
		m_hideShowStateChangeEvent.Add(action);
	}

	public void RemoveHideShowStateChangeEvent(Action action)
	{
		m_hideShowStateChangeEvent.Remove(action);
	}

	public void RegisterPetBreakTargetChangeEvent(Action<bool> action)
	{
		m_petBreakTargetChangeEvent.Add(action);
	}

	public void RemovePetBreakTargetChangeEvent(Action<bool> action)
	{
		m_petBreakTargetChangeEvent.Remove(action);
	}

	public void RegisterJointStrikeTypeChangeEvent(Action<EPetJoinStrikeType, EPetJoinStrikeType> action)
	{
		m_jointStrikeTypeChangeEvent.Add(action);
	}

	public void RemoveJointStrikeTypeChangeEvent(Action<EPetJoinStrikeType, EPetJoinStrikeType> action)
	{
		m_jointStrikeTypeChangeEvent.Remove(action);
	}

	public void SetPetState(int petState)
	{
		this.petState = petState;
	}

	public void SetPuzzleTargetId(int _petState, int _targetId)
	{
		petState = _petState;
		puzzleTargetId = _targetId;
	}

	public void SetIsStay(bool isStay)
	{
		if (this.isStay != isStay)
		{
			this.isStay = isStay;
			m_petStateChangeEvent.Invoke();
		}
	}

	public void SetParagliderStamina(float stamina)
	{
		paragliderStamina = stamina;
	}

	public void SetIsTempStay(bool isTempStay)
	{
		if (this.isTempStay != isTempStay)
		{
			this.isTempStay = isTempStay;
			m_petStateChangeEvent.Invoke();
		}
	}

	public void SetIsManualStopBT(bool isStop)
	{
		isManualStopBT = isStop;
	}

	public void SetHeroLastTarget(EntityHandle _heroLastTarget)
	{
		heroLastTarget = _heroLastTarget;
	}

	public void SetHeroEntity(EntityHandle heroEntityHandle)
	{
		if (heroEntity != heroEntityHandle)
		{
			heroEntity = heroEntityHandle;
			m_petStateChangeEvent.Invoke();
		}
	}

	public override void SetLockTarget(EntityHandle entity)
	{
		lockTarget = entity;
	}

	public void SetConfig(TDPet config)
	{
		this.config = config;
		if (config != null && config.element != null)
		{
			for (int i = 0; i < config.element.Count; i++)
			{
				elementProperty.SetElementType(config.element.get_Item(i));
			}
		}
	}

	public void GetPetResponseSkillId(out int slot1Id, out int slot2Id)
	{
		slot1Id = 0;
		slot2Id = 0;
		List<SkillProperty.Skill> skills = skillProperty.skills;
		if (skills == null || skills.Count == 0)
		{
			return;
		}
		for (int i = 0; i < skills.Count; i++)
		{
			SkillProperty.Skill skill = skills.get_Item(i);
			if (skill != null && !(skill.config == null) && !skill.config.GetPetSkillLogicTag().ContainsKey(-1) && skill.config.GetPetSkillLogicTag().ContainsKey(150))
			{
				if (slot1Id == 0)
				{
					slot1Id = skill.id;
				}
				else if (slot2Id == 0)
				{
					slot2Id = skill.id;
				}
			}
		}
	}

	public int GetPetResponseSkillList(List<SkillProperty.Skill> list)
	{
		List<SkillProperty.Skill> skills = skillProperty.skills;
		list.Clear();
		if (skills == null || skills.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < skills.Count; i++)
		{
			SkillProperty.Skill skill = skills.get_Item(i);
			if (skill != null && !(skill.config == null) && !skill.config.GetPetSkillLogicTag().ContainsKey(-1) && skill.config.GetPetSkillLogicTag().ContainsKey(150))
			{
				list.Add(skill);
			}
		}
		return list.Count;
	}

	public PetUltimateCfgProperty GetPetUltimateCfgProperty(bool nullAlloc = false)
	{
		if ((petUltimateCfgProperty == null) & nullAlloc)
		{
			petUltimateCfgProperty = ClassManager.Get<PetUltimateCfgProperty>();
		}
		return petUltimateCfgProperty;
	}

	public void SetCreatePetData(EntityManager.CreatePetData data)
	{
		createPetData = data;
	}

	public override void OnReset()
	{
		puzzleVisibilityOwned = false;
		puzzleFinishPending = false;
		base.OnReset();
		heroEntity = null;
		heroLastTarget = null;
		m_ExistPetBreakTarget = false;
		config = default;
		m_RebornTime = 0f;
		m_PetName = string.Empty;
		isStay = true;
		isManualStopBT = false;
		m_mountStatus = WorldMapPlayerMountStatusType.WmpmstDefault;
		ClassManager.Free(petUltimateCfgProperty);
		petUltimateCfgProperty = null;
		hideShowCdTime = 0f;
		hideShowIsDisable = false;
		m_PuzzleTargetId = 0;
		isManualAi = false;
		isHenshinTarget = false;
		isHenshinSource = false;
		flashParamMediaPackId = 0;
		m_EnemyType = 3;
		remoteSwitch = false;
		remoteSwitchInterrupted = false;
		isPreloadMount = false;
		m_JointStrikeType = EPetJoinStrikeType.None;
		m_petStateChangeEvent.Clear();
		m_hideShowStateChangeEvent.Clear();
		m_petBreakTargetChangeEvent.Clear();
		m_jointStrikeTypeChangeEvent.Clear();
		createPetData = default;
		isTempStay = false;
		m_PetType = 0;
		m_PetState = 0;
		m_JointStrikeCoolDownTime = 0f;
		m_caressPoint = Vector3.zero;
		dodgeCoolDown?.OnReset();
		skillMountStatus?.Clear();
		petPuzzleStayState = true;
		worldProperty?.OnReset();
		paragliderStamina = 0f;
	}

	public override void OnReborn()
	{
		base.OnReborn();
		base.OnReset();
		heroLastTarget = null;
		m_ExistPetBreakTarget = false;
		m_RebornTime = 0f;
		m_PetName = string.Empty;
		flashParamMediaPackId = 0;
		worldProperty?.OnReset();
		m_petStateChangeEvent.Clear();
		m_hideShowStateChangeEvent.Clear();
		m_petBreakTargetChangeEvent.Clear();
		m_jointStrikeTypeChangeEvent.Clear();
	}

	public PetData()
	{
		dataType = EDataType.Persistent;
	}

	public bool IsPresent()
	{
		if ((!isStay && !isTempStay) || controlProperty.background || aliveState != EEntityAliveState.Alive)
		{
			return entityType == EEntityType.Mount;
		}
		return true;
	}

	public bool IsFloatGun()
	{
		return config.behaviorType == 2;
	}

	public bool IsFloatGunCanBeAttacked(ECampType camp)
	{
		if (!IsFloatGun())
		{
			return true;
		}
		ETargetType targetCampType = ETargetType.Ally;
		ECampTypeFilter targetCampType2 = LockUtility.GetTargetCampType(campType, targetCampType);
		if (((uint)(1 << (int)camp) & (uint)targetCampType2) != 0)
		{
			return true;
		}
		return false;
	}

	public void SetWorldProperty(int petConfigId)
	{
		if (worldProperty == null)
		{
			worldProperty = new WorldProperty();
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		if (!(data == null))
		{
			worldProperty.SetProperty(data.worldProperty);
		}
	}
}

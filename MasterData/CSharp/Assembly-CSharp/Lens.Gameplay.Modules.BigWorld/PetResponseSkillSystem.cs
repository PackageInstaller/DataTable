using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseSkillSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle m_petEntity;

	private int m_curResponseSkillTag;

	private const int s_noValidSkillEventId = -2;

	private int m_curReponseSkill;

	private List<PetResponseConditionhBase> m_conditions = new List<PetResponseConditionhBase>();

	private readonly Dictionary<int, EInputKeyType> m_inputTypeToResponseDic = new Dictionary<int, EInputKeyType>
	{
		{
			1,
			EInputKeyType.EMainAttack
		},
		{
			2,
			EInputKeyType.EMainSkill
		},
		{
			3,
			EInputKeyType.EMainUltimateSkill
		},
		{
			4,
			EInputKeyType.EMainEvade
		},
		{
			5,
			EInputKeyType.EMainCountermeasures
		}
	};

	private Dictionary<int, InputManager.KeyCallback> m_inputResponseDic = new Dictionary<int, InputManager.KeyCallback>();

	public string className { get; set; } = "PetResponseSkillSystem";

	public bool isUpdateFrameAble { get; private set; } = true;

	public bool staticLateUpdateCondition => false;

	public bool staticBeforeUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_petEntity = entity;
		m_curResponseSkillTag = -2;
		m_curReponseSkill = 0;
		InitConditions();
		RgisterMasterSkillBoardEvent();
		RegisterInputResponseEvent();
		isUpdateFrameAble = false;
	}

	public void OnReset()
	{
		if (m_petEntity.GetEntity<PetEntity>().IsValid() && m_petEntity.GetEntity<PetEntity>().data.heroEntity != null && m_petEntity.GetEntity<PetEntity>().data.heroEntity.IsValid())
		{
			m_petEntity.GetEntity<PetEntity>().data.heroEntity.GetEntity<AliveEntity>().data.aliveProperty.spChangeEvent.Remove(OnSpChangeEventHandler);
		}
		RemoveInputResponseEvent();
		RemoveMasterSkillBoardEvent();
		ClearConditions();
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.OnSkillStop:
			if ((args as OnSkillStopTransmitArgs).skillId == m_curReponseSkill)
			{
				m_curResponseSkillTag = -2;
			}
			break;
		case ETransmitType.PetAdd:
			m_petEntity.GetEntity<PetEntity>().data.heroEntity.GetEntity<AliveEntity>().data.aliveProperty.spChangeEvent.Add(OnSpChangeEventHandler);
			break;
		case ETransmitType.PetRemove:
			m_petEntity.GetEntity<PetEntity>().data.heroEntity.GetEntity<AliveEntity>().data.aliveProperty.spChangeEvent.Remove(OnSpChangeEventHandler);
			break;
		case ETransmitType.FluentBehavior:
			if ((args as FluentBehaviorArgs).behaviorType == EFluentBehaviorType.Die)
			{
				List<SkillProperty.Skill> list = new List<SkillProperty.Skill>();
				m_petEntity.GetEntity<PetEntity>().data.GetPetResponseSkillList(list);
				for (int i = 0; i < list.Count; i++)
				{
					list.get_Item(i).petResponseSp = 0f;
					PetResponseSpChangeArgs petResponseSpChangeArgs = ClassManager.Get<PetResponseSpChangeArgs>();
					petResponseSpChangeArgs.castEntityId = m_petEntity.GetEntity<PetEntity>().data.entityId;
					petResponseSpChangeArgs.skillId = list.get_Item(i).id;
					ExternalManager.DispatchEvent(EExternalEventType.PetResponseSpChange, petResponseSpChangeArgs);
					ClassManager.Free(petResponseSpChangeArgs);
				}
			}
			break;
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_petEntity.GetEntity<PetEntity>().IsValid() && m_petEntity.GetEntity<PetEntity>().data.entityType != EEntityType.Mount && m_petEntity.GetEntity<PetEntity>().data.aliveState == EEntityAliveState.Alive)
		{
			CheckMasterHpChange();
			for (int i = 0; i < m_conditions.Count; i++)
			{
				m_conditions.get_Item(i).Update();
			}
		}
	}

	private void InitConditions()
	{
		PetResponseConditionhBase petResponseConditionhBase = ClassManager.Get<PetResponseBreakCondition>();
		petResponseConditionhBase.SetPet(m_petEntity);
		m_conditions.Add(petResponseConditionhBase);
		petResponseConditionhBase = ClassManager.Get<PetResponsePeopertyChangeCondition>();
		petResponseConditionhBase.SetPet(m_petEntity);
		m_conditions.Add(petResponseConditionhBase);
		petResponseConditionhBase = ClassManager.Get<PetResponseSpChangeCondition>();
		petResponseConditionhBase.SetPet(m_petEntity);
		m_conditions.Add(petResponseConditionhBase);
		petResponseConditionhBase = ClassManager.Get<PetResponseSkillEventCondition>();
		petResponseConditionhBase.SetPet(m_petEntity);
		m_conditions.Add(petResponseConditionhBase);
		petResponseConditionhBase = ClassManager.Get<PetResponseInputKeyCondition>();
		petResponseConditionhBase.SetPet(m_petEntity);
		m_conditions.Add(petResponseConditionhBase);
	}

	private void ClearConditions()
	{
		for (int i = 0; i < m_conditions.Count; i++)
		{
			ClassManager.Free(m_conditions.get_Item(i));
		}
		m_conditions.Clear();
	}

	private void CheckConditions(PetResponseConditionArgs conditionArgs)
	{
		SkillProperty.Skill skill = null;
		int eventTag = -2;
		for (int i = 0; i < m_conditions.Count && !m_conditions.get_Item(i).CheckCondition(conditionArgs, out skill, out eventTag); i++)
		{
		}
		if (skill == null || !CheckCanCastResponseSkill(eventTag))
		{
			return;
		}
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		m_petEntity.GetEntity<PetEntity>().Transmit(ETransmitType.SkillStop, args);
		m_curResponseSkillTag = eventTag;
		m_curReponseSkill = skill.id;
		EntityHandle heroEntity = m_petEntity.GetEntity<PetEntity>().data.heroEntity;
		if (heroEntity != null && heroEntity.IsValid())
		{
			m_petEntity.GetEntity<PetEntity>().data.SetLockTarget(heroEntity.entity.data.lockTarget);
		}
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		skillTransmitArgs.slot = m_petEntity.GetEntity<PetEntity>().data.skillProperty.GetSlotBySkillID(skill.id);
		skillTransmitArgs.isRotateToTarget = false;
		m_petEntity.GetEntity<PetEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	private bool CheckCanCastResponseSkill(int petSkillTag)
	{
		if (m_petEntity.GetEntity<PetEntity>().data.skillSyncInfo.curSkillId == -1)
		{
			m_curResponseSkillTag = -2;
			return true;
		}
		if (m_curResponseSkillTag == -2)
		{
			return true;
		}
		return petSkillTag > m_curResponseSkillTag;
	}

	private void RegisterInputResponseEvent()
	{
		foreach (KeyValuePair<int, EInputKeyType> keyValue in m_inputTypeToResponseDic)
		{
			m_inputResponseDic.Add(keyValue.Key, (bool isPress) =>
			{
				OnInputKeyResponse(keyValue.Key, isPress);
			});
			InputManager.AddKeyListener(keyValue.Value, m_inputResponseDic.get_Item(keyValue.Key));
		}
	}

	private void RemoveInputResponseEvent()
	{
		foreach (KeyValuePair<int, EInputKeyType> item in m_inputTypeToResponseDic)
		{
			InputManager.RemoveKeyListener(item.Value, m_inputResponseDic.get_Item(item.Key));
		}
		m_inputResponseDic.Clear();
	}

	private void OnInputKeyResponse(int keyConstId, bool isPress)
	{
		if (isPress)
		{
			PetResponseInputConditionArgs petResponseInputConditionArgs = ClassManager.Get<PetResponseInputConditionArgs>();
			petResponseInputConditionArgs.inputKeyType = keyConstId;
			petResponseInputConditionArgs.skillEvent = -2;
			CheckConditions(petResponseInputConditionArgs);
			ClassManager.Free(petResponseInputConditionArgs);
		}
	}

	private void RgisterMasterSkillBoardEvent()
	{
		if (m_petEntity != null)
		{
			m_petEntity.GetEntity<PetEntity>().handler.boardCastEventHandler.Add(OnBoardCastHeroEventHandler);
		}
	}

	private void RemoveMasterSkillBoardEvent()
	{
		if (m_petEntity != null)
		{
			m_petEntity.GetEntity<PetEntity>().handler.boardCastEventHandler.Remove(OnBoardCastHeroEventHandler);
		}
	}

	private void OnBoardCastHeroEventHandler(EBoardCastEventType type, int arg2)
	{
		if (type == EBoardCastEventType.CastSkill)
		{
			PetResponseConditionArgs petResponseConditionArgs = ClassManager.Get<PetResponseConditionArgs>();
			petResponseConditionArgs.skillEvent = arg2;
			CheckConditions(petResponseConditionArgs);
			ClassManager.Free(petResponseConditionArgs);
		}
	}

	private void OnSpChangeEventHandler(TSpElementParams.ERecoverTagType recoverTageType, float baseChangeValue, float changeValue)
	{
		if (recoverTageType != TSpElementParams.ERecoverTagType.AttackRecoverySp || !(baseChangeValue > 0f) || m_petEntity == null || m_petEntity.GetEntity<PetEntity>() == null)
		{
			return;
		}
		PetEntity entity = m_petEntity.GetEntity<PetEntity>();
		EntityHandle entityHandle = entity.data?.heroEntity;
		if (entityHandle != null && entityHandle == EntityManager.ControllingHeroEntity && entity.data.aliveState == EEntityAliveState.Alive)
		{
			List<SkillProperty.Skill> list = new List<SkillProperty.Skill>();
			m_petEntity.GetEntity<PetEntity>().data.GetPetResponseSkillList(list);
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).petResponseSp += baseChangeValue;
				PetResponseSpChangeArgs petResponseSpChangeArgs = ClassManager.Get<PetResponseSpChangeArgs>();
				petResponseSpChangeArgs.castEntityId = m_petEntity.GetEntity<PetEntity>().data.entityId;
				petResponseSpChangeArgs.skillId = list.get_Item(i).id;
				ExternalManager.DispatchEvent(EExternalEventType.PetResponseSpChange, petResponseSpChangeArgs);
				ClassManager.Free(petResponseSpChangeArgs);
			}
			if (list.Count > 0)
			{
				PetResponseSpChangeConditionArgs petResponseSpChangeConditionArgs = ClassManager.Get<PetResponseSpChangeConditionArgs>();
				petResponseSpChangeConditionArgs.skillEvent = -2;
				petResponseSpChangeConditionArgs.baseChangeValue = baseChangeValue;
				petResponseSpChangeConditionArgs.changeValue = changeValue;
				CheckConditions(petResponseSpChangeConditionArgs);
				ClassManager.Free(petResponseSpChangeConditionArgs);
			}
			list.Clear();
		}
	}

	private void CheckMasterHpChange()
	{
		OnMasterHpChange();
	}

	private void OnMasterHpChange()
	{
		PetResponseConditionArgs petResponseConditionArgs = ClassManager.Get<PetResponseConditionArgs>();
		petResponseConditionArgs.skillEvent = -2;
		CheckConditions(petResponseConditionArgs);
		ClassManager.Free(petResponseConditionArgs);
	}
}

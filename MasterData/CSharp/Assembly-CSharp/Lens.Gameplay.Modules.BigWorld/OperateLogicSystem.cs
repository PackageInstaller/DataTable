using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class OperateLogicSystem : ISystem, IClass, ITransmit
{
	private Dictionary<int, EntityHandle> m_operateEntityDic = new Dictionary<int, EntityHandle>();

	private HashSet<EEntityType> m_operateEntityTypeDic = new HashSet<EEntityType>();

	private bool isRegister;

	public string className { get; set; } = "OperateLogicSystem";

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
	}

	private void OnEntityBirth(EntityHandle entity)
	{
		if (m_operateEntityTypeDic.Contains(entity.entity.data.entityType))
		{
			m_operateEntityDic.Add(entity.entity.data.entityId, entity);
			if (entity.IsValid())
			{
				entity.GetEntity<AliveEntity>().SetLogicActive(active: false, EntityVisibleData.EEntityVisibleSourceType.KiBoOperateLogic);
			}
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.EntityTypeArrayLogicOperate || !(args is EntityLogicOperateArgs entityLogicOperateArgs))
		{
			return;
		}
		if (entityLogicOperateArgs.operateType == EntityLogicOperateType.Clear)
		{
			if (!isRegister)
			{
				return;
			}
			EntityManager.entityBirthHandler.Remove(OnEntityBirth);
			isRegister = false;
			foreach (EntityHandle value in m_operateEntityDic.Values)
			{
				if (value.IsValid())
				{
					value.GetEntity<AliveEntity>().SetLogicActive(active: true, EntityVisibleData.EEntityVisibleSourceType.KiBoOperateLogic);
				}
			}
			m_operateEntityDic.Clear();
			m_operateEntityTypeDic.Clear();
		}
		else
		{
			if (entityLogicOperateArgs.operateType != EntityLogicOperateType.Set)
			{
				return;
			}
			if (!isRegister)
			{
				isRegister = true;
				EntityManager.entityBirthHandler.Add(OnEntityBirth);
			}
			List<EEntityType> targetEntityTypes = entityLogicOperateArgs.targetEntityTypes;
			if (targetEntityTypes == null || targetEntityTypes.Count <= 0)
			{
				return;
			}
			foreach (EEntityType item in targetEntityTypes)
			{
				m_operateEntityTypeDic.Add(item);
			}
			foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
			{
				if (m_operateEntityTypeDic.Contains(allEntity.entity.data.entityType) && !m_operateEntityDic.ContainsKey(allEntity.entity.data.entityId) && allEntity.IsValid())
				{
					m_operateEntityDic.Add(allEntity.entity.data.entityId, allEntity);
					allEntity.GetEntity<AliveEntity>().SetLogicActive(active: false, EntityVisibleData.EEntityVisibleSourceType.KiBoOperateLogic);
				}
			}
		}
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		if (isRegister)
		{
			EntityManager.entityBirthHandler.Remove(OnEntityBirth);
			foreach (EntityHandle value in m_operateEntityDic.Values)
			{
				if (value.IsValid())
				{
					value.GetEntity<AliveEntity>().SetLogicActive(active: true, EntityVisibleData.EEntityVisibleSourceType.KiBoOperateLogic);
				}
			}
			m_operateEntityDic.Clear();
			m_operateEntityTypeDic.Clear();
		}
		isRegister = false;
	}
}

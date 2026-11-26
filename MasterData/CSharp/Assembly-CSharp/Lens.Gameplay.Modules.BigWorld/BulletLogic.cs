using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletLogic : IClass, IBulletLogicObject
{
	private ConfigBulletLogicObject m_bulletLogicConfig;

	private List<BulletConditionBase> m_bulletConditionBases = new List<BulletConditionBase>();

	private List<BulletTriggerBase> m_bulletActionBase = new List<BulletTriggerBase>();

	private BulletConditionHitInfo m_bulletConditionInfo;

	private IBulletLogicAgent m_logicAgent;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int logicIndex { get; private set; }

	public bool canTrigger { get; private set; }

	public List<BulletTriggerBase> bulletActionBases => m_bulletActionBase;

	public void SetLogicIndex(int _logicIndex)
	{
		logicIndex = _logicIndex;
	}

	public void Init(ConfigBulletLogicObject _bulletLogicObject, BulletConditionHitInfo _bulletConditionInfo, IBulletLogicAgent bulletLogicAgent)
	{
		m_bulletLogicConfig = _bulletLogicObject;
		m_bulletConditionInfo = _bulletConditionInfo;
		m_logicAgent = bulletLogicAgent;
		InitBulletCondition();
		InitBulletAction();
	}

	private void InitBulletCondition()
	{
		if (!(m_bulletLogicConfig != null) || !(m_bulletLogicConfig.conditionObjects != null))
		{
			return;
		}
		for (int i = 0; i < m_bulletLogicConfig.conditionObjects.Count; i++)
		{
			ConfigBulletConditionObject bulletConditionObject = m_bulletLogicConfig.conditionObjects[i];
			BulletConditionBase bulletConditionBase = null;
			switch (bulletConditionObject.conditionType)
			{
			case EBulletConditionType.LifeTime:
				bulletConditionBase = ClassManager.Get<BulletConditionLifeTime>();
				break;
			case EBulletConditionType.MoveDistance:
				bulletConditionBase = ClassManager.Get<BulletConditionMoveDistance>();
				break;
			case EBulletConditionType.RayCastTarget:
				bulletConditionBase = ClassManager.Get<BulletConditionRayCastTarget>();
				break;
			case EBulletConditionType.CurLifeTime:
				bulletConditionBase = ClassManager.Get<BulletConditionCurLifeTime>();
				break;
			case EBulletConditionType.NoTarget:
				bulletConditionBase = ClassManager.Get<BulletConditionNoTarget>();
				break;
			case EBulletConditionType.TargetPosDistance:
				bulletConditionBase = ClassManager.Get<BulletConditionTargetPosDistance>();
				break;
			case EBulletConditionType.SpecifyElementInjectCount:
				bulletConditionBase = ClassManager.Get<BulletConditionElementInjectCount>();
				break;
			case EBulletConditionType.RangeCheckTarget:
				bulletConditionBase = ClassManager.Get<BulletRangeCheckTarget>();
				break;
			case EBulletConditionType.RotationAngle:
				bulletConditionBase = ClassManager.Get<BulletConditionRotationAngle>();
				break;
			case EBulletConditionType.OwnerSkillStop:
				bulletConditionBase = ClassManager.Get<BulletConditionOwnerSkillStop>();
				break;
			case EBulletConditionType.MoveToTargetEntityType:
				bulletConditionBase = ClassManager.Get<BulletConditionToTargetEntityType>();
				break;
			case EBulletConditionType.MoveToTargetEntityTypeCount:
				bulletConditionBase = ClassManager.Get<BulletConditionToTargetEntityTypeCount>();
				break;
			case EBulletConditionType.SkillBoardEventType:
				bulletConditionBase = ClassManager.Get<BulletConditionSkillBoardCast>();
				break;
			case EBulletConditionType.TargetAngle:
				bulletConditionBase = ClassManager.Get<BulletConditionTargetAngle>();
				break;
			case EBulletConditionType.LoopCondition:
				bulletConditionBase = ClassManager.Get<BulletLoopCondition>();
				break;
			case EBulletConditionType.CustomVariable:
				bulletConditionBase = ClassManager.Get<BulletConditionCustomVariable>();
				break;
			case EBulletConditionType.RayCastTargetEntityType:
				bulletConditionBase = ClassManager.Get<BulletConditionRayCastTargetEntityType>();
				break;
			case EBulletConditionType.TargetDir:
				bulletConditionBase = ClassManager.Get<BulletConditionTargetDir>();
				break;
			}
			if (bulletConditionBase != null)
			{
				bulletConditionBase.Init(m_bulletConditionInfo, bulletConditionObject);
				m_bulletConditionBases.Add(bulletConditionBase);
			}
		}
	}

	private void InitBulletAction()
	{
		AliveEntity entity = m_logicAgent.GetEntity().GetEntity<AliveEntity>();
		if (entity == null || !(m_bulletLogicConfig != null) || !(m_bulletLogicConfig.actionObjects != null))
		{
			return;
		}
		for (int i = 0; i < m_bulletLogicConfig.actionObjects.Count; i++)
		{
			ConfigBulletActionObject bulletActionObject = m_bulletLogicConfig.actionObjects[i];
			BulletTriggerBase bulletTriggerBase = null;
			switch (bulletActionObject.actionType)
			{
			case EBulletActionType.RemoveBullet:
				bulletTriggerBase = ((!entity.data.isMainControl) ? ((BulletTriggerBase)ClassManager.Get<RemoteBulletTriggerRemove>()) : ((BulletTriggerBase)ClassManager.Get<BulletTriggerRemove>()));
				break;
			case EBulletActionType.ChangeMoveType:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerChangeMoveType>();
				}
				break;
			case EBulletActionType.InjectOwnElement:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerInjectOwnElement>();
				}
				break;
			case EBulletActionType.InjectTargetElement:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerInjectTargetElement>();
				}
				break;
			case EBulletActionType.SummonBulletShoot:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerSummonBullet>();
				}
				break;
			case EBulletActionType.SendEventToCast:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerSendEventToCast>();
				}
				break;
			case EBulletActionType.GetBulletTarget:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerGetBulletTarget>();
				}
				break;
			case EBulletActionType.PlayEffect:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerPlayEffect>();
				}
				break;
			case EBulletActionType.ModifyCollider:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerModifyCollision>();
				}
				break;
			case EBulletActionType.Reflex:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerReflex>();
				}
				break;
			case EBulletActionType.ModifyPreCollider:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerModifyPreCollision>();
				}
				break;
			case EBulletActionType.EarlyWarning:
				bulletTriggerBase = ClassManager.Get<BulletTriggerEarlyWarning>();
				break;
			case EBulletActionType.ModifyCustomVariable:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerModifyCustomVariable>();
				}
				break;
			case EBulletActionType.CatchBack:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerCatchBack>();
				}
				break;
			case EBulletActionType.PetCatchAction:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerPetCatch>();
				}
				break;
			case EBulletActionType.PetCatchBackCard:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerPetCatchBackCard>();
				}
				break;
			case EBulletActionType.ResetRotation:
				if (entity.data.isMainControl)
				{
					bulletTriggerBase = ClassManager.Get<BulletTriggerResetRotation>();
				}
				break;
			case EBulletActionType.SetCustomTarget:
				bulletTriggerBase = ClassManager.Get<BulletTriggerSetCustomTarget>();
				break;
			}
			if (bulletTriggerBase != null)
			{
				bulletTriggerBase.Init(bulletActionObject, m_logicAgent);
				bulletTriggerBase.SetLogic(this);
				m_bulletActionBase.Add(bulletTriggerBase);
			}
		}
	}

	private bool CheckCondition()
	{
		for (int i = 0; i < m_bulletConditionBases.Count; i++)
		{
			BulletConditionBase bulletConditionBase = m_bulletConditionBases.get_Item(i);
			switch (m_bulletLogicConfig.operatorType)
			{
			case EBulletLogicOperatorType.And:
				if (!bulletConditionBase.MeetTheCondition())
				{
					return false;
				}
				break;
			case EBulletLogicOperatorType.Or:
				if (bulletConditionBase.MeetTheCondition())
				{
					return true;
				}
				break;
			}
		}
		return m_bulletLogicConfig.operatorType switch
		{
			EBulletLogicOperatorType.And => true, 
			EBulletLogicOperatorType.Or => false, 
			_ => false, 
		};
	}

	public void UpdateCondition()
	{
		canTrigger = CheckCondition();
	}

	public bool CheckTarget(EntityHandle target, BulletHitResult bulletHitResult)
	{
		for (int i = 0; i < m_bulletConditionBases.Count; i++)
		{
			if (m_bulletConditionBases.get_Item(i).CheckTarget(target, bulletHitResult))
			{
				return true;
			}
		}
		return false;
	}

	public void OnReset()
	{
		for (int i = 0; i < m_bulletActionBase.Count; i++)
		{
			ClassManager.Free(m_bulletActionBase.get_Item(i));
		}
		for (int j = 0; j < m_bulletConditionBases.Count; j++)
		{
			ClassManager.Free(m_bulletConditionBases.get_Item(j));
		}
		m_bulletConditionBases.Clear();
		m_bulletActionBase.Clear();
		logicIndex = 0;
		canTrigger = false;
	}
}

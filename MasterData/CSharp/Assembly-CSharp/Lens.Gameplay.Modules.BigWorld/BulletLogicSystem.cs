using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletLogicSystem : ISystem, IClass, IUpdate, IBulletChasingFrames, IBulletLogicAgent
{
	private EntityHandle m_entity;

	private BulletData m_bulletData;

	private List<BulletLogic> m_bulletLogics = new List<BulletLogic>();

	private ETargetType m_eTargetType;

	private List<BulletTriggerBase> m_bulletTriggers = new List<BulletTriggerBase>();

	public string className { get; set; } = "BulletLogicSystem";

	public bool isUpdateFrameAble { get; private set; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		if (m_bulletLogics.Count > 0)
		{
			for (int i = 0; i < m_bulletLogics.Count; i++)
			{
				ClassManager.Free(m_bulletLogics.get_Item(i));
			}
		}
		m_bulletLogics.Clear();
		m_bulletTriggers.Clear();
		DriveManager.RemoveDrive(EExternalDrive.ExitBattle, ExitBattle);
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_bulletData = m_entity.GetEntity<BulletEntity>().data;
		InitBulletHitInfo();
		InitBulletLogics();
		DriveManager.AddDrive(EExternalDrive.ExitBattle, ExitBattle);
		isUpdateFrameAble = false;
	}

	private void ExitBattle(BaseDriveArgs param)
	{
		m_bulletData.bulletConditionInfo?.ClearCollision();
		m_bulletData.StopRunning();
	}

	private void InitBulletHitInfo()
	{
		BulletConditionHitInfo bulletConditionHitInfo = ClassManager.Get<BulletConditionHitInfo>();
		m_bulletData.SetBulletConditionInfo(bulletConditionHitInfo);
		m_eTargetType = (ETargetType)TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(m_bulletData.ownSkillId).targetType;
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.GetEntity<BulletEntity>().data.campType, m_eTargetType);
		ConfigBulletConfig bulletConfig = m_bulletData.bulletConfig;
		bulletConditionHitInfo.Init(this, targetCampType);
		bulletConditionHitInfo.SetRepeatTime(bulletConfig.repeatTime);
		bulletConditionHitInfo.SetRepeatObstacleTime(bulletConfig.repeatObstacleTime);
		bulletConditionHitInfo.SetCollisionEntityMaxCount(bulletConfig.repeatCount);
		bulletConditionHitInfo.preBulletHitParameter.SetCollision(bulletConfig.preCollision);
		bulletConditionHitInfo.preBulletHitParameter.SetRadius(bulletConfig.preRadius);
		bulletConditionHitInfo.preBulletHitParameter.SetColliderOffset(bulletConfig.preColliderOffset);
		bulletConditionHitInfo.preBulletHitParameter.SetCollisionType(bulletConfig.preCollisionType);
		bulletConditionHitInfo.preBulletHitParameter.SetCollisionSize(bulletConfig.preCollisionSize);
		bulletConditionHitInfo.preBulletHitParameter.SetColliderDir(bulletConfig.preColliderDir);
		bulletConditionHitInfo.preBulletHitParameter.SetFreezeColliderRotX(bulletConfig.preFreezeColliderRotX);
		bulletConditionHitInfo.preBulletHitParameter.SetFreezeColliderRotY(bulletConfig.preFreezeColliderRotY);
		bulletConditionHitInfo.preBulletHitParameter.SetFreezeColliderRotZ(bulletConfig.preFreezeColliderRotZ);
		bulletConditionHitInfo.preBulletHitParameter.SetHeight(bulletConfig.preHeight);
		bulletConditionHitInfo.preBulletHitParameter.SetAngle(bulletConfig.preAngle);
		bulletConditionHitInfo.preBulletHitParameter.SetInnerRadius(bulletConfig.preInnerRadius);
		bulletConditionHitInfo.preBulletHitParameter.SetBulletCollisionState(bulletConfig.preBulletCollisionState);
		bulletConditionHitInfo.preBulletHitParameter.SetBulletCollisionInfos(bulletConfig.preKeyBulletCollisionInfos);
		if (bulletConditionHitInfo.preBulletHitParameter is LinkBulletHitParameter linkBulletHitParameter)
		{
			linkBulletHitParameter.SetLinkBulletCollisionType(bulletConfig.linkBulletInfo.preCollisionType);
		}
		bulletConditionHitInfo.bulletHitParameter.SetCollision(bulletConfig.collision);
		bulletConditionHitInfo.bulletHitParameter.SetRadius(bulletConfig.radius);
		bulletConditionHitInfo.bulletHitParameter.SetColliderOffset(bulletConfig.colliderOffset);
		bulletConditionHitInfo.bulletHitParameter.SetCollisionSize(bulletConfig.collisionSize);
		bulletConditionHitInfo.bulletHitParameter.SetCollisionType(bulletConfig.collisionType);
		bulletConditionHitInfo.bulletHitParameter.SetColliderDir(bulletConfig.colliderDir);
		bulletConditionHitInfo.bulletHitParameter.SetFreezeColliderRotX(bulletConfig.freezeColliderRotX);
		bulletConditionHitInfo.bulletHitParameter.SetFreezeColliderRotY(bulletConfig.freezeColliderRotY);
		bulletConditionHitInfo.bulletHitParameter.SetFreezeColliderRotZ(bulletConfig.freezeColliderRotZ);
		bulletConditionHitInfo.bulletHitParameter.InitFreezeRotation();
		bulletConditionHitInfo.bulletHitParameter.SetHeight(bulletConfig.height);
		bulletConditionHitInfo.bulletHitParameter.SetAngle(bulletConfig.angle);
		bulletConditionHitInfo.bulletHitParameter.SetInnerRadius(bulletConfig.innerRadius);
		bulletConditionHitInfo.bulletHitParameter.SetBulletCollisionState(bulletConfig.bulletCollisionState);
		bulletConditionHitInfo.bulletHitParameter.SetBulletCollisionInfos(bulletConfig.keyBulletCollisionInfos);
		if (bulletConditionHitInfo.bulletHitParameter is LinkBulletHitParameter linkBulletHitParameter2)
		{
			linkBulletHitParameter2.SetLinkBulletCollisionType(bulletConfig.linkBulletInfo.collisionType);
		}
	}

	private void InitBulletLogics()
	{
		if (m_bulletData.bulletConfig.bulletLogicObjects != null && m_bulletData.bulletConfig.bulletLogicObjects.Count > 0)
		{
			for (int i = 0; i < m_bulletData.bulletConfig.bulletLogicObjects.Count; i++)
			{
				ConfigBulletLogicObject bulletLogicObject = m_bulletData.bulletConfig.bulletLogicObjects[i];
				BulletLogic bulletLogic = ClassManager.Get<BulletLogic>();
				bulletLogic.Init(bulletLogicObject, m_bulletData.bulletConditionInfo, this);
				bulletLogic.SetLogicIndex(i);
				m_bulletTriggers.AddRange(bulletLogic.bulletActionBases);
				m_bulletLogics.Add(bulletLogic);
			}
		}
		m_bulletTriggers.Sort(OnSortActions);
	}

	private int OnSortActions(BulletTriggerBase x, BulletTriggerBase y)
	{
		if (x.eBulletActionPriority != y.eBulletActionPriority)
		{
			return x.eBulletActionPriority.CompareTo(y.eBulletActionPriority);
		}
		return x.triggerActionIndex.CompareTo(y.triggerActionIndex);
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_bulletData.IsRunning())
		{
			UpdateLogic(deltaTime);
		}
	}

	private void UpdateLogic(float deltaTime)
	{
		using (new ProfilerScopeName("skillUpdate.BulletUpdate.BulletLogicUpdate"))
		{
			m_bulletData.SetLogicFrame(m_bulletData.logicFrame + 1);
			BulletConditionHitInfo bulletConditionInfo = m_bulletData.bulletConditionInfo;
			if (bulletConditionInfo != null)
			{
				bulletConditionInfo.UpdateCollision(deltaTime);
				bulletConditionInfo.PreCollisionHit(deltaTime);
				bulletConditionInfo.BeginOnceHitCheck(deltaTime);
			}
			for (int i = 0; i < m_bulletLogics.Count; i++)
			{
				m_bulletLogics.get_Item(i).UpdateCondition();
			}
			for (int j = 0; j < m_bulletTriggers.Count; j++)
			{
				m_bulletTriggers.get_Item(j).Trigger();
				m_bulletTriggers.get_Item(j).Actuator(deltaTime);
			}
			bulletConditionInfo?.EndOnceHitCheck();
		}
	}

	public void OnLateUpdate()
	{
	}

	public void ClearTargetTime(EntityHandle _target)
	{
		if (_target != null)
		{
			m_bulletData.bulletConditionInfo.RemoveCollisionTime(_target.entity.data.entityId);
		}
	}

	public EntityHandle GetEntity()
	{
		return m_entity;
	}

	public ETargetType GetTargetCampType()
	{
		return m_eTargetType;
	}
}

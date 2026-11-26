using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BulletTriggerBase : IClass
{
	protected List<BulletActionActuator> m_bulletActionActuators = new List<BulletActionActuator>(8);

	protected IBulletLogicAgent m_bulletLogicAgent;

	protected ConfigBulletActionObject m_bulletActionConfig;

	protected IBulletLogicObject m_bulletLogic;

	protected int m_curDoActionCount;

	protected BulletData bulletData { get; private set; }

	protected EntityHandle bullet { get; private set; }

	public int triggerActionIndex => m_bulletActionConfig.triggerActionIndex;

	public virtual EBulletActionTriggerPriority eBulletActionPriority => EBulletActionTriggerPriority.NormalPriority;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		m_curDoActionCount = 0;
		m_bulletLogic = null;
		for (int i = 0; i < m_bulletActionActuators.Count; i++)
		{
			ClassManager.Free(m_bulletActionActuators.get_Item(i));
		}
		m_bulletActionActuators.Clear();
		bullet = null;
		bulletData = null;
		m_bulletActionConfig = default;
		m_bulletLogicAgent = null;
	}

	public virtual void Init(ConfigBulletActionObject _bulletActionObject, IBulletLogicAgent bulletLogicAgent)
	{
		m_bulletLogicAgent = bulletLogicAgent;
		m_bulletActionConfig = _bulletActionObject;
		bullet = m_bulletLogicAgent.GetEntity();
		bulletData = bullet.GetEntity<BulletEntity>().data;
	}

	public void SetLogic(IBulletLogicObject _bulletLogic)
	{
		m_bulletLogic = _bulletLogic;
	}

	protected virtual bool CanTrigger()
	{
		if (bulletData.IsRunning())
		{
			if (m_curDoActionCount >= m_bulletActionConfig.doActionMaxCount)
			{
				return m_bulletActionConfig.doActionMaxCount == -1;
			}
			return true;
		}
		return false;
	}

	public void Trigger()
	{
		if (m_bulletLogic.canTrigger && CanTrigger())
		{
			m_curDoActionCount++;
			OnAddActionActuator();
		}
	}

	public void Actuator(float deltaTime)
	{
		for (int i = 0; i < m_bulletActionActuators.Count; i++)
		{
			BulletActionActuator bulletActionActuator = m_bulletActionActuators.get_Item(i);
			bool flag;
			try
			{
				bulletActionActuator.Update(deltaTime);
				flag = bulletActionActuator.free;
			}
			catch (Exception ex)
			{
				flag = true;
				MJLog.LogError(ex.ToString(), ELogModule.Entity);
			}
			if (flag)
			{
				m_bulletActionActuators.RemoveAt(i);
				ClassManager.Free(bulletActionActuator);
				i--;
			}
		}
	}

	protected BulletHitResult GetHitResult()
	{
		BulletConditionHitInfo bulletConditionInfo = m_bulletLogicAgent.GetEntity().GetData<BulletData>().bulletConditionInfo;
		BulletHitResult bulletHitResult = ClassManager.Get<BulletHitResult>();
		bulletHitResult.collisionInfos.Clear();
		bulletHitResult.customCheckTargetHandle.Clear();
		bulletHitResult.collisionInfos.AddRange(bulletConditionInfo.collisionInfos);
		bulletHitResult.customCheckTargetHandle.AddRange(bulletConditionInfo.customCheckTargetHandle);
		bulletHitResult.collisionLayer = bulletConditionInfo.collisionLayer;
		return bulletHitResult;
	}

	protected virtual void OnAddActionActuator()
	{
		BulletActionActuator bulletActionActuator = ClassManager.Get<BulletActionActuator>();
		bulletActionActuator.RegisterActuator(OnActuator, GetHitResult());
		bulletActionActuator.SetDelayTime(m_bulletActionConfig.doDelayActionTime);
		bulletActionActuator.Init();
		m_bulletActionActuators.Add(bulletActionActuator);
	}

	private void OnActuator(BulletActionActuator bulletActionActuator)
	{
		OnDoAction(bulletActionActuator);
	}

	protected abstract void OnDoAction(BulletActionActuator bulletActionActuator);
}

using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ProjectileBase
{
	protected ConfigDataFlyObjetInfo m_projectileInfo;

	protected Transform m_casTransform;

	protected Transform m_targetTransform;

	protected Transform m_projectileTrans;

	public TrailEffectHelper m_trailEffectHelper;

	protected float m_duration;

	protected List<DramaOnHit> m_dramaOnHitList;

	protected bool m_skipHitPerformance;

	protected bool m_isEnding;

	public float LifeTime { get; protected set; }

	public bool IsEnd { get; protected set; }

	public virtual void Init(ConfigDataFlyObjetInfo p1, Transform p2, Transform p3, Vector3 p4, CharacterSocketType p5, List<DramaOnHit> p6, bool p7)
	{
		if (p3 == null)
		{
			p3 = p2;
		}
		if (p1 != null)
		{
			m_projectileTrans = CreateObj(p1.FlyObjetEffect);
			if (p1.FlyObjetVelocity < 0f)
			{
				LifeTime = 0f - p1.FlyObjetVelocity;
			}
			else
			{
				float magnitude = (p3.position - p2.position).magnitude;
				LifeTime = (((double)magnitude > 1E-05) ? (magnitude / p1.FlyObjetVelocity) : 0.01f);
			}
		}
		m_projectileInfo = p1;
		m_casTransform = p2;
		m_targetTransform = p3;
		m_dramaOnHitList = p6;
		m_skipHitPerformance = p7;
		SceneActorBase component = m_casTransform.GetComponent<SceneActorBase>();
		if (component != null && component.BoneBinder != null)
		{
			m_casTransform = component.BoneBinder.Foot;
		}
		if (m_casTransform != null && m_projectileTrans != null)
		{
			m_projectileTrans.position = m_casTransform.TransformPoint(p4);
		}
		SceneActorBase component2 = p3.GetComponent<SceneActorBase>();
		if (component2 != null && component2.BoneBinder != null)
		{
			m_targetTransform = component2.BoneBinder._0024rUb(p5);
		}
		if (m_projectileTrans != null)
		{
			m_projectileTrans.SetActiveSafely(p2: false);
			m_trailEffectHelper = m_projectileTrans.GetComponent<TrailEffectHelper>();
		}
		IsEnd = false;
	}

	public virtual void Start(bool p1)
	{
		if (m_trailEffectHelper != null)
		{
			m_trailEffectHelper._0024FTb();
		}
		m_projectileTrans.SetActiveSafely(p1);
	}

	protected virtual bool Trace(float p1)
	{
		return true;
	}

	public void Tick(float p1)
	{
		if (IsEnd || m_isEnding || !Trace(p1))
		{
			return;
		}
		if (!m_dramaOnHitList.IsNullOrEmpty())
		{
			m_projectileTrans.SetActiveSafely(p2: false);
			DramaTimeline dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
			DramaSequence dramaSequence = new DramaSequence();
			dramaTimeline.AddDramaSequence(dramaSequence);
			foreach (DramaOnHit dramaOnHit in m_dramaOnHitList)
			{
				dramaSequence.AppendDrama(dramaOnHit);
			}
			EZ_PoolManager.Despawn(m_projectileTrans);
			if (m_skipHitPerformance)
			{
				IsEnd = true;
				dramaTimeline.Start();
				return;
			}
			m_isEnding = true;
			dramaTimeline.Start(() =>
			{
				m_isEnding = false;
				IsEnd = true;
			});
		}
		else
		{
			EZ_PoolManager.Despawn(m_projectileTrans);
			IsEnd = true;
		}
	}

	public void Cancel()
	{
		if (!IsEnd && m_projectileTrans != null)
		{
			EZ_PoolManager.Despawn(m_projectileTrans);
		}
		IsEnd = true;
	}

	protected Transform CreateObj(int p1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p1);
		if (!string.IsNullOrEmpty(configDataCharacterEffectInfo.ResPath))
		{
			if (!Singleton<BattleResourceScheduler>.Instance.TryGetResource<GameObject>(configDataCharacterEffectInfo.ResPath, out var p2))
			{
				Singleton<BattleResourceScheduler>.Instance.LogSyncFallback(configDataCharacterEffectInfo.ResPath, "ProjectileBase.CreateObj");
				p2 = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataCharacterEffectInfo.ResPath);
				Singleton<BattleResourceScheduler>.Instance.RegisterSyncResource(configDataCharacterEffectInfo.ResPath, p2);
			}
			if (p2 != null)
			{
				return EZ_PoolManager.Spawn(p2.transform, Vector3.zero, Quaternion.identity);
			}
		}
		return null;
	}

	public static ProjectileBase SpawnProjectile(TrajectoryType p1)
	{
		return p1 switch
		{
			TrajectoryType.TrajectoryType_Bezier => (ProjectileBase)new CatmullProjectile(), 
			TrajectoryType.TrajectoryType_Straight => new LineProjectile(), 
			TrajectoryType.TrajectoryType_Fall => new FallProjectile(), 
			TrajectoryType.TrajectoryType_FallFromCaster => new FallFromCasterProjectile(), 
			_ => new DefaultProjectile(), 
		};
	}
}

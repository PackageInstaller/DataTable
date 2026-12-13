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

	public virtual void Init(ConfigDataFlyObjetInfo _1, Transform _1, Transform _1, Vector3 _1, CharacterSocketType _1, List<DramaOnHit> _1, bool _1)
	{
		if (_1 == null)
		{
			_1 = _1;
		}
		if (_1 != null)
		{
			m_projectileTrans = CreateObj(_1.FlyObjetEffect);
			if (_1.FlyObjetVelocity < 0f)
			{
				LifeTime = 0f - _1.FlyObjetVelocity;
			}
			else
			{
				float magnitude = (_1.position - _1.position).magnitude;
				LifeTime = (((double)magnitude > 1E-05) ? (magnitude / _1.FlyObjetVelocity) : 0.01f);
			}
		}
		m_projectileInfo = _1;
		m_casTransform = _1;
		m_targetTransform = _1;
		m_dramaOnHitList = _1;
		m_skipHitPerformance = _1;
		SceneActorBase component = m_casTransform.GetComponent<SceneActorBase>();
		if (component != null && component.BoneBinder != null)
		{
			m_casTransform = component.BoneBinder.Foot;
		}
		if (m_casTransform != null && m_projectileTrans != null)
		{
			m_projectileTrans.position = m_casTransform.TransformPoint(_1);
		}
		SceneActorBase component2 = _1.GetComponent<SceneActorBase>();
		if (component2 != null && component2.BoneBinder != null)
		{
			m_targetTransform = component2.BoneBinder._0024Jub(_1);
		}
		if (m_projectileTrans != null)
		{
			m_projectileTrans.SetActiveSafely(_1: false);
			m_trailEffectHelper = m_projectileTrans.GetComponent<TrailEffectHelper>();
		}
		IsEnd = false;
	}

	public virtual void Start(bool _1)
	{
		if (m_trailEffectHelper != null)
		{
			m_trailEffectHelper._0024ySb();
		}
		m_projectileTrans.SetActiveSafely(_1);
	}

	protected virtual bool Trace(float _1)
	{
		return true;
	}

	public void Tick(float _1)
	{
		if (IsEnd || m_isEnding || !Trace(_1))
		{
			return;
		}
		if (!m_dramaOnHitList.IsNullOrEmpty())
		{
			m_projectileTrans.SetActiveSafely(_1: false);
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

	protected Transform CreateObj(int _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (!string.IsNullOrEmpty(configDataCharacterEffectInfo.ResPath))
		{
			if (!Singleton<BattleResourceScheduler>.Instance.TryGetResource<GameObject>(configDataCharacterEffectInfo.ResPath, out var _2))
			{
				Singleton<BattleResourceScheduler>.Instance.LogSyncFallback(configDataCharacterEffectInfo.ResPath, "ProjectileBase.CreateObj");
				_2 = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataCharacterEffectInfo.ResPath);
				Singleton<BattleResourceScheduler>.Instance.RegisterSyncResource(configDataCharacterEffectInfo.ResPath, _2);
			}
			if (_2 != null)
			{
				return EZ_PoolManager.Spawn(_2.transform, Vector3.zero, Quaternion.identity);
			}
		}
		return null;
	}

	public static ProjectileBase SpawnProjectile(TrajectoryType _1)
	{
		return _1 switch
		{
			TrajectoryType.TrajectoryType_Bezier => (ProjectileBase)new CatmullProjectile(), 
			TrajectoryType.TrajectoryType_Straight => new LineProjectile(), 
			TrajectoryType.TrajectoryType_Fall => new FallProjectile(), 
			TrajectoryType.TrajectoryType_FallFromCaster => new FallFromCasterProjectile(), 
			_ => new DefaultProjectile(), 
		};
	}
}

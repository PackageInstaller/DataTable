using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class FallProjectile : ProjectileBase
{
	private Vector3 m_mStartPos;

	public override void Init(ConfigDataFlyObjetInfo _1, Transform _1, Transform _1, Vector3 _1, CharacterSocketType _1, List<DramaOnHit> _1, bool _1)
	{
		if (_1 == null)
		{
			IsEnd = true;
			return;
		}
		Vector3 vector = new Vector3((float)_1.TrajectoryParams.get_Item(0) / 1000f, (float)_1.TrajectoryParams.get_Item(1) / 1000f, (float)_1.TrajectoryParams.get_Item(2) / 1000f);
		m_projectileTrans = CreateObj(_1.FlyObjetEffect);
		if (m_projectileTrans == null)
		{
			IsEnd = true;
			return;
		}
		if (_1.FlyObjetVelocity < 0f)
		{
			LifeTime = 0f - _1.FlyObjetVelocity;
		}
		else
		{
			float magnitude = vector.magnitude;
			LifeTime = (((double)magnitude > 1E-05) ? (magnitude / _1.FlyObjetVelocity) : 0.01f);
		}
		m_projectileInfo = _1;
		m_casTransform = null;
		m_targetTransform = _1;
		m_dramaOnHitList = _1;
		m_skipHitPerformance = _1;
		m_projectileTrans.position = _1.position + vector;
		SceneActorBase component = _1.GetComponent<SceneActorBase>();
		if (component != null && component.BoneBinder != null)
		{
			m_targetTransform = component.BoneBinder._0024Jub(_1);
		}
		m_projectileTrans.SetActiveSafely(_1: false);
		m_trailEffectHelper = m_projectileTrans.GetComponent<TrailEffectHelper>();
		IsEnd = false;
	}

	public override void Start(bool _1)
	{
		Vector3 position = m_projectileTrans.position;
		Vector3 vector = m_targetTransform.position - position;
		m_mStartPos = position;
		m_projectileTrans.forward = ((vector == Vector3.zero) ? Vector3.forward : vector.normalized);
		base.Start(_1);
	}

	protected override bool Trace(float _1)
	{
		m_duration += _1;
		float b = m_duration / LifeTime;
		b = Mathf.Min(1f, b);
		m_projectileTrans.position = Vector3.Lerp(m_mStartPos, m_targetTransform.position, b);
		return m_duration >= LifeTime;
	}
}

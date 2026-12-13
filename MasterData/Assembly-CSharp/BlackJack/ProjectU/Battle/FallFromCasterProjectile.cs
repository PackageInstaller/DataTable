using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class FallFromCasterProjectile : ProjectileBase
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
		Vector3 vector2 = new Vector3((float)_1.TrajectoryParams.get_Item(3) / 1000f, (float)_1.TrajectoryParams.get_Item(4) / 1000f, (float)_1.TrajectoryParams.get_Item(5) / 1000f);
		vector += new Vector3(Random.Range(0f - vector2.x, vector2.x), Random.Range(0f - vector2.y, vector2.y), Random.Range(0f - vector2.z, vector2.z));
		m_projectileTrans = CreateObj(_1.FlyObjetEffect);
		if (m_projectileTrans == null)
		{
			IsEnd = true;
			return;
		}
		m_projectileInfo = _1;
		m_casTransform = _1;
		SceneActorBase component = m_casTransform.GetComponent<SceneActorBase>();
		if (component != null && component.BoneBinder != null)
		{
			m_casTransform = component.BoneBinder.Foot;
		}
		m_targetTransform = _1;
		SceneActorBase component2 = _1.GetComponent<SceneActorBase>();
		if (component2 != null && component2.BoneBinder != null)
		{
			m_targetTransform = component2.BoneBinder._0024Jub(_1);
		}
		m_projectileTrans.position = m_casTransform.position + vector;
		float magnitude = (m_projectileTrans.position - m_targetTransform.position).magnitude;
		LifeTime = (((double)magnitude > 1E-05) ? (magnitude / _1.FlyObjetVelocity) : 0.01f);
		m_projectileTrans.SetActiveSafely(_1: false);
		m_dramaOnHitList = _1;
		m_skipHitPerformance = _1;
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

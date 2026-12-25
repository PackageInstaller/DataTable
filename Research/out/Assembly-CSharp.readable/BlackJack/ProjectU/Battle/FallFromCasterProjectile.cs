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

	public override void Init(ConfigDataFlyObjetInfo p1, Transform p2, Transform p3, Vector3 p4, CharacterSocketType p5, List<DramaOnHit> p6, bool p7)
	{
		if (p1 == null)
		{
			IsEnd = true;
			return;
		}
		Vector3 vector = new Vector3((float)p1.TrajectoryParams.get_Item(0) / 1000f, (float)p1.TrajectoryParams.get_Item(1) / 1000f, (float)p1.TrajectoryParams.get_Item(2) / 1000f);
		Vector3 vector2 = new Vector3((float)p1.TrajectoryParams.get_Item(3) / 1000f, (float)p1.TrajectoryParams.get_Item(4) / 1000f, (float)p1.TrajectoryParams.get_Item(5) / 1000f);
		vector += new Vector3(Random.Range(0f - vector2.x, vector2.x), Random.Range(0f - vector2.y, vector2.y), Random.Range(0f - vector2.z, vector2.z));
		m_projectileTrans = CreateObj(p1.FlyObjetEffect);
		if (m_projectileTrans == null)
		{
			IsEnd = true;
			return;
		}
		m_projectileInfo = p1;
		m_casTransform = p2;
		SceneActorBase component = m_casTransform.GetComponent<SceneActorBase>();
		if (component != null && component.BoneBinder != null)
		{
			m_casTransform = component.BoneBinder.Foot;
		}
		m_targetTransform = p3;
		SceneActorBase component2 = p3.GetComponent<SceneActorBase>();
		if (component2 != null && component2.BoneBinder != null)
		{
			m_targetTransform = component2.BoneBinder._0024rUb(p5);
		}
		m_projectileTrans.position = m_casTransform.position + vector;
		float magnitude = (m_projectileTrans.position - m_targetTransform.position).magnitude;
		LifeTime = (((double)magnitude > 1E-05) ? (magnitude / p1.FlyObjetVelocity) : 0.01f);
		m_projectileTrans.SetActiveSafely(p2: false);
		m_dramaOnHitList = p6;
		m_skipHitPerformance = p7;
		m_trailEffectHelper = m_projectileTrans.GetComponent<TrailEffectHelper>();
		IsEnd = false;
	}

	public override void Start(bool p1)
	{
		Vector3 position = m_projectileTrans.position;
		Vector3 vector = m_targetTransform.position - position;
		m_mStartPos = position;
		m_projectileTrans.forward = ((vector == Vector3.zero) ? Vector3.forward : vector.normalized);
		base.Start(p1);
	}

	protected override bool Trace(float p1)
	{
		m_duration += p1;
		float b = m_duration / LifeTime;
		b = Mathf.Min(1f, b);
		m_projectileTrans.position = Vector3.Lerp(m_mStartPos, m_targetTransform.position, b);
		return m_duration >= LifeTime;
	}
}

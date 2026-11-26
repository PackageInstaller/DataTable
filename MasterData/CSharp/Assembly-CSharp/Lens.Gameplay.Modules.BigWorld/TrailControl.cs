using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[RequireComponent(typeof(TrailRenderer))]
[ExecuteInEditMode]
public class TrailControl : MonoBehaviour, ISubEffect
{
	public TrailRenderer trailRenderer;

	public ParticleTrailEnhance particleEnhance;

	public float time;

	public Transform target;

	public List<Vector3> position = new List<Vector3>();

	public int m_maxCount;

	private List<Vector3> m_tempPoint = new List<Vector3>(128);

	private List<float> m_tempDelta = new List<float>(128);

	private bool m_pause;

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	void ISubEffect.SetModel(IModel model)
	{
	}

	void ISubEffect.SetTarget(Transform target)
	{
		this.target = target;
	}

	void ISubEffect.SetTime(float time)
	{
	}

	void ISubEffect.OnCreate()
	{
	}

	public void ToFree()
	{
	}

	void ISubEffect.OnFree()
	{
		if (particleEnhance != null)
		{
			particleEnhance.UseDieGradient();
		}
	}

	void ISubEffect.OnUpdate(float deltaTime)
	{
	}

	void ISubEffect.OnLateUpdate()
	{
		if (!(trailRenderer != null) || !(target != null) || !(target.parent != null))
		{
			return;
		}
		if (!m_pause)
		{
			position.Add(target.localPosition);
			if (position.Count > m_maxCount - 1)
			{
				position.RemoveAt(0);
			}
		}
		int count = Mathf.Max(position.Count, trailRenderer.positionCount);
		Vector3[] positions = LinearInterpolation(position, count);
		trailRenderer.SetPositions(positions);
	}

	void ISubEffect.Play()
	{
		if (trailRenderer != null)
		{
			position.Clear();
			trailRenderer.Clear();
		}
		if (particleEnhance != null)
		{
			particleEnhance.UseNormalGradient();
		}
		m_pause = false;
	}

	void ISubEffect.Pause()
	{
		m_pause = true;
	}

	void ISubEffect.Resume()
	{
		m_pause = false;
	}

	void ISubEffect.Stop()
	{
		trailRenderer.Clear();
	}

	void ISubEffect.StarLinkFxShow()
	{
	}

	void ISubEffect.StarLinkFxHidden()
	{
	}

	void ISubEffect.ChangePlaySpeed(float speed)
	{
	}

	public void GetTime()
	{
		time = trailRenderer.time;
		if (particleEnhance != null)
		{
			if (particleEnhance.dieGradient)
			{
				time = particleEnhance.dieTime;
			}
			else
			{
				time = particleEnhance.lifeTime;
			}
		}
	}

	private Vector3[] LinearInterpolation(List<Vector3> list, int count)
	{
		m_tempPoint.Clear();
		m_tempDelta.Clear();
		if (list.Count < 2)
		{
			for (int i = 0; i < count; i++)
			{
				m_tempPoint.Add(GetWorldPoint(list.get_Item(0)));
			}
			return m_tempPoint.ToArray();
		}
		if (list.Count == count)
		{
			for (int j = 0; j < count; j++)
			{
				m_tempPoint.Add(GetWorldPoint(list.get_Item(j)));
			}
			return m_tempPoint.ToArray();
		}
		float num = 0f;
		for (int k = 1; k < list.Count; k++)
		{
			float num2 = Vector3.Distance(list.get_Item(k), list.get_Item(k - 1));
			m_tempDelta.Add(num2);
			num += num2;
		}
		float num3 = num / (float)(count - 1);
		num = 0f;
		int num4 = 0;
		float num5 = 0f;
		m_tempPoint.Add(GetWorldPoint(list.get_Item(0)));
		for (int l = 0; l < count; l++)
		{
			num5 += num3;
			if (num5 > num + m_tempDelta.get_Item(num4))
			{
				num += m_tempDelta.get_Item(num4);
				float num6 = num5 - num;
				num4++;
				if (num4 >= m_tempDelta.Count)
				{
					break;
				}
				float t = num6 / m_tempDelta.get_Item(num4);
				Vector3 point = Vector3.Lerp(list.get_Item(num4), list.get_Item(num4 + 1), t);
				m_tempPoint.Add(GetWorldPoint(point));
			}
			else
			{
				float t2 = (num5 - num) / m_tempDelta.get_Item(num4);
				Vector3 point2 = Vector3.Lerp(list.get_Item(num4), list.get_Item(num4 + 1), t2);
				m_tempPoint.Add(GetWorldPoint(point2));
			}
		}
		if (m_tempPoint.Count < count)
		{
			m_tempPoint.Add(GetWorldPoint(list.get_Item(list.Count - 1)));
		}
		return m_tempPoint.ToArray();
	}

	private Vector3 GetWorldPoint(Vector3 point)
	{
		if (target.parent == null)
		{
			return point;
		}
		return target.parent.TransformPoint(point);
	}
}

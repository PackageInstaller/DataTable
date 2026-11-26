using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.SkillEditor;

public class EntityModelShakeControl : MonoBehaviour
{
	private bool m_start;

	[HideInInspector]
	public float amp;

	[HideInInspector]
	public float freq;

	[HideInInspector]
	public float time;

	[HideInInspector]
	public float currentTime;

	[HideInInspector]
	public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private float seed;

	private Transform shakerObj;

	public Renderer[] m_renderers;

	private MaterialPropertyBlock m_block;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_start)
		{
			currentTime += Time.deltaTime;
			float num = currentTime / time;
			Vector4 zero = Vector4.zero;
			if (num > 1f)
			{
				zero = Vector4.zero;
				m_start = false;
			}
			else if (Mathf.PerlinNoise(seed + 2f, Time.time * freq) * 2f - 1f > 0f)
			{
				zero.x = 1f * amp * curve.Evaluate(num);
			}
			else
			{
				zero.x = -1f * amp * curve.Evaluate(num);
			}
			if (m_block == null)
			{
				m_block = new MaterialPropertyBlock();
			}
			Renderer[] renderers = m_renderers;
			foreach (Renderer r in renderers)
			{
				r.AZGetPropertyBlock("EntityModelShakeControl", m_block);
				m_block.SetVector("_OffsetPositionVS", zero);
				r.AZSetPropertyBlock("EntityModelShakeControl", m_block);
			}
		}
	}

	public void Simulate(float factor)
	{
		Vector4 zero = Vector4.zero;
		if (factor > 1f)
		{
			zero = Vector4.zero;
		}
		else
		{
			zero.x = Mathf.PerlinNoise(seed, Time.time * freq) * 2f - 1f;
			zero.y = 0f;
			zero.w = 0f;
			zero.z = (Mathf.PerlinNoise(seed + 2f, Time.time * freq) * 2f - 1f) * amp * curve.Evaluate(factor);
		}
		if (m_block == null)
		{
			m_block = new MaterialPropertyBlock();
		}
		Renderer[] renderers = m_renderers;
		foreach (Renderer r in renderers)
		{
			r.AZGetPropertyBlock("EntityModelShakeControl", m_block);
			m_block.SetVector("_OffsetPositionWS", zero);
			r.AZSetPropertyBlock("EntityModelShakeControl", m_block);
		}
	}

	public void StartJitter()
	{
		m_start = true;
		currentTime = 0f;
		seed = Random.value;
		if (m_renderers == null)
		{
			if (shakerObj == null)
			{
				shakerObj = gameObject.transform;
			}
			m_renderers = shakerObj.gameObject.GetComponentsInChildren<Renderer>();
		}
	}
}

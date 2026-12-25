using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Scene;

public class BattleGridDecal(GameObject p1) : BattleGridPrefab(p1)
{
	private bool m_isShow;

	private float m_delayShowTime;

	private float m_delayHideTime;

	private float m_duration = 0.2f;

	private float m_time;

	protected Vector3 m_sourceScale = new Vector3(0f, 1f, 0f);

	protected Vector3 m_destScale = new Vector3(1f, 1f, 1f);

	public string Name => m_gameObject.name;

	public override Vector3 Offset => new Vector3(0f, 0.003f, 0f);

	public void UpdateGridPosition()
	{
		m_gameObject.transform.position += Offset;
	}

	public void UpdateGirdVertexColor(Color p1, int p2 = 0)
	{
		DecalMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
		DecalMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		UpdateVertexColor(p1);
	}

	public void Show(float p1, bool p2 = false)
	{
		m_isShow = true;
		m_gameObject.transform.localScale = Vector3.zero;
		m_time = 0f;
		m_delayShowTime = p1;
		Show();
		if (p2)
		{
			ShowGridNoSmooth();
		}
	}

	public void Hide(float p1, bool p2 = false)
	{
		if (p2)
		{
			Hide();
			return;
		}
		m_isShow = false;
		m_delayHideTime = p1;
	}

	public override void Show()
	{
		DecalMeshRenderer.enabled = true;
		base.Show();
	}

	public override void Dispose()
	{
		m_delayShowTime = 0f;
		m_delayHideTime = 0f;
		m_duration = 0.3f;
		m_time = 0f;
	}

	public override void Tick()
	{
		if (m_isShow)
		{
			SmoothShowGrid(Time.deltaTime);
		}
		else
		{
			SmoothHideGrid(Time.deltaTime);
		}
	}

	private void ShowGridNoSmooth()
	{
		m_gameObject.transform.localScale = m_destScale;
		m_time = m_duration;
	}

	private void SmoothShowGrid(float p1)
	{
		if (m_delayShowTime > 0f)
		{
			m_delayShowTime -= p1;
			if (m_delayShowTime > 0f)
			{
				return;
			}
			m_delayShowTime = 0f;
		}
		if (m_time < m_duration)
		{
			m_time += p1;
			float k = Mathf.Clamp01(m_time / m_duration);
			m_gameObject.transform.localScale = Vector3.LerpUnclamped(m_sourceScale, m_destScale, Easing.Back.Out(k));
		}
	}

	private void SmoothHideGrid(float p1)
	{
		if (m_delayHideTime > 0f)
		{
			m_delayHideTime -= p1;
			if (m_delayHideTime > 0f)
			{
				return;
			}
			m_delayHideTime = 0f;
		}
		if (m_time > 0f)
		{
			m_time -= p1;
			float k = Mathf.Clamp01(m_time / m_duration);
			m_gameObject.transform.localScale = Vector3.LerpUnclamped(m_sourceScale, m_destScale, Easing.Back.Out(k));
			if (m_time <= 0f)
			{
				Hide();
			}
		}
	}
}

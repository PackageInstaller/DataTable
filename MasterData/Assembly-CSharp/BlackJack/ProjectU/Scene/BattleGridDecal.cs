using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Scene;

public class BattleGridDecal(GameObject _1) : BattleGridPrefab(_1)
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

	public void UpdateGirdVertexColor(Color _1, int _1 = 0)
	{
		DecalMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
		DecalMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		UpdateVertexColor(_1);
	}

	public void Show(float _1, bool _1 = false)
	{
		m_isShow = true;
		m_gameObject.transform.localScale = Vector3.zero;
		m_time = 0f;
		m_delayShowTime = _1;
		Show();
		if (_1)
		{
			ShowGridNoSmooth();
		}
	}

	public void Hide(float _1, bool _1 = false)
	{
		if (_1)
		{
			Hide();
			return;
		}
		m_isShow = false;
		m_delayHideTime = _1;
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

	private void SmoothShowGrid(float _1)
	{
		if (m_delayShowTime > 0f)
		{
			m_delayShowTime -= _1;
			if (m_delayShowTime > 0f)
			{
				return;
			}
			m_delayShowTime = 0f;
		}
		if (m_time < m_duration)
		{
			m_time += _1;
			float k = Mathf.Clamp01(m_time / m_duration);
			m_gameObject.transform.localScale = Vector3.LerpUnclamped(m_sourceScale, m_destScale, Easing.Back.Out(k));
		}
	}

	private void SmoothHideGrid(float _1)
	{
		if (m_delayHideTime > 0f)
		{
			m_delayHideTime -= _1;
			if (m_delayHideTime > 0f)
			{
				return;
			}
			m_delayHideTime = 0f;
		}
		if (m_time > 0f)
		{
			m_time -= _1;
			float k = Mathf.Clamp01(m_time / m_duration);
			m_gameObject.transform.localScale = Vector3.LerpUnclamped(m_sourceScale, m_destScale, Easing.Back.Out(k));
			if (m_time <= 0f)
			{
				Hide();
			}
		}
	}
}

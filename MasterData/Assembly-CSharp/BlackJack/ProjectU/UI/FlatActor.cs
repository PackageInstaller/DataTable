using System;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class FlatActor : MonoBehaviour
{
	[SerializeField]
	protected float m_eyeBlinkInterval;

	[SerializeField]
	private Vector3 m_fullPivot;

	[SerializeField]
	private Vector3 m_fullScale = Vector3.one;

	[SerializeField]
	private Vector3 m_halfPivot;

	[SerializeField]
	private Vector3 m_halfScale = Vector3.one;

	[SerializeField]
	private Vector3 m_bustPivot;

	[SerializeField]
	private Vector3 m_bustScale = Vector3.one;

	[SerializeField]
	private Vector3 m_displayPivot;

	[SerializeField]
	private Vector3 m_displayScale = Vector3.one;

	[SerializeField]
	protected Color m_disableColor = new Color(83f / 255f, 83f / 255f, 83f / 255f);

	protected bool m_isEyeBlinkPlaying;

	protected bool m_isMouthOpenCloseAnimPlaying;

	private bool m_isInialized;

	private float m_eyeBlinkTime;

	public bool isInitialized => m_isInialized;

	public virtual bool isWatingPlayAnimEnd => false;

	public virtual bool isLooping => false;

	public Vector3 halfPivot => m_halfPivot;

	public Vector3 halfScale => m_halfScale;

	public Vector3 fullPivot => m_fullPivot;

	public Vector3 fullScale => m_fullScale;

	public Vector3 bustPivot => m_bustPivot;

	public Vector3 bustScale => m_bustScale;

	public Vector3 displayPivot => m_displayPivot;

	public Vector3 displayScale => m_displayScale;

	protected virtual bool canPlayMouthAnim => false;

	protected virtual bool canPlayEyeAnim => false;

	public void Init(object _1 = null)
	{
		if (!m_isInialized)
		{
			m_isInialized = true;
			OnInit(_1);
		}
	}

	public void Clear()
	{
		OnClear();
	}

	public virtual void SetRes(UnityEngine.Object _1)
	{
	}

	public virtual void StartMouthOpenClose(float _1, float _1, float _1, float _1, bool _1)
	{
	}

	public virtual void StopMouthOpenClose()
	{
	}

	public virtual void StartEyeBlink()
	{
		if (canPlayEyeAnim && !m_isEyeBlinkPlaying)
		{
			m_isEyeBlinkPlaying = true;
			m_eyeBlinkTime = 0f;
		}
	}

	public virtual void StopEyeBlink()
	{
		if (m_isEyeBlinkPlaying)
		{
			m_isEyeBlinkPlaying = false;
		}
	}

	protected virtual void Update()
	{
		if (m_isEyeBlinkPlaying)
		{
			m_eyeBlinkTime += Time.deltaTime;
			if (m_eyeBlinkTime > m_eyeBlinkInterval)
			{
				m_eyeBlinkTime = 0f;
				PlayEyeBlink();
			}
		}
	}

	public virtual void SetParticleActive(bool _1)
	{
	}

	public void SetNormalColor()
	{
		SetColor(Color.white);
	}

	public void SetDisableColor()
	{
		SetColor(m_disableColor);
	}

	public void UpdatePos(Vector3 _1)
	{
		transform.localPosition = -new Vector3(_1.x * transform.localScale.x, _1.y * transform.localScale.y, _1.z * transform.localScale.z);
	}

	public void UpdateScale(Vector3 _1)
	{
		transform.localScale = _1;
	}

	public virtual void SetColor(Color _1)
	{
	}

	protected virtual void PlayEyeBlink()
	{
	}

	public virtual void Play(string _1, float _1, bool _1, Action _1 = null)
	{
	}

	public virtual void Play(string _1, string _1, float _1, bool _1)
	{
	}

	public virtual void Stop(float _1)
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	protected virtual void OnInit(object _1)
	{
	}

	protected virtual void OnClear()
	{
	}
}

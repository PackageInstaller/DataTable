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

	public void Init(object p1 = null)
	{
		if (!m_isInialized)
		{
			m_isInialized = true;
			OnInit(p1);
		}
	}

	public void Clear()
	{
		OnClear();
	}

	public virtual void SetRes(UnityEngine.Object p1)
	{
	}

	public virtual void StartMouthOpenClose(float p1, float p2, float p3, float p4, bool p5)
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

	public virtual void SetParticleActive(bool p1)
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

	public void UpdatePos(Vector3 p1)
	{
		transform.localPosition = -new Vector3(p1.x * transform.localScale.x, p1.y * transform.localScale.y, p1.z * transform.localScale.z);
	}

	public void UpdateScale(Vector3 p1)
	{
		transform.localScale = p1;
	}

	public virtual void SetColor(Color p1)
	{
	}

	protected virtual void PlayEyeBlink()
	{
	}

	public virtual void Play(string p1, float p2, bool p3, Action p4 = null)
	{
	}

	public virtual void Play(string p1, string p2, float p3, bool p4)
	{
	}

	public virtual void Stop(float p1)
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	protected virtual void OnInit(object p1)
	{
	}

	protected virtual void OnClear()
	{
	}
}

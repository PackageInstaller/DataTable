using System;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.World;

[Serializable]
public class VATAnimStateRecyclable : IClass
{
	[SerializeField]
	public string m_StateName;

	[SerializeField]
	private string m_AnimName;

	[SerializeField]
	private int m_AnimIndex;

	[SerializeField]
	private float m_AnimLength;

	[SerializeField]
	private bool m_IsLoop;

	[SerializeField]
	private string m_NextAnimName;

	private float m_Timer;

	private bool m_IsPlaying;

	private Action<string> m_OnComplete;

	public string StateName => m_StateName;

	public string AnimName => m_AnimName;

	public int AnimIndex => m_AnimIndex;

	public float AnimLength => m_AnimLength;

	public bool IsLoop => m_IsLoop;

	public string NextAnimName => m_NextAnimName;

	public float CurrentNormalizedTime => m_Timer / m_AnimLength;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public VATAnimStateRecyclable()
	{
	}

	public VATAnimStateRecyclable(string stateName, int index, string animName, string nextAnimName, float animLength, bool isLoop)
	{
		m_StateName = stateName;
		m_AnimIndex = index;
		m_AnimName = animName;
		m_AnimLength = animLength;
		m_IsLoop = isLoop;
		m_NextAnimName = nextAnimName;
	}

	public void Init(string stateName, int index, string animName, string nextAnimName, float animLength, bool isLoop)
	{
		m_StateName = stateName;
		m_AnimIndex = index;
		m_AnimName = animName;
		m_AnimLength = animLength;
		m_IsLoop = isLoop;
		m_NextAnimName = nextAnimName;
	}

	public void OnReset()
	{
		m_StateName = string.Empty;
		m_AnimIndex = 0;
		m_AnimName = string.Empty;
		m_AnimLength = 0f;
		m_IsLoop = false;
		m_NextAnimName = string.Empty;
	}

	public void Init(Action<string> onComplete)
	{
		m_Timer = 0f;
		m_IsPlaying = false;
		m_OnComplete = onComplete;
	}

	public void Update(float dt)
	{
		if (!m_IsPlaying)
		{
			return;
		}
		m_Timer += dt;
		if (m_Timer >= m_AnimLength)
		{
			if (m_IsLoop)
			{
				m_Timer %= m_AnimLength;
				return;
			}
			m_IsPlaying = false;
			m_OnComplete?.Invoke(m_AnimName);
		}
	}

	public void SetState(float normalizedTime)
	{
		m_Timer = normalizedTime * m_AnimLength;
	}

	public void Start(float fromNormalizedTime = 0f)
	{
		m_IsPlaying = true;
		m_Timer = fromNormalizedTime * m_AnimLength;
	}

	public void Stop()
	{
		m_IsPlaying = false;
	}
}

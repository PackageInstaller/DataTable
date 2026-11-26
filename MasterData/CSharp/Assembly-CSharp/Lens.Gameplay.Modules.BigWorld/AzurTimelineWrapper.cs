using System;
using Unity.Mathematics;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

public class AzurTimelineWrapper
{
	private PlayableDirector m_Director;

	private float m_CurTime;

	private float m_Duration;

	private bool m_IsPlaying;

	private AzurTimelineConst.UpdateModel m_UpdateModel;

	public int Id { get; private set; }

	public float GetTime()
	{
		return m_CurTime;
	}

	public float GetDuration()
	{
		return m_Duration;
	}

	public void Dispose()
	{
		Stop();
		Id = -1;
		m_Director = null;
		m_CurTime = 0f;
		m_IsPlaying = false;
		m_UpdateModel = AzurTimelineConst.UpdateModel.WorldUpdate;
	}

	public void Init(int id, PlayableDirector director, AzurTimelineConst.UpdateModel updateModel)
	{
		Id = id;
		m_Director = director;
		m_Director.timeUpdateMode = DirectorUpdateMode.Manual;
		m_Director.time = 0.0;
		m_Director.playOnAwake = false;
		m_Duration = (float)director.duration;
	}

	public void Tick(float dTime)
	{
		if (m_IsPlaying)
		{
			m_CurTime += dTime;
			m_CurTime = math.clamp(m_CurTime, 0f, m_Duration);
			if (m_Director != null)
			{
				m_Director.time = m_CurTime;
				m_Director.Evaluate();
			}
		}
		if (m_CurTime >= m_Duration)
		{
			Stop();
		}
	}

	public void Play()
	{
		if (!m_IsPlaying)
		{
			m_IsPlaying = true;
			if (m_Director != null)
			{
				m_Director.time = m_CurTime;
				m_Director.Play();
			}
		}
	}

	public void Stop()
	{
		if (m_IsPlaying)
		{
			m_IsPlaying = false;
			if (m_Director != null)
			{
				m_Director.Stop();
			}
		}
	}

	public void SetStopCallBack(Action callback, bool autoDestroy = true)
	{
	}
}

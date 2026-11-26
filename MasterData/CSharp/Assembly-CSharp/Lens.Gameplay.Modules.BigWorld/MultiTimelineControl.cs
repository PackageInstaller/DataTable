using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
public class MultiTimelineControl : MonoBehaviour, ITimeline
{
	public PlayableDirector playableDirector;

	public List<MultiStateBinding> commanders = new List<MultiStateBinding>();

	public List<MultiStateBinding> soldiers = new List<MultiStateBinding>();

	private GameObject m_gameObject;

	private TimelineHandler m_timelineOverHandler;

	private bool m_playing;

	private double m_playableTime;

	private bool m_autoFree = true;

	float ITimeline.duration { get; set; }

	bool ITimeline.autoFree
	{
		get
		{
			return m_autoFree;
		}
		set
		{
			m_autoFree = value;
		}
	}

	public float freeTime { get; set; }

	bool ITimeline.canBreak { get; set; }

	GameObject ITimeline.gameObject
	{
		get
		{
			return m_gameObject;
		}
		set
		{
		}
	}

	long ITimeline.index { get; set; }

	void ITimeline.AddEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
	}

	void ITimeline.Bind(Transform trans, ETimelineBindType bindType, Vector3 offset, Vector3 eulerOffset, bool canBreak, Dictionary<string, Object> genericBinding, TimelineHandler onTimelineOver)
	{
		m_playing = true;
		if (playableDirector != null)
		{
			foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
			{
				if (!(output.streamName == "Cinemachine") && genericBinding != null && genericBinding.ContainsKey(output.streamName))
				{
					playableDirector.SetGenericBinding(output.sourceObject, genericBinding.get_Item(output.streamName));
				}
			}
		}
		switch (bindType)
		{
		case ETimelineBindType.Local:
			transform.SetParent(trans);
			transform.localPosition = Vector3.zero + offset;
			break;
		case ETimelineBindType.Origin:
			transform.SetParent(null);
			break;
		default:
			transform.SetParent(null);
			if (trans != null)
			{
				transform.position = trans.position + offset;
			}
			break;
		}
		((ITimeline)this).canBreak = canBreak;
		m_timelineOverHandler = onTimelineOver;
	}

	void ITimeline.Create()
	{
		m_gameObject = gameObject;
	}

	void ITimeline.Dispatch(ETimelineCycleType cycleType, ETimelineEventType type, object str)
	{
	}

	void ITimeline.Validate()
	{
	}

	void ITimeline.ForceFree()
	{
		if (enabled)
		{
			playableDirector.Stop();
			for (int i = 0; i < commanders.Count; i++)
			{
				commanders.get_Item(i).TimelineOver();
			}
			for (int j = 0; j < soldiers.Count; j++)
			{
				soldiers.get_Item(j).TimelineOver();
			}
			if (m_timelineOverHandler != null)
			{
				m_timelineOverHandler();
			}
			TimelineManager.Free(this);
			m_timelineOverHandler = null;
		}
		m_playing = false;
	}

	void ITimeline.Pause()
	{
		playableDirector.Pause();
		m_playing = false;
	}

	void ITimeline.Resume()
	{
		playableDirector.Resume();
		m_playing = true;
	}

	void ITimeline.Play()
	{
		playableDirector.Play();
	}

	void ITimeline.Stop()
	{
		playableDirector.Stop();
	}

	void ITimeline.Evaluate(float time)
	{
		playableDirector.Evaluate();
	}

	void ITimeline.SetUpdateMode(ETimelineUpdateMode mode)
	{
	}

	void ITimeline.SetTime(float time)
	{
		playableDirector.time = time;
	}

	void ITimeline.RemoveEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
	}

	public MultiStateBinding GetCommander(int id)
	{
		for (int i = 0; i < commanders.Count; i++)
		{
			if (commanders.get_Item(i).id == id)
			{
				return commanders.get_Item(i);
			}
		}
		return null;
	}

	public MultiStateBinding GetSoldier(int id)
	{
		for (int i = 0; i < soldiers.Count; i++)
		{
			if (soldiers.get_Item(i).id == id)
			{
				return soldiers.get_Item(i);
			}
		}
		return null;
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (playableDirector.time > 0.0)
		{
			m_playableTime = playableDirector.time;
		}
		else if (m_playableTime > 0.0)
		{
			m_playableTime += Time.deltaTime;
		}
		if (playableDirector != null && m_playableTime >= playableDirector.duration && m_playing)
		{
			for (int i = 0; i < commanders.Count; i++)
			{
				commanders.get_Item(i).TimelineOver();
			}
			for (int j = 0; j < soldiers.Count; j++)
			{
				soldiers.get_Item(j).TimelineOver();
			}
			if (m_timelineOverHandler != null)
			{
				m_timelineOverHandler();
			}
			TimelineManager.Free(this);
			m_timelineOverHandler = null;
			playableDirector.Stop();
			m_playing = false;
		}
	}
}

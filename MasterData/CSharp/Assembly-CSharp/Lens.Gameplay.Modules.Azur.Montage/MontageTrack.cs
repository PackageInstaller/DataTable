using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageTrack : IClass, IMontagePlayable
{
	protected MontageTrackData m_trackData;

	protected Object m_binding;

	protected List<MontageClip> m_clips = new List<MontageClip>();

	protected List<MontageClip> m_runningClips = new List<MontageClip>();

	protected MontageSubPlayer m_subPlayer;

	protected MontageMixer m_montageMixer;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Object Binding => m_binding;

	public MontageTrackData TrackData => m_trackData;

	public MontageSubPlayer SubPlayer => m_subPlayer;

	public bool HasRunningClip => m_runningClips.Count > 0;

	public List<MontageClip> RunningClips => m_runningClips;

	public bool IsLoop => SubPlayer.isLoop;

	public bool IsPaused => SubPlayer.State == EMontagePlayerState.Paused;

	public virtual void OnReset()
	{
		RecycleAllClips();
		m_binding = null;
		m_trackData = null;
	}

	public void UpdateContext(MontageUpdateContext updateContext)
	{
		if (!NeedUpdate())
		{
			return;
		}
		updateContext.updatePlayableList.Add(this);
		m_runningClips.Clear();
		for (int i = 0; i < m_clips.Count; i++)
		{
			MontageClip montageClip = m_clips.get_Item(i);
			if (montageClip.UpdateContext(updateContext))
			{
				montageClip.Weight = 1f;
				m_runningClips.Add(montageClip);
			}
			else
			{
				montageClip.Weight = 0f;
			}
		}
		if (m_runningClips.Count > 1)
		{
			double num = m_runningClips.get_Item(0).ClipData.end - m_runningClips.get_Item(1).ClipData.start;
			double num2 = updateContext.frameData.curTime - m_runningClips.get_Item(1).ClipData.start;
			double num3 = m_runningClips.get_Item(0).ClipData.end - updateContext.frameData.curTime;
			if (num > 0.0)
			{
				m_runningClips.get_Item(0).Weight = Mathf.Clamp01((float)(num3 / num));
				m_runningClips.get_Item(1).Weight = Mathf.Clamp01((float)(num2 / num));
			}
		}
	}

	public void SetMontageSubPlayer(MontageSubPlayer subPlayer)
	{
		m_subPlayer = subPlayer;
	}

	public void SetMontageMixer(MontageMixer montageMixer)
	{
		m_montageMixer = montageMixer;
	}

	public virtual void SetBinding(Object binding)
	{
		m_binding = binding;
	}

	public virtual void SetTrackData(MontageTrackData trackData)
	{
		m_trackData = trackData;
		RecycleAllClips();
		MontageManager instance = MontageManager.Instance;
		foreach (MontageClipData clip2 in trackData.clips)
		{
			MontageClip clip = instance.GetClip(clip2.GetType());
			clip.SetClipData(clip2);
			clip.SetTrack(this);
			m_clips.Add(clip);
		}
	}

	public void RecycleAllClips()
	{
		foreach (MontageClip clip in m_clips)
		{
			ClassManager.Free(clip);
		}
		m_clips.Clear();
	}

	public void Add2Mixer()
	{
		if (m_montageMixer != null)
		{
			m_montageMixer.AddTrack(this);
		}
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnUpdate(MontageFrameData frameData)
	{
	}

	public virtual void OnLateUpdate(MontageFrameData frameData)
	{
	}

	public virtual void OnLeave()
	{
	}

	public virtual void OnPause()
	{
	}

	public virtual void OnResume()
	{
	}

	public virtual bool NeedUpdate()
	{
		return m_trackData.duration > 0.0;
	}
}

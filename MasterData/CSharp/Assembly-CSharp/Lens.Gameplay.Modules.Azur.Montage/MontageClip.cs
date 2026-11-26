using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageClip : IClass, IMontagePlayable
{
	protected MontageTrack m_track;

	protected MontageClipData m_clipData;

	protected bool m_isRunning;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public MontageClipData ClipData => m_clipData;

	public MontageTrack Track => m_track;

	public bool IsRunning => m_isRunning;

	public float Weight { get; set; }

	public virtual void OnReset()
	{
		m_clipData = null;
		m_track = null;
		m_isRunning = false;
	}

	public void SetTrack(MontageTrack track)
	{
		m_track = track;
	}

	public MontagePlayer GetPlayer()
	{
		MontagePlayer montagePlayer = Track.SubPlayer?.MainPlayer;
		if ((bool)montagePlayer)
		{
			return montagePlayer;
		}
		return null;
	}

	public virtual void SetClipData(MontageClipData clipData)
	{
		m_clipData = clipData;
	}

	public bool UpdateContext(MontageUpdateContext updateContext)
	{
		if (ClipData.duration <= 0.0)
		{
			return false;
		}
		bool result = false;
		if (!m_isRunning)
		{
			if (updateContext.frameData.lastTime <= ClipData.start && updateContext.frameData.curTime >= ClipData.start)
			{
				updateContext.enterPlayableList.Add(this);
				m_isRunning = true;
			}
			else if (updateContext.frameData.curTime >= ClipData.start && updateContext.frameData.curTime <= ClipData.start + ClipData.duration)
			{
				updateContext.enterPlayableList.Add(this);
				m_isRunning = true;
			}
		}
		if (m_isRunning)
		{
			updateContext.updatePlayableList.Add(this);
			result = true;
			if (!ClipData.isInfinite && updateContext.frameData.curTime >= ClipData.start + ClipData.duration)
			{
				updateContext.leavePlayableList.Add(this);
				m_isRunning = false;
			}
		}
		return result;
	}

	public virtual void OnUpdate(MontageFrameData frameData)
	{
	}

	public virtual void OnLateUpdate(MontageFrameData frameData)
	{
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnLeave()
	{
		m_isRunning = false;
	}

	public virtual void OnPause()
	{
	}

	public virtual void OnResume()
	{
	}
}

using System.Collections.Generic;
using AK.Wwise;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SoundManager : Singleton<SoundManager>
{
	private struct PendingRelease
	{
		public AudioSourceWrap wrap;

		public float releaseRealTime;
	}

	private readonly List<PendingRelease> m_pendingReleases = new List<PendingRelease>();

	public void ScheduleRelease(AudioSourceWrap wrap, int delayMs)
	{
		if (wrap.IsValid() && delayMs > 0)
		{
			m_pendingReleases.Add(new PendingRelease
			{
				wrap = wrap,
				releaseRealTime = Time.realtimeSinceStartup + (float)delayMs / 1000f
			});
		}
	}

	public override void Update()
	{
		if (m_pendingReleases.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int num = m_pendingReleases.Count - 1; num >= 0; num--)
		{
			PendingRelease pendingRelease = m_pendingReleases.get_Item(num);
			if (!pendingRelease.wrap.IsValid())
			{
				m_pendingReleases.RemoveAt(num);
			}
			else if (!(realtimeSinceStartup < pendingRelease.releaseRealTime))
			{
				AudioManager.FreeSource(pendingRelease.wrap);
				m_pendingReleases.RemoveAt(num);
			}
		}
	}
}

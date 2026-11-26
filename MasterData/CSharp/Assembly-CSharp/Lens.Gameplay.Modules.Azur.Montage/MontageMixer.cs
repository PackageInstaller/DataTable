using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageMixer : IClass
{
	protected Object m_binding;

	protected List<MontageTrack> m_mixTrackList = new List<MontageTrack>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
	}

	public void AddTrack(MontageTrack track)
	{
		m_mixTrackList.Add(track);
	}

	public void ClearTrackList()
	{
		m_mixTrackList.Clear();
	}

	public virtual void SetBinding(Object binding)
	{
		m_binding = binding;
	}

	public virtual void ProcessFrame()
	{
	}
}

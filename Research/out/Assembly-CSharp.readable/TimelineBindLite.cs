using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class TimelineBindLite : MonoBehaviour
{
	[Serializable]
	public class TrackMapping
	{
		public string className;

		public string trackName;

		public string mappingName;
	}

	protected PlayableDirector m_director;

	public List<TrackMapping> m_trackMappingList = new List<TrackMapping>();

	private void Awake()
	{
		m_director = GetComponent<PlayableDirector>();
	}

	public void Bind(string p1, UnityEngine.Object p2)
	{
		if (!(m_director != null) || string.IsNullOrEmpty(p1))
		{
			return;
		}
		TrackMapping trackMapping = m_trackMappingList.Find((TrackMapping trackMapping2) => trackMapping2.mappingName == p1);
		if (trackMapping == null)
		{
			return;
		}
		foreach (PlayableBinding output in m_director.playableAsset.outputs)
		{
			if (!(output.streamName == trackMapping.trackName))
			{
				continue;
			}
			if (trackMapping.className == p2.GetType().Name)
			{
				m_director.SetGenericBinding(output.sourceObject, p2);
			}
			else if (p2 is GameObject)
			{
				Component component = (p2 as GameObject).GetComponent(trackMapping.className);
				if (component != null && component.GetType().Name == trackMapping.className)
				{
					m_director.SetGenericBinding(output.sourceObject, p2);
				}
			}
			break;
		}
	}

	public void Flush()
	{
		if (m_director != null)
		{
			m_director.RebuildGraph();
		}
	}
}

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

	public void Bind(string _1, UnityEngine.Object _1)
	{
		if (!(m_director != null) || string.IsNullOrEmpty(_1))
		{
			return;
		}
		TrackMapping trackMapping = m_trackMappingList.Find((TrackMapping trackMapping2) => trackMapping2.mappingName == _1);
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
			if (trackMapping.className == _1.GetType().Name)
			{
				m_director.SetGenericBinding(output.sourceObject, _1);
			}
			else if (_1 is GameObject)
			{
				Component component = (_1 as GameObject).GetComponent(trackMapping.className);
				if (component != null && component.GetType().Name == trackMapping.className)
				{
					m_director.SetGenericBinding(output.sourceObject, _1);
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

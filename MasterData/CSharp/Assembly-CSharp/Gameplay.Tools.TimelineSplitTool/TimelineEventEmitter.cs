using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
[DisplayName("Event/EventEmitter")]
public class TimelineEventEmitter : Marker, INotification, INotificationOptionProvider
{
	[SerializeField]
	private bool m_Retroactive;

	[SerializeField]
	private bool m_EmitOnce;

	[SerializeField]
	private bool m_skipCanEmit;

	[SerializeField]
	private TimelineEventType m_timelineEventType;

	[SerializeField]
	private int m_uuid;

	public string strParam1;

	public string strParam2;

	public string strParam3;

	public int intParam1;

	public int intParam2;

	public int intParam3;

	public bool retroactive
	{
		get
		{
			return m_Retroactive;
		}
		set
		{
			m_Retroactive = value;
		}
	}

	public bool emitOnce
	{
		get
		{
			return m_EmitOnce;
		}
		set
		{
			m_EmitOnce = value;
		}
	}

	public bool skipCanEmit
	{
		get
		{
			return m_skipCanEmit;
		}
		set
		{
			m_skipCanEmit = value;
		}
	}

	public TimelineEventType timelineEventType
	{
		get
		{
			return m_timelineEventType;
		}
		set
		{
			m_timelineEventType = value;
		}
	}

	public int uuid
	{
		get
		{
			return m_uuid;
		}
		set
		{
			m_uuid = value;
		}
	}

	PropertyName INotification.id
	{
		get
		{
			if (m_timelineEventType != TimelineEventType.None)
			{
				return new PropertyName(m_timelineEventType.ToString());
			}
			return new PropertyName(string.Empty);
		}
	}

	NotificationFlags INotificationOptionProvider.flags => (NotificationFlags)((retroactive ? 2 : 0) | (emitOnce ? 4 : 0) | 1);

	public TimelineEventData ConvertToData()
	{
		return new TimelineEventData
		{
			uuid = uuid,
			skipCanEmit = skipCanEmit,
			timelineEventType = (int)timelineEventType,
			strParam1 = strParam1,
			strParam2 = strParam2,
			strParam3 = strParam3,
			intParam1 = intParam1,
			intParam2 = intParam2,
			intParam3 = intParam3
		};
	}
}

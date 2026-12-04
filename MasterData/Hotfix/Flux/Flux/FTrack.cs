using System;
using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class FTrack : FObject
{
	[SerializeField]
	[HideInInspector]
	private FTimeline _timeline;

	[SerializeField]
	[HideInInspector]
	private string _evtTypeStr;

	private Type _evtType;

	[SerializeField]
	[HideInInspector]
	private List<FEvent> _events = new List<FEvent>();

	[SerializeField]
	[HideInInspector]
	private CacheMode _cacheMode;

	private int _currentEvent;

	private FTrackCache _cache;

	public List<FEvent> Events => _events;

	public bool RequiresNoCache => CacheMode == 0;

	public bool RequiresEditorCache => (CacheMode & CacheMode.Editor) != 0;

	public bool RequiresForwardCache => (CacheMode & CacheMode.RuntimeForward) != 0;

	public bool RequiresBackwardsCache => (CacheMode & CacheMode.RuntimeBackwards) != 0;

	public CacheMode CacheMode
	{
		get
		{
			return _cacheMode;
		}
		set
		{
			_cacheMode = value;
		}
	}

	public virtual CacheMode RequiredCacheMode => (CacheMode)0;

	public virtual CacheMode AllowedCacheMode => (CacheMode)0;

	public override FSequence Sequence => _timeline.Sequence;

	public override Transform Owner => _timeline.Owner;

	public FTimeline Timeline => _timeline;

	public FTrackCache Cache
	{
		get
		{
			return _cache;
		}
		set
		{
			_cache = value;
		}
	}

	public bool HasCache => _cache != null;

	public virtual void InputKeyCode(KeyCode key)
	{
	}

	public static FTrack Create<T>() where T : FEvent
	{
		Type typeFromHandle = typeof(T);
		GameObject gameObject = new GameObject(typeFromHandle.Name);
		Type componentType = typeof(FTrack);
		object[] customAttributes = typeFromHandle.GetCustomAttributes(typeof(FEventAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			componentType = ((FEventAttribute)customAttributes[0]).trackType;
		}
		FTrack fTrack = (FTrack)gameObject.AddComponent(componentType);
		fTrack.SetEventType(typeFromHandle);
		fTrack.CacheMode = fTrack.RequiredCacheMode;
		return fTrack;
	}

	internal void SetTimeline(FTimeline timeline)
	{
		_timeline = timeline;
		if ((bool)_timeline)
		{
			transform.parent = _timeline.transform;
		}
		else
		{
			transform.parent = null;
		}
	}

	public virtual void OnOwnerChange(Transform owner)
	{
	}

	public virtual void OnEditorInit()
	{
	}

	public override void Init()
	{
		_currentEvent = ((!Sequence.IsPlayingForward) ? (_events.Count - 1) : 0);
		for (int i = 0; i != _events.Count; i++)
		{
			_events.get_Item(i).Init();
		}
	}

	public virtual void Pause()
	{
		for (int i = 0; i != _events.Count; i++)
		{
			if (_events.get_Item(i).HasTriggered && !_events.get_Item(i).HasFinished)
			{
				_events.get_Item(i).Pause();
			}
		}
	}

	public virtual void Resume()
	{
		for (int i = 0; i != _events.Count; i++)
		{
			if (_events.get_Item(i).HasTriggered && !_events.get_Item(i).HasFinished)
			{
				_events.get_Item(i).Resume();
			}
		}
	}

	public override void Stop()
	{
		for (int num = _events.Count - 1; num >= 0; num--)
		{
			if (_events.get_Item(num).HasTriggered)
			{
				_events.get_Item(num).Stop();
			}
		}
		_currentEvent = ((!Sequence.IsPlayingForward) ? (_events.Count - 1) : 0);
	}

	public bool IsEmpty()
	{
		return _events.Count == 0;
	}

	public Type GetEventType()
	{
		if (_evtType == null)
		{
			_evtType = Type.GetType(_evtTypeStr);
		}
		return _evtType;
	}

	private void SetEventType(Type evtType)
	{
		if (!evtType.IsSubclassOf(typeof(FEvent)))
		{
			throw new ArgumentException(evtType.ToString() + " does not inherit from FEvent");
		}
		_evtType = evtType;
		_evtTypeStr = evtType.ToString();
	}

	public FEvent GetEvent(int index)
	{
		return _events.get_Item(index);
	}

	public int GetEventsAt(int t, FEvent[] evtBuffer)
	{
		int result = 0;
		for (int i = 0; i != _events.Count; i++)
		{
			if (_events.get_Item(i).Start <= t && _events.get_Item(i).End >= t)
			{
				evtBuffer[result++] = _events.get_Item(i);
			}
			else if (_events.get_Item(i).Start > t)
			{
				break;
			}
		}
		return result;
	}

	public int GetEventsAt(int t, out FEvent first, out FEvent second)
	{
		int num = 0;
		first = null;
		second = null;
		for (int i = 0; i != _events.Count; i++)
		{
			if (_events.get_Item(i).Start <= t && _events.get_Item(i).End >= t)
			{
				if (num == 0)
				{
					first = _events.get_Item(i);
				}
				else
				{
					second = _events.get_Item(i);
				}
				num++;
			}
			else if (_events.get_Item(i).Start > t)
			{
				break;
			}
		}
		return num;
	}

	public FEvent GetEventBefore(int t)
	{
		for (int i = 0; i != _events.Count; i++)
		{
			if (_events.get_Item(i).Start >= t)
			{
				if (i > 0)
				{
					return _events.get_Item(i - 1);
				}
				return null;
			}
		}
		if (_events.Count <= 0)
		{
			return null;
		}
		return _events.get_Item(_events.Count - 1);
	}

	public FEvent GetEventAfter(int t)
	{
		for (int num = _events.Count - 1; num >= 0; num--)
		{
			if (_events.get_Item(num).End <= t)
			{
				if (num < _events.Count - 1)
				{
					return _events.get_Item(num + 1);
				}
				return null;
			}
		}
		if (_events.Count <= 0)
		{
			return null;
		}
		return _events.get_Item(0);
	}

	public bool CanAdd(FEvent evt)
	{
		foreach (FEvent @event in _events)
		{
			if (@event.Start > evt.End)
			{
				break;
			}
			if (evt.Collides(@event))
			{
				return false;
			}
		}
		return true;
	}

	public bool CanAdd(FEvent evt, FrameRange newRange)
	{
		for (int i = 0; i != _events.Count && _events.get_Item(i).Start <= newRange.End; i++)
		{
			if (!(_events.get_Item(i) == evt) && _events.get_Item(i).FrameRange.Collides(newRange))
			{
				return false;
			}
		}
		return true;
	}

	public bool CanAddAt(int t)
	{
		foreach (FEvent @event in _events)
		{
			if (@event.Start < t + 1 && @event.End > t)
			{
				return false;
			}
		}
		return true;
	}

	public bool CanAddAt(int t, out int maxLength)
	{
		maxLength = 0;
		if (t < 0)
		{
			return false;
		}
		for (int i = 0; i != _events.Count; i++)
		{
			if (_events.get_Item(i).Start > t)
			{
				maxLength = _events.get_Item(i).Start - t;
				return true;
			}
			if (_events.get_Item(i).Start <= t && _events.get_Item(i).End > t)
			{
				return false;
			}
		}
		if (t >= Sequence.Length - 1)
		{
			return false;
		}
		maxLength = Sequence.Length - t;
		return true;
	}

	public void Add(FEvent evt)
	{
		evt.SetTrack(this);
		int i = 0;
		for (int count = _events.Count; i != count; i++)
		{
			if (_events.get_Item(i).Start > evt.End)
			{
				_events.Insert(i, evt);
				UpdateEventIds();
				return;
			}
		}
		evt.SetId(_events.Count);
		_events.Add(evt);
		if (!Sequence.IsStopped)
		{
			Init();
		}
	}

	public void Remove(FEvent evt)
	{
		_events.Remove(evt);
		evt.SetTrack(null);
		UpdateEventIds();
	}

	public virtual void UpdateEvents(int frame, float time)
	{
		int num = _events.Count;
		if (num == 0)
		{
			return;
		}
		int num2 = 1;
		if (!Sequence.IsPlayingForward)
		{
			num = -1;
			num2 = -1;
		}
		for (int i = _currentEvent; i != num; i += num2)
		{
			if (frame < _events.get_Item(i).Start)
			{
				if (_events.get_Item(i).HasTriggered)
				{
					_events.get_Item(i).Stop();
				}
				if (Sequence.IsPlayingForward)
				{
					break;
				}
				_currentEvent = Mathf.Clamp(i - 1, 0, _events.Count - 1);
			}
			else if (frame >= _events.get_Item(i).Start && frame <= _events.get_Item(i).End)
			{
				if (_events.get_Item(i).HasFinished && Sequence.FrameChanged)
				{
					_events.get_Item(i).Stop();
				}
				if (!_events.get_Item(i).HasFinished)
				{
					_events.get_Item(i).UpdateEvent(frame - _events.get_Item(i).Start, time - _events.get_Item(i).StartTime);
				}
			}
			else
			{
				if (!_events.get_Item(i).HasFinished && (_events.get_Item(i).HasTriggered || _events.get_Item(i).TriggerOnSkip))
				{
					_events.get_Item(i).UpdateEvent(_events.get_Item(i).Length, _events.get_Item(i).LengthTime);
				}
				if (!Sequence.IsPlayingForward)
				{
					break;
				}
				_currentEvent = Mathf.Clamp(i + 1, 0, _events.Count - 1);
			}
		}
	}

	public virtual void UpdateEventsEditor(int frame, float time)
	{
		_currentEvent = ((!Sequence.IsPlayingForward) ? (_events.Count - 1) : 0);
		UpdateEvents(frame, time);
	}

	public virtual void CreateCache()
	{
	}

	public virtual void ClearCache()
	{
	}

	public virtual bool CanCreateCache()
	{
		return true;
	}

	public void Rebuild()
	{
		Transform transform = base.transform;
		_events.Clear();
		for (int i = 0; i != transform.childCount; i++)
		{
			FEvent component = transform.GetChild(i).GetComponent<FEvent>();
			if ((bool)component)
			{
				component.SetTrack(this);
				_events.Add(component);
			}
		}
		UpdateEventIds();
	}

	public void UpdateEventIds()
	{
		_events.Sort((FEvent c1, FEvent c2) => c1.FrameRange.Start.CompareTo(c2.FrameRange.Start));
		int num = 0;
		for (int count = _events.Count; num != count; num++)
		{
			_events.get_Item(num).SetId(num);
		}
	}

	public FrameRange GetValidRange(FEvent evt)
	{
		int i;
		for (i = 0; i < _events.Count && !(_events.get_Item(i) == evt); i++)
		{
		}
		FrameRange result = new FrameRange(0, Sequence.Length);
		if (i > 0)
		{
			result.Start = _events.get_Item(i - 1).End;
		}
		if (i < _events.Count - 1)
		{
			result.End = _events.get_Item(i + 1).Start;
		}
		if (result.Length > evt.GetMaxLength())
		{
			result.Length = evt.GetMaxLength();
		}
		return result;
	}
}

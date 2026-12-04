using System.Collections.Generic;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace Flux;

public class XCEventsTrack : IResetable
{
	public IAISkillRunner selfRunner;

	public SkillOwner owner;

	public string skillName;

	public bool HasFinished;

	public float _currentTime = -0.1f;

	public int _currentFrame;

	public int _currentEvent;

	public XCEventsRunnerContext Context;

	public bool HasTrigger;

	public List<XCEvent> XcEvents { get; private set; }

	public void Init(IAISkillRunner runner, List<XCEvent> xcEvents, SkillOwner _owner, XCEventsRunnerContext _context, string _skillName)
	{
		owner = _owner;
		Context = _context;
		selfRunner = runner;
		for (int num = xcEvents.Count - 1; num >= 0; num--)
		{
			xcEvents.get_Item(num)?.Init(_owner, this);
		}
		XcEvents = xcEvents;
		_currentTime = -0.1f;
		_currentFrame = 0;
		HasFinished = false;
		skillName = _skillName;
	}

	public void StartEvent()
	{
		HasFinished = false;
		HasTrigger = false;
	}

	public void OnEventUpdate(float deltaTime)
	{
		int count = XcEvents.Count;
		if (count == 0)
		{
			HasFinished = true;
			return;
		}
		_ = _currentTime;
		_currentTime += deltaTime;
		_ = _currentFrame;
		_currentFrame = Mathf.FloorToInt(_currentTime * (float)XCSetting.FrameRate);
		_ = XCEvent.IsDebugMode;
		for (int i = _currentEvent; i < count; i++)
		{
			XCEvent xCEvent = XcEvents.get_Item(i);
			if (xCEvent == null)
			{
				continue;
			}
			if (_currentFrame < xCEvent.Start)
			{
				if (xCEvent.HasTriggered)
				{
					xCEvent.OnReset();
				}
			}
			else if (_currentFrame >= xCEvent.Start && _currentFrame <= xCEvent.End)
			{
				if (!xCEvent.HasFinished)
				{
					if (!xCEvent.HasTriggered)
					{
						xCEvent.OnTrigger(_currentTime - xCEvent.StartTime, Context);
					}
					HasTrigger = true;
					xCEvent.UpdateEvent(_currentFrame, _currentTime - xCEvent.StartTime);
				}
			}
			else
			{
				if (!xCEvent.HasFinished && xCEvent.HasTriggered)
				{
					xCEvent.OnFinish();
				}
				if (i == count - 1)
				{
					HasFinished = true;
				}
				_currentEvent = Mathf.Clamp(i + 1, 0, count - 1);
			}
		}
	}

	public void FinishAllEvents()
	{
		int count = XcEvents.Count;
		for (int i = 0; i < count; i++)
		{
			XCEvent xCEvent = XcEvents.get_Item(i);
			if (xCEvent != null && !xCEvent.HasFinished && xCEvent.HasTriggered)
			{
				xCEvent.OnFinish();
			}
		}
	}

	public void Reset()
	{
		HasFinished = false;
		_currentTime = -0.1f;
		_currentFrame = 0;
		_currentEvent = 0;
		_ = XCEvent.IsDebugMode;
		owner = null;
		Context = null;
		XcEvents?.Clear();
	}
}

using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GameEventPipeLarge : GameEventPipe
{
	protected Dictionary<EventCategory, List<IGameEventPipeListener>> m_listeners = new Dictionary<EventCategory, List<IGameEventPipeListener>>(EqualityComparer.m_eventCategoryComparer);

	public override void _0024IHd(IGameEventPipeListener _1)
	{
		if (_1 == null)
		{
			return;
		}
		int categoryMask = (int)_1.GetCategoryMask();
		foreach (EventCategory item in EventPipeHelper._0024Ehb()._0024Fhb(categoryMask))
		{
			List<IGameEventPipeListener> list = _0024bhb(item);
			if (!list.Contains(_1))
			{
				list.Add(_1);
			}
		}
	}

	public override void _0024jHd(IGameEventPipeListener _1)
	{
		if (_1 == null)
		{
			return;
		}
		int categoryMask = (int)_1.GetCategoryMask();
		foreach (EventCategory item in EventPipeHelper._0024Ehb()._0024Fhb(categoryMask))
		{
			_0024bhb(item).Remove(_1);
		}
	}

	public override void _0024JHd(GameEvent _1)
	{
		int eventCategory = (int)_1.m_eventCategory;
		foreach (EventCategory item in EventPipeHelper._0024Ehb()._0024Fhb(eventCategory))
		{
			List<IGameEventPipeListener> collection = _0024bhb(item);
			List<IGameEventPipeListener> list = new List<IGameEventPipeListener>(200);
			list.AddRange(collection);
			foreach (IGameEventPipeListener item2 in list)
			{
				item2.OnEvent(_1);
			}
		}
	}

	protected List<IGameEventPipeListener> _0024bhb(EventCategory _1)
	{
		if (!m_listeners.TryGetValue(_1, out var value))
		{
			value = new List<IGameEventPipeListener>();
			m_listeners.Add(_1, value);
		}
		return value;
	}
}

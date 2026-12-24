public class EventManager : SingletonBase<EventManager>
{
	private Dictionary<string, Action<string, object>> mEvents = new Dictionary<string, Action<string, object>>();

	private Dictionary<string, int> mEventCount = new Dictionary<string, int>();

	public void AddListener(string eventName, Action<string, object> action)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
			{
				Dictionary<string, Action<string, object>> dictionary = mEvents;
				string key = eventName;
				dictionary[key] = (Action<string, object>)Delegate.Combine(dictionary[key], action);
				mEventCount[eventName] += 1;
				return;
			}
			default:
				num = (mEvents.ContainsKey(eventName) ? 1 : 2);
				break;
			case 2:
				mEvents[eventName] = action;
				mEventCount[eventName] = 1;
				return;
			}
		}
	}

	public void RemoveListener(string eventName, Action<string, object> action)
	{
				goto __obf_state_0_default;
		__obf_state_0_0:
			{
				Dictionary<string, Action<string, object>> dictionary = mEvents;
				string key = eventName;
				dictionary[key] = (Action<string, object>)Delegate.Remove(dictionary[key], action);
				Dictionary<string, int> dictionary2 = mEventCount;
				key = eventName;
				dictionary2[key] = ExprUtility.Subtract((dictionary2[key]), (1));
				if (mEvents[eventName] == null)
				{
					goto __obf_state_0_2;
				}
				return;
			}
		__obf_state_0_default:
			if (mEvents.ContainsKey(eventName))
			{
				goto __obf_state_0_0;
			}
			return;
		__obf_state_0_2:
			mEvents.Remove(eventName);
			return;


	}

	public void HandleListener(bool isAdd, string eventName, Action<string, object> action)
	{
		switch ((!isAdd) ? 0 : 1)
		{
		default:
			((EventManager)(this)).AddListener((string)(eventName), (Action<string, object>)(action));
			break;
		case 0:
			((EventManager)(this)).RemoveListener((string)(eventName), (Action<string, object>)(action));
			break;
		}
	}

	public void DispatchEvent(string eventName, object obj)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				mEvents[eventName](eventName, obj);
				return;
			}
			if (mEvents.ContainsKey(eventName))
			{
				num = 0;
				continue;
			}
			return;
		}
	}

	public void Print()
	{
		switch (0)
		{
		default:
		{
			Dictionary<string, int>.KeyCollection.Enumerator enumerator = mEventCount.Keys.GetEnumerator();
			try
			{
				string current = default;
				int num2 = default;
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							num2 = mEventCount[current];
							if (num2 > 0)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
						{
							object[] array = new object[2];
							array[ExprUtility.Multiply((-1691519837), (0))] = current;
							array[1] = num2;
							UnityEngine.Debug.LogWarningFormat((string)("name={0} count={1}"), (array));
							break;
						}
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							return;
						}
						break;
					}
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}
		}
	}

	public void OnDestroy()
	{
		mEvents.Clear();
		mEventCount.Clear();
	}
}

using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Playables;

namespace Tantawowa.TimelineEvents;

[Serializable]
public class TimelineEventBehaviour : PlayableBehaviour
{
	public string HandlerKey;

	public bool IsMethodWithParam;

	public bool InvokeEventsInEditMode;

	private bool m_hasPaused;

	public GameObject TargetObject;

	public string ArgValue;

	private EventInvocationInfo invocationInfo;

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		if (_1.frameId == 0L || _1.deltaTime > 0f || m_hasPaused)
		{
			m_hasPaused = false;
			UpdateDelegates();
			if (invocationInfo != null)
			{
				invocationInfo.Invoke(IsMethodWithParam, ArgValue);
			}
		}
	}

	public override void OnBehaviourPause(Playable _1, FrameData _1)
	{
		m_hasPaused = true;
	}

	private void UpdateDelegates()
	{
		bool flag = Application.isPlaying || InvokeEventsInEditMode;
		invocationInfo = GetInvocationInfo(flag, HandlerKey, invocationInfo, IsMethodWithParam);
	}

	private EventInvocationInfo GetInvocationInfo(bool _1, string _1, EventInvocationInfo _1, bool _1)
	{
		if (_1 != null && _1.Key == _1 && !string.IsNullOrEmpty(_1) && !(_1.ToLower() == "none"))
		{
			return _1;
		}
		Behaviour _2 = null;
		string methodName = null;
		GetBehaviourAndMethod(_1, _1, ref _2, ref methodName);
		if (_2 != null)
		{
			MethodInfo methodInfo = _2.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo methodInfo2) => methodInfo2.Name == methodName && methodInfo2.ReturnType == typeof(void) && methodInfo2.GetParameters().Length == (_1 ? 1 : 0));
			return new EventInvocationInfo(_1, _2, methodInfo);
		}
		return null;
	}

	private void GetBehaviourAndMethod(bool _1, string _1, ref Behaviour _1, ref string _1)
	{
		if (!_1 || string.IsNullOrEmpty(_1) || _1.ToLower() == "none" || string.IsNullOrEmpty(_1))
		{
			return;
		}
		int num = _1.LastIndexOf('.');
		string text = _1.Substring(0, num);
		_1 = _1.Substring(num + 1, _1.Length - (num + 1));
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(_1))
		{
			throw new Exception("Unable to parse callback method: " + _1);
		}
		_1 = null;
		if (TargetObject == null)
		{
			throw new Exception("No target set for key " + _1);
		}
		Behaviour[] components = TargetObject.GetComponents<Behaviour>();
		foreach (Behaviour behaviour in components)
		{
			if (text == behaviour.GetType().ToString())
			{
				_1 = behaviour;
				break;
			}
		}
		if (!(_1 == null))
		{
			return;
		}
		throw new Exception("Unable to find target behaviour: key " + _1 + " typename " + text);
	}
}

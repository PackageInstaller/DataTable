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

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		if (p2.frameId == 0L || p2.deltaTime > 0f || m_hasPaused)
		{
			m_hasPaused = false;
			UpdateDelegates();
			if (invocationInfo != null)
			{
				invocationInfo.Invoke(IsMethodWithParam, ArgValue);
			}
		}
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		m_hasPaused = true;
	}

	private void UpdateDelegates()
	{
		bool p = Application.isPlaying || InvokeEventsInEditMode;
		invocationInfo = GetInvocationInfo(p, HandlerKey, invocationInfo, IsMethodWithParam);
	}

	private EventInvocationInfo GetInvocationInfo(bool p1, string p2, EventInvocationInfo p3, bool p4)
	{
		if (p3 != null && p3.Key == p2 && !string.IsNullOrEmpty(p2) && !(p2.ToLower() == "none"))
		{
			return p3;
		}
		Behaviour p5 = null;
		string methodName = null;
		GetBehaviourAndMethod(p1, p2, ref p5, ref methodName);
		if (p5 != null)
		{
			MethodInfo p6 = p5.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo methodInfo) => methodInfo.Name == methodName && methodInfo.ReturnType == typeof(void) && methodInfo.GetParameters().Length == (p4 ? 1 : 0));
			return new EventInvocationInfo(p2, p5, p6);
		}
		return null;
	}

	private void GetBehaviourAndMethod(bool p1, string p2, ref Behaviour p3, ref string p4)
	{
		if (!p1 || string.IsNullOrEmpty(p2) || p2.ToLower() == "none" || string.IsNullOrEmpty(p2))
		{
			return;
		}
		int num = p2.LastIndexOf('.');
		string text = p2.Substring(0, num);
		p4 = p2.Substring(num + 1, p2.Length - (num + 1));
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(p4))
		{
			throw new Exception("Unable to parse callback method: " + p2);
		}
		p3 = null;
		if (TargetObject == null)
		{
			throw new Exception("No target set for key " + p2);
		}
		Behaviour[] components = TargetObject.GetComponents<Behaviour>();
		foreach (Behaviour behaviour in components)
		{
			if (text == behaviour.GetType().ToString())
			{
				p3 = behaviour;
				break;
			}
		}
		if (!(p3 == null))
		{
			return;
		}
		throw new Exception("Unable to find target behaviour: key " + p2 + " typename " + text);
	}
}

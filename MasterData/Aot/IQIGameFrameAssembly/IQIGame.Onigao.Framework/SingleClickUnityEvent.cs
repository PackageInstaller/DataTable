using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

[Serializable]
public class SingleClickUnityEvent : Button.ButtonClickedEvent
{
	private UnityAction baseListener;

	private UnityAction currentListener;

	public SingleClickUnityEvent(UnityAction baseCall)
	{
		baseListener = baseCall;
		base.AddListener(baseCall);
	}

	public new void AddListener(UnityAction call)
	{
		if (currentListener != null)
		{
			LogGame.LogError("ExButton: 不能添加多个侦听器。已有:" + currentListener.Method.DeclaringType?.Name + "." + currentListener.Method.Name + ", 新增:" + call.Method.DeclaringType?.Name + "." + call.Method.Name);
		}
		else
		{
			base.AddListener(call);
			currentListener = call;
		}
	}

	public new void RemoveListener(UnityAction call)
	{
		base.RemoveListener(call);
		if (currentListener == call)
		{
			currentListener = null;
		}
	}

	public new void RemoveAllListeners()
	{
		base.RemoveAllListeners();
		base.AddListener(baseListener);
		currentListener = null;
	}
}

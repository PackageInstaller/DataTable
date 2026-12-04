using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

[Serializable]
public class SingleValueChangeUnityEvent : Toggle.ToggleEvent
{
	private UnityAction<bool> baseListener;

	private UnityAction<bool> currentListener;

	public SingleValueChangeUnityEvent(UnityAction<bool> call)
	{
		baseListener = call;
		base.AddListener(call);
	}

	public new void AddListener(UnityAction<bool> call)
	{
		if (call != null)
		{
			if (currentListener != null)
			{
				LogGame.LogError("ExToggle: 不能添加多个侦听器。");
				return;
			}
			base.AddListener(call);
			currentListener = call;
		}
	}

	public new void RemoveListener(UnityAction<bool> call)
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

using System;
using UnityEngine;

internal class OnWindowFocusChangeListener : AndroidJavaProxy
{
	public Action<bool> onFocusChanged;

	public OnWindowFocusChangeListener()
		: base("android.view.ViewTreeObserver$OnWindowFocusChangeListener")
	{
	}

	private void onWindowFocusChanged(bool hasFocus)
	{
		onFocusChanged?.Invoke(hasFocus);
	}
}

using System;

namespace UnityEngine.Timeline;

[UnityEngine.AssetFileNameExtension("signal", new string[] { })]
public class SignalAsset : ScriptableObject
{
	internal static event Action<SignalAsset> OnEnableCallback;

	private void OnEnable()
	{
		if (OnEnableCallback != null)
		{
			OnEnableCallback(this);
		}
	}
}

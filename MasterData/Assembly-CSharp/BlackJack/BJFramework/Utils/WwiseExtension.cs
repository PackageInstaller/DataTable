using System;
using BlackJack.BJFramework.Runtime;
using UnityEngine;

namespace BlackJack.BJFramework.Utils;

public class WwiseExtension : MonoBehaviour
{
	public void AudioRouteChangeWwiseEvent(string p1)
	{
		((IWwiseAudioManager)GameManager.Instance.AudioManager).PlaySound(p1, (GameObject)null, 0, 0u, (Action)null);
	}

	public void AudioRouteChange(string p1)
	{
	}

	private void Awake()
	{
		RegisterAudioRouteChangeObserverUnity(gameObject.name);
	}

	private void OnEnable()
	{
		AudioRouteDetectUnity();
	}

	private void OnDestroy()
	{
		UnregisterAudioRouteChangeObserverUnity();
	}

	private static void RegisterAudioRouteChangeObserverUnity(string p1)
	{
	}

	private static void UnregisterAudioRouteChangeObserverUnity()
	{
	}

	private static void AudioRouteDetectUnity()
	{
	}
}

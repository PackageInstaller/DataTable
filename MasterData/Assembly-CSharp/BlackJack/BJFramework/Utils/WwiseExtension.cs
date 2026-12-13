using System;
using BlackJack.BJFramework.Runtime;
using UnityEngine;

namespace BlackJack.BJFramework.Utils;

public class WwiseExtension : MonoBehaviour
{
	public void AudioRouteChangeWwiseEvent(string _1)
	{
		((IWwiseAudioManager)GameManager.Instance.AudioManager).PlaySound(_1, (GameObject)null, 0, 0u, (Action)null);
	}

	public void AudioRouteChange(string _1)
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

	private static void RegisterAudioRouteChangeObserverUnity(string _1)
	{
	}

	private static void UnregisterAudioRouteChangeObserverUnity()
	{
	}

	private static void AudioRouteDetectUnity()
	{
	}
}

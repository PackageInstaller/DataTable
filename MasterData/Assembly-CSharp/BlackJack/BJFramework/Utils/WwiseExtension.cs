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
		AkSoundEngineController.Instance.ActivateAudio(activate: false);
		AkSoundEngineController.Instance.ActivateAudio(activate: true);
		Debug.Log("WwiseExtension: AudioRouteChange Refresh.");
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
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.lang.String", _1);
			using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.JMProduction.AudioRouteChangeDetect.AudioRouteChangeDetect");
			androidJavaClass2.CallStatic("AudioRouteChangeBroadcastReceiver", androidJavaObject, androidJavaObject2);
		}
		Debug.Log("WwiseExtension: Register AudioRouteChange Broadcast Receiver from Unity.");
	}

	private static void UnregisterAudioRouteChangeObserverUnity()
	{
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.JMProduction.AudioRouteChangeDetect.AudioRouteChangeDetect");
			androidJavaClass2.CallStatic("AudioRouteChangeUnregisterBroadcastReceiver", androidJavaObject);
		}
		Debug.Log("WwiseExtension: Unregister AudioRouteChange Broadcast Receiver from Unity.");
	}

	private static void AudioRouteDetectUnity()
	{
		new AndroidJavaClass("com.JMProduction.AudioRouteChangeDetect.AudioRouteChangeDetect").CallStatic("AudioRouteDetect");
		Debug.Log("WwiseExtension: Audio Route Detect from Unity.");
	}
}

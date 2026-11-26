using System;
using AK.Wwise;
using UnityEngine;

public class LAudioPlay : MonoBehaviour
{
	[Header("Start")]
	[SerializeField]
	private string startAudioName;

	[Header("OnEnable")]
	[SerializeField]
	private string enableAudioName;

	[Header("OnDisable")]
	[SerializeField]
	private string disableAudioName;

	[Header("OnDestroy")]
	[SerializeField]
	private string destroyAudioName;

	public string eventName;

	private Func<int, bool> condition;

	private void Start()
	{
		if (startAudioName != string.Empty)
		{
			AudioManager.Play(startAudioName);
		}
	}

	private void OnEnable()
	{
		if (enableAudioName != string.Empty)
		{
			AudioManager.Play(enableAudioName);
		}
	}

	private void OnDisable()
	{
		if (disableAudioName != string.Empty)
		{
			AudioManager.Play(disableAudioName);
		}
	}

	private void OnDestroy()
	{
		if (destroyAudioName != string.Empty)
		{
			AudioManager.Play(destroyAudioName);
		}
	}

	public void SetCondition(Func<int, bool> condition)
	{
		this.condition = condition;
	}

	public void PlayAudio()
	{
		if (eventName != string.Empty)
		{
			AudioManager.Play(eventName);
		}
	}

	public void PlayAudioCondition(int conditionValue)
	{
		if (condition != null && condition(conditionValue))
		{
			PlayAudio();
		}
	}
}

using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExToggle))]
public class ToggleAudio : MonoBehaviour
{
	[Header("音效Id")]
	[SerializeField]
	private ButtonAudioType AudioType = ButtonAudioType.Common;

	private void Awake()
	{
		ExToggle component = GetComponent<ExToggle>();
		component.systemCallClick = (Action<ExToggle>)Delegate.Combine(component.systemCallClick, new Action<ExToggle>(PlayAudio));
	}

	private void PlayAudio(ExToggle toggle)
	{
		ManagerCenter.Audio.PlayAudioById(APICommon.GetButtonAudioId(AudioType));
	}
}

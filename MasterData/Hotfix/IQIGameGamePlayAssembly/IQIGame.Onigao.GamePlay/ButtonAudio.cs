using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExButton))]
public class ButtonAudio : MonoBehaviour
{
	[Header("音效Id")]
	[SerializeField]
	private ButtonAudioType AudioType = ButtonAudioType.Common;

	private void Awake()
	{
		ExButton component = GetComponent<ExButton>();
		component.systemCallClick = (Action<ExButton>)Delegate.Combine(component.systemCallClick, new Action<ExButton>(PlayAudio));
	}

	private void PlayAudio(ExButton button)
	{
		if (ManagerCenter.Audio != null)
		{
			ManagerCenter.Audio.PlayAudioById(APICommon.GetButtonAudioId(AudioType));
		}
	}
}

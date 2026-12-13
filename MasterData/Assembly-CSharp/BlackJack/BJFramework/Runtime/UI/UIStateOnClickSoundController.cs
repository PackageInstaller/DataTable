using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

[RequireComponent(typeof(ButtonEx))]
public class UIStateOnClickSoundController : MonoBehaviour
{
	[Serializable]
	public class UIStateOnClickSound
	{
		public string m_uiStateName = string.Empty;

		public string m_soundEventName = string.Empty;

		public bool m_isEnableSound = true;
	}

	public GameObject m_uiStateControllerGameObject;

	public List<UIStateOnClickSound> m_uiStateOnClickSoundList = new List<UIStateOnClickSound>();

	private CommonUIStateController m_commonUIStateController;

	private static IWwiseAudioManager WwiseAudioManager
	{
		get
		{
			if (GameManager.Instance == null || AudioManager4Wwise.Instance == null)
			{
				return null;
			}
			return AudioManager4Wwise.Instance;
		}
	}

	private void Start()
	{
		ButtonEx component = GetComponent<ButtonEx>();
		if ((bool)component)
		{
			component.ProhibitAudio = true;
			component.onClick.AddListener(PlayOnClickSound);
		}
		if ((bool)m_uiStateControllerGameObject)
		{
			m_commonUIStateController = m_uiStateControllerGameObject.GetComponent<CommonUIStateController>();
		}
	}

	private void PlayOnClickSound()
	{
		if (m_uiStateOnClickSoundList.Count == 0 || !m_uiStateControllerGameObject)
		{
			return;
		}
		string text = string.Empty;
		if (!m_commonUIStateController)
		{
			m_commonUIStateController = m_uiStateControllerGameObject.GetComponent<CommonUIStateController>();
		}
		if ((bool)m_commonUIStateController && m_commonUIStateController.GetCurrentUIState() != null)
		{
			text = m_commonUIStateController.GetCurrentUIState().StateName;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (UIStateOnClickSound uiStateOnClickSound in m_uiStateOnClickSoundList)
		{
			if (uiStateOnClickSound.m_uiStateName != text)
			{
				continue;
			}
			if (uiStateOnClickSound.m_isEnableSound)
			{
				string text2 = (string.IsNullOrEmpty(uiStateOnClickSound.m_soundEventName) ? AudioUtil.GetDefaultButtonClickSoundName() : uiStateOnClickSound.m_soundEventName);
				if (WwiseAudioManager != null)
				{
					WwiseAudioManager.PlayUISound(text2, gameObject);
				}
			}
			break;
		}
	}
}

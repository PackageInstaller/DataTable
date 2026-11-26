using System;
using DataSizeUnits;
using Lens.Framework.UI;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.Update;

public class UpdateSelectAlert : MonoBehaviour
{
	private UIBinding m_binding;

	private Text m_messageText;

	private Button m_confirmButton;

	private Text m_confirmText;

	private LToggleGroup m_toggleGroup;

	private LToggle m_toggleFull;

	private LToggle m_toggleBasic;

	private Text m_toggleFullTitleText;

	private Text m_toggleFullSubtitleText;

	private Text m_toggleBasicTitleText;

	private Text m_toggleBasicSubtitleText;

	private bool m_full = true;

	private DataSize m_basicDataSize;

	private DataSize m_extraDataSize;

	private DataSize m_fullDataSize;

	private Action<bool> m_confirmHandler;

	private void Awake()
	{
		if (TryGetComponent<UIBinding>(out m_binding))
		{
			m_messageText = m_binding.GetBindComponent<Text>("messageText");
			m_confirmButton = m_binding.GetBindComponent<Button>("confirmButton");
			if ((bool)m_confirmButton)
			{
				m_confirmButton.onClick.AddListener(OnClickConfirm);
			}
			m_confirmText = m_binding.GetBindComponent<Text>("confirmText");
			m_toggleGroup = m_binding.GetBindComponent<LToggleGroup>("toggleGroup");
			m_toggleFull = m_binding.GetBindComponent<LToggle>("toggleFull");
			if ((bool)m_toggleFull)
			{
				m_toggleFull.on.AddListener(() =>
				{
					OnToggleOn(isFull: true);
				});
			}
			m_toggleBasic = m_binding.GetBindComponent<LToggle>("toggleBasic");
			if ((bool)m_toggleBasic)
			{
				m_toggleBasic.on.AddListener(() =>
				{
					OnToggleOn(isFull: false);
				});
			}
			m_toggleFullTitleText = m_binding.GetBindComponent<Text>("toggleFullTitleText");
			m_toggleFullSubtitleText = m_binding.GetBindComponent<Text>("toggleFullSubtitleText");
			m_toggleBasicTitleText = m_binding.GetBindComponent<Text>("toggleBasicTitleText");
			m_toggleBasicSubtitleText = m_binding.GetBindComponent<Text>("toggleBasicSubtitleText");
		}
		else
		{
			Debug.LogError("Failed to get UIBinding component. " + gameObject.name);
		}
	}

	public void Open(long basicDataSize, long extraDataSize, Action<bool> confirmHandler)
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		m_basicDataSize = new DataSize(basicDataSize).Normalize();
		m_extraDataSize = new DataSize(extraDataSize).Normalize();
		m_fullDataSize = new DataSize(basicDataSize + extraDataSize).Normalize();
		m_confirmHandler = confirmHandler;
		InitView();
	}

	public void Close()
	{
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
	}

	private void InitView()
	{
		m_messageText.text = BuiltInLangStringUtility.Get("update_alert_message");
		m_confirmText.text = BuiltInLangStringUtility.Get("confirm");
		m_toggleFullTitleText.text = string.Format(BuiltInLangStringUtility.Get("update_alert_toggle_full_title"), m_fullDataSize.CustomToString());
		m_toggleFullSubtitleText.text = BuiltInLangStringUtility.Get("update_alert_toggle_full_subtitle");
		m_toggleBasicTitleText.text = string.Format(BuiltInLangStringUtility.Get("update_alert_toggle_basic_title"), m_basicDataSize.CustomToString());
		m_toggleBasicSubtitleText.text = BuiltInLangStringUtility.Get("update_alert_toggle_basic_subtitle");
	}

	private void OnToggleOn(bool isFull)
	{
		m_full = isFull;
	}

	private void OnClickConfirm()
	{
		Close();
		m_confirmHandler?.Invoke(m_full);
		m_confirmHandler = null;
	}
}

using System;
using Azur.Gameplay.GM.AzurDJ;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.GM;

public class AzurDJItemUI : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI m_NameLabel;

	[SerializeField]
	private TextMeshProUGUI m_PercentageLabel;

	[SerializeField]
	private Slider m_Slider;

	[SerializeField]
	private TMP_InputField m_InputField;

	[SerializeField]
	private Button m_ApplyButton;

	private static readonly Color s_NameColorNormal = new Color(0.1176f, 0.1176f, 0.1176f);

	private static readonly Color s_NameColorDirty = Color.red;

	private EAzurDJItemType m_ItemType;

	private string m_DisplayName;

	private bool m_Inited;

	private ColorBlock m_ApplyButtonColors;

	public Action OnApplied;

	public Action<float> OnEditingValueChanged;

	public Action CustomApplyOverride;

	public EAzurDJItemType ItemType => m_ItemType;

	public string NameSuffix { get; set; }

	public float EditingValue => m_Slider.value;

	public void Init(EAzurDJItemType itemType, string displayName)
	{
		m_ItemType = itemType;
		m_DisplayName = displayName;
		m_Inited = true;
		UpdateNameLabel();
		m_Slider.minValue = 0f;
		m_Slider.maxValue = 100f;
		m_Slider.wholeNumbers = true;
		float uIValue = Mathf.Round(AzurDJPercentageAccessor.GetPercentage(itemType) * 100f);
		SetUIValue(uIValue);
		m_Slider.onValueChanged.AddListener(OnSliderChanged);
		m_InputField.onEndEdit.AddListener(OnInputFieldEndEdit);
		m_ApplyButton.onClick.AddListener(OnApplyClicked);
		m_ApplyButtonColors = m_ApplyButton.colors;
		UpdateDirtyState();
	}

	public void Refresh()
	{
		if (m_Inited)
		{
			float uIValue = Mathf.Round(AzurDJPercentageAccessor.GetPercentage(m_ItemType) * 100f);
			SetUIValue(uIValue);
			UpdateNameLabel();
			UpdateDirtyState();
		}
	}

	public void SetUIValue(float val0To100)
	{
		val0To100 = Mathf.Clamp(val0To100, 0f, 100f);
		m_Slider.SetValueWithoutNotify(val0To100);
		m_InputField.SetTextWithoutNotify(val0To100.ToString("F0"));
		UpdatePercentageLabel(val0To100);
	}

	public void Apply()
	{
		float pct = m_Slider.value / 100f;
		AzurDJPercentageAccessor.SetPercentage(m_ItemType, pct);
		UpdateNameLabel();
		UpdateDirtyState();
		OnApplied?.Invoke();
	}

	private void OnSliderChanged(float val)
	{
		m_InputField.SetTextWithoutNotify(val.ToString("F0"));
		UpdatePercentageLabel(val);
		UpdateDirtyState();
		OnEditingValueChanged?.Invoke(val);
	}

	private void OnInputFieldEndEdit(string text)
	{
		if (float.TryParse(text, out var result))
		{
			result = Mathf.Clamp(result, 0f, 100f);
			m_Slider.SetValueWithoutNotify(result);
			m_InputField.SetTextWithoutNotify(result.ToString("F0"));
			UpdatePercentageLabel(result);
			OnEditingValueChanged?.Invoke(result);
		}
		else
		{
			m_InputField.SetTextWithoutNotify(m_Slider.value.ToString("F0"));
		}
		UpdateDirtyState();
	}

	private void OnApplyClicked()
	{
		if (CustomApplyOverride != null)
		{
			CustomApplyOverride();
		}
		else
		{
			Apply();
		}
	}

	private void UpdatePercentageLabel(float val0To100)
	{
		if (m_PercentageLabel != null)
		{
			m_PercentageLabel.text = $"{val0To100:F0}%";
		}
	}

	public void UpdateDirtyState()
	{
		float a = Mathf.Round(m_Slider.value);
		float b = Mathf.Round(AzurDJPercentageAccessor.GetPercentage(m_ItemType) * 100f);
		bool flag = !Mathf.Approximately(a, b);
		if (m_NameLabel != null)
		{
			m_NameLabel.color = (flag ? s_NameColorDirty : s_NameColorNormal);
		}
		if (m_ApplyButton != null)
		{
			m_ApplyButton.interactable = flag;
		}
	}

	public void UpdateNameLabel()
	{
		if (!(m_NameLabel == null))
		{
			float num = AzurDJPercentageAccessor.GetPercentage(m_ItemType) * 100f;
			m_NameLabel.text = (string.IsNullOrEmpty(NameSuffix) ? $"{m_DisplayName}({num:F0}%)" : $"{m_DisplayName}({num:F0}%){NameSuffix}");
		}
	}

	private void OnDestroy()
	{
		if (m_Slider != null)
		{
			m_Slider.onValueChanged.RemoveListener(OnSliderChanged);
		}
		if (m_InputField != null)
		{
			m_InputField.onEndEdit.RemoveListener(OnInputFieldEndEdit);
		}
		if (m_ApplyButton != null)
		{
			m_ApplyButton.onClick.RemoveListener(OnApplyClicked);
		}
	}
}

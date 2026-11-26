using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.GM.AzurDJ;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.GM;

public class AzurDJPanelUI : MonoBehaviour
{
	private class AzurDJPreset
	{
		public string Name;

		public Dictionary<EAzurDJItemType, float> Values;
	}

	[Header("预设")]
	[SerializeField]
	private TMP_Dropdown m_TMPDropdown;

	[SerializeField]
	private Button m_ApplyPresetButton;

	[Header("滚动框")]
	[SerializeField]
	private ScrollRect m_SearchScrollRect;

	[SerializeField]
	private RectTransform m_SearchRoot;

	[SerializeField]
	private RectTransform m_SearchContent;

	[Header("滚动项")]
	[SerializeField]
	private AzurDJItemUI m_DJItem;

	[SerializeField]
	private RectTransform m_DJTitleItem;

	[Header("操作")]
	[SerializeField]
	private Button m_ApplyAllButton;

	private readonly List<AzurDJItemUI> m_ItemInstances = new List<AzurDJItemUI>();

	private AzurDJItemUI m_MasterControlItem;

	private List<AzurDJPreset> m_Presets;

	private void OnEnable()
	{
		BuildUI();
		InitPresets();
	}

	private void BuildUI()
	{
		m_DJItem.gameObject.SetActive(value: false);
		m_DJTitleItem.gameObject.SetActive(value: false);
		ClearInstances();
		Array values = Enum.GetValues(typeof(EAzurDJGroupType));
		Array values2 = Enum.GetValues(typeof(EAzurDJItemType));
		foreach (EAzurDJGroupType item in values)
		{
			List<(EAzurDJItemType, string)> list = new List<(EAzurDJItemType, string)>();
			foreach (EAzurDJItemType item2 in values2)
			{
				AzurDJItemAttribute itemAttribute = GetItemAttribute(item2);
				if (itemAttribute != null && itemAttribute.GroupType == item)
				{
					list.Add((item2, itemAttribute.Name));
				}
			}
			if (list.Count == 0)
			{
				continue;
			}
			CreateTitleItem(AzurDJPercentageAccessor.GetGroupDisplayName(item));
			foreach (var (itemType, displayName) in list)
			{
				CreateDJItem(itemType, displayName);
			}
		}
		if (m_ApplyAllButton != null)
		{
			m_ApplyAllButton.onClick.AddListener(OnApplyAllClicked);
		}
		UpdateMasterControlLabel();
	}

	private void CreateTitleItem(string title)
	{
		RectTransform rectTransform = UnityEngine.Object.Instantiate(m_DJTitleItem, m_SearchContent);
		rectTransform.gameObject.SetActive(value: true);
		TextMeshProUGUI componentInChildren = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
		if (componentInChildren != null)
		{
			componentInChildren.text = title;
		}
	}

	private void CreateDJItem(EAzurDJItemType itemType, string displayName)
	{
		AzurDJItemUI azurDJItemUI = UnityEngine.Object.Instantiate(m_DJItem, m_SearchContent);
		azurDJItemUI.gameObject.SetActive(value: true);
		azurDJItemUI.Init(itemType, displayName);
		m_ItemInstances.Add(azurDJItemUI);
		if (itemType == EAzurDJItemType.MasterControl)
		{
			m_MasterControlItem = azurDJItemUI;
			azurDJItemUI.CustomApplyOverride = OnApplyAllClicked;
			azurDJItemUI.OnEditingValueChanged = OnMasterSliderChanged;
		}
		else
		{
			azurDJItemUI.OnApplied = UpdateMasterControlLabel;
		}
	}

	private void OnMasterSliderChanged(float val0To100)
	{
		foreach (AzurDJItemUI itemInstance in m_ItemInstances)
		{
			if (itemInstance.ItemType != EAzurDJItemType.MasterControl)
			{
				itemInstance.SetUIValue(val0To100);
				itemInstance.UpdateDirtyState();
			}
		}
	}

	private void RefreshAllItems()
	{
		foreach (AzurDJItemUI itemInstance in m_ItemInstances)
		{
			itemInstance.Refresh();
		}
	}

	private void UpdateMasterControlLabel()
	{
		if (!(m_MasterControlItem == null))
		{
			bool flag = AzurDJPercentageAccessor.IsAllConsistentWithMaster();
			m_MasterControlItem.NameSuffix = (flag ? null : "(自定义)");
			m_MasterControlItem.UpdateNameLabel();
		}
	}

	private void ClearInstances()
	{
		for (int num = m_SearchContent.childCount - 1; num >= 0; num--)
		{
			Transform child = m_SearchContent.GetChild(num);
			if (!(child == m_DJItem.transform) && !(child == m_DJTitleItem))
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
		m_ItemInstances.Clear();
	}

	private static AzurDJItemAttribute GetItemAttribute(EAzurDJItemType itemType)
	{
		FieldInfo field = typeof(EAzurDJItemType).GetField(itemType.ToString());
		if (field == null)
		{
			return null;
		}
		object[] customAttributes = field.GetCustomAttributes(typeof(AzurDJItemAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			return (AzurDJItemAttribute)customAttributes[0];
		}
		return null;
	}

	private void OnApplyAllClicked()
	{
		if (m_MasterControlItem != null)
		{
			AzurDJPercentageAccessor.SetMasterControlValue(m_MasterControlItem.EditingValue / 100f);
			m_MasterControlItem.UpdateNameLabel();
			m_MasterControlItem.UpdateDirtyState();
		}
		foreach (AzurDJItemUI itemInstance in m_ItemInstances)
		{
			if (itemInstance.ItemType != EAzurDJItemType.MasterControl)
			{
				itemInstance.Apply();
			}
		}
		UpdateMasterControlLabel();
	}

	private void InitPresets()
	{
		m_Presets = CreateBuiltinPresets();
		m_TMPDropdown.ClearOptions();
		List<string> list = new List<string>();
		foreach (AzurDJPreset preset in m_Presets)
		{
			list.Add(preset.Name);
		}
		m_TMPDropdown.AddOptions(list);
		if (m_ApplyPresetButton != null)
		{
			m_ApplyPresetButton.onClick.AddListener(OnApplyPresetClicked);
		}
	}

	private void OnApplyPresetClicked()
	{
		int value = m_TMPDropdown.value;
		if (value < 0 || value >= m_Presets.Count)
		{
			return;
		}
		foreach (KeyValuePair<EAzurDJItemType, float> value2 in m_Presets.get_Item(value).Values)
		{
			if (value2.Key != EAzurDJItemType.MasterControl)
			{
				AzurDJPercentageAccessor.SetPercentage(value2.Key, value2.Value);
			}
		}
		foreach (AzurDJItemUI itemInstance in m_ItemInstances)
		{
			itemInstance.Refresh();
		}
		UpdateMasterControlLabel();
	}

	private static List<AzurDJPreset> CreateBuiltinPresets()
	{
		EAzurDJItemType[] allItems = (EAzurDJItemType[])Enum.GetValues(typeof(EAzurDJItemType));
		return new List<AzurDJPreset>
		{
			CreateUniformPreset("全部 100%", allItems, 1f),
			CreateUniformPreset("低配 50%", allItems, 0.5f),
			CreateUniformPreset("极低 25%", allItems, 0.25f),
			CreateGroupOnlyPreset("仅场景流式", allItems, EAzurDJGroupType.SceneStreaming),
			CreateGroupOffPreset("无大地图对象", allItems, EAzurDJGroupType.WorldMap)
		};
	}

	private static AzurDJPreset CreateUniformPreset(string name, EAzurDJItemType[] allItems, float pct)
	{
		Dictionary<EAzurDJItemType, float> dictionary = new Dictionary<EAzurDJItemType, float>();
		foreach (EAzurDJItemType eAzurDJItemType in allItems)
		{
			if (eAzurDJItemType != EAzurDJItemType.MasterControl)
			{
				dictionary.set_Item(eAzurDJItemType, pct);
			}
		}
		return new AzurDJPreset
		{
			Name = name,
			Values = dictionary
		};
	}

	private static AzurDJPreset CreateGroupOnlyPreset(string name, EAzurDJItemType[] allItems, EAzurDJGroupType targetGroup)
	{
		Dictionary<EAzurDJItemType, float> dictionary = new Dictionary<EAzurDJItemType, float>();
		foreach (EAzurDJItemType eAzurDJItemType in allItems)
		{
			if (eAzurDJItemType != EAzurDJItemType.MasterControl)
			{
				AzurDJItemAttribute itemAttribute = GetItemAttribute(eAzurDJItemType);
				dictionary.set_Item(eAzurDJItemType, (itemAttribute != null && itemAttribute.GroupType == targetGroup) ? 1f : 0f);
			}
		}
		return new AzurDJPreset
		{
			Name = name,
			Values = dictionary
		};
	}

	private static AzurDJPreset CreateGroupOffPreset(string name, EAzurDJItemType[] allItems, EAzurDJGroupType targetGroup)
	{
		Dictionary<EAzurDJItemType, float> dictionary = new Dictionary<EAzurDJItemType, float>();
		foreach (EAzurDJItemType eAzurDJItemType in allItems)
		{
			if (eAzurDJItemType != EAzurDJItemType.MasterControl)
			{
				AzurDJItemAttribute itemAttribute = GetItemAttribute(eAzurDJItemType);
				dictionary.set_Item(eAzurDJItemType, (itemAttribute != null && itemAttribute.GroupType == targetGroup) ? 0f : 1f);
			}
		}
		return new AzurDJPreset
		{
			Name = name,
			Values = dictionary
		};
	}

	private void OnDisable()
	{
		if (m_ApplyAllButton != null)
		{
			m_ApplyAllButton.onClick.RemoveListener(OnApplyAllClicked);
		}
		if (m_ApplyPresetButton != null)
		{
			m_ApplyPresetButton.onClick.RemoveListener(OnApplyPresetClicked);
		}
	}
}

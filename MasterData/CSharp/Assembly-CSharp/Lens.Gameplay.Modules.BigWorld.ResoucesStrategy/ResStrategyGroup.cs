using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ResStrategyGroup : MonoBehaviour
{
	[Header("UI References")]
	public LTextMeshProUGUI ModuleNameText;

	public Transform PropertyContainer;

	public GameObject PropertyItemPrefab;

	private ResModule moduleType;

	private ResStrategyModule module;

	private Dictionary<int, ResStrategyPropertyItem> propertyItems = new Dictionary<int, ResStrategyPropertyItem>();

	public void Initialize(ResModule moduleType, ResStrategyModule module)
	{
		this.moduleType = moduleType;
		this.module = module;
		gameObject.SetActive(value: true);
		if (ModuleNameText != null)
		{
			ModuleNameText.text = $"Module: {moduleType}";
		}
		CreatePropertyUIs();
	}

	private void CreatePropertyUIs()
	{
		if (module == null || module.m_Propertires == null || PropertyContainer == null)
		{
			Debug.LogError("ResStrategyGroup: Cannot create property UIs - missing module or container");
			return;
		}
		if (PropertyItemPrefab == null)
		{
			Debug.LogError("ResStrategyGroup: PropertyItemPrefab is null!");
			return;
		}
		ClearPropertyUIs();
		foreach (KeyValuePair<int, IResStrategyProperty> propertire in module.m_Propertires)
		{
			int key = propertire.Key;
			IResStrategyProperty value = propertire.Value;
			CreatePropertyUI(key, value);
		}
	}

	private void CreatePropertyUI(int key, IResStrategyProperty property)
	{
		if (!(PropertyContainer == null) && !(PropertyItemPrefab == null))
		{
			GameObject gameObject = Object.Instantiate(PropertyItemPrefab, PropertyContainer);
			ResStrategyPropertyItem component = gameObject.GetComponent<ResStrategyPropertyItem>();
			if (component == null)
			{
				Debug.LogError($"ResStrategyGroup: PropertyItemPrefab must have ResStrategyPropertyItem component! Key: {key}");
				Object.DestroyImmediate(gameObject);
			}
			else
			{
				component.Initialize(key, property);
				propertyItems.set_Item(key, component);
			}
		}
	}

	public void Refresh()
	{
		foreach (KeyValuePair<int, ResStrategyPropertyItem> propertyItem in propertyItems)
		{
			if (propertyItem.Value != null)
			{
				propertyItem.Value.Refresh();
			}
		}
	}

	private void ClearPropertyUIs()
	{
		foreach (KeyValuePair<int, ResStrategyPropertyItem> propertyItem in propertyItems)
		{
			if (propertyItem.Value != null)
			{
				Object.DestroyImmediate(propertyItem.Value.gameObject);
			}
		}
		propertyItems.Clear();
	}

	private void OnDestroy()
	{
		ClearPropertyUIs();
	}
}

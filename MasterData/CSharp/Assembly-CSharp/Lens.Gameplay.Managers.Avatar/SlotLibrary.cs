using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class SlotLibrary : SlotLibraryBase
{
	[SerializeField]
	protected SlotDataAsset[] slotElementList = new SlotDataAsset[0];

	[NonSerialized]
	private Dictionary<int, SlotDataAsset> slotDictionary;

	private void Awake()
	{
		ValidateDictionary();
	}

	public override void UpdateDictionary()
	{
		ValidateDictionary();
		slotDictionary.Clear();
		for (int i = 0; i < slotElementList.Length; i++)
		{
			if ((bool)slotElementList[i])
			{
				int nameHash = slotElementList[i].nameHash;
				if (!slotDictionary.ContainsKey(nameHash))
				{
					slotDictionary.Add(nameHash, slotElementList[i]);
				}
			}
		}
	}

	public override void ValidateDictionary()
	{
		if (slotDictionary == null)
		{
			slotDictionary = new Dictionary<int, SlotDataAsset>();
			UpdateDictionary();
		}
	}

	public override void AddSlotAsset(SlotDataAsset slot)
	{
		ValidateDictionary();
		if (slotDictionary.ContainsKey(slot.nameHash))
		{
			for (int i = 0; i < slotElementList.Length; i++)
			{
				if (slotElementList[i].slotName == slot.slotName)
				{
					slotElementList[i] = slot;
					break;
				}
			}
		}
		else
		{
			SlotDataAsset[] array = new SlotDataAsset[slotElementList.Length + 1];
			for (int j = 0; j < slotElementList.Length; j++)
			{
				array[j] = slotElementList[j];
			}
			array[^1] = slot;
			slotElementList = array;
		}
		slotDictionary.set_Item(slot.nameHash, slot);
	}

	public override bool HasSlot(string name)
	{
		ValidateDictionary();
		return slotDictionary.ContainsKey(AvatarUtils.StringToHash(name));
	}

	public override bool HasSlot(int nameHash)
	{
		ValidateDictionary();
		return slotDictionary.ContainsKey(nameHash);
	}

	public override SlotData InstantiateSlot(string name)
	{
		SlotData slotData = Internal_InstantiateSlot(AvatarUtils.StringToHash(name));
		if (slotData == null)
		{
			throw new ResourceNotFoundException("SlotLibrary: Unable to find: " + name);
		}
		return slotData;
	}

	public override SlotData InstantiateSlot(int nameHash)
	{
		SlotData slotData = Internal_InstantiateSlot(nameHash);
		if (slotData == null)
		{
			throw new ResourceNotFoundException("SlotLibrary: Unable to find hash: " + nameHash);
		}
		return slotData;
	}

	public override SlotData InstantiateSlot(string name, List<OverlayData> overlayList)
	{
		SlotData slotData = Internal_InstantiateSlot(AvatarUtils.StringToHash(name));
		if (slotData == null)
		{
			throw new ResourceNotFoundException("SlotLibrary: Unable to find: " + name);
		}
		slotData.SetOverlayList(overlayList);
		return slotData;
	}

	public override SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList)
	{
		SlotData slotData = Internal_InstantiateSlot(nameHash);
		if (slotData == null)
		{
			throw new ResourceNotFoundException("SlotLibrary: Unable to find hash: " + nameHash);
		}
		slotData.SetOverlayList(overlayList);
		return slotData;
	}

	private SlotData Internal_InstantiateSlot(int nameHash)
	{
		ValidateDictionary();
		if (!slotDictionary.TryGetValue(nameHash, out var value))
		{
			return null;
		}
		return new SlotData(value);
	}

	public override SlotDataAsset[] GetAllSlotAssets()
	{
		return slotElementList;
	}
}

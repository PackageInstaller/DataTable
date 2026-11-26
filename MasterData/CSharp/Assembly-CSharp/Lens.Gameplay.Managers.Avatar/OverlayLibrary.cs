using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class OverlayLibrary : OverlayLibraryBase
{
	[SerializeField]
	protected OverlayDataAsset[] overlayElementList = new OverlayDataAsset[0];

	[NonSerialized]
	private Dictionary<int, OverlayDataAsset> overlayDictionary;

	public int scaleAdjust = 1;

	public bool readWrite;

	public bool compress;

	private void Awake()
	{
		ValidateDictionary();
	}

	public override void UpdateDictionary()
	{
		ValidateDictionary();
		overlayDictionary.Clear();
		for (int i = 0; i < overlayElementList.Length; i++)
		{
			if ((bool)overlayElementList[i])
			{
				int key = AvatarUtils.StringToHash(overlayElementList[i].overlayName);
				if (!overlayDictionary.ContainsKey(key))
				{
					overlayDictionary.Add(key, overlayElementList[i]);
				}
			}
		}
	}

	public override bool HasOverlay(string Name)
	{
		ValidateDictionary();
		int key = AvatarUtils.StringToHash(Name);
		return overlayDictionary.ContainsKey(key);
	}

	public override bool HasOverlay(int NameHash)
	{
		ValidateDictionary();
		return overlayDictionary.ContainsKey(NameHash);
	}

	public override void AddOverlayAsset(OverlayDataAsset overlay)
	{
		ValidateDictionary();
		int key = AvatarUtils.StringToHash(overlay.overlayName);
		if (overlayDictionary.ContainsKey(key))
		{
			for (int i = 0; i < overlayElementList.Length; i++)
			{
				if (overlayElementList[i].overlayName == overlay.overlayName)
				{
					overlayElementList[i] = overlay;
					break;
				}
			}
		}
		else
		{
			OverlayDataAsset[] array = new OverlayDataAsset[overlayElementList.Length + 1];
			for (int j = 0; j < overlayElementList.Length; j++)
			{
				array[j] = overlayElementList[j];
			}
			array[^1] = overlay;
			overlayElementList = array;
		}
		overlayDictionary.set_Item(key, overlay);
	}

	public override void ValidateDictionary()
	{
		if (overlayDictionary == null)
		{
			overlayDictionary = new Dictionary<int, OverlayDataAsset>();
			UpdateDictionary();
		}
	}

	public override OverlayData InstantiateOverlay(string name)
	{
		OverlayData overlayData = Internal_InstantiateOverlay(AvatarUtils.StringToHash(name));
		if (overlayData == null)
		{
			throw new ResourceNotFoundException("OverlayLibrary: Unable to find: " + name);
		}
		return overlayData;
	}

	public override OverlayData InstantiateOverlay(int nameHash)
	{
		OverlayData overlayData = Internal_InstantiateOverlay(nameHash);
		if (overlayData == null)
		{
			throw new ResourceNotFoundException("OverlayLibrary: Unable to find hash: " + nameHash);
		}
		return overlayData;
	}

	public override OverlayData InstantiateOverlay(string name, Color color)
	{
		OverlayData overlayData = Internal_InstantiateOverlay(AvatarUtils.StringToHash(name));
		if (overlayData == null)
		{
			throw new ResourceNotFoundException("OverlayLibrary: Unable to find: " + name);
		}
		overlayData.colorData.color = color;
		return overlayData;
	}

	public override OverlayData InstantiateOverlay(int nameHash, Color color)
	{
		OverlayData overlayData = Internal_InstantiateOverlay(nameHash);
		if (overlayData == null)
		{
			throw new ResourceNotFoundException("OverlayLibrary: Unable to find hash: " + nameHash);
		}
		overlayData.colorData.color = color;
		return overlayData;
	}

	private OverlayData Internal_InstantiateOverlay(int nameHash)
	{
		ValidateDictionary();
		if (!overlayDictionary.TryGetValue(nameHash, out var value))
		{
			return null;
		}
		return new OverlayData(value);
	}

	public override OverlayDataAsset[] GetAllOverlayAssets()
	{
		return overlayElementList;
	}
}

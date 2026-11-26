using System;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AssetItem
{
	private Type _TheType;

	public string _BaseTypeName;

	public string _Name;

	public UnityEngine.Object _SerializedItem;

	public string _Path;

	public string _Guid;

	public bool IsAlwaysLoaded;

	public Type _Type
	{
		get
		{
			if (_TheType != null && _TheType != typeof(UnityEngine.Object))
			{
				return _TheType;
			}
			if (!AssetIndexer.TypeFromString.ContainsKey(_BaseTypeName))
			{
				if (_BaseTypeName.Contains("SlotData"))
				{
					_TheType = typeof(SlotDataAsset);
				}
				else if (_BaseTypeName.Contains("OverlayData"))
				{
					_TheType = typeof(OverlayDataAsset);
				}
				else if (_BaseTypeName.Contains("Animator"))
				{
					_TheType = typeof(RuntimeAnimatorController);
				}
				else if (_BaseTypeName.Contains("RaceData"))
				{
					_TheType = typeof(RaceData);
				}
			}
			else
			{
				_TheType = AssetIndexer.TypeFromString.get_Item(_BaseTypeName);
			}
			return _TheType;
		}
	}

	public UnityEngine.Object Item => _SerializedItem;

	public string _AssetBaseName => Path.GetFileNameWithoutExtension(_Path);

	public string EvilName => GetEvilName(Item);

	public AssetItem CreateSerializedItem(bool ForceItemSave)
	{
		if (ForceItemSave)
		{
			return new AssetItem(_Type, _Name, _Path, Item);
		}
		return new AssetItem(_Type, _Name, _Path, null);
	}

	private UnityEngine.Object GetItem()
	{
		return null;
	}

	public void CacheSerializedItem()
	{
	}

	public static string GetEvilName(UnityEngine.Object o)
	{
		if (!o)
		{
			return "<Not Found!>";
		}
		if (o is SlotDataAsset)
		{
			SlotDataAsset slotDataAsset = o as SlotDataAsset;
			if (!string.IsNullOrEmpty(slotDataAsset.slotName))
			{
				return slotDataAsset.slotName;
			}
		}
		if (o is OverlayDataAsset)
		{
			OverlayDataAsset overlayDataAsset = o as OverlayDataAsset;
			if (!string.IsNullOrEmpty(overlayDataAsset.overlayName))
			{
				return overlayDataAsset.overlayName;
			}
		}
		if (o is RaceData)
		{
			RaceData raceData = o as RaceData;
			if (!string.IsNullOrEmpty(raceData.raceName))
			{
				return raceData.raceName;
			}
		}
		return o.name;
	}

	public void AddReference()
	{
	}

	public void FreeReference()
	{
		_SerializedItem = null;
	}

	public void ReleaseItem()
	{
		FreeReference();
	}

	public AssetItem(Type Type, string Name, string Path, UnityEngine.Object Item)
	{
		if (!(Type == null))
		{
			_TheType = Type;
			_BaseTypeName = Type.Name;
			_Name = Name;
			_SerializedItem = Item;
			_Path = Path;
		}
	}

	public AssetItem(Type Type, UnityEngine.Object Item)
	{
		if (!(Type == null))
		{
			_TheType = Type;
			_BaseTypeName = Type.Name;
			_SerializedItem = Item;
			_Name = EvilName;
		}
	}
}

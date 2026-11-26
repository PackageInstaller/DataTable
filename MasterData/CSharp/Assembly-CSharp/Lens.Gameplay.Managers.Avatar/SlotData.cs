using System;
using System.Collections;
using System.Collections.Generic;
using Gameplay.Manager.AvatarManager.Runtime.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class SlotData : IEquatable<SlotData>, ISerializationCallbackReceiver
{
	public SlotDataAsset asset;

	public float overlayScale = 1f;

	public string[] tags;

	public string[] Races;

	public AvatarMaterial altMaterial;

	public bool Suppressed;

	public bool dontSerialize;

	private List<OverlayData> overlayList = new List<OverlayData>();

	public EyeData EyeData;

	public BitArray[] meshHideMask;

	public RendererAsset rendererAsset;

	public bool useAtlasOverlay
	{
		get
		{
			if (asset != null)
			{
				return asset.useAtlasOverlay;
			}
			return false;
		}
	}

	public int MaxLod => asset.maxLOD;

	public int lod => asset.lod;

	public string slotLodFillName => asset.slotLodFillName;

	public string slotGroupFill => asset.slotGroupFill;

	public string slotOverlayLodFillName => asset.slotOverlayLodFillName;

	public AvatarMaterial material
	{
		get
		{
			if (altMaterial != null)
			{
				return altMaterial;
			}
			return asset.material;
		}
	}

	public string slotName
	{
		get
		{
			if (asset != null)
			{
				return asset.slotName;
			}
			return "";
		}
	}

	public int OverlayCount => overlayList.Count;

	public SlotData(SlotDataAsset asset)
	{
		this.asset = asset;
		if ((bool)asset)
		{
			tags = asset.tags;
			Races = asset.Races;
			overlayScale = asset.overlayScale;
			rendererAsset = asset.RendererAsset;
			EyeData = asset.eyeData;
		}
		else
		{
			tags = new string[0];
			overlayScale = 1f;
		}
		if (Races == null)
		{
			Races = new string[0];
		}
	}

	public SlotData()
	{
		overlayScale = 1f;
		rendererAsset = null;
	}

	public bool HasRace(string raceName)
	{
		if (Races == null || Races.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < Races.Length; i++)
		{
			if (Races[i] == raceName)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTag(List<string> tagList)
	{
		if (tagList == null || tags == null)
		{
			return false;
		}
		string[] array = tags;
		foreach (string item in array)
		{
			if (tagList.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTag(string[] tagList)
	{
		if (tagList == null || tags == null)
		{
			return false;
		}
		string[] array = tags;
		foreach (string text in array)
		{
			for (int j = 0; j < tagList.Length; j++)
			{
				if (tagList[j] == text)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasTag(string tag)
	{
		if (tags == null)
		{
			return false;
		}
		string[] array = tags;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == tag)
			{
				return true;
			}
		}
		return false;
	}

	public SlotData Copy()
	{
		SlotData slotData = new SlotData(asset);
		int count = overlayList.Count;
		slotData.overlayList = new List<OverlayData>(count);
		for (int i = 0; i < count; i++)
		{
			OverlayData overlayData = overlayList.get_Item(i);
			if (overlayData != null)
			{
				slotData.overlayList.Add(overlayData.Duplicate());
			}
		}
		slotData.Races = Races;
		slotData.tags = tags;
		slotData.EyeData = EyeData;
		return slotData;
	}

	public bool RemoveOverlay(params string[] names)
	{
		bool result = false;
		foreach (string text in names)
		{
			for (int j = 0; j < overlayList.Count; j++)
			{
				if (overlayList.get_Item(j).overlayName == text)
				{
					overlayList.RemoveAt(j);
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool SetOverlayColor(Color32 color, params string[] names)
	{
		bool result = false;
		foreach (string text in names)
		{
			foreach (OverlayData overlay in overlayList)
			{
				if (overlay.overlayName == text)
				{
					overlay.colorData.color = color;
					result = true;
				}
			}
		}
		return result;
	}

	public OverlayData GetOverlay(params string[] names)
	{
		foreach (string text in names)
		{
			foreach (OverlayData overlay in overlayList)
			{
				if (overlay.overlayName == text)
				{
					return overlay;
				}
			}
		}
		return null;
	}

	public void SetOverlay(int index, OverlayData overlay)
	{
		if (index >= overlayList.Count)
		{
			overlayList.Capacity = index + 1;
			while (index >= overlayList.Count)
			{
				overlayList.Add(null);
			}
		}
		overlayList.set_Item(index, overlay);
	}

	public OverlayData GetOverlay(int index)
	{
		if (index < 0 || index >= overlayList.Count)
		{
			return null;
		}
		return overlayList.get_Item(index);
	}

	public OverlayData GetEquivalentOverlay(OverlayData overlay)
	{
		foreach (OverlayData overlay2 in overlayList)
		{
			if (OverlayData.Equivalent(overlay, overlay2))
			{
				return overlay2;
			}
		}
		return null;
	}

	public OverlayData GetEquivalentUsedOverlay(OverlayData overlay)
	{
		foreach (OverlayData overlay2 in overlayList)
		{
			if (OverlayData.EquivalentAssetAndUse(overlay, overlay2))
			{
				return overlay2;
			}
		}
		return null;
	}

	public void SetOverlayList(List<OverlayData> newOverlayList)
	{
		overlayList = newOverlayList;
	}

	public void UpdateOverlayList(List<OverlayData> newOverlayList)
	{
		if (overlayList.Count == newOverlayList.Count)
		{
			for (int i = 0; i < overlayList.Count; i++)
			{
				overlayList.set_Item(i, newOverlayList.get_Item(i));
			}
		}
		else
		{
			overlayList = newOverlayList;
		}
	}

	public void AddOverlay(OverlayData overlayData)
	{
		if ((bool)overlayData)
		{
			overlayList.Add(overlayData);
		}
	}

	public void AddOverlayList(List<OverlayData> newOverlays)
	{
		if (overlayList == null)
		{
			overlayList = new List<OverlayData>();
		}
		if (newOverlays != null)
		{
			overlayList.AddRange(newOverlays);
		}
	}

	public List<OverlayData> GetOverlayList()
	{
		return overlayList;
	}

	internal bool Validate()
	{
		bool result = true;
		if (tags == null)
		{
			tags = new string[0];
		}
		if (asset == null)
		{
			return true;
		}
		if (asset.meshData != null)
		{
			if (asset.material == null)
			{
				asset.material = AssetIndexer.Instance.GetAsset<AvatarMaterial>(asset.materialName);
			}
			if (material == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogError($"Slot '{asset.slotName}' has a mesh but no material.", asset);
				}
				result = false;
			}
			else if (material.material == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogError($"Slot '{asset.slotName}' has an umaMaterial without a material assigned.", asset);
				}
				result = false;
			}
			else
			{
				for (int i = 0; i < material.channels.Length; i++)
				{
					AvatarMaterial.MaterialChannel materialChannel = material.channels[i];
					if (!materialChannel.NonShaderTexture && !material.material.HasProperty(materialChannel.materialPropertyName))
					{
						if (Debug.isDebugBuild)
						{
							Debug.LogError($"Slot '{asset.slotName}' Material Channel {i} refers to material property '{materialChannel.materialPropertyName}' but no such property exists.", asset);
						}
						result = false;
					}
				}
			}
			for (int j = 0; j < overlayList.Count; j++)
			{
				overlayList.get_Item(j);
			}
		}
		else if (material != null)
		{
			for (int k = 0; k < material.channels.Length; k++)
			{
				AvatarMaterial.MaterialChannel materialChannel2 = material.channels[k];
				if (!materialChannel2.NonShaderTexture && !material.material.HasProperty(materialChannel2.materialPropertyName))
				{
					if (Debug.isDebugBuild)
					{
						Debug.LogError($"Slot '{asset.slotName}' Material Channel {k} refers to material property '{materialChannel2.materialPropertyName}' but no such property exists.", asset);
					}
					result = false;
				}
			}
		}
		return result;
	}

	public override string ToString()
	{
		return "SlotData: " + asset.slotName;
	}

	public static implicit operator bool(SlotData obj)
	{
		if ((object)obj != null)
		{
			return obj.asset != null;
		}
		return false;
	}

	public bool Equals(SlotData other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		return Equals(other as SlotData);
	}

	public static bool operator ==(SlotData slot, SlotData obj)
	{
		if ((bool)slot)
		{
			if ((bool)obj)
			{
				return (object)slot == obj;
			}
			return false;
		}
		return !obj;
	}

	public static bool operator !=(SlotData slot, SlotData obj)
	{
		if ((bool)slot)
		{
			if ((bool)obj)
			{
				return (object)slot != obj;
			}
			return true;
		}
		return obj;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public void OnAfterDeserialize()
	{
		if (overlayList == null)
		{
			overlayList = new List<OverlayData>();
		}
	}

	public void OnBeforeSerialize()
	{
	}
}

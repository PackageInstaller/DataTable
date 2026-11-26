using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class OverlayData : IEquatable<OverlayData>
{
	public class ColorComponentAdjuster
	{
		public enum AdjustmentType
		{
			Absolute,
			Adjust,
			AbsoluteAdditive,
			AdjustAdditive,
			BlendFactor
		}

		public int channel;

		public int colorComponent;

		public float adjustment;

		public AdjustmentType adjustmentType = AdjustmentType.Adjust;

		public bool Additive
		{
			get
			{
				if (adjustmentType != AdjustmentType.AbsoluteAdditive)
				{
					return adjustmentType == AdjustmentType.AdjustAdditive;
				}
				return true;
			}
		}

		public ColorComponentAdjuster()
		{
		}

		public ColorComponentAdjuster(int channel, int colorComponent, float adjustment, AdjustmentType adjustmentType = AdjustmentType.Adjust)
		{
			this.channel = channel;
			this.colorComponent = colorComponent;
			this.adjustment = adjustment;
			this.adjustmentType = adjustmentType;
		}

		public ColorComponentAdjuster(ColorComponentAdjuster other)
		{
			channel = other.channel;
			colorComponent = other.colorComponent;
			adjustment = other.adjustment;
			adjustmentType = other.adjustmentType;
		}
	}

	public OverlayDataAsset asset;

	public Rect rect;

	private const string proceduralSizeProperty = "$outputsize";

	public List<ColorComponentAdjuster> colorComponentAdjusters = new List<ColorComponentAdjuster>();

	[NonSerialized]
	public OverlayColorData colorData = new OverlayColorData(1);

	public bool instanceTransformed;

	public Vector3 Scale = Vector3.one;

	[Range(0f, 360f)]
	public float Rotation;

	public bool isEmpty => asset.textureCount == 0;

	public bool isProcedural => asset.material.IsProcedural();

	public string overlayName => asset.overlayName;

	public OverlayDataAsset.OverlayType overlayType => asset.overlayType;

	public Texture alphaMask
	{
		get
		{
			if (asset.alphaMask != null)
			{
				return asset.alphaMask;
			}
			return asset.textureList[0];
		}
	}

	public Texture[] textureArray => asset.textureList;

	public bool[] toAtlas => asset.toAtlas;

	public int pixelCount
	{
		get
		{
			if (asset.textureList == null || asset.textureList.Length == 0 || asset.textureList[0] == null)
			{
				return 0;
			}
			return asset.textureList[0].width * asset.textureList[0].height;
		}
	}

	public OverlayData Duplicate()
	{
		OverlayData overlayData = new OverlayData(asset);
		overlayData.rect = rect;
		overlayData.instanceTransformed = instanceTransformed;
		overlayData.Rotation = Rotation;
		overlayData.Scale = Scale;
		if (colorData != null)
		{
			overlayData.colorData = colorData.Duplicate();
		}
		return overlayData;
	}

	protected OverlayData()
	{
	}

	public OverlayData(OverlayDataAsset asset)
	{
		if (asset == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Overlay Data Asset is NULL!");
			}
		}
		else
		{
			this.asset = asset;
			rect = asset.rect;
			Validate();
		}
	}

	public void Validate()
	{
		if (asset == null || isEmpty)
		{
			return;
		}
		if (asset.material == null)
		{
			asset.material = AssetIndexer.Instance.GetAsset<AvatarMaterial>(asset.materialName);
			if (asset.material == null)
			{
				colorData = new OverlayColorData(3);
			}
			else
			{
				colorData = new OverlayColorData(asset.material.channels.Length);
			}
		}
		else if (!colorData)
		{
			colorData = new OverlayColorData(asset.material.channels.Length);
		}
	}

	internal bool Validate(AvatarMaterial targetMaterial, bool isBaseOverlay)
	{
		bool result = true;
		Validate();
		if (asset.material == null)
		{
			return false;
		}
		if (asset.material != null && asset.material.name != targetMaterial.name && asset.material != targetMaterial && !asset.material.Equals(targetMaterial))
		{
			result = false;
		}
		if (isEmpty)
		{
			return true;
		}
		if (asset.textureCount != targetMaterial.channels.Length)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError($"Overlay '{asset.overlayName}' doesn't have the right number of channels");
			}
			result = false;
		}
		else if (!isProcedural)
		{
			for (int i = 0; i < targetMaterial.channels.Length; i++)
			{
				if (asset.textureList[i] == null && targetMaterial.channels[i].channelType != AvatarMaterial.ChannelType.MaterialColor)
				{
					if (Debug.isDebugBuild)
					{
						Debug.LogError($"Overlay '{asset.overlayName}' missing required texture in channel {i}");
					}
					result = false;
				}
				if (!isBaseOverlay)
				{
					break;
				}
			}
		}
		if (colorData.channelMask.Length < targetMaterial.channels.Length)
		{
			int num = colorData.channelMask.Length;
			Array.Resize(ref colorData.channelMask, targetMaterial.channels.Length);
			Array.Resize(ref colorData.channelAdditiveMask, targetMaterial.channels.Length);
			for (int j = num; j < targetMaterial.channels.Length; j++)
			{
				colorData.channelMask[j] = Color.white;
				colorData.channelAdditiveMask[j] = new Color32(0, 0, 0, 0);
			}
		}
		return result;
	}

	public float GetComponentAdjustmentsForChannel(float inColor, int channel, int component, bool additive = false)
	{
		float num = 0f;
		List<float> list = new List<float>();
		if (colorComponentAdjusters.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < colorComponentAdjusters.Count; i++)
		{
			if (colorComponentAdjusters.get_Item(i).channel == channel && colorComponentAdjusters.get_Item(i).colorComponent == component && colorComponentAdjusters.get_Item(i).Additive == additive)
			{
				if (colorComponentAdjusters.get_Item(i).adjustmentType == ColorComponentAdjuster.AdjustmentType.Adjust || colorComponentAdjusters.get_Item(i).adjustmentType == ColorComponentAdjuster.AdjustmentType.AdjustAdditive)
				{
					num += Mathf.Abs(inColor + colorComponentAdjusters.get_Item(i).adjustment - inColor);
					list.Add(inColor + colorComponentAdjusters.get_Item(i).adjustment - inColor);
				}
				else
				{
					num += Mathf.Abs(colorComponentAdjusters.get_Item(i).adjustment - inColor);
					list.Add(colorComponentAdjusters.get_Item(i).adjustment - inColor);
				}
			}
		}
		float num2 = 0f;
		if (num != 0f)
		{
			for (int j = 0; j < list.Count; j++)
			{
				num2 += list.get_Item(j) * (Mathf.Abs(list.get_Item(j)) / num);
			}
		}
		return num2;
	}

	public void SetColor(int channel, Color32 color)
	{
		EnsureChannels(channel + 1);
		colorData.channelMask[channel] = color;
	}

	public Color32 GetColor(int channel)
	{
		EnsureChannels(channel + 1);
		return colorData.channelMask[channel];
	}

	public Color32 GetAdditive(int channel)
	{
		EnsureChannels(channel + 1);
		return colorData.channelAdditiveMask[channel];
	}

	public void SetAdditive(int channel, Color32 color)
	{
		EnsureChannels(channel + 1);
		colorData.channelAdditiveMask[channel] = color;
	}

	public void CopyColors(OverlayData overlay)
	{
		colorData = overlay.colorData.Duplicate();
	}

	public void EnsureChannels(int channels)
	{
		colorData.EnsureChannels(channels);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool Equivalent(OverlayData overlay1, OverlayData overlay2)
	{
		if ((bool)overlay1)
		{
			if ((bool)overlay2)
			{
				if (overlay1.asset != overlay2.asset || overlay1.rect != overlay2.rect || overlay1.colorData != overlay2.colorData)
				{
					return false;
				}
				return true;
			}
			return false;
		}
		return !overlay2;
	}

	public static bool EquivalentAssetAndUse(OverlayData overlay1, OverlayData overlay2)
	{
		if ((bool)overlay1)
		{
			if ((bool)overlay2)
			{
				if (overlay1.asset.overlayName == overlay2.asset.overlayName && overlay1.asset.material.Equals(overlay2.asset.material))
				{
					return overlay1.rect == overlay2.rect;
				}
				return false;
			}
			return false;
		}
		return !overlay2;
	}

	public static implicit operator bool(OverlayData obj)
	{
		if ((object)obj != null)
		{
			return obj.asset != null;
		}
		return false;
	}

	public bool Equals(OverlayData other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		return Equals(other as OverlayData);
	}

	public static bool operator ==(OverlayData overlay, OverlayData obj)
	{
		if ((bool)overlay)
		{
			if ((bool)obj)
			{
				return (object)overlay == obj;
			}
			return false;
		}
		return !obj;
	}

	public static bool operator !=(OverlayData overlay, OverlayData obj)
	{
		if ((bool)overlay)
		{
			if ((bool)obj)
			{
				return (object)overlay != obj;
			}
			return true;
		}
		return obj;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}

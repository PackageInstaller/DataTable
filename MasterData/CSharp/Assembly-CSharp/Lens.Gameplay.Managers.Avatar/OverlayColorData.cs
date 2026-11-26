using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class OverlayColorData : IEquatable<OverlayColorData>
{
	public static int currentinstance = 0;

	[NonSerialized]
	public int instance;

	public static Color EmptyAdditive = new Color(0f, 0f, 0f, 0f);

	public const string UNSHARED = "-";

	public string name;

	[ColorUsage(true, true)]
	public Color[] channelMask = new Color[0];

	public Color[] channelAdditiveMask = new Color[0];

	public AvatarMaterialPropertyBlock PropertyBlock;

	public Color color
	{
		get
		{
			if (channelMask.Length < 1)
			{
				return Color.white;
			}
			return channelMask[0];
		}
		set
		{
			if (channelMask.Length != 0)
			{
				channelMask[0] = value;
			}
		}
	}

	public int channelCount => channelMask.Length;

	public bool IsASharedColor
	{
		get
		{
			if (HasName() && name != "-")
			{
				return true;
			}
			return false;
		}
	}

	public bool isValid
	{
		get
		{
			if (PropertyBlock == null)
			{
				return channelMask.Length == 0;
			}
			return false;
		}
	}

	public bool HasColors => channelMask.Length != 0;

	public bool HasPropertyBlock => PropertyBlock != null;

	public bool HasProperties
	{
		get
		{
			if (PropertyBlock == null)
			{
				return false;
			}
			return PropertyBlock.shaderProperties.Count > 0;
		}
	}

	public bool isOnlyColors
	{
		get
		{
			if (PropertyBlock == null)
			{
				return channelMask.Length != 0;
			}
			return false;
		}
	}

	public bool isOnlyProperties
	{
		get
		{
			if (PropertyBlock != null)
			{
				return channelMask.Length != 0;
			}
			return false;
		}
	}

	public bool isDefault(int Channel)
	{
		if (Channel <= channelCount && channelMask[Channel] == Color.white && channelAdditiveMask[Channel] == EmptyAdditive)
		{
			return true;
		}
		return false;
	}

	public OverlayColorData()
	{
		instance = currentinstance++;
	}

	public OverlayColorData(int channels)
	{
		channelMask = new Color[channels];
		channelAdditiveMask = new Color[channels];
		for (int i = 0; i < channels; i++)
		{
			channelMask[i] = Color.white;
			channelAdditiveMask[i] = new Color(0f, 0f, 0f, 0f);
		}
	}

	public OverlayColorData Duplicate()
	{
		OverlayColorData overlayColorData = new OverlayColorData();
		overlayColorData.name = name;
		overlayColorData.channelMask = new Color[channelMask.Length];
		for (int i = 0; i < channelMask.Length; i++)
		{
			overlayColorData.channelMask[i] = channelMask[i];
		}
		overlayColorData.channelAdditiveMask = new Color[channelAdditiveMask.Length];
		for (int j = 0; j < channelAdditiveMask.Length; j++)
		{
			overlayColorData.channelAdditiveMask[j] = channelAdditiveMask[j];
		}
		if (PropertyBlock != null)
		{
			overlayColorData.PropertyBlock = new AvatarMaterialPropertyBlock();
			overlayColorData.PropertyBlock.alwaysUpdate = PropertyBlock.alwaysUpdate;
			overlayColorData.PropertyBlock.shaderProperties = new List<AvatarProperty>(PropertyBlock.shaderProperties.Count);
			for (int k = 0; k < PropertyBlock.shaderProperties.Count; k++)
			{
				AvatarProperty avatarProperty = PropertyBlock.shaderProperties.get_Item(k);
				if (avatarProperty != null)
				{
					overlayColorData.PropertyBlock.shaderProperties.Add(avatarProperty.Clone());
				}
			}
		}
		return overlayColorData;
	}

	public bool HasName()
	{
		if (name != null)
		{
			return name.Length > 0;
		}
		return false;
	}

	public static bool SameColor(Color color1, Color color2)
	{
		if (Mathf.Approximately(color1.r, color2.r) && Mathf.Approximately(color1.g, color2.g) && Mathf.Approximately(color1.b, color2.b))
		{
			return Mathf.Approximately(color1.a, color2.a);
		}
		return false;
	}

	public static bool DifferentColor(Color color1, Color color2)
	{
		if (Mathf.Approximately(color1.r, color2.r) && Mathf.Approximately(color1.g, color2.g) && Mathf.Approximately(color1.b, color2.b))
		{
			return !Mathf.Approximately(color1.a, color2.a);
		}
		return true;
	}

	public static implicit operator bool(OverlayColorData obj)
	{
		return (object)obj != null;
	}

	public bool Equals(OverlayColorData other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		return Equals(other as OverlayColorData);
	}

	public static bool operator ==(OverlayColorData cd1, OverlayColorData cd2)
	{
		if ((bool)cd1)
		{
			if ((bool)cd2)
			{
				if (cd2.channelMask.Length != cd1.channelMask.Length)
				{
					return false;
				}
				for (int i = 0; i < cd1.channelMask.Length; i++)
				{
					if (DifferentColor(cd1.channelMask[i], cd2.channelMask[i]))
					{
						return false;
					}
				}
				for (int j = 0; j < cd1.channelAdditiveMask.Length; j++)
				{
					if (DifferentColor(cd1.channelAdditiveMask[j], cd2.channelAdditiveMask[j]))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
		return !cd2;
	}

	public static bool operator !=(OverlayColorData cd1, OverlayColorData cd2)
	{
		if ((bool)cd1)
		{
			if ((bool)cd2)
			{
				if (cd2.channelMask.Length != cd1.channelMask.Length)
				{
					return true;
				}
				for (int i = 0; i < cd1.channelMask.Length; i++)
				{
					if (DifferentColor(cd1.channelMask[i], cd2.channelMask[i]))
					{
						return true;
					}
				}
				for (int j = 0; j < cd1.channelAdditiveMask.Length; j++)
				{
					if (DifferentColor(cd1.channelAdditiveMask[j], cd2.channelAdditiveMask[j]))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}
		return cd2;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public void SetChannels(int channels)
	{
		EnsureChannels(channels);
		if (channelMask.Length > channels)
		{
			Array.Resize(ref channelMask, channels);
			Array.Resize(ref channelAdditiveMask, channels);
		}
	}

	public void EnsureChannels(int channels)
	{
		if (channelMask == null)
		{
			channelMask = new Color[channels];
			channelAdditiveMask = new Color[channels];
			for (int i = 0; i < channels; i++)
			{
				channelMask[i] = Color.white;
				channelAdditiveMask[i] = new Color(0f, 0f, 0f, 0f);
			}
			return;
		}
		if (channelMask.Length < channels)
		{
			Color[] array = new Color[channels];
			Array.Copy(channelMask, array, channelMask.Length);
			for (int j = channelMask.Length; j < channels; j++)
			{
				array[j] = Color.white;
			}
			channelMask = array;
		}
		if (channelAdditiveMask.Length < channels)
		{
			Color[] array2 = new Color[channels];
			Array.Copy(channelAdditiveMask, array2, channelAdditiveMask.Length);
			for (int k = channelAdditiveMask.Length; k < channels; k++)
			{
				array2[k] = new Color(0f, 0f, 0f, 0f);
			}
			channelAdditiveMask = array2;
		}
	}

	public void AssignTo(OverlayColorData dest)
	{
		if (name != null)
		{
			dest.name = string.Copy(name);
		}
		dest.channelMask = new Color[channelMask.Length];
		for (int i = 0; i < channelMask.Length; i++)
		{
			dest.channelMask[i] = channelMask[i];
		}
		dest.channelAdditiveMask = new Color[channelAdditiveMask.Length];
		for (int j = 0; j < channelAdditiveMask.Length; j++)
		{
			dest.channelAdditiveMask[j] = channelAdditiveMask[j];
		}
	}

	public void AssignFrom(OverlayColorData src)
	{
		if (src.name != null)
		{
			name = string.Copy(src.name);
		}
		EnsureChannels(src.channelMask.Length);
		for (int i = 0; i < src.channelMask.Length; i++)
		{
			channelMask[i] = src.channelMask[i];
		}
		for (int j = 0; j < src.channelAdditiveMask.Length; j++)
		{
			channelAdditiveMask[j] = src.channelAdditiveMask[j];
		}
		PropertyBlock = new AvatarMaterialPropertyBlock();
		if (src.PropertyBlock != null)
		{
			PropertyBlock.alwaysUpdate = src.PropertyBlock.alwaysUpdate;
			PropertyBlock.shaderProperties = new List<AvatarProperty>(src.PropertyBlock.shaderProperties.Count);
			for (int k = 0; k < src.PropertyBlock.shaderProperties.Count; k++)
			{
				AvatarProperty avatarProperty = src.PropertyBlock.shaderProperties.get_Item(k);
				PropertyBlock.shaderProperties.Add(avatarProperty.Clone());
			}
		}
	}
}

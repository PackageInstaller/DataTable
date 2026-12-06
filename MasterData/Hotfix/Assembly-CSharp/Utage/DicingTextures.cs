using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[CreateAssetMenu(menuName = "Utage/DicingTextures")]
public class DicingTextures : ScriptableObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public string pattern;

		public _003C_003Ec__DisplayClass12_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CExists_003Eb__0(DicingTextureData x)
		{
			return x.Name == pattern;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public string name;

		public _003C_003Ec__DisplayClass17_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CGetTexture_003Eb__0(Texture2D x)
		{
			if (x != null)
			{
				return x.name == name;
			}
			return false;
		}
	}

	[IntPopup(new int[] { 32, 64, 128, 256 })]
	[HelpBox("ImportSetting", HelpBoxAttribute.Type.Info, 0)]
	[SerializeField]
	private int cellSize = 64;

	[Min(1f)]
	[SerializeField]
	private int padding = 3;

	[NotEditable]
	[SerializeField]
	private List<Texture2D> atlasTextures = new List<Texture2D>();

	[SerializeField]
	[NotEditable]
	private List<DicingTextureData> textureDataList = new List<DicingTextureData>();

	public int CellSize
	{
		get
		{
			return cellSize;
		}
		set
		{
			cellSize = value;
		}
	}

	public int Padding
	{
		get
		{
			return padding;
		}
		set
		{
			padding = value;
		}
	}

	public List<Texture2D> AtlasTextures => atlasTextures;

	public List<DicingTextureData> TextureDataList => textureDataList;

	internal DicingTextureData GetTextureData(string pattern)
	{
		foreach (DicingTextureData textureData in textureDataList)
		{
			if (textureData.Name == pattern)
			{
				return textureData;
			}
		}
		return null;
	}

	internal bool Exists(string pattern)
	{
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals2.pattern = pattern;
		return textureDataList.Exists((DicingTextureData x) => x.Name == CS_0024_003C_003E8__locals2.pattern);
	}

	internal List<DicingTextureData> GetTextureDataList(string topDirectory)
	{
		if (string.IsNullOrEmpty(topDirectory))
		{
			return TextureDataList;
		}
		if (!topDirectory.EndsWith("/"))
		{
			topDirectory += "/";
		}
		List<DicingTextureData> list = new List<DicingTextureData>();
		foreach (DicingTextureData textureData in TextureDataList)
		{
			if (textureData.Name.StartsWith(topDirectory))
			{
				list.Add(textureData);
			}
		}
		return list;
	}

	public Texture2D GetTexture(string name)
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals2.name = name;
		return atlasTextures.Find((Texture2D x) => x != null && x.name == CS_0024_003C_003E8__locals2.name);
	}

	public List<string> GetPattenNameList()
	{
		List<string> list = new List<string>();
		foreach (DicingTextureData textureData in textureDataList)
		{
			list.Add(textureData.Name);
		}
		return list;
	}

	public List<DicingTextureData.QuadVerts> GetVerts(DicingTextureData data)
	{
		return data.GetVerts(this);
	}
}

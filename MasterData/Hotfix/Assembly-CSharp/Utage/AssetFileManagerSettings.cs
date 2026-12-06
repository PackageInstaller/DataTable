using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[Serializable]
public class AssetFileManagerSettings
{
	public enum LoadType
	{
		Local,
		Server,
		StreamingAssets,
		Advanced
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public AssetFileType type;

		public _003C_003Ec__DisplayClass13_0()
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

		internal bool _003CFind_003Eb__0(AssetFileSetting x)
		{
			return x.FileType == type;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public string path;

		public _003C_003Ec__DisplayClass14_0()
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

		internal bool _003CFindSettingFromPath_003Eb__0(AssetFileSetting x)
		{
			return x.ContainsExtensions(path);
		}
	}

	[SerializeField]
	private LoadType loadType;

	[SerializeField]
	private List<AssetFileSetting> fileSettings = new List<AssetFileSetting>
	{
		new AssetFileSetting(AssetFileType.Text, new string[11]
		{
			".txt", ".json", ".html", ".htm", ".xml", ".yaml", ".fnt", ".bin", ".bytes", ".csv",
			".tsv"
		}),
		new AssetFileSetting(AssetFileType.Texture, new string[9] { ".png", ".jpg", ".bmp", ".psd", ".tif", ".tga", ".gif", ".iff", ".pict" }),
		new AssetFileSetting(AssetFileType.Sound, new string[9] { ".mp3", ".ogg", ".wav", ".aif", ".aiff", ".xm", ".mod", ".it", ".s3m" }),
		new AssetFileSetting(AssetFileType.UnityObject, new string[1] { "" })
	};

	[NonSerialized]
	private List<AssetFileSetting> rebuildFileSettings;

	public LoadType LoadTypeSetting
	{
		get
		{
			return loadType;
		}
		private set
		{
			loadType = value;
		}
	}

	public List<AssetFileSetting> FileSettings
	{
		get
		{
			RebuildFileSettings();
			return rebuildFileSettings;
		}
	}

	private void RebuildFileSettings()
	{
		if (rebuildFileSettings != null)
		{
			return;
		}
		if (fileSettings.Count != Enum.GetValues(typeof(AssetFileType)).Length)
		{
			rebuildFileSettings = (fileSettings = DefaultFileSettings());
		}
		else
		{
			rebuildFileSettings = fileSettings;
		}
		foreach (AssetFileSetting rebuildFileSetting in rebuildFileSettings)
		{
			rebuildFileSetting.InitLink(this);
		}
	}

	private List<AssetFileSetting> DefaultFileSettings()
	{
		List<AssetFileSetting> list = new List<AssetFileSetting>();
		list.Add(new AssetFileSetting(AssetFileType.Text, new string[11]
		{
			".txt", ".json", ".html", ".htm", ".xml", ".yaml", ".fnt", ".bin", ".bytes", ".csv",
			".tsv"
		}));
		list.Add(new AssetFileSetting(AssetFileType.Texture, new string[9] { ".png", ".jpg", ".bmp", ".psd", ".tif", ".tga", ".gif", ".iff", ".pict" }));
		list.Add(new AssetFileSetting(AssetFileType.Sound, new string[9] { ".mp3", ".ogg", ".wav", ".aif", ".aiff", ".xm", ".mod", ".it", ".s3m" }));
		list.Add(new AssetFileSetting(AssetFileType.UnityObject, new string[1] { "" }));
		return list;
	}

	public void BootInit(LoadType loadType)
	{
		this.loadType = loadType;
		foreach (AssetFileSetting fileSetting in FileSettings)
		{
			fileSetting.InitLink(this);
		}
	}

	public void AddExtensions(AssetFileType type, string[] extensions)
	{
		Find(type).AddExtensions(extensions);
	}

	public AssetFileSetting Find(AssetFileType type)
	{
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals2.type = type;
		return FileSettings.Find((AssetFileSetting x) => x.FileType == CS_0024_003C_003E8__locals2.type);
	}

	public AssetFileSetting FindSettingFromPath(string path)
	{
		_003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass14_0();
		CS_0024_003C_003E8__locals2.path = path;
		AssetFileSetting assetFileSetting = fileSettings.Find((AssetFileSetting x) => x.ContainsExtensions(CS_0024_003C_003E8__locals2.path));
		if (assetFileSetting == null)
		{
			assetFileSetting = Find(AssetFileType.UnityObject);
		}
		return assetFileSetting;
	}
}

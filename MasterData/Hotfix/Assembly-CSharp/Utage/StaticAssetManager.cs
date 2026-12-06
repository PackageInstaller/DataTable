using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/File/StaticAssetManager")]
public class StaticAssetManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public string assetName;

		public _003C_003Ec__DisplayClass3_0()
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

		internal bool _003CFindAssetFile_003Eb__0(StaticAsset x)
		{
			return x.Asset.name == assetName;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public string assetName;

		public _003C_003Ec__DisplayClass5_0()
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

		internal bool _003CContains_003Eb__0(StaticAsset x)
		{
			return x.Asset.name == assetName;
		}
	}

	[SerializeField]
	private List<StaticAsset> assets = new List<StaticAsset>();

	private List<StaticAsset> Assets => assets;

	public AssetFileBase FindAssetFile(AssetFileManager mangager, AssetFileInfo fileInfo, IAssetFileSettingData settingData)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass3_0();
		if (Assets == null)
		{
			return null;
		}
		CS_0024_003C_003E8__locals2.assetName = FilePathUtil.GetFileNameWithoutExtension(fileInfo.FileName);
		StaticAsset staticAsset = Assets.Find((StaticAsset x) => x.Asset.name == CS_0024_003C_003E8__locals2.assetName);
		if (staticAsset == null)
		{
			return null;
		}
		return new StaticAssetFile(staticAsset, mangager, fileInfo, settingData);
	}

	public bool Contains(Object asset)
	{
		foreach (StaticAsset asset2 in Assets)
		{
			if (asset2.Asset == asset)
			{
				return true;
			}
		}
		return false;
	}

	public bool Contains(string path)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals2.assetName = FilePathUtil.GetFileNameWithoutExtension(path);
		return Assets.Find((StaticAsset x) => x.Asset.name == CS_0024_003C_003E8__locals2.assetName) != null;
	}
}

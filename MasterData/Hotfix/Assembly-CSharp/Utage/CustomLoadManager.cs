using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/File/CustomLoadManager")]
public class CustomLoadManager : MonoBehaviour
{
	public delegate void FindAsset(AssetFileManager mangager, AssetFileInfo fileInfo, IAssetFileSettingData settingData, ref AssetFileBase asset);

	public FindAsset OnFindAsset { get; set; }

	public AssetFileBase Find(AssetFileManager mangager, AssetFileInfo fileInfo, IAssetFileSettingData settingData)
	{
		if (OnFindAsset != null)
		{
			AssetFileBase asset = null;
			OnFindAsset(mangager, fileInfo, settingData, ref asset);
			if (asset != null)
			{
				return asset;
			}
		}
		return null;
	}

	public CustomLoadManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

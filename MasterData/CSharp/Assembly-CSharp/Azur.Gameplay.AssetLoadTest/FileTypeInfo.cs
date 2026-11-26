using System;

namespace Azur.Gameplay.AssetLoadTest;

[Serializable]
public class FileTypeInfo
{
	public LoadTestConst.AssetsType type;

	public string displayName;

	public string[] extensions;

	public bool isSelected;

	public FileTypeInfo(LoadTestConst.AssetsType type, string name, bool selected = true)
	{
		this.type = type;
		displayName = name;
		extensions = LoadTestUtil.GetAssetExtension(type);
		isSelected = selected;
	}
}

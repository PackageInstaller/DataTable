using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools.AssetRenameTool;

[CreateAssetMenu(fileName = "ast_assetRenameConfig", menuName = "CreateCustomAsset/AssetRenameConfig")]
public class AssetRenameConfig : ScriptableObject
{
	public List<AssetRenameData> extensionConfigList = new List<AssetRenameData>();

	public List<AssetRenameIgnore> ignoreFolderList = new List<AssetRenameIgnore>();

	public List<AssetRenameIgnore> IgonreExtensionList = new List<AssetRenameIgnore>();
}

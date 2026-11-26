using System;
using Lens.Framework.Manager;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Framework.Tools;

[Serializable]
public class AtlasReferenceInfo
{
	public string nodePath;

	public string componentType;

	public ETextureReadType textureType;

	public string spriteName;

	public string atlasName;

	public string texturePath;

	public Vector2Int textureSize;

	public EAtlasLogicType atlasLogicType;

	public bool isValid;

	public long memorySize;

	public GameObject gameObject;

	public string GetDisplayInfo()
	{
		string displayAtlasName = GetDisplayAtlasName();
		string displaySpriteName = GetDisplaySpriteName();
		return $"{nodePath} | {componentType} | {textureType} | {displayAtlasName} | {displaySpriteName}";
	}

	public string GetDisplayAtlasName()
	{
		if (!string.IsNullOrEmpty(atlasName))
		{
			return "[" + atlasName + "]";
		}
		return textureType switch
		{
			ETextureReadType.DynamicAtlas => $"[Dynamic_{atlasLogicType}]", 
			ETextureReadType.SpriteAtlas => "[StaticAtlas]", 
			ETextureReadType.DefaultSprite => "[DirectSprite]", 
			_ => "[Unknown]", 
		};
	}

	public string GetDisplaySpriteName()
	{
		if (!string.IsNullOrEmpty(spriteName))
		{
			return spriteName;
		}
		return "<Empty>";
	}

	public string GetAtlasDisplayInfo()
	{
		string displayAtlasName = GetDisplayAtlasName();
		string text = (isValid ? $"{textureSize.x}x{textureSize.y}" : "N/A");
		string text2 = (isValid ? $"{(float)memorySize / 1024f:F1}KB" : "N/A");
		return displayAtlasName + " | " + text + " | " + text2;
	}

	public string GetDetailedDisplayInfo()
	{
		string displayAtlasName = GetDisplayAtlasName();
		string displaySpriteName = GetDisplaySpriteName();
		string text = (isValid ? $"{textureSize.x}x{textureSize.y}" : "N/A");
		string text2 = (isValid ? $"{(float)memorySize / 1024f:F1}KB" : "N/A");
		return $"{nodePath}\n  类型: {componentType} | {textureType}\n  图集: {displayAtlasName}\n  Sprite: {displaySpriteName}\n  尺寸: {text} | 内存: {text2}";
	}
}

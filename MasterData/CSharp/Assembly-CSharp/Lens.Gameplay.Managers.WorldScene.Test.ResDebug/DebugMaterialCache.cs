using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public static class DebugMaterialCache
{
	public static Dictionary<Material, HashSet<Texture>> MatTexMap = new Dictionary<Material, HashSet<Texture>>();

	public static HashSet<Texture> GetMaterialTextures(Material mat)
	{
		if (MatTexMap.TryGetValue(mat, out var value))
		{
			return value;
		}
		HashSet<Texture> hashSet = new HashSet<Texture>();
		Shader shader = mat.shader;
		int propertyCount = shader.GetPropertyCount();
		for (int i = 0; i < propertyCount; i++)
		{
			if (shader.GetPropertyType(i) == ShaderPropertyType.Texture)
			{
				string propertyName = shader.GetPropertyName(i);
				Texture texture = mat.GetTexture(propertyName);
				if (texture != null)
				{
					hashSet.Add(texture);
				}
			}
		}
		MatTexMap.Add(mat, hashSet);
		return hashSet;
	}
}

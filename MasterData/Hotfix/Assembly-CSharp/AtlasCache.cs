using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;

public class AtlasCache : MonoBehaviour
{
	public static AtlasCache Instance;

	private List<UIAtlas> _cache = new List<UIAtlas>();

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		Instance = null;
		_cache = null;
	}

	public UIAtlas MakeAtlas(UIAtlas atlas, Shader shader)
	{
		UIAtlas uIAtlas = null;
		if (atlas != null)
		{
			uIAtlas = FindAtlas(atlas, shader);
			if (uIAtlas == null)
			{
				UIAtlas uIAtlas2 = Object.Instantiate(atlas);
				Misc.SetParent(uIAtlas2.transform, transform);
				uIAtlas2.spriteMaterial = new Material(shader);
				uIAtlas2.spriteMaterial.mainTexture = atlas.spriteMaterial.mainTexture;
				uIAtlas = uIAtlas2;
				_cache.Add(uIAtlas);
			}
		}
		return uIAtlas;
	}

	private UIAtlas FindAtlas(UIAtlas atlas, Shader shader)
	{
		for (int i = 0; i < _cache.Count; i++)
		{
			UIAtlas uIAtlas = _cache.get_Item(i);
			if (uIAtlas != null && uIAtlas.spriteMaterial.shader == shader && uIAtlas.spriteMaterial.mainTexture == atlas.spriteMaterial.mainTexture)
			{
				return uIAtlas;
			}
		}
		return null;
	}
}

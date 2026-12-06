using System;
using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class AirWallTextureConfig : MonoBehaviour
{
	[Serializable]
	public class TextureInfo
	{
		public GameObject gameObject;

		public List<string> textures;

		public List<string> properties;
	}

	public bool isPlat;

	public List<TextureInfo> textureInfos;

	private void Awake()
	{
		foreach (TextureInfo textureInfo in textureInfos)
		{
			Material material = null;
			Renderer renderer = textureInfo?.gameObject?.GetComponent<Renderer>();
			if (renderer != null)
			{
				material = renderer.material;
			}
			else
			{
				DecalProjector decalProjector = textureInfo?.gameObject?.GetComponent<DecalProjector>();
				if (decalProjector != null)
				{
					Vector3 one = Vector3.one;
					one.x *= transform.localScale.x;
					if (isPlat)
					{
						one.y *= transform.localScale.z;
					}
					else
					{
						one.y *= transform.localScale.y;
					}
					decalProjector.size = one;
					break;
				}
			}
			if (!(material != null))
			{
				continue;
			}
			foreach (string texture in textureInfo.textures)
			{
				if (!texture.IsNullOrEmpty())
				{
					Vector2 textureScale = material.GetTextureScale(texture);
					textureScale.x *= transform.localScale.x;
					if (isPlat)
					{
						textureScale.y *= transform.localScale.z;
					}
					else
					{
						textureScale.y *= transform.localScale.y;
					}
					material.SetTextureScale(texture, textureScale);
				}
			}
			foreach (string property in textureInfo.properties)
			{
				if (!property.IsNullOrEmpty())
				{
					Vector4 vector = material.GetVector(property);
					vector.x *= transform.localScale.x;
					if (isPlat)
					{
						vector.y *= transform.localScale.z;
					}
					else
					{
						vector.y *= transform.localScale.y;
					}
					material.SetVector(property, vector);
				}
			}
		}
	}
}

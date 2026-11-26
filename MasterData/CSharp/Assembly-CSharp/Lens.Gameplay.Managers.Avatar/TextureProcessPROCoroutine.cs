using System;
using System.Collections;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class TextureProcessPROCoroutine : TextureProcessBaseCoroutine
{
	private AvatarData _avatarData;

	private RenderTexture destinationTexture;

	private Texture[] resultingTextures;

	private GeneratorBase _generator;

	private bool fastPath;

	public override void Prepare(AvatarData avatarData, GeneratorBase generator)
	{
		_avatarData = avatarData;
		_generator = generator;
		if (_generator is Generator)
		{
			fastPath = (_generator as Generator).fastGeneration;
		}
		if (_avatarData.atlasResolutionScale <= 0f)
		{
			_avatarData.atlasResolutionScale = 1f;
		}
	}

	protected override void Start()
	{
	}

	public static RenderTexture ResizeRenderTexture(RenderTexture source, int newWidth, int newHeight, FilterMode filter)
	{
		source.filterMode = filter;
		RenderTexture renderTexture = AssetManager.Instance.NewRenderTexture("TextureProcessPROCoroutine", newWidth, newHeight, 0, source.format, RenderTextureReadWrite.Linear);
		renderTexture.name = "Resized Render Texture..." + Time.frameCount;
		renderTexture.filterMode = FilterMode.Point;
		RenderTexture.active = renderTexture;
		Graphics.Blit(source, renderTexture);
		return renderTexture;
	}

	protected override IEnumerator workerMethod()
	{
		TextureMerge textureMerge = _generator.textureMerge;
		textureMerge.RefreshMaterials();
		if (textureMerge == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("TextureMerge is null!");
			}
			yield return null;
		}
		for (int atlasIndex = _avatarData.generatedMaterials.materials.Count - 1; atlasIndex >= 0; atlasIndex--)
		{
			AvatarData.GeneratedMaterial generatedMaterial = _avatarData.generatedMaterials.materials.get_Item(atlasIndex);
			int num = 0;
			for (int i = 0; i < generatedMaterial.materialFragments.Count; i++)
			{
				if (!generatedMaterial.materialFragments.get_Item(i).isRectShared)
				{
					num++;
					num += generatedMaterial.materialFragments.get_Item(i).overlays.Length;
				}
			}
			textureMerge.EnsureCapacity(num);
			SlotData slotData = generatedMaterial.materialFragments.get_Item(0).slotData;
			resultingTextures = new Texture[slotData.material.channels.Length];
			for (int textureType = slotData.material.channels.Length - 1; textureType >= 0; textureType--)
			{
				switch (slotData.material.channels[textureType].channelType)
				{
				case AvatarMaterial.ChannelType.Texture:
				case AvatarMaterial.ChannelType.NormalMap:
				case AvatarMaterial.ChannelType.DiffuseTexture:
				case AvatarMaterial.ChannelType.DetailNormalMap:
				{
					textureMerge.Reset();
					for (int n = 0; n < generatedMaterial.materialFragments.Count; n++)
					{
						textureMerge.SetupModule(generatedMaterial, n, textureType);
					}
					int num2;
					int num3;
					if (generatedMaterial.materialFragments.get_Item(0).baseOverlay.toAtlas.Length > textureType && generatedMaterial.materialFragments.get_Item(0).baseOverlay.toAtlas[textureType])
					{
						Texture texture = generatedMaterial.materialFragments.get_Item(0).baseOverlay.textureList[textureType];
						num2 = texture.width;
						num3 = texture.height;
						if (num2 == 0 || num3 == 0)
						{
							break;
						}
						float num4 = ((slotData.material.channels[textureType].DownSample == 0) ? 1f : (1f / (float)slotData.material.channels[textureType].DownSample));
						destinationTexture = AssetManager.Instance.NewRenderTexture("TextureProcessPROCoroutine", Mathf.CeilToInt((float)texture.width * _avatarData.atlasResolutionScale * num4), Mathf.CeilToInt((float)num3 * _avatarData.atlasResolutionScale * num4), 0, slotData.material.channels[textureType].textureFormat, RenderTextureReadWrite.Linear);
					}
					else
					{
						num2 = Mathf.CeilToInt(generatedMaterial.cropResolution.x);
						num3 = Mathf.CeilToInt(generatedMaterial.cropResolution.y);
						float num5 = ((slotData.material.channels[textureType].DownSample == 0) ? 1f : (1f / (float)slotData.material.channels[textureType].DownSample));
						destinationTexture = AssetManager.Instance.NewRenderTexture("TextureProcessPROCoroutine", Mathf.CeilToInt(generatedMaterial.cropResolution.x * _avatarData.atlasResolutionScale * num5), Mathf.CeilToInt(generatedMaterial.cropResolution.y * _avatarData.atlasResolutionScale * num5), 0, slotData.material.channels[textureType].textureFormat, RenderTextureReadWrite.Linear);
					}
					destinationTexture.filterMode = FilterMode.Point;
					destinationTexture.useMipMap = _generator.convertMipMaps && !_generator.convertRenderTexture;
					destinationTexture.name = slotData.material.name + " Chan " + textureType + " frame: " + Time.frameCount;
					AvatarMaterial.ChannelType channelType = slotData.material.channels[textureType].channelType;
					TextureWrapMode wrapMode = slotData.material.channels[textureType].wrapMode;
					textureMerge.DrawAllRects(background: (!slotData.material.MaskWithCurrentColor || (channelType != AvatarMaterial.ChannelType.DiffuseTexture && channelType != AvatarMaterial.ChannelType.Texture && channelType != AvatarMaterial.ChannelType.TintedTexture)) ? AvatarMaterial.GetBackgroundColor(slotData.material.channels[textureType].channelType) : (slotData.material.maskMultiplier * textureMerge.camBackgroundColor), target: destinationTexture, width: num2, height: num3, sharperFitTextures: _generator.SharperFitTextures);
					textureMerge.PostProcess(destinationTexture, slotData.material.channels[textureType].channelType);
					if (_generator.convertRenderTexture || slotData.material.channels[textureType].ConvertRenderTexture)
					{
						if (!fastPath)
						{
							yield return 25;
						}
						Texture2D tempTexture = AssetManager.Instance.NewTexture2D("TextureProcessPROCoroutine", destinationTexture.width, destinationTexture.height, TextureFormat.ARGB32, _generator.convertMipMaps, linear: true);
						tempTexture.name = "TextureProcessPROCoroutine_cs";
						int xblocks = destinationTexture.width / 512;
						int yblocks = destinationTexture.height / 512;
						if (xblocks == 0 || yblocks == 0 || fastPath)
						{
							RenderTexture.active = destinationTexture;
							tempTexture.ReadPixels(new Rect(0f, 0f, destinationTexture.width, destinationTexture.height), 0, 0, _generator.convertMipMaps);
							RenderTexture.active = null;
						}
						else if (IsOpenGL())
						{
							for (int x = 0; x < xblocks; x++)
							{
								for (int y = 0; y < yblocks; y++)
								{
									RenderTexture.active = destinationTexture;
									tempTexture.ReadPixels(new Rect(x * 512, y * 512, 512f, 512f), x * 512, y * 512, _generator.convertMipMaps);
									RenderTexture.active = null;
									yield return 8;
								}
							}
						}
						else
						{
							for (int x = 0; x < xblocks; x++)
							{
								for (int y = 0; y < yblocks; y++)
								{
									RenderTexture.active = destinationTexture;
									tempTexture.ReadPixels(new Rect(x * 512, destinationTexture.height - 512 - y * 512, 512f, 512f), x * 512, y * 512, _generator.convertMipMaps);
									RenderTexture.active = null;
									yield return 8;
								}
							}
						}
						resultingTextures[textureType] = tempTexture;
						RenderTexture.active = null;
						destinationTexture.Release();
						AssetManager.Instance.DestroyNewAsset(destinationTexture);
						if (!fastPath)
						{
							yield return 6;
						}
						tempTexture = resultingTextures[textureType] as Texture2D;
						tempTexture.Apply();
						tempTexture.wrapMode = wrapMode;
						tempTexture.anisoLevel = slotData.material.AnisoLevel;
						tempTexture.mipMapBias = slotData.material.MipMapBias;
						tempTexture.filterMode = slotData.material.MatFilterMode;
						if (slotData.material.channels[textureType].Compression != AvatarMaterial.CompressionSettings.None)
						{
							tempTexture.Compress(slotData.material.channels[textureType].Compression == AvatarMaterial.CompressionSettings.HighQuality);
						}
						resultingTextures[textureType] = tempTexture;
						if (!slotData.material.channels[textureType].NonShaderTexture)
						{
							generatedMaterial.material.SetTexture(slotData.material.channels[textureType].materialPropertyName, tempTexture);
						}
					}
					else
					{
						destinationTexture.anisoLevel = slotData.material.AnisoLevel;
						destinationTexture.mipMapBias = slotData.material.MipMapBias;
						destinationTexture.filterMode = slotData.material.MatFilterMode;
						destinationTexture.wrapMode = wrapMode;
						resultingTextures[textureType] = destinationTexture;
						if (!slotData.material.channels[textureType].NonShaderTexture)
						{
							generatedMaterial.material.SetTexture(slotData.material.channels[textureType].materialPropertyName, destinationTexture);
						}
					}
					break;
				}
				case AvatarMaterial.ChannelType.MaterialColor:
					if (!slotData.material.channels[textureType].NonShaderTexture)
					{
						generatedMaterial.material.SetColor(slotData.material.channels[textureType].materialPropertyName, generatedMaterial.materialFragments.get_Item(0).baseColor);
					}
					break;
				case AvatarMaterial.ChannelType.TintedTexture:
				{
					for (int j = 0; j < generatedMaterial.materialFragments.Count; j++)
					{
						AvatarData.MaterialFragment materialFragment = generatedMaterial.materialFragments.get_Item(j);
						if (materialFragment.isRectShared)
						{
							continue;
						}
						for (int k = 0; k < materialFragment.baseOverlay.textureList.Length; k++)
						{
							if (materialFragment.baseOverlay.textureList[k] != null)
							{
								if (!slotData.material.channels[textureType].NonShaderTexture)
								{
									generatedMaterial.material.SetTexture(slotData.material.channels[k].materialPropertyName, materialFragment.baseOverlay.textureList[k]);
								}
								if (k == 0)
								{
									generatedMaterial.material.color = materialFragment.baseColor;
								}
							}
						}
						AvatarData.textureData[] overlays = materialFragment.overlays;
						foreach (AvatarData.textureData textureData in overlays)
						{
							if (generatedMaterial.textureNameList != null)
							{
								continue;
							}
							for (int m = 0; m < textureData.textureList.Length; m++)
							{
								if (textureData.textureList[m] != null && !slotData.material.channels[textureType].NonShaderTexture)
								{
									generatedMaterial.material.SetTexture(slotData.material.channels[m].materialPropertyName, textureData.textureList[m]);
								}
							}
						}
					}
					break;
				}
				}
			}
			generatedMaterial.resultingAtlasList = resultingTextures;
		}
	}

	private bool IsOpenGL()
	{
		return SystemInfo.graphicsDeviceVersion.StartsWith("OpenGL");
	}

	protected override void Stop()
	{
	}
}

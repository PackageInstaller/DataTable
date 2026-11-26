using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class TextureProcessPRO
{
	private AvatarData _avatarData;

	private RenderTexture destinationTexture;

	private Texture[] resultingTextures;

	private GeneratorBase _generator;

	private bool fastPath;

	public bool SupportsRTToTexture2D => (CopyTextureSupport.RTToTexture & SystemInfo.copyTextureSupport) == CopyTextureSupport.RTToTexture;

	public static RenderTexture ResizeRenderTexture(RenderTexture source, int newWidth, int newHeight, FilterMode filter)
	{
		source.filterMode = filter;
		RenderTexture renderTexture = AssetManager.Instance.NewRenderTexture("TextureProcessPro", newWidth, newHeight, 0, source.format, RenderTextureReadWrite.Linear);
		renderTexture.filterMode = FilterMode.Point;
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = renderTexture;
		Graphics.Blit(source, renderTexture);
		RenderTexture.active = active;
		return renderTexture;
	}

	public void ProcessTexture(AvatarData avatarData, GeneratorBase generator)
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
		TextureMerge textureMerge = _generator.textureMerge;
		textureMerge.RefreshMaterials();
		if (textureMerge == null && Debug.isDebugBuild)
		{
			Debug.LogError("TextureMerge is null!");
		}
		try
		{
			for (int num = _avatarData.generatedMaterials.materials.Count - 1; num >= 0; num--)
			{
				AvatarData.GeneratedMaterial generatedMaterial = _avatarData.generatedMaterials.materials.get_Item(num);
				int num2 = 0;
				for (int i = 0; i < generatedMaterial.materialFragments.Count; i++)
				{
					if (!generatedMaterial.materialFragments.get_Item(i).isRectShared && !generatedMaterial.materialFragments.get_Item(i).isNoTextures)
					{
						num2++;
						num2 += generatedMaterial.materialFragments.get_Item(i).overlays.Length;
					}
				}
				textureMerge.EnsureCapacity(num2);
				SlotData slotData = generatedMaterial.materialFragments.get_Item(0).slotData;
				resultingTextures = new Texture[slotData.material.channels.Length];
				for (int num3 = slotData.material.channels.Length - 1; num3 >= 0; num3--)
				{
					switch (slotData.material.channels[num3].channelType)
					{
					case AvatarMaterial.ChannelType.Texture:
					case AvatarMaterial.ChannelType.NormalMap:
					case AvatarMaterial.ChannelType.DiffuseTexture:
					case AvatarMaterial.ChannelType.DetailNormalMap:
					{
						bool flag = SupportsRTToTexture2D && fastPath;
						textureMerge.Reset();
						for (int n = 0; n < generatedMaterial.materialFragments.Count; n++)
						{
							textureMerge.SetupModule(generatedMaterial, n, num3);
						}
						num2 = 0;
						int num4 = 0;
						int num5 = 0;
						if (generatedMaterial.materialFragments.get_Item(0).baseOverlay.toAtlas.Length > num3 && generatedMaterial.materialFragments.get_Item(0).baseOverlay.toAtlas[num3])
						{
							Texture texture = generatedMaterial.materialFragments.get_Item(0).baseOverlay.textureList[num3];
							num4 = texture.width;
							num5 = texture.height;
							if (num4 == 0 || num5 == 0)
							{
								break;
							}
							float num6 = ((slotData.material.channels[num3].DownSample == 0) ? 1f : (1f / (float)slotData.material.channels[num3].DownSample));
							destinationTexture = AssetManager.Instance.NewRenderTexture("TextureProcessPro", Mathf.CeilToInt((float)texture.width * _avatarData.atlasResolutionScale * num6), Mathf.CeilToInt((float)num5 * _avatarData.atlasResolutionScale * num6), 0, slotData.material.channels[num3].textureFormat, RenderTextureReadWrite.Linear);
						}
						else
						{
							num4 = Mathf.CeilToInt(generatedMaterial.cropResolution.x);
							num5 = Mathf.CeilToInt(generatedMaterial.cropResolution.y);
							float num7 = ((slotData.material.channels[num3].DownSample == 0) ? 1f : (1f / (float)slotData.material.channels[num3].DownSample));
							destinationTexture = AssetManager.Instance.NewRenderTexture("TextureProcessPro", Mathf.CeilToInt(generatedMaterial.cropResolution.x * _avatarData.atlasResolutionScale * num7), Mathf.CeilToInt(generatedMaterial.cropResolution.y * _avatarData.atlasResolutionScale * num7), 0, slotData.material.channels[num3].textureFormat, RenderTextureReadWrite.Linear);
						}
						destinationTexture.filterMode = FilterMode.Point;
						destinationTexture.useMipMap = _generator.convertMipMaps & flag;
						destinationTexture.name = slotData.material.name + " Chan " + num3 + " frame: " + Time.frameCount;
						AvatarMaterial.ChannelType channelType = slotData.material.channels[num3].channelType;
						TextureWrapMode wrapMode = slotData.material.channels[num3].wrapMode;
						textureMerge.DrawAllRects(background: (!slotData.material.MaskWithCurrentColor || (channelType != AvatarMaterial.ChannelType.DiffuseTexture && channelType != AvatarMaterial.ChannelType.Texture && channelType != AvatarMaterial.ChannelType.TintedTexture)) ? AvatarMaterial.GetBackgroundColor(slotData.material.channels[num3].channelType) : (slotData.material.maskMultiplier * textureMerge.camBackgroundColor), target: destinationTexture, width: num4, height: num5, sharperFitTextures: _generator.SharperFitTextures);
						textureMerge.PostProcess(destinationTexture, slotData.material.channels[num3].channelType);
						if (_generator.convertRenderTexture || slotData.material.channels[num3].ConvertRenderTexture)
						{
							if (flag)
							{
								Texture2D texture2D = AssetManager.Instance.NewTexture2D("TextureProcessPro", destinationTexture.width, destinationTexture.height, TextureFormat.ARGB32, _generator.convertMipMaps, linear: true);
								texture2D.name = "TextureProcessPro_cs";
								Graphics.CopyTexture(destinationTexture, texture2D);
								destinationTexture.Release();
								AssetManager.Instance.DestroyNewAsset(destinationTexture);
								texture2D.wrapMode = wrapMode;
								texture2D.anisoLevel = slotData.material.AnisoLevel;
								texture2D.mipMapBias = slotData.material.MipMapBias;
								texture2D.filterMode = slotData.material.MatFilterMode;
								resultingTextures[num3] = texture2D;
								if (!slotData.material.channels[num3].NonShaderTexture)
								{
									if (generatedMaterial.avatarMaterial.translateSRP)
									{
										generatedMaterial.material.SetTexture(AvatarUtils.TranslatedSRPTextureName(slotData.material.channels[num3].materialPropertyName), texture2D);
									}
									else
									{
										generatedMaterial.material.SetTexture(slotData.material.channels[num3].materialPropertyName, texture2D);
									}
								}
								break;
							}
							Texture2D texture2D2 = AssetManager.Instance.NewTexture2D("TextureProcessPro", destinationTexture.width, destinationTexture.height, TextureFormat.ARGB32, _generator.convertMipMaps, linear: true);
							texture2D2.name = "TextureProcessPro_cs";
							RenderTexture.active = destinationTexture;
							texture2D2.ReadPixels(new Rect(0f, 0f, destinationTexture.width, destinationTexture.height), 0, 0, _generator.convertMipMaps);
							RenderTexture.active = null;
							destinationTexture.Release();
							AssetManager.Instance.DestroyNewAsset(destinationTexture);
							texture2D2.Apply();
							texture2D2.wrapMode = wrapMode;
							texture2D2.anisoLevel = slotData.material.AnisoLevel;
							texture2D2.mipMapBias = slotData.material.MipMapBias;
							texture2D2.filterMode = slotData.material.MatFilterMode;
							resultingTextures[num3] = texture2D2;
							if (!slotData.material.channels[num3].NonShaderTexture)
							{
								if (generatedMaterial.avatarMaterial.translateSRP)
								{
									generatedMaterial.material.SetTexture(AvatarUtils.TranslatedSRPTextureName(slotData.material.channels[num3].materialPropertyName), texture2D2);
								}
								else
								{
									generatedMaterial.material.SetTexture(slotData.material.channels[num3].materialPropertyName, texture2D2);
								}
								generatedMaterial.material.SetTexture(AvatarUtils.TranslatedSRPTextureName(slotData.material.channels[num3].materialPropertyName), texture2D2);
							}
							break;
						}
						destinationTexture.anisoLevel = slotData.material.AnisoLevel;
						destinationTexture.mipMapBias = slotData.material.MipMapBias;
						destinationTexture.filterMode = slotData.material.MatFilterMode;
						destinationTexture.wrapMode = wrapMode;
						resultingTextures[num3] = destinationTexture;
						if (!slotData.material.channels[num3].NonShaderTexture)
						{
							if (generatedMaterial.avatarMaterial.translateSRP)
							{
								generatedMaterial.material.SetTexture(AvatarUtils.TranslatedSRPTextureName(slotData.material.channels[num3].materialPropertyName), destinationTexture);
							}
							else
							{
								generatedMaterial.material.SetTexture(slotData.material.channels[num3].materialPropertyName, destinationTexture);
							}
						}
						break;
					}
					case AvatarMaterial.ChannelType.MaterialColor:
						if (!slotData.material.channels[num3].NonShaderTexture)
						{
							generatedMaterial.material.SetColor(slotData.material.channels[num3].materialPropertyName, generatedMaterial.materialFragments.get_Item(0).baseColor);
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
								if (!(materialFragment.baseOverlay.textureList[k] != null))
								{
									continue;
								}
								if (!slotData.material.channels[num3].NonShaderTexture)
								{
									if (generatedMaterial.avatarMaterial.translateSRP)
									{
										generatedMaterial.material.SetTexture(AvatarUtils.TranslatedSRPTextureName(slotData.material.channels[k].materialPropertyName), materialFragment.baseOverlay.textureList[k]);
									}
									else
									{
										generatedMaterial.material.SetTexture(slotData.material.channels[k].materialPropertyName, materialFragment.baseOverlay.textureList[k]);
									}
								}
								if (k == 0)
								{
									generatedMaterial.material.color = materialFragment.baseColor;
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
									if (textureData.textureList[m] != null && !slotData.material.channels[num3].NonShaderTexture)
									{
										if (generatedMaterial.avatarMaterial.translateSRP)
										{
											generatedMaterial.material.SetTexture(AvatarUtils.TranslatedSRPTextureName(slotData.material.channels[m].materialPropertyName), textureData.textureList[m]);
										}
										else
										{
											generatedMaterial.material.SetTexture(slotData.material.channels[m].materialPropertyName, textureData.textureList[m]);
										}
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
		finally
		{
			RenderTexture.active = null;
		}
	}

	private bool IsOpenGL()
	{
		return SystemInfo.graphicsDeviceVersion.StartsWith("OpenGL");
	}
}

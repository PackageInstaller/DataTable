using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[ExecuteInEditMode]
[CreateAssetMenu(menuName = "CreateCustomAsset/角色/Rendering/TextureMerge")]
public class TextureMerge : ScriptableObject
{
	public struct TextureMergeRect
	{
		public Material mat;

		public Texture tex;

		public Rect rect;

		public bool transform;

		public float rotation;

		public Vector3 scale;

		public Vector3 position;
	}

	public Material material;

	public Shader normalShader;

	public Shader diffuseShader;

	public Shader dataShader;

	public Shader cutoutShader;

	public Shader detailNormalShader;

	private Vector2 pivotPoint;

	[NonSerialized]
	public Color camBackgroundColor = new Color(0f, 0f, 0f, 0f);

	public List<AvatarPostProcess> diffusePostProcesses = new List<AvatarPostProcess>();

	public List<AvatarPostProcess> normalPostProcesses = new List<AvatarPostProcess>();

	public List<AvatarPostProcess> dataPostProcesses = new List<AvatarPostProcess>();

	public List<AvatarPostProcess> detailNormalPostProcesses = new List<AvatarPostProcess>();

	private int textureMergeRectCount;

	private TextureMergeRect[] textureMergeRects;

	private Rect atlasRect;

	private Vector2 resolutionScale;

	private int height;

	public void RefreshMaterials()
	{
		if (textureMergeRects == null)
		{
			return;
		}
		for (int i = 0; i < textureMergeRects.Length; i++)
		{
			if (textureMergeRects[i].mat == null)
			{
				textureMergeRects[i].mat = AssetManager.Instance.NewMaterial("TextureMerge RefreshMaterials", material);
			}
		}
	}

	public void DrawAllRects(RenderTexture target, int width, int height, Color background = default(Color), bool sharperFitTextures = true)
	{
		if (textureMergeRects != null)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = target;
			GL.Clear(clearDepth: true, clearColor: true, background);
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, width, height, 0f);
			for (int i = 0; i < textureMergeRectCount; i++)
			{
				DrawRect(ref textureMergeRects[i], sharperFitTextures);
			}
			GL.PopMatrix();
			RenderTexture.active = active;
		}
	}

	public static void RotateAroundPivot(float angle, Vector2 pivotPoint)
	{
		GL.MultMatrix(Matrix4x4.TRS(pivotPoint, Quaternion.Euler(0f, 0f, angle), Vector3.one) * Matrix4x4.TRS(-pivotPoint, Quaternion.identity, Vector3.one));
	}

	private void DrawRect(ref TextureMergeRect tr, bool sharperFitTextures)
	{
		if (!(tr.tex == null))
		{
			if (tr.transform)
			{
				GL.PushMatrix();
				pivotPoint.Set(tr.rect.x + tr.rect.width / 2f, tr.rect.y + tr.rect.height / 2f);
				GL.MultMatrix(Matrix4x4.TRS(pivotPoint, Quaternion.Euler(0f, 0f, tr.rotation), tr.scale) * Matrix4x4.TRS(-pivotPoint, Quaternion.identity, Vector3.one));
			}
			if (sharperFitTextures)
			{
				tr.tex.mipMapBias = -1f;
			}
			else
			{
				tr.tex.mipMapBias = 0f;
			}
			Graphics.DrawTexture(tr.rect, tr.tex, tr.mat);
			if (tr.transform)
			{
				GL.PopMatrix();
			}
		}
	}

	public void PostProcess(RenderTexture destination, AvatarMaterial.ChannelType channelType)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(destination.width, destination.height, 0, destination.format, RenderTextureReadWrite.Linear);
		switch (channelType)
		{
		case AvatarMaterial.ChannelType.NormalMap:
			foreach (AvatarPostProcess normalPostProcess in normalPostProcesses)
			{
				Graphics.Blit(destination, temporary);
				normalPostProcess.Process(temporary, destination);
			}
			break;
		case AvatarMaterial.ChannelType.Texture:
			foreach (AvatarPostProcess dataPostProcess in dataPostProcesses)
			{
				Graphics.Blit(destination, temporary);
				dataPostProcess.Process(temporary, destination);
			}
			break;
		case AvatarMaterial.ChannelType.DiffuseTexture:
			foreach (AvatarPostProcess diffusePostProcess in diffusePostProcesses)
			{
				Graphics.Blit(destination, temporary);
				diffusePostProcess.Process(temporary, destination);
			}
			break;
		case AvatarMaterial.ChannelType.DetailNormalMap:
			foreach (AvatarPostProcess detailNormalPostProcess in detailNormalPostProcesses)
			{
				Graphics.Blit(destination, temporary);
				detailNormalPostProcess.Process(temporary, destination);
			}
			break;
		}
		RenderTexture.active = null;
		RenderTexture.ReleaseTemporary(temporary);
	}

	public void Reset()
	{
		textureMergeRectCount = 0;
	}

	internal void EnsureCapacity(int moduleCount)
	{
		if (textureMergeRects != null && textureMergeRects.Length > moduleCount)
		{
			return;
		}
		TextureMergeRect[] array = textureMergeRects;
		int num;
		for (num = 100; num < moduleCount; num *= 2)
		{
		}
		textureMergeRects = new TextureMergeRect[num];
		int i = 0;
		if (array != null)
		{
			for (i = 0; i < array.Length; i++)
			{
				textureMergeRects[i].mat = array[i].mat;
			}
		}
		for (; i < num; i++)
		{
			textureMergeRects[i].mat = AssetManager.Instance.NewMaterial("TextureMerge EnsureCapacity", material);
		}
	}

	private void SetupMaterial(ref TextureMergeRect textureMergeRect, AvatarData.MaterialFragment source, int textureType)
	{
		if (!source.isNoTextures)
		{
			camBackgroundColor = source.GetMultiplier(0, textureType);
			camBackgroundColor.a = 0f;
			textureMergeRect.tex = source.baseOverlay.textureList[textureType];
			switch (source.slotData.material.channels[textureType].channelType)
			{
			case AvatarMaterial.ChannelType.NormalMap:
				textureMergeRect.mat.shader = normalShader;
				break;
			case AvatarMaterial.ChannelType.Texture:
				textureMergeRect.mat.shader = dataShader;
				break;
			case AvatarMaterial.ChannelType.DiffuseTexture:
				textureMergeRect.mat.shader = diffuseShader;
				break;
			case AvatarMaterial.ChannelType.DetailNormalMap:
				textureMergeRect.mat.shader = detailNormalShader;
				break;
			}
			textureMergeRect.mat.SetTexture("_MainTex", source.baseOverlay.textureList[textureType]);
		}
	}

	public void SetupModule(AvatarData.MaterialFragment source, int textureType)
	{
		if (!source.isNoTextures)
		{
			if (source.baseOverlay.toAtlas.Length > textureType && source.baseOverlay.toAtlas[textureType])
			{
				textureMergeRects[textureMergeRectCount].rect = new Rect(0f, 0f, source.baseOverlay.textureList[textureType].width, source.baseOverlay.textureList[textureType].height);
			}
			else
			{
				textureMergeRects[textureMergeRectCount].rect = source.atlasRegion;
				textureMergeRects[textureMergeRectCount].rect.y = (float)height - textureMergeRects[textureMergeRectCount].rect.y - textureMergeRects[textureMergeRectCount].rect.height;
			}
			atlasRect = textureMergeRects[textureMergeRectCount].rect;
			SetupMaterial(ref textureMergeRects[textureMergeRectCount], source, textureType);
		}
		textureMergeRectCount++;
	}

	public void SetupModule(AvatarData.GeneratedMaterial atlas, int idx, int textureType)
	{
		AvatarData.MaterialFragment materialFragment = atlas.materialFragments.get_Item(idx);
		if (materialFragment.isRectShared)
		{
			return;
		}
		height = Mathf.FloorToInt(atlas.cropResolution.y);
		SetupModule(materialFragment, textureType);
		resolutionScale = atlas.resolutionScale * materialFragment.slotData.overlayScale;
		if (materialFragment.overlays != null)
		{
			for (int i = 0; i < materialFragment.overlays.Length; i++)
			{
				SetupOverlay(materialFragment, i, textureType);
			}
		}
	}

	private void SetupOverlay(AvatarData.MaterialFragment source, int OverlayIndex, int textureType)
	{
		if (source.overlays[OverlayIndex] != null && !(source.overlays[OverlayIndex].textureList[textureType] == null) && !source.isNoTextures)
		{
			Rect overlayRect = ((source.rects[OverlayIndex].width == 0f) ? atlasRect : new Rect(atlasRect.xMin + source.rects[OverlayIndex].x * resolutionScale.x, atlasRect.yMax - source.rects[OverlayIndex].y * resolutionScale.y - source.rects[OverlayIndex].height * resolutionScale.y, source.rects[OverlayIndex].width * resolutionScale.x, source.rects[OverlayIndex].height * resolutionScale.y));
			SetupMaterial(ref textureMergeRects[textureMergeRectCount], source, OverlayIndex, ref overlayRect, textureType);
			if (source.overlayData[OverlayIndex + 1].instanceTransformed)
			{
				OverlayData overlayData = source.overlayData[OverlayIndex + 1];
				textureMergeRects[textureMergeRectCount].transform = true;
				textureMergeRects[textureMergeRectCount].rotation = overlayData.Rotation;
				textureMergeRects[textureMergeRectCount].scale = overlayData.Scale;
			}
			else
			{
				textureMergeRects[textureMergeRectCount].transform = false;
			}
			textureMergeRectCount++;
		}
	}

	private void SetupMaterial(ref TextureMergeRect textureMergeRect, AvatarData.MaterialFragment source, int i2, ref Rect overlayRect, int textureType)
	{
		textureMergeRect.rect = overlayRect;
		textureMergeRect.tex = source.overlays[i2].textureList[textureType];
		if (source.overlays[i2].overlayType == OverlayDataAsset.OverlayType.Normal)
		{
			switch (source.slotData.material.channels[textureType].channelType)
			{
			case AvatarMaterial.ChannelType.NormalMap:
				textureMergeRect.mat.shader = normalShader;
				break;
			case AvatarMaterial.ChannelType.Texture:
				textureMergeRect.mat.shader = dataShader;
				break;
			case AvatarMaterial.ChannelType.DiffuseTexture:
				textureMergeRect.mat.shader = diffuseShader;
				break;
			case AvatarMaterial.ChannelType.DetailNormalMap:
				textureMergeRect.mat.shader = detailNormalShader;
				break;
			}
			textureMergeRect.mat.SetTexture("_MainTex", source.overlays[i2].textureList[textureType]);
			textureMergeRect.mat.SetTexture("_ExtraTex", source.overlays[i2].alphaTexture);
			textureMergeRect.mat.SetColor("_Color", source.GetMultiplier(i2 + 1, textureType));
			textureMergeRect.mat.SetColor("_AdditiveColor", source.GetAdditive(i2 + 1, textureType));
		}
		else
		{
			textureMergeRect.mat.shader = cutoutShader;
		}
	}
}

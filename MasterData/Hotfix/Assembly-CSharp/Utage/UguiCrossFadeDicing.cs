using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiCrossFadeDicing")]
public class UguiCrossFadeDicing : UguiCrossFadeRawImage
{
	protected DicingTextureData fadePatternData;

	public unsafe override Graphic Target
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xEE*/;
		}
	}

	internal void CrossFade(DicingTextureData fadePatternData, Texture fadeTexture, float time, Action onComplete)
	{
		this.fadePatternData = fadePatternData;
		Target.SetAllDirty();
		CrossFade(fadeTexture, time, onComplete);
	}

	public override void RebuildVertex(VertexHelper vh)
	{
		if (fadePatternData == null)
		{
			return;
		}
		vh.Clear();
		Rect pixelAdjustedRect = Target.GetPixelAdjustedRect();
		Color color = Target.color;
		DicingImage dicingImage = Target as DicingImage;
		float num = pixelAdjustedRect.width / (float)fadePatternData.Width;
		float num2 = pixelAdjustedRect.height / (float)fadePatternData.Height;
		int num3 = 0;
		List<DicingTextureData.QuadVerts> verts = dicingImage.GetVerts(dicingImage.PatternData);
		List<DicingTextureData.QuadVerts> verts2 = dicingImage.GetVerts(fadePatternData);
		int num4 = verts.Count;
		if (num4 != verts2.Count)
		{
			num4 = Mathf.Min(num4, verts2.Count);
			Debug.LogError($"Not equal texture size {dicingImage.PatternData.Name} and {fadePatternData.Name}");
		}
		for (int i = 0; i < num4; i++)
		{
			DicingTextureData.QuadVerts quadVerts = verts.get_Item(i);
			DicingTextureData.QuadVerts quadVerts2 = verts2.get_Item(i);
			if (!dicingImage.SkipTransParentCell || !quadVerts.isAllTransparent || !quadVerts2.isAllTransparent)
			{
				Vector4 vector = new Vector4(pixelAdjustedRect.x + num * quadVerts.v.x, pixelAdjustedRect.y + num2 * quadVerts.v.y, pixelAdjustedRect.x + num * quadVerts.v.z, pixelAdjustedRect.y + num2 * quadVerts.v.w);
				Rect uvRect = quadVerts.uvRect;
				Rect uvRect2 = quadVerts2.uvRect;
				vh.AddVert(new Vector3(vector.x, vector.y), color, new Vector2(uvRect.xMin, uvRect.yMin), new Vector2(uvRect2.xMin, uvRect2.yMin), Vector3.zero, Vector4.zero);
				vh.AddVert(new Vector3(vector.x, vector.w), color, new Vector2(uvRect.xMin, uvRect.yMax), new Vector2(uvRect2.xMin, uvRect2.yMax), Vector3.zero, Vector4.zero);
				vh.AddVert(new Vector3(vector.z, vector.w), color, new Vector2(uvRect.xMax, uvRect.yMax), new Vector2(uvRect2.xMax, uvRect2.yMax), Vector3.zero, Vector4.zero);
				vh.AddVert(new Vector3(vector.z, vector.y), color, new Vector2(uvRect.xMax, uvRect.yMin), new Vector2(uvRect2.xMax, uvRect2.yMin), Vector3.zero, Vector4.zero);
				vh.AddTriangle(num3, num3 + 1, num3 + 2);
				vh.AddTriangle(num3 + 2, num3 + 3, num3);
				num3 += 4;
			}
		}
	}
}

using UnityEngine.Sprites;

namespace UnityEngine.UI;

[AddComponentMenu("UI/UIMaskImage")]
public class UIMaskImage : Image
{
	protected override void OnPopulateMesh(VertexHelper p1)
	{
		if (overrideSprite == null)
		{
			base.OnPopulateMesh(p1);
		}
		else if (type == Type.Simple)
		{
			GenerateSimpleSprite(p1, preserveAspect);
		}
		else
		{
			base.OnPopulateMesh(p1);
		}
	}

	private void GenerateSimpleSprite(VertexHelper p1, bool p2)
	{
		Vector4 drawingDimensions = GetDrawingDimensions(p2);
		Vector4 vector = ((overrideSprite != null) ? DataUtility.GetOuterUV(overrideSprite) : Vector4.zero);
		Color color = this.color;
		p1.Clear();
		p1.AddVert(new Vector3(drawingDimensions.x, drawingDimensions.y), color, new Vector2(vector.x, vector.y), new Vector2(0f, 0f), Vector3.zero, Vector4.zero);
		p1.AddVert(new Vector3(drawingDimensions.x, drawingDimensions.w), color, new Vector2(vector.x, vector.w), new Vector2(0f, 1f), Vector3.zero, Vector4.zero);
		p1.AddVert(new Vector3(drawingDimensions.z, drawingDimensions.w), color, new Vector2(vector.z, vector.w), new Vector2(1f, 1f), Vector3.zero, Vector4.zero);
		p1.AddVert(new Vector3(drawingDimensions.z, drawingDimensions.y), color, new Vector2(vector.z, vector.y), new Vector2(1f, 0f), Vector3.zero, Vector4.zero);
		p1.AddTriangle(0, 1, 2);
		p1.AddTriangle(2, 3, 0);
	}

	private new Vector4 GetDrawingDimensions(bool p1)
	{
		Vector2 vector = ((overrideSprite == null) ? Vector2.zero : new Vector2(overrideSprite.rect.width, overrideSprite.rect.height));
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		Vector4 vector2 = new Vector4(0f, 0f, 1f, 1f);
		if (p1 && vector.sqrMagnitude > 0f)
		{
			Vector4 vector3 = ((overrideSprite == null) ? Vector4.zero : DataUtility.GetPadding(overrideSprite));
			int num = Mathf.RoundToInt(vector.x);
			int num2 = Mathf.RoundToInt(vector.y);
			vector2 = new Vector4(vector3.x / (float)num, vector3.y / (float)num2, ((float)num - vector3.z) / (float)num, ((float)num2 - vector3.w) / (float)num2);
			float num3 = vector.x / vector.y;
			float num4 = pixelAdjustedRect.width / pixelAdjustedRect.height;
			if (num3 > num4)
			{
				float height = pixelAdjustedRect.height;
				pixelAdjustedRect.height = pixelAdjustedRect.width * (1f / num3);
				pixelAdjustedRect.y += (height - pixelAdjustedRect.height) * rectTransform.pivot.y;
			}
			else
			{
				float width = pixelAdjustedRect.width;
				pixelAdjustedRect.width = pixelAdjustedRect.height * num3;
				pixelAdjustedRect.x += (width - pixelAdjustedRect.width) * rectTransform.pivot.x;
			}
		}
		return new Vector4(pixelAdjustedRect.x + pixelAdjustedRect.width * vector2.x, pixelAdjustedRect.y + pixelAdjustedRect.height * vector2.y, pixelAdjustedRect.x + pixelAdjustedRect.width * vector2.z, pixelAdjustedRect.y + pixelAdjustedRect.height * vector2.w);
	}
}

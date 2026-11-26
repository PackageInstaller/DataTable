using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using UnityEngine;

namespace Framework.UI.LGui.Runtime.Utility;

public class AttributeGraph : MonoBehaviour
{
	private Texture2D texture;

	private float width = 256f;

	private float height = 256f;

	public Color m_color;

	public float[] pos = new float[6];

	private void Awake()
	{
		RectTransform rectTransform = GetComponent<LImage>().rectTransform;
		width = rectTransform.rect.width;
		height = rectTransform.rect.height;
		m_color = Color.cyan;
		texture = AssetManager.Instance.NewTexture2D("AttributeGraph", (int)width, (int)height);
		GetComponent<LImage>().sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
	}

	private void OnDestroy()
	{
		AssetManager.Instance.DestroyNewAsset(texture);
		texture = null;
	}

	public void ReBuildGraph(float[] pos)
	{
		this.pos = pos;
		DrawGraph(pos);
	}

	private void DrawGraph(float[] attributes)
	{
		List<Vector2> list = new List<Vector2>();
		float num = 360f / (float)attributes.Length;
		float num2 = 90f;
		float num3 = Mathf.Min(width, height) / 2f * 0.95f;
		Vector2 vector = new Vector2(width / 2f, height / 2f);
		for (int i = 0; i < attributes.Length; i++)
		{
			float num4 = Mathf.Clamp(attributes[i], 0f, 1f);
			float f = (num2 - (float)i * num) * (MathF.PI / 180f);
			list.Add(vector + new Vector2(Mathf.Cos(f) * num3 * num4, Mathf.Sin(f) * num3 * num4));
		}
		FillPolygon(list);
		texture.Apply();
	}

	private void FillPolygon(List<Vector2> points)
	{
		for (int i = 0; (float)i < height; i++)
		{
			for (int j = 0; (float)j < width; j++)
			{
				texture.SetPixel(j, i, Color.clear);
			}
		}
		for (int k = 0; (float)k < height; k++)
		{
			List<int> list = new List<int>();
			int index = points.Count - 1;
			for (int l = 0; l < points.Count; l++)
			{
				if ((points.get_Item(l).y < (float)k && points.get_Item(index).y >= (float)k) || (points.get_Item(index).y < (float)k && points.get_Item(l).y >= (float)k))
				{
					list.Add((int)(points.get_Item(l).x + ((float)k - points.get_Item(l).y) / (points.get_Item(index).y - points.get_Item(l).y) * (points.get_Item(index).x - points.get_Item(l).x)));
				}
				index = l;
			}
			if (list.Count > 1)
			{
				list.Sort();
			}
			for (int m = 0; m < list.Count && !((float)list.get_Item(m) >= width); m += 2)
			{
				if (list.get_Item(m + 1) > 0)
				{
					if (list.get_Item(m) < 0)
					{
						list.set_Item(m, 0);
					}
					if ((float)list.get_Item(m + 1) > width)
					{
						list.set_Item(m + 1, (int)width);
					}
					for (int n = list.get_Item(m); n < list.get_Item(m + 1); n++)
					{
						texture.SetPixel(n, k, m_color);
					}
				}
			}
		}
	}
}

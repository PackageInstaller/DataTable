using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LMeshCutImage : LMeshImage
{
	public RectTransform cutRectTransform;

	[SerializeField]
	private Vector3[] newVerts;

	[SerializeField]
	private Vector2[] newUVs;

	public void DoCutVerts()
	{
		if (cutRectTransform == null)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		Rect rect = cutRectTransform.rect;
		if (rawSpriteSize.Equals(Vector2.zero) && mesh != null)
		{
			rawSpriteSize = new Vector2(mesh.bounds.size.x + 1f, mesh.bounds.size.y + 1f);
		}
		rect.x = cutRectTransform.localPosition.x + rawSpriteSize.x / 2f;
		rect.y = cutRectTransform.localPosition.y + rawSpriteSize.y / 2f;
		float num = rect.x - rect.width / 2f;
		float num2 = rect.x + rect.width / 2f;
		float num3 = rect.y - rect.height / 2f;
		float num4 = rect.y + rect.height / 2f;
		Vector3[] array;
		Vector2[] array2;
		if (mesh != null)
		{
			array = mesh.vertices;
			array2 = mesh.uv;
		}
		else
		{
			array = new Vector3[4]
			{
				new Vector3(0f, 0f),
				new Vector3(0f, rawSpriteSize.y),
				new Vector3(rawSpriteSize.x, rawSpriteSize.y),
				new Vector3(rawSpriteSize.x, 0f)
			};
			array2 = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			};
		}
		for (int i = 0; i < array.Length / 4; i++)
		{
			int num5 = 4 * i;
			Vector3[] array3 = new Vector3[4]
			{
				array[num5],
				array[num5 + 1],
				array[num5 + 2],
				array[num5 + 3]
			};
			Vector2[] array4 = new Vector2[4]
			{
				array2[num5],
				array2[num5 + 1],
				array2[num5 + 2],
				array2[num5 + 3]
			};
			float x = array3[0].x;
			float x2 = array3[2].x;
			float y = array3[0].y;
			float y2 = array3[2].y;
			float x3 = array4[0].x;
			float x4 = array4[2].x;
			float y3 = array4[0].y;
			_ = ref array4[2];
			float num6 = array3[2].x - array3[1].x;
			float num7 = array3[1].y - array3[0].y;
			float num8 = array4[2].x - array4[1].x;
			float num9 = (array4[1].y - array4[0].y) / num7;
			float num10 = num8 / num6;
			int num11 = 0;
			if (num2 > x && num < x2)
			{
				if (num4 > y && num4 < y2)
				{
					num11 += 2;
				}
				if (num3 > y && num3 < y2)
				{
					num11 += 8;
				}
			}
			if (num4 > y && num3 < y2)
			{
				if (num > x && num < x2)
				{
					num11++;
				}
				if (num2 > x && num2 < x2)
				{
					num11 += 4;
				}
			}
			if (num11 == 0)
			{
				for (int j = 0; j < 4; j++)
				{
					list.Add(array[num5 + j]);
					list2.Add(array2[num5 + j]);
				}
				continue;
			}
			if ((num11 & 1) == 1)
			{
				float num12 = math.max(y, num3);
				float num13 = math.min(y2, num4);
				float num14 = x;
				float num15 = num;
				float y4 = y3 + (num12 - y) * num9;
				float y5 = y3 + (num13 - y) * num9;
				float x5 = x3;
				float x6 = x3 + (num15 - num14) * num10;
				list.Add(new Vector3(num14, num12));
				list.Add(new Vector3(num14, num13));
				list.Add(new Vector3(num15, num13));
				list.Add(new Vector3(num15, num12));
				list2.Add(new Vector2(x5, y4));
				list2.Add(new Vector2(x5, y5));
				list2.Add(new Vector2(x6, y5));
				list2.Add(new Vector2(x6, y4));
			}
			if ((num11 & 2) == 2)
			{
				Vector3 item = new Vector3(x, num4);
				Vector2 item2 = new Vector2(x3, y3 + (num4 - y) * num9);
				Vector3 item3 = new Vector3(x2, num4);
				Vector2 item4 = new Vector2(x4, y3 + (num4 - y) * num9);
				list.Add(item);
				list.Add(array3[1]);
				list.Add(array3[2]);
				list.Add(item3);
				list2.Add(item2);
				list2.Add(array4[1]);
				list2.Add(array4[2]);
				list2.Add(item4);
			}
			if ((num11 & 4) == 4)
			{
				float num16 = math.max(y, num3);
				float num17 = math.min(y2, num4);
				float num18 = num2;
				float x7 = x2;
				float y6 = y3 + (num16 - y) * num9;
				float y7 = y3 + (num17 - y) * num9;
				float x8 = x3 + (num18 - x) * num10;
				float x9 = x4;
				list.Add(new Vector3(num18, num16));
				list.Add(new Vector3(num18, num17));
				list.Add(new Vector3(x7, num17));
				list.Add(new Vector3(x7, num16));
				list2.Add(new Vector2(x8, y6));
				list2.Add(new Vector2(x8, y7));
				list2.Add(new Vector2(x9, y7));
				list2.Add(new Vector2(x9, y6));
			}
			if ((num11 & 8) == 8)
			{
				Vector3 item5 = new Vector3(x, num3);
				Vector2 item6 = new Vector2(x3, y3 + (num3 - y) * num9);
				Vector3 item7 = new Vector3(x2, num3);
				Vector2 item8 = new Vector2(x4, y3 + (num3 - y) * num9);
				list.Add(array3[0]);
				list.Add(item5);
				list.Add(item7);
				list.Add(array3[3]);
				list2.Add(array4[0]);
				list2.Add(item6);
				list2.Add(item8);
				list2.Add(array4[3]);
			}
		}
		newVerts = list.ToArray();
		newUVs = list2.ToArray();
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		base.OnPopulateMesh(toFill);
		if (cutRectTransform == null)
		{
			base.OnPopulateMesh(toFill);
			return;
		}
		toFill.Clear();
		Vector2 pivot = rectTransform.pivot;
		Rect rect = rectTransform.rect;
		if (rawSpriteSize.Equals(Vector2.zero))
		{
			rawSpriteSize = new Vector2(mesh.bounds.size.x + 1f, mesh.bounds.size.y + 1f);
		}
		Vector2 vector = new Vector2(rect.width / rawSpriteSize.x, rect.height / rawSpriteSize.y);
		float num = (0f - pivot.x) * rawSpriteSize.x;
		float num2 = (0f - pivot.y) * rawSpriteSize.y;
		Color32 color = this.color;
		for (int i = 0; i < newVerts.Length; i++)
		{
			Vector3 vector2 = newVerts[i];
			Vector2 vector3 = newUVs[i];
			toFill.AddVert(new Vector3((vector2.x + num) * vector.x, (vector2.y + num2) * vector.y), color, vector3);
		}
		int num3 = newVerts.Length / 4;
		for (int j = 0; j < num3; j++)
		{
			int num4 = j * 4;
			toFill.AddTriangle(num4, num4 + 1, num4 + 2);
			toFill.AddTriangle(num4 + 2, num4 + 3, num4);
		}
	}
}

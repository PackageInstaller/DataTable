using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LIndicatorEllipseHud : LImage
{
	public bool autoAddShaderChannel = true;

	public List<LIndicatorEllipseHudInfo> indicatorInfos = new List<LIndicatorEllipseHudInfo>();

	public float scale = 1f;

	public Color attackColor = new Color(250f / 255f, 79f / 255f, 80f / 255f, 1f);

	public Color attackPrepareColor = new Color(1f, 13f / 15f, 6f / 255f, 1f);

	public Color normalColor = new Color(1f, 1f, 1f, 1f);

	protected override void OnEnable()
	{
		base.OnEnable();
		Init();
	}

	public void Update()
	{
	}

	public void Init()
	{
		Canvas componentInParent = transform.GetComponentInParent<Canvas>();
		if (!(componentInParent == null))
		{
			Camera worldCamera = componentInParent.worldCamera;
			Vector3[] array = new Vector3[4];
			rectTransform.GetWorldCorners(array);
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(worldCamera, array[0]);
			Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(worldCamera, array[2]);
			float num = Mathf.Abs(vector2.x - vector.x);
			float num2 = Mathf.Abs(vector2.y - vector.y);
			scale = (float)Screen.width / 1920f;
			material.SetFloat("_EllipseBorderWidth", (float)Screen.width - num);
			material.SetFloat("_EllipseBorderHeight", (float)Screen.height - num2);
			float value = 2f * scale;
			float value2 = 56f * scale;
			material.SetFloat("_EllipseWidth", value);
			material.SetFloat("_LengthSoftness", value2);
		}
	}

	public void Clear()
	{
		indicatorInfos.Clear();
	}

	public void Add(LIndicatorEllipseHudInfo indicatorInfo)
	{
		if (!indicatorInfos.Contains(indicatorInfo))
		{
			indicatorInfos.Add(indicatorInfo);
		}
	}

	protected void AddPoint(VertexHelper vh, float angel, float length, float lm, int count, bool isAttack = false, bool isAttackPrepare = false)
	{
		float num = rectTransform.rect.width / 2f + Mathf.Cos(angel) * rectTransform.rect.width / 2f - length;
		float num2 = rectTransform.rect.height / 2f + Mathf.Sin(angel) * rectTransform.rect.height / 2f - length;
		float num3 = length * 2f;
		float num4 = length * 2f;
		float num5 = length * 2f;
		float num6 = length * 2f;
		float num7 = 0f;
		float num8 = 0f;
		if (num < 0f)
		{
			num7 = 0f - num;
			num = 0f;
		}
		if (num + num4 > rectTransform.rect.width)
		{
			num6 = rectTransform.rect.width - num;
		}
		if (num2 < 0f)
		{
			num8 = 0f - num2;
			num2 = 0f;
		}
		if (num2 + num3 > rectTransform.rect.height)
		{
			num5 = rectTransform.rect.height - num2;
		}
		Vector4 uv = new Vector4(angel, length * 0.5f, lm * 0.5f, 0f);
		Color color = normalColor;
		if (isAttack)
		{
			color = attackColor;
		}
		if (isAttackPrepare)
		{
			color = attackPrepareColor;
		}
		vh.AddVert(new Vector3(rectTransform.rect.x + num, rectTransform.rect.y + num2), color, new Vector4(num7 / num4, num8 / num3, 0f, 0f), uv, new Vector4(0f, 0f, 0f, 0f), new Vector4(0f, 0f, 0f, 0f));
		vh.AddVert(new Vector3(rectTransform.rect.x + num, rectTransform.rect.y + num2 + num5), color, new Vector4(num7 / num4, num5 / num3, 0f, 0f), uv, new Vector4(0f, 1f, 0f, 0f), new Vector4(0f, 1f, 0f, 0f));
		vh.AddVert(new Vector3(rectTransform.rect.x + num + num6, rectTransform.rect.y + num2 + num5), color, new Vector4(num6 / num4, num5 / num3, 0f, 0f), uv, new Vector4(1f, 1f, 0f, 0f), new Vector4(1f, 1f, 0f, 0f));
		vh.AddVert(new Vector3(rectTransform.rect.x + num + num6, rectTransform.rect.y + num2), color, new Vector4(num6 / num4, num8 / num3, 0f, 0f), uv, new Vector4(1f, 0f, 0f, 0f), new Vector4(1f, 0f, 0f, 0f));
		vh.AddTriangle(4 * count, 4 * count + 1, 4 * count + 2);
		vh.AddTriangle(4 * count, 4 * count + 2, 4 * count + 3);
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		int num = 0;
		for (int i = 0; i < indicatorInfos.Count; i++)
		{
			if ((bool)indicatorInfos.get_Item(i) && indicatorInfos.get_Item(i).needShow && !indicatorInfos.get_Item(i).isAttack)
			{
				AddPoint(vh, indicatorInfos.get_Item(i).angel, indicatorInfos.get_Item(i).GetLength() * scale, indicatorInfos.get_Item(i).lengthMask * scale, num, indicatorInfos.get_Item(i).isAttack, indicatorInfos.get_Item(i).isAttackPrepare);
				num++;
			}
		}
		for (int j = 0; j < indicatorInfos.Count; j++)
		{
			if ((bool)indicatorInfos.get_Item(j) && indicatorInfos.get_Item(j).needShow && indicatorInfos.get_Item(j).isAttack)
			{
				AddPoint(vh, indicatorInfos.get_Item(j).angel, indicatorInfos.get_Item(j).GetLength() * scale, indicatorInfos.get_Item(j).lengthMask * scale, num, indicatorInfos.get_Item(j).isAttack, indicatorInfos.get_Item(j).isAttackPrepare);
				num++;
			}
		}
	}
}

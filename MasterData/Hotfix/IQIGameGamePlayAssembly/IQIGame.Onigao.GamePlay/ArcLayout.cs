using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class ArcLayout : MonoBehaviour
{
	[Header("圆弧参数")]
	[Min(1f)]
	public float radius = 300f;

	[Range(0f, 180f)]
	public float arcAngle = 60f;

	public Vector2 centerOffset;

	[Header("元素朝向")]
	public bool rotateAlongArc;

	private RectTransform rectTransform;

	private void OnEnable()
	{
		rectTransform = transform as RectTransform;
		Rebuild();
	}

	public void Rebuild()
	{
		if (this.rectTransform == null)
		{
			this.rectTransform = transform as RectTransform;
		}
		int childCount = transform.childCount;
		if (childCount == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < childCount; i++)
		{
			if (transform.GetChild(i).gameObject.activeSelf)
			{
				num2++;
			}
		}
		float num3 = arcAngle / ((float)num2 + 1f);
		float num4 = (0f - num3) * (float)(num2 - 1) * 0.5f;
		foreach (RectTransform item in transform)
		{
			if (item.gameObject.activeSelf)
			{
				float num5 = num4 + (float)num * num3;
				float f = num5 * ((float)Math.PI / 180f);
				Vector2 vector = new Vector2(Mathf.Sin(f) * radius, Mathf.Cos(f) * radius);
				item.anchoredPosition = centerOffset + vector;
				if (rotateAlongArc)
				{
					item.localRotation = Quaternion.Euler(0f, 0f, 0f - num5);
				}
				else
				{
					item.localRotation = Quaternion.identity;
				}
				num++;
			}
		}
	}
}

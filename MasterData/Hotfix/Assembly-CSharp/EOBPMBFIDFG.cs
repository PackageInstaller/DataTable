using UnityEngine;
using UnityEngine.UI;

internal static class EOBPMBFIDFG
{
	internal static void FEEJPOONKEC(ScrollRect AMDGDGHALIG, RectTransform FCMKJABEDAA, Vector3 JAKIEOLINEF, Vector3[] OAFJKNEONNM)
	{
		AMDGDGHALIG?.StopMovement();
		if (FCMKJABEDAA == null)
		{
			return;
		}
		FCMKJABEDAA.position += JAKIEOLINEF;
		if (AMDGDGHALIG == null || AMDGDGHALIG.content != FCMKJABEDAA || AMDGDGHALIG.movementType == ScrollRect.MovementType.Unrestricted)
		{
			return;
		}
		RectTransform rectTransform = ((AMDGDGHALIG.viewport != null) ? AMDGDGHALIG.viewport : ((RectTransform)AMDGDGHALIG.transform));
		FCMKJABEDAA.GetWorldCorners(OAFJKNEONNM);
		Bounds bounds = new Bounds(rectTransform.InverseTransformPoint(OAFJKNEONNM[0]), Vector3.zero);
		for (int i = 1; i < 4; i++)
		{
			bounds.Encapsulate(rectTransform.InverseTransformPoint(OAFJKNEONNM[i]));
		}
		Rect rect = rectTransform.rect;
		Vector3 size = bounds.size;
		Vector3 center = bounds.center;
		for (int j = 0; j < 2; j++)
		{
			float num = rect.size.get_Item(j) - size.get_Item(j);
			if (!(num <= 0f))
			{
				center.get_Item(j) -= num * (FCMKJABEDAA.pivot.get_Item(j) - 0.5f);
				size.set_Item(j, rect.size.get_Item(j));
			}
		}
		bounds.center = center;
		bounds.size = size;
		Vector3 zero = Vector3.zero;
		if (AMDGDGHALIG.horizontal)
		{
			float num2 = rect.xMin - bounds.min.x;
			float num3 = rect.xMax - bounds.max.x;
			float x;
			if (num2 < -0.001f)
			{
				x = num2;
			}
			else
			{
				x = ((num3 > 0.001f) ? num3 : 0f);
			}
			zero.x = x;
		}
		if (AMDGDGHALIG.vertical)
		{
			float num4 = rect.yMin - bounds.min.y;
			float num5 = rect.yMax - bounds.max.y;
			float y;
			if (num5 > 0.001f)
			{
				y = num5;
			}
			else
			{
				y = ((num4 < -0.001f) ? num4 : 0f);
			}
			zero.y = y;
		}
		FCMKJABEDAA.position += rectTransform.TransformVector(zero);
	}
}

using System.Collections.Generic;
using UnityEngine;

public class BattleSuppressArrow : MonoBehaviour
{
	public LineRenderer m_LineRenderer;

	public Vector3 Offset = Vector3.zero;

	public void LPGHBBNLIFA(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		Vector3 vector = Vector3.Lerp(FEJNILNCPEL, BHPNAHLMIHE, 0.05f) + new Vector3(0f, 0.1f, 0f);
		Vector3 vector2 = Vector3.Lerp(FEJNILNCPEL, BHPNAHLMIHE, 0.95f) + new Vector3(0f, 0.1f, 0f);
		float y = Mathf.Min((vector - vector2).magnitude * 0.7f, 2f);
		Vector3 vector3 = (vector + vector2) / 2f + new Vector3(0f, y, 0f);
		Vector3[] bOAMFMCDCPA = new Vector3[3] { vector, vector3, vector2 };
		bOAMFMCDCPA = EDICDHJPMMK(bOAMFMCDCPA, 5f);
		m_LineRenderer.positionCount = bOAMFMCDCPA.Length;
		m_LineRenderer.SetPositions(bOAMFMCDCPA);
	}

	private Vector3[] EDICDHJPMMK(Vector3[] BOAMFMCDCPA, float GHBMJOAODFI)
	{
		int num = 0;
		int num2 = 0;
		if (GHBMJOAODFI < 1f)
		{
			GHBMJOAODFI = 1f;
		}
		num = BOAMFMCDCPA.Length;
		num2 = num * Mathf.RoundToInt(GHBMJOAODFI) - 1;
		List<Vector3> list = new List<Vector3>(num2);
		float num3 = 0f;
		for (int i = 0; i < num2 + 1; i++)
		{
			num3 = Mathf.InverseLerp(0f, num2, i);
			List<Vector3> list2 = new List<Vector3>(BOAMFMCDCPA);
			for (int num4 = num - 1; num4 > 0; num4--)
			{
				for (int j = 0; j < num4; j++)
				{
					list2.set_Item(j, (1f - num3) * list2.get_Item(j) + num3 * list2.get_Item(j + 1));
				}
			}
			list.Add(list2.get_Item(0));
		}
		return list.ToArray();
	}

	public void FADKNEGGNHE(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		LPGHBBNLIFA(FEJNILNCPEL, BHPNAHLMIHE);
	}
}

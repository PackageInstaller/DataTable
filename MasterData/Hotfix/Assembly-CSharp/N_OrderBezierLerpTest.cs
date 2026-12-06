using System.Collections.Generic;
using UnityEngine;

public class N_OrderBezierLerpTest : MonoBehaviour
{
	private LineRenderer ODKPJDPIGOE;

	public List<Vector3> bezierPointList;

	private List<Vector3> IONNGGALPAA = new List<Vector3>();

	public Vector3 FAMHIPPCGLH(float GIANBBJADPH)
	{
		if (bezierPointList == null || bezierPointList.Count <= 0)
		{
			return Vector3.zero;
		}
		if (bezierPointList.Count == 1)
		{
			return bezierPointList.get_Item(0);
		}
		_ = Vector3.zero;
		IONNGGALPAA = bezierPointList;
		while (IONNGGALPAA.Count >= 2)
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < IONNGGALPAA.Count - 1; i++)
			{
				Vector3 a = IONNGGALPAA.get_Item(i);
				Vector3 b = IONNGGALPAA.get_Item(i + 1);
				list.Add(Vector3.Lerp(a, b, GIANBBJADPH));
			}
			IONNGGALPAA = list;
		}
		return IONNGGALPAA.get_Item(0);
	}

	private void Update()
	{
		for (int i = 1; i < ODKPJDPIGOE.positionCount + 1; i++)
		{
			Vector3 position = FAMHIPPCGLH((float)i * 0.01f);
			ODKPJDPIGOE.SetPosition(i - 1, position);
		}
	}

	private void Start()
	{
		ODKPJDPIGOE = GetComponent<LineRenderer>();
		ODKPJDPIGOE.positionCount = 100;
	}
}

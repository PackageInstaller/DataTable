using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-2000)]
public class BoneModifier : MonoBehaviour
{
	public float scale = 1f;

	public float stretch = 1f;

	private Transform CGALHNDBCOK;

	private Vector3 HODHOAACMIJ;

	private Dictionary<Transform, Vector3> CCOEBBGIBBA = new Dictionary<Transform, Vector3>();

	private void CPCDIMABJDK(Dictionary<Transform, Vector3> DMLAAAJAFLL, Transform NMHIDLMLBHE, float NLEPJEHDPIN)
	{
		foreach (KeyValuePair<Transform, Vector3> item in DMLAAAJAFLL)
		{
			if (item.Key != null)
			{
				item.Key.localPosition = item.Value * NLEPJEHDPIN;
			}
		}
	}

	private void LateUpdate()
	{
		EOMGJFCODJA(CCOEBBGIBBA, CGALHNDBCOK);
		HODHOAACMIJ = CGALHNDBCOK.localScale;
		if (scale > 0f)
		{
			CPCDIMABJDK(CCOEBBGIBBA, CGALHNDBCOK, stretch / scale);
		}
		CGALHNDBCOK.localScale = HODHOAACMIJ * scale;
	}

	private void Awake()
	{
		CGALHNDBCOK = transform;
		HODHOAACMIJ = CGALHNDBCOK.localScale;
	}

	private static void EOMGJFCODJA(Dictionary<Transform, Vector3> DMLAAAJAFLL, Transform NMHIDLMLBHE)
	{
		for (int i = 0; i < NMHIDLMLBHE.childCount; i++)
		{
			Transform child = NMHIDLMLBHE.GetChild(i);
			EOMGJFCODJA(DMLAAAJAFLL, child);
			DMLAAAJAFLL.set_Item(child, child.localPosition);
		}
	}

	private void Update()
	{
		if (CCOEBBGIBBA.Count > 0)
		{
			CPCDIMABJDK(CCOEBBGIBBA, CGALHNDBCOK, 1f);
		}
		CGALHNDBCOK.localScale = HODHOAACMIJ;
	}
}

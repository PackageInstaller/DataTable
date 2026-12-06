using System.Collections.Generic;
using UnityEngine;

public class LoungeLoadPropHelper : MonoBehaviour
{
	private List<GameObject> OBDPAEDIGKK = new List<GameObject>();

	public LoungePropHangingPoint[] points;

	private LoungePropHangingPoint[] EJJEKEIGDPP;

	public void NDKCFGLLCCG(int JFDBEBMJNEE, Object BPNAMLNEDMJ)
	{
		foreach (GameObject item in OBDPAEDIGKK)
		{
			Object.Destroy(item);
		}
		OBDPAEDIGKK.Clear();
		if (BPNAMLNEDMJ != null)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(BPNAMLNEDMJ);
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.eulerAngles = Vector3.zero;
			if (JFDBEBMJNEE > 0)
			{
				Transform parent = FICPMGMKLMG((BBNOEFMOBFK)JFDBEBMJNEE);
				gameObject.transform.SetParent(parent);
			}
			OBDPAEDIGKK.Add(gameObject);
		}
		else
		{
			Debug.LogError("没有绑定object，请检查对应AnimationEvent！");
		}
	}

	private void Awake()
	{
		if (Application.isPlaying)
		{
			EJJEKEIGDPP = new LoungePropHangingPoint[points.Length];
			for (int i = 0; i < points.Length; i++)
			{
				EJJEKEIGDPP[i] = points[i].MIAONEDPMMA();
			}
		}
	}

	public Transform FICPMGMKLMG(BBNOEFMOBFK MDBGKGEPCJF)
	{
		LoungePropHangingPoint[] array = points;
		foreach (LoungePropHangingPoint loungePropHangingPoint in array)
		{
			if (loungePropHangingPoint.hangingType == MDBGKGEPCJF)
			{
				return loungePropHangingPoint.hangingTransform;
			}
		}
		return null;
	}

	public void JMLLMNDIFDP(Object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			foreach (GameObject item in OBDPAEDIGKK)
			{
				if (item.name.Equals(BPNAMLNEDMJ.name))
				{
					OBDPAEDIGKK.Remove(item);
					Object.Destroy(item);
				}
			}
			return;
		}
		foreach (GameObject item2 in OBDPAEDIGKK)
		{
			Object.Destroy(item2);
		}
		OBDPAEDIGKK.Clear();
	}
}

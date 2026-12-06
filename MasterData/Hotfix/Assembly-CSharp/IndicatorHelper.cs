using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class IndicatorHelper : MonoBehaviour
{
	public string path;

	public void EPGNKGIPHBO(int AFAIAHOHDHJ)
	{
		List<RectTransform> list = (from JEOBKKJDPFE in GetComponentsInChildren<RectTransform>()
			where JEOBKKJDPFE.parent == base.transform
			select JEOBKKJDPFE).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			Transform transform = list.get_Item(num).Find(path);
			if (transform != null)
			{
				transform.gameObject.SetActive(num - 1 == AFAIAHOHDHJ);
			}
		}
	}

	public IndicatorHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private bool DNDBBOGECEG(RectTransform JEOBKKJDPFE)
	{
		return JEOBKKJDPFE.parent == transform;
	}
}

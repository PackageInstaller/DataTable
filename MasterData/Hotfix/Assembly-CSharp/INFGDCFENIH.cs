using Live2D.Cubism.Core;
using UnityEngine;

public static class INFGDCFENIH
{
	public static CubismModel EJMBEPBDDBH(this Component OCFPBMHKNFO, bool HIMFFDNFCAL = false)
	{
		if (OCFPBMHKNFO == null)
		{
			return null;
		}
		CubismModel component = OCFPBMHKNFO.GetComponent<CubismModel>();
		if (component != null)
		{
			return component;
		}
		if (HIMFFDNFCAL)
		{
			Transform parent = OCFPBMHKNFO.transform.parent;
			while (parent != null)
			{
				component = parent.GetComponent<CubismModel>();
				if ((bool)component)
				{
					return component;
				}
				parent = parent.parent;
			}
		}
		return null;
	}
}

using System.Collections.Generic;
using UnityEngine;

public class SfxGridWay : TrailMesh
{
	private float EJJCGHKILDE;

	private List<NCNLJOAEJGK> HLMEPDMJHFM = new List<NCNLJOAEJGK>();

	private Vector3 AODLACICCCK(Vector3 IKFIGPANENK, Vector3 DMBANKANKKK)
	{
		return (DMBANKANKKK - IKFIGPANENK).normalized * EJJCGHKILDE;
	}

	public void EMMAMNHLFOH(List<NCNLJOAEJGK> EKJBFIPKFGP)
	{
		if (EKJBFIPKFGP != null && EKJBFIPKFGP.Count >= 2)
		{
			HLMEPDMJHFM = EKJBFIPKFGP;
			gameObject.transform.position = EKJBFIPKFGP.get_Item(0).DNDDFBCEICN;
			if (LNPDDBJNCAF == null)
			{
				LPGHBBNLIFA(Vector3.zero);
			}
			if (LNPDDBJNCAF != null)
			{
				DFPCCOHAAEO();
			}
		}
	}

	private void Update()
	{
	}

	private void DFPCCOHAAEO()
	{
		NIJCKENBIHJ();
		if (HLMEPDMJHFM.Count >= 2)
		{
			Vector3 vector = HLMEPDMJHFM.get_Item(0).DNDDFBCEICN;
			vector += AODLACICCCK(vector, HLMEPDMJHFM.get_Item(1).DNDDFBCEICN);
			for (int i = 1; i < HLMEPDMJHFM.Count - 1; i++)
			{
				NGCHFNCHCDB(HLMEPDMJHFM.get_Item(i).DNDDFBCEICN - vector);
			}
			int num = HLMEPDMJHFM.Count - 1;
			Vector3 vector2 = HLMEPDMJHFM.get_Item(num).DNDDFBCEICN - AODLACICCCK(HLMEPDMJHFM.get_Item(num - 1).DNDDFBCEICN, HLMEPDMJHFM.get_Item(num).DNDDFBCEICN);
			NGCHFNCHCDB(vector2 - vector);
		}
		ELBIEBKNEJL();
	}

	public void BGEOHDGJPOC()
	{
		NIJCKENBIHJ();
		KBEBLHEANKM.BGEOHDGJPOC(gameObject);
	}
}

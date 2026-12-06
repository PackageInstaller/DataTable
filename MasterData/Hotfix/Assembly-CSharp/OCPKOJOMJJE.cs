using System;
using LogEngine;
using UnityEngine;

public static class OCPKOJOMJJE
{
	public static void AABFLHBICFC(GameObject BPNAMLNEDMJ, int CLNHKOKMOEG, DPAAPGDMIKK BLBAOLKJKLI)
	{
		try
		{
			ReplaceableModel component = BPNAMLNEDMJ.GetComponent<ReplaceableModel>();
			if (!(null == component) && BLBAOLKJKLI.CFLHABEPEDF())
			{
				int aJHOHMNKFJH = Mathf.Clamp(CLNHKOKMOEG, 0, 3);
				ReplaceableModel.LAKPKEMEBFP lBBODALDDDM = ReplaceableModel.LAKPKEMEBFP.HFEKOMGOEBP(CEEDDDDACJK.MHNDHHHNDFB("lod{0}", aJHOHMNKFJH), in BLBAOLKJKLI);
				component.FBLDCGFOKLD(lBBODALDDDM);
				component.HEKHOHAOAGJ();
				component.MGPNMGOELHC(lBBODALDDDM.PKADNNLDGKN);
				component.BDOHFNHGIAF();
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public static void HFIJEBLDGEF(GameObject LLJMDMEOLKJ, int MOOIAKONNFG, string EKIPELAFDEG)
	{
		if (LLJMDMEOLKJ.CompareTag(EKIPELAFDEG))
		{
			return;
		}
		LLJMDMEOLKJ.layer = MOOIAKONNFG;
		foreach (Transform item in LLJMDMEOLKJ.transform)
		{
			HFIJEBLDGEF(item.gameObject, MOOIAKONNFG, EKIPELAFDEG);
		}
	}

	public static T GGIKAPJFCNL<T>(this GameObject OCFPBMHKNFO) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Not a type handle*/;
	}

	public static void IBHLNCGFODE(GameObject LLJMDMEOLKJ, int MOOIAKONNFG, bool DEGIKJNDPNE = false)
	{
		Transform[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<Transform>(DEGIKJNDPNE);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = MOOIAKONNFG;
		}
		RoleMaterialExclude[] componentsInChildren2 = LLJMDMEOLKJ.GetComponentsInChildren<RoleMaterialExclude>(DEGIKJNDPNE);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			Renderer[] componentsInChildren3 = componentsInChildren2[i].GetComponentsInChildren<Renderer>(DEGIKJNDPNE);
			for (int j = 0; j < componentsInChildren3.Length; j++)
			{
				componentsInChildren3[j].gameObject.layer = KBEBLHEANKM.JMFLNCCFENO;
			}
		}
	}
}

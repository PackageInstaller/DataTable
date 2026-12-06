using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCMNLKAONJG
{
	public static List<OGPIJOIFLLB> DJLGDIKJHBE(int LJIIFBFGGDJ, RectTransform OJEBGDAMEPG, bool JDBNPOCDIAA = false, int INLLLLLKLDA = 0)
	{
		List<int> list = KBEBLHEANKM.ECIABHPNMOL(LJIIFBFGGDJ);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		List<OGPIJOIFLLB> list2 = new List<OGPIJOIFLLB>();
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			OGPIJOIFLLB dataById = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(num);
			if (dataById != null)
			{
				list2.Add(dataById);
			}
		}
		List<GameObject> list3 = JNMHODHFHJB(list2, OJEBGDAMEPG, INLLLLLKLDA);
		if (list3 == null)
		{
			return null;
		}
		for (int j = 0; j < list3.Count; j++)
		{
			GameObject gameObject = list3.get_Item(j);
			gameObject.SetActive(value: true);
			OGPIJOIFLLB oGPIJOIFLLB = list2.get_Item(j);
			LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mText_Element");
			if (null != text)
			{
				text.text = oGPIJOIFLLB.LOFOELMBDBM.EFBNCCHMFCE;
			}
			Image image = component.GMBACJEEACH<Image>("mImg_Element");
			if (null != image)
			{
				string text2 = oGPIJOIFLLB.GPCAEFFCAME;
				text2 = ((!JDBNPOCDIAA) ? (text2 + "_Weakpoint") : (text2 + "_S"));
				Sprite sprite = APCFNMEIDEM.NBGFBKGKBJN(text2);
				image.sprite = sprite;
			}
		}
		return list2;
	}

	public static List<OGPIJOIFLLB> AHCIOIJIDOD(int MHNEDBJJAJC, int CMIJCFHPPEM)
	{
		List<int> list = KBEBLHEANKM.ECIABHPNMOL(LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM).JBKELCOFPOO);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		List<OGPIJOIFLLB> list2 = new List<OGPIJOIFLLB>();
		if (list.get_Item(0) == 1)
		{
			int num = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNEDBJJAJC).JBKELCOFPOO;
			OGPIJOIFLLB dataById = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(num);
			if (dataById != null)
			{
				list2.Add(dataById);
				list.RemoveAt(0);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num2 = list.get_Item(i);
			OGPIJOIFLLB dataById2 = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(num2);
			if (dataById2 != null)
			{
				list2.Add(dataById2);
			}
		}
		return list2;
	}

	public static List<OGPIJOIFLLB> ICNNJJELKJN(int GLMHFKJLMDP, RectTransform OJEBGDAMEPG, bool JDBNPOCDIAA = false, int INLLLLLKLDA = 0)
	{
		if (GLMHFKJLMDP == 0)
		{
			return null;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		return DJLGDIKJHBE(dataById.HJIJGILHCFN, OJEBGDAMEPG, JDBNPOCDIAA, INLLLLLKLDA);
	}

	public static List<GameObject> PDPMBCPLGLF(int CLEJHENANDK, int CMIJCFHPPEM, RectTransform OJEBGDAMEPG, bool JDBNPOCDIAA = false, int INLLLLLKLDA = 0)
	{
		List<OGPIJOIFLLB> list = NOOMIIMJBDP(CLEJHENANDK, CMIJCFHPPEM);
		List<GameObject> list2 = JNMHODHFHJB(list, OJEBGDAMEPG, INLLLLLKLDA);
		for (int i = 0; i < OJEBGDAMEPG.childCount; i++)
		{
			OJEBGDAMEPG.GetChild(i).gameObject.SetActive(value: false);
		}
		if (list2 == null)
		{
			return null;
		}
		for (int j = 0; j < list2.Count; j++)
		{
			GameObject gameObject = list2.get_Item(j);
			LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
			if (!(null == component))
			{
				OGPIJOIFLLB oGPIJOIFLLB = list.get_Item(j);
				gameObject.SetActive(value: true);
				Text text = component.GMBACJEEACH<Text>("mText_Element");
				if (null != text)
				{
					text.text = oGPIJOIFLLB.LOFOELMBDBM.EFBNCCHMFCE;
				}
				Image image = component.GMBACJEEACH<Image>("mImg_Element");
				if (null != image)
				{
					string text2 = list.get_Item(j).GPCAEFFCAME;
					text2 = ((!JDBNPOCDIAA) ? (text2 + "_Weakpoint") : (text2 + "_S"));
					Sprite sprite = APCFNMEIDEM.NBGFBKGKBJN(text2);
					image.sprite = sprite;
				}
			}
		}
		return list2;
	}

	public static string[] HPPAIHKIEEI(int GLMHFKJLMDP, RectTransform OJEBGDAMEPG, bool JDBNPOCDIAA = false, int INLLLLLKLDA = 0)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		return OOKCMEBPILD(dataById.FCMPFBFIEEH, OJEBGDAMEPG, JDBNPOCDIAA, INLLLLLKLDA);
	}

	public HCMNLKAONJG()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static string[] OOKCMEBPILD(string FCMPFBFIEEH, RectTransform OJEBGDAMEPG, bool JDBNPOCDIAA = false, int INLLLLLKLDA = 0)
	{
		string[] array = FCMPFBFIEEH.Split(',');
		Transform child = OJEBGDAMEPG.GetChild(INLLLLLKLDA);
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = null;
			transform = ((OJEBGDAMEPG.childCount <= i + INLLLLLKLDA) ? Object.Instantiate(child, OJEBGDAMEPG, worldPositionStays: false) : OJEBGDAMEPG.GetChild(i + INLLLLLKLDA));
			transform.gameObject.SetActive(value: true);
			LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(int.Parse(array[i]));
			if (dataById != null)
			{
				Text text = component.GMBACJEEACH<Text>("mText_Element");
				if (null != text)
				{
					text.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				}
				Image image = component.GMBACJEEACH<Image>("mImg_Element");
				if (null != image)
				{
					string text2 = dataById.GPCAEFFCAME;
					text2 = ((!JDBNPOCDIAA) ? (text2 + "_Weakpoint") : (text2 + "_S"));
					Sprite sprite = APCFNMEIDEM.NBGFBKGKBJN(text2);
					image.sprite = sprite;
				}
			}
		}
		return array;
	}

	public static List<OGPIJOIFLLB> NOOMIIMJBDP(int CLEJHENANDK, int CMIJCFHPPEM)
	{
		List<int> list = KBEBLHEANKM.ECIABHPNMOL(LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM).JBKELCOFPOO);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		List<OGPIJOIFLLB> list2 = new List<OGPIJOIFLLB>();
		if (list.get_Item(0) == 1)
		{
			int num = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CLEJHENANDK).JBKELCOFPOO;
			OGPIJOIFLLB dataById = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(num);
			if (dataById != null)
			{
				list2.Add(dataById);
				list.RemoveAt(0);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num2 = list.get_Item(i);
			OGPIJOIFLLB dataById2 = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(num2);
			if (dataById2 != null)
			{
				list2.Add(dataById2);
			}
		}
		return list2;
	}

	public static List<GameObject> JNMHODHFHJB(List<OGPIJOIFLLB> GCANJONAGJI, RectTransform OJEBGDAMEPG, int INLLLLLKLDA = 0)
	{
		if (GCANJONAGJI == null)
		{
			return null;
		}
		Transform child = OJEBGDAMEPG.GetChild(INLLLLLKLDA);
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < GCANJONAGJI.Count; i++)
		{
			GameObject item = ((OJEBGDAMEPG.childCount <= i + INLLLLLKLDA) ? Object.Instantiate(child, OJEBGDAMEPG).gameObject : OJEBGDAMEPG.GetChild(i + INLLLLLKLDA).gameObject);
			list.Add(item);
		}
		return list;
	}
}

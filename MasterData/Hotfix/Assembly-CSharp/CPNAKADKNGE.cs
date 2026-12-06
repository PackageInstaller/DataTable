using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPNAKADKNGE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text PDBODOOLDOD;

	private RectTransform LBJAMBJGDIO;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		LCKJDMMBLAE();
	}

	public void MHEEICBDOEE()
	{
	}

	private void LCKJDMMBLAE()
	{
		Transform transform = ((IIOABMACGMK != null) ? IIOABMACGMK.parent : null);
		if (transform == null)
		{
			return;
		}
		Transform transform2 = null;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				transform2 = child;
			}
		}
		for (int j = 0; j < transform.childCount; j++)
		{
			Transform child2 = transform.GetChild(j);
			if (!(child2 == null) && child2.gameObject.activeSelf)
			{
				Transform transform3 = child2.Find("ImgLine");
				if (transform3 != null)
				{
					transform3.EJIOKCJNFOL(child2 != transform2);
				}
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}

	public void FDBOHKEIMPP(string MDANKFBCFDK)
	{
		PDBODOOLDOD.text = MDANKFBCFDK;
		ALECGJNLLNK.EJIOKCJNFOL(JMIBAFKJDJF: false);
		LCKJDMMBLAE();
	}

	public CPNAKADKNGE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MEGBENKDIPG(string MDANKFBCFDK, string KOKKONFAHHP)
	{
		PDBODOOLDOD.text = MDANKFBCFDK;
		ALECGJNLLNK.EJIOKCJNFOL(JMIBAFKJDJF: true);
		ALECGJNLLNK.text = KOKKONFAHHP;
		LCKJDMMBLAE();
	}
}

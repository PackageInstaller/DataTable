using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMFNBILIDGO
{
	private Image ADBOMJCLOKH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABDALNLHEPI;

	private RectTransform ONAHKCACMHK;

	private Image POCPEMLBGHD;

	private Image DJCFAFCKOAF;

	private Text MECHKOLEEEN;

	private Button KBILIFJAOBJ;

	public EMFNBILIDGO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		MECHKOLEEEN.text = HOMJKCMHFCE.OEFJKLGKDEC(80057, JJDBINEHHEK);
	}

	public void MHEEICBDOEE()
	{
		ADBOMJCLOKH = null;
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		POCPEMLBGHD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Avatar");
		DJCFAFCKOAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Rank");
		MECHKOLEEEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Power");
		KBILIFJAOBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mContainer_Element");
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		IIOABMACGMK.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			ONAHKCACMHK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		ONAHKCACMHK.KJKHOEOBEPE(JLDANEKNAAH: true);
		MECHKOLEEEN.text = string.Empty;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		Sprite sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
		POCPEMLBGHD.sprite = sprite;
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		if (ADBOMJCLOKH == null)
		{
			ADBOMJCLOKH = KBILIFJAOBJ?.GetComponentInChildren<LuaBindingNew>()?.GMBACJEEACH<Image>("mImage_Element");
		}
		if (ADBOMJCLOKH != null)
		{
			uint num = dataById.FEEFMPNHIOM;
			MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
			Sprite sprite2 = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Element/" + dataById2.HJANMMINPGN);
			ADBOMJCLOKH.sprite = sprite2;
		}
	}
}

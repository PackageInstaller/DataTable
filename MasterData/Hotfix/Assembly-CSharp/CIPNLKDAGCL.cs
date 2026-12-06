using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIPNLKDAGCL
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SmoothMask LBCGMCHCKOF;

	private TextImgColorList CNPPEOCMOJO;

	private Image GEJDEBKKECA;

	public void EFNODPDPDBH(float IMBDBDFDNLH)
	{
		LBCGMCHCKOF.FillAmount = math.clamp(IMBDBDFDNLH, 0f, 1f);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void GCIPGCBGHKI(bool ECHDKNPDKLG)
	{
		GEJDEBKKECA.color = CNPPEOCMOJO.ImageColor.get_Item((!ECHDKNPDKLG) ? 1 : 0);
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public CIPNLKDAGCL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LBCGMCHCKOF = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Line");
		CNPPEOCMOJO = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Line");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
	}
}

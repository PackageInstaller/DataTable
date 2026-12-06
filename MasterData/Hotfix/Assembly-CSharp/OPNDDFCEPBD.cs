using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPNDDFCEPBD
{
	private uint KKOMPLKMGML;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IANABMABCJD;

	private Text GJDCICPAIFF;

	private RectTransform HKBGGDMJFKF;

	public uint CBLHHMLLKCE => KKOMPLKMGML;

	public OPNDDFCEPBD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void DNCNEFIKPBF(bool JLDANEKNAAH)
	{
		HKBGGDMJFKF.KJKHOEOBEPE(JLDANEKNAAH);
	}

	public void CMAAAGGFBDD(string JJDBINEHHEK, string IMBDBDFDNLH)
	{
		IANABMABCJD.text = JJDBINEHHEK;
		GJDCICPAIFF.text = IMBDBDFDNLH;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(uint JJDBINEHHEK, double IMBDBDFDNLH)
	{
		KKOMPLKMGML = JJDBINEHHEK;
		IANABMABCJD.text = JJDBINEHHEK.ToString();
		GJDCICPAIFF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592052), $"{IMBDBDFDNLH:F0}");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IANABMABCJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyNum");
		GJDCICPAIFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Price");
		HKBGGDMJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNow");
	}
}

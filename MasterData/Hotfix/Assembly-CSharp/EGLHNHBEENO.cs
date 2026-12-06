using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EGLHNHBEENO
{
	public Text DCLHIBHKHKB;

	public Text DCMBJCNLOPN;

	public Transform MEEDMDMIPFM;

	private uint GLDGDMAGAHO;

	private uint OJMENHBDBCD;

	private uint GFEOFKLBDIH;

	private uint CNPJCJHMHJL;

	private uint OKOICFJDDDP;

	public EGLHNHBEENO(Transform IIHMKDNGOAA, uint MKFBKAAKLNP, uint OJMENHBDBCD)
	{
		MEEDMDMIPFM = IIHMKDNGOAA;
		LuaBindingNew component = MEEDMDMIPFM.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		DCMBJCNLOPN = component.GMBACJEEACH<Text>("mText_Desc");
		GLDGDMAGAHO = MKFBKAAKLNP;
		this.OJMENHBDBCD = OJMENHBDBCD;
		GFEOFKLBDIH = LKPKEOCIFAI.FNDKCHDODEH.PLCEHGBKPPD;
		CNPJCJHMHJL = LKPKEOCIFAI.FNDKCHDODEH.AHGKHNBGMLE;
		OKOICFJDDDP = LKPKEOCIFAI.FNDKCHDODEH.DDMALFMNHDL;
		PKBKGFGNFBL();
	}

	public void PKBKGFGNFBL(uint GKBAFLDFNAK)
	{
		OJMENHBDBCD = GKBAFLDFNAK;
		string arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903500), GLDGDMAGAHO);
		string arg2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903501), OJMENHBDBCD);
		DCLHIBHKHKB.text = $"{arg}\n{arg2}";
	}

	public void PKBKGFGNFBL()
	{
		string arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903500), GLDGDMAGAHO);
		string arg2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903501), OJMENHBDBCD);
		DCLHIBHKHKB.text = $"{arg}\n{arg2}";
		string arg3 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903502), GFEOFKLBDIH);
		string arg4 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903503), CNPJCJHMHJL);
		string arg5 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903504), OKOICFJDDDP);
		DCMBJCNLOPN.text = $"{arg3}\n{arg4}\n{arg5}";
	}
}

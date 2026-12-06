using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBDOKNHKNHC
{
	private HEGCPBKNPCI HLBOGPEBPFM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DIPELDNAGKI;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private Text ACHMCPDFFNM;

	private RectTransform CEJBDEADMKN;

	private ScrollListChild LIFMFEAHPLP;

	public void PKBKGFGNFBL(KICLMHEJIFL GBABMABCIOM, bool OGLKPEKPCIA)
	{
		uint num = GBABMABCIOM.JDPPFCPDKJL;
		ACHMCPDFFNM.text = HOMJKCMHFCE.OEFJKLGKDEC(400181, num);
		if (num > 1)
		{
			KICLMHEJIFL dataById = LKPKEOCIFAI.MFEEFNBBFCJ.GetDataById(num - 1);
			uint num2 = GBABMABCIOM.LKNJKFEHDPF - dataById.LKNJKFEHDPF;
			DIPELDNAGKI.text = num2.ToString();
		}
		else
		{
			DIPELDNAGKI.text = GBABMABCIOM.LKNJKFEHDPF.ToString();
		}
		BPANIINPJPH.KJKHOEOBEPE(!OGLKPEKPCIA);
		GMJGMENDLDL.KJKHOEOBEPE(OGLKPEKPCIA);
		if (LIFMFEAHPLP.transform.childCount > 0)
		{
			HLBOGPEBPFM = new HEGCPBKNPCI(LIFMFEAHPLP.transform.GetChild(0));
		}
		else
		{
			HLBOGPEBPFM = new HEGCPBKNPCI(LIFMFEAHPLP.GHHMGPGKEBD());
		}
		HLBOGPEBPFM.OLECPOBNFCK(num.ToString(), num <= 5, num > 5);
	}

	public LBDOKNHKNHC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void HLKBFNKBIAO(bool HAGLNLAFGNA)
	{
		CEJBDEADMKN.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DIPELDNAGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Number");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		CEJBDEADMKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgArrow");
		LIFMFEAHPLP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Love");
	}
}

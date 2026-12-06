using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDHNMMKJDLN
{
	[CompilerGenerated]
	private sealed class APHNIJKAEEB
	{
		public Action<PDHNMMKJDLN> onItemBtnClick;

		public PDHNMMKJDLN _003C_003E4__this;

		internal void CNDIAGCMINM(GameObject _)
		{
			onItemBtnClick(_003C_003E4__this);
		}

		public APHNIJKAEEB()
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
	}

	public bool LNHBGBEAHIP;

	public CELIGHEOLLK HLBEMDFFEFE;

	private bool AJNJHLJLDPI;

	protected GFButton IBLKJPFNKJE;

	private Text GKDAMMHNMJI;

	private RectTransform KCLJHJBGHGG;

	private Text IHCIMKABOHF;

	private Image GCLAMIDCKEG;

	private RectTransform DLABECIBKKA;

	private TextImgColor PPOHKGHBHHP;

	private RectTransform EADAGINPNLJ;

	private GameObject HOODHEPCCMM;

	private LuaBindingNew JPMCONNBFOB;

	public Color JPHJKLABGAB;

	public Color HFMPHPOELJN;

	public void HBOELJDAODM(bool DOPNDNCHIAB)
	{
		if (!(IHCIMKABOHF == null))
		{
			IHCIMKABOHF.gameObject.SetActive(DOPNDNCHIAB);
		}
	}

	public bool GGPMNAEFIEF()
	{
		return AJNJHLJLDPI;
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		HLBEMDFFEFE.MOLMKCBPIAH = LOFOELMBDBM;
		GKDAMMHNMJI.text = LOFOELMBDBM;
	}

	public void HACMGHNIMIE(Sprite IFECOKPIPNB)
	{
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.sprite = IFECOKPIPNB;
		}
	}

	public void GGMBBFPLMHH()
	{
		NKKEJDKGIKJ(JGOFOKFGDKI: false);
		OGFBBIAJFJN(0);
		MHCBHMHCEJC("");
		AGCPENBFBHE("");
		ACKMDEMHKAM(AJNJHLJLDPI: false);
		GAMHCHLKMLK(DOPNDNCHIAB: false);
		GFLBMHNJPDB(ACPMAMKALKO: false);
	}

	public virtual void NKKEJDKGIKJ(bool JGOFOKFGDKI)
	{
		LNHBGBEAHIP = JGOFOKFGDKI;
		KCLJHJBGHGG.gameObject.SetActive(JGOFOKFGDKI);
		GKDAMMHNMJI.color = (JGOFOKFGDKI ? PPOHKGHBHHP.AfterSelected : PPOHKGHBHHP.BeforeSelected);
		if (IHCIMKABOHF != null)
		{
			IHCIMKABOHF.color = (JGOFOKFGDKI ? PPOHKGHBHHP.AfterSelected : PPOHKGHBHHP.BeforeSelected);
		}
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.color = (JGOFOKFGDKI ? HFMPHPOELJN : JPHJKLABGAB);
		}
	}

	public void GCOIBHGFMOC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = null;
	}

	public void GFLBMHNJPDB(bool ACPMAMKALKO)
	{
		HOODHEPCCMM.SetActive(ACPMAMKALKO);
	}

	public void GAMHCHLKMLK(bool DOPNDNCHIAB)
	{
		if (!(DLABECIBKKA == null))
		{
			DLABECIBKKA.gameObject.SetActive(DOPNDNCHIAB);
		}
	}

	public void BDNPFLNEABM(bool JMIBAFKJDJF)
	{
		EADAGINPNLJ?.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void AGCPENBFBHE(string INBEPFFJIJG)
	{
		if (!(IHCIMKABOHF == null))
		{
			IHCIMKABOHF.text = INBEPFFJIJG;
		}
	}

	public void OGFBBIAJFJN(int IHCHOJFOAAJ)
	{
		HLBEMDFFEFE.BJHIGAPDGBP = IHCHOJFOAAJ;
	}

	public GameObject IGPGPFPFPKL()
	{
		return HOODHEPCCMM;
	}

	public void BKLNOBHICGJ(Action<PDHNMMKJDLN> CMKDEIKLCCD)
	{
		APHNIJKAEEB CS_0024_003C_003E8__locals4 = new APHNIJKAEEB();
		CS_0024_003C_003E8__locals4.onItemBtnClick = CMKDEIKLCCD;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject _) =>
		{
			CS_0024_003C_003E8__locals4.onItemBtnClick(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public PDHNMMKJDLN(GameObject IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		JPMCONNBFOB = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		IBLKJPFNKJE = JPMCONNBFOB.JOKJKBCBJAG("mBtn_Select") as GFButton;
		GKDAMMHNMJI = JPMCONNBFOB.JOKJKBCBJAG("mText_SuitName") as Text;
		KCLJHJBGHGG = JPMCONNBFOB.JOKJKBCBJAG("mTrans_GrpSel") as RectTransform;
		IHCIMKABOHF = JPMCONNBFOB.JOKJKBCBJAG("mText_SuitNum") as Text;
		GCLAMIDCKEG = JPMCONNBFOB.JOKJKBCBJAG("mImg_Icon") as Image;
		DLABECIBKKA = JPMCONNBFOB.JOKJKBCBJAG("mTrans_Icon") as RectTransform;
		PPOHKGHBHHP = HOODHEPCCMM.GetComponent<TextImgColor>();
		EADAGINPNLJ = JPMCONNBFOB.JOKJKBCBJAG("mTrans_SplitLine") as RectTransform;
		HLBEMDFFEFE = new CELIGHEOLLK();
		JPHJKLABGAB = PPOHKGHBHHP.ImgAfterSelected;
		HFMPHPOELJN = PPOHKGHBHHP.ImgBeforeSelected;
	}

	public void ACKMDEMHKAM(bool AJNJHLJLDPI)
	{
		this.AJNJHLJLDPI = AJNJHLJLDPI;
	}
}

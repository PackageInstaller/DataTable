using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEOBNIGBCAJ
{
	[CompilerGenerated]
	private bool POPNDEHHFAF__BackingField;

	private uint OPDGMOABBBN = uint.MaxValue;

	private bool BDEOHELEDFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private Image AIAAIEDJJII;

	private Text ODBKPPCJABF;

	private Image GCLAMIDCKEG;

	private RectTransform LMNGIFIDKOG;

	private RectTransform MKLLFHOCHEB;

	public bool NHNONCOPGKP
	{
		[CompilerGenerated]
		get
		{
			return POPNDEHHFAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POPNDEHHFAF__BackingField = value;
		}
	}

	public void MKBFFOAHNFM(int APHNAKNEGED)
	{
		if (APHNAKNEGED != 0)
		{
			BBEOHKGEHIK dataById = LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(APHNAKNEGED);
			if (dataById != null)
			{
				Sprite sprite = APCFNMEIDEM.EBHDBNMGPPG(dataById.HJANMMINPGN);
				AIAAIEDJJII.sprite = sprite;
			}
		}
	}

	public void BNNMKNPDMPL(uint LACIJKCNAAP, bool IHBCBEOGLID)
	{
		uint num = Math.Max(LACIJKCNAAP, 60u);
		uint num2 = num / 60;
		if (num2 != OPDGMOABBBN || IHBCBEOGLID != BDEOHELEDFB)
		{
			OPDGMOABBBN = num2;
			BDEOHELEDFB = IHBCBEOGLID;
			string iHIJNGMLPPK = HOMJKCMHFCE.OEFJKLGKDEC(IHBCBEOGLID ? 2006040 : 2011023, DKPKAKAEJLO.JKANBNOHAHP(num));
			AGAKLCLLJEN.MEGBENKDIPG(ODBKPPCJABF, iHIJNGMLPPK);
		}
	}

	public CEOBNIGBCAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		OPDGMOABBBN = uint.MaxValue;
	}

	public void CFIMEKCGCKE(bool IDJOLHPECMD)
	{
		NHNONCOPGKP = IDJOLHPECMD;
		AEAEMNGPIFA.KJKHOEOBEPE(IDJOLHPECMD);
		MKLLFHOCHEB.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		AIAAIEDJJII = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weather");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LMNGIFIDKOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecialTips");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	public void CAHHANAPPPC(int CHELPAKEKJD, int FAANHOOCANF)
	{
		AGAKLCLLJEN.MEGBENKDIPG(AEAEMNGPIFA, $"{CHELPAKEKJD:00}:{FAANHOOCANF:00}");
	}

	public void OOIOBDEFOID(bool ECACABAAFDJ)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(LMNGIFIDKOG, ECACABAAFDJ);
	}
}

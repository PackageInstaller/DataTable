using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CNIGIFHDMHL
{
	private Transform HOODHEPCCMM;

	private Transform EJMEFCCOIKD;

	private Transform MLOABHJEPEE;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	private GFButton BHMBNPHKLKN;

	private Action PMEDFLPAKNC;

	private Image JACADCHOLAN;

	private Transform OBOEPKHJEBJ;

	private Transform HFGHFMJGDEH;

	public void KKOIANBFKKA()
	{
		if (HOODHEPCCMM.gameObject.activeSelf)
		{
			HOODHEPCCMM.gameObject.SetActive(value: false);
		}
	}

	public void NDKIIECELIC(NJNJDFOMPLD NCKJEFLCKJB, PCODPEIDJAH KHPNDKKKENF)
	{
		if (!HOODHEPCCMM.gameObject.activeSelf)
		{
			HOODHEPCCMM.gameObject.SetActive(value: true);
		}
		if (KHPNDKKKENF != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.BFPDFLJOIIE(KHPNDKKKENF.CLPIBAHMDDP);
			if (NCKJEFLCKJB != NJNJDFOMPLD.None)
			{
				Color color = HOMJKCMHFCE.BNKHNBLJLLJ(KHPNDKKKENF.LLHOLOLDGHL);
				JACADCHOLAN.color = color;
			}
		}
		switch (NCKJEFLCKJB)
		{
		case NJNJDFOMPLD.ShowName:
			EJMEFCCOIKD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MLOABHJEPEE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			JACADCHOLAN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			OBOEPKHJEBJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HFGHFMJGDEH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			DCLHIBHKHKB.text = KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
			break;
		case NJNJDFOMPLD.None:
			EJMEFCCOIKD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MLOABHJEPEE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			JACADCHOLAN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			OBOEPKHJEBJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HFGHFMJGDEH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		case NJNJDFOMPLD.ShowLevel:
			break;
		}
	}

	private void FAPMMFAGJFE(GameObject BPHHALPPCME)
	{
		PMEDFLPAKNC?.Invoke();
	}

	public CNIGIFHDMHL(Transform HOODHEPCCMM, Action LBMGENDDBAI)
	{
		this.HOODHEPCCMM = HOODHEPCCMM;
		PMEDFLPAKNC = LBMGENDDBAI;
		FAGHHFMMNLH();
	}

	private void FAGHHFMMNLH()
	{
		LuaBindingNew component = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		EJMEFCCOIKD = component.GMBACJEEACH<Transform>("mTrans_Level");
		MLOABHJEPEE = component.GMBACJEEACH<Transform>("mTrans_Name");
		OBOEPKHJEBJ = component.GMBACJEEACH<Transform>("mTrans_None");
		HFGHFMJGDEH = component.GMBACJEEACH<Transform>("mTrans_Content");
		BHMBNPHKLKN = component.GMBACJEEACH<GFButton>("mBtn_Self");
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
		JACADCHOLAN = component.GMBACJEEACH<Image>("mImg_Rank");
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = FAPMMFAGJFE;
	}

	public void MHEEICBDOEE()
	{
		EJMEFCCOIKD = null;
		MLOABHJEPEE = null;
		DCLHIBHKHKB = null;
		GCLAMIDCKEG = null;
		BHMBNPHKLKN = null;
		PMEDFLPAKNC = null;
		UnityEngine.Object.Destroy(HOODHEPCCMM.gameObject);
	}
}

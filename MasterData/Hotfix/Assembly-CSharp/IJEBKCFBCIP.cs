using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IJEBKCFBCIP
{
	private Transform HOODHEPCCMM;

	private Image MHGMIOJPFAC;

	public Button BHMBNPHKLKN;

	private int FBLOLLOFEGM;

	[CompilerGenerated]
	private int OLBAODPNDKN__BackingField;

	private Action<int> LBMGENDDBAI;

	public int BHPBMJDECFP
	{
		[CompilerGenerated]
		get
		{
			return OLBAODPNDKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLBAODPNDKN__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
		LBMGENDDBAI = null;
	}

	public void IHJOKDOPHLD(MDMJDHJHNHF DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		BHPBMJDECFP = (int)DMLAAAJAFLL.IHCHOJFOAAJ;
		FBLOLLOFEGM = JFDBEBMJNEE;
		MHGMIOJPFAC.sprite = APCFNMEIDEM.IDCLFCHCJHK("Attribute", DMLAAAJAFLL.PCIDGPFCDKC);
	}

	public IJEBKCFBCIP(Transform HOODHEPCCMM)
	{
		this.HOODHEPCCMM = HOODHEPCCMM;
		FAGHHFMMNLH();
		BHMBNPHKLKN.onClick.AddListener(FAPMMFAGJFE);
	}

	public void NFBKOCKEALN()
	{
		FBLOLLOFEGM = 0;
		BHPBMJDECFP = -1;
		MHGMIOJPFAC.sprite = APCFNMEIDEM.EHPGOAAHIPF("Icon_Professional_ALL_W");
	}

	public void FAGHHFMMNLH()
	{
		LuaBindingNew component = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		MHGMIOJPFAC = component.JOKJKBCBJAG("mTrans_Icon") as Image;
		BHMBNPHKLKN = component.JOKJKBCBJAG("mBtn_Self") as Button;
		HDAMEHKPKIH(HJEDLAKFEPN: true);
	}

	public void HDAMEHKPKIH(bool HJEDLAKFEPN)
	{
		BHMBNPHKLKN.interactable = HJEDLAKFEPN;
	}

	public void FHDGJGPNCCG()
	{
		BHPBMJDECFP = 0;
		FBLOLLOFEGM = 0;
	}

	public void FKMOPLFDHKC(Action<int> GLOMABFJPLO)
	{
		LBMGENDDBAI = (Action<int>)Delegate.Combine(LBMGENDDBAI, GLOMABFJPLO);
	}

	public void FAPMMFAGJFE()
	{
		LBMGENDDBAI?.Invoke(FBLOLLOFEGM);
	}

	public void MOIOEJPEKHF(NJEACMNLNFB DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		BHPBMJDECFP = (int)DMLAAAJAFLL.IHCHOJFOAAJ;
		FBLOLLOFEGM = JFDBEBMJNEE;
		MHGMIOJPFAC.sprite = APCFNMEIDEM.NICJEEFJIAD(DMLAAAJAFLL.HJANMMINPGN);
	}
}

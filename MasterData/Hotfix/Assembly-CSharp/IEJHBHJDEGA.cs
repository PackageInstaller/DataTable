using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IEJHBHJDEGA
{
	private Transform HOODHEPCCMM;

	private Transform HDNOCBKKKCH;

	private Text ALECGJNLLNK;

	private Text JLANDIPLNBF;

	private GFButton BHMBNPHKLKN;

	[CompilerGenerated]
	private FJCGPAFIHFP PDPMNPNIAEC__BackingField;

	[CompilerGenerated]
	private bool JLKLLLAEIBJ__BackingField;

	public GFButton CIFANPMKBKP => BHMBNPHKLKN;

	public FJCGPAFIHFP JPCDKDEOKMG
	{
		[CompilerGenerated]
		get
		{
			return PDPMNPNIAEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDPMNPNIAEC__BackingField = value;
		}
	}

	public bool MNBCGNIDJGE
	{
		[CompilerGenerated]
		get
		{
			return JLKLLLAEIBJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JLKLLLAEIBJ__BackingField = value;
		}
	}

	public IEJHBHJDEGA(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = component.GMBACJEEACH<Transform>("mTrans_RedPoint");
		ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
		JLANDIPLNBF = component.GMBACJEEACH<Text>("mText_Info");
		BHMBNPHKLKN = component.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(HOODHEPCCMM.gameObject);
	}

	public void KBHKCIHMBBK(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public void HDABKPKFCOA(bool JMIBAFKJDJF)
	{
		MNBCGNIDJGE = JMIBAFKJDJF;
		HDNOCBKKKCH.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		HOODHEPCCMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}

	public void PKBKGFGNFBL(uint BEPPOPHGNEA, int JFDBEBMJNEE)
	{
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(BEPPOPHGNEA);
		if (dataById != null)
		{
			ALECGJNLLNK.text = (JFDBEBMJNEE + 1).ToString("00");
			JLANDIPLNBF.text = dataById.CGEPCHNCGHL.EFBNCCHMFCE;
		}
		JPCDKDEOKMG = dataById;
	}
}

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEJPPILPAHO
{
	private Transform HOODHEPCCMM;

	private Text ALECGJNLLNK;

	private Image GBPKIOJKBPO;

	private Image JLAOPHIJGLJ;

	private Image EBENKLBMMKK;

	[CompilerGenerated]
	private GFButton OGBKMMPDDNB__BackingField;

	public GFButton BHMBNPHKLKN
	{
		[CompilerGenerated]
		get
		{
			return OGBKMMPDDNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGBKMMPDDNB__BackingField = value;
		}
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		HOODHEPCCMM.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void PKBKGFGNFBL(uint PAKJNBLLJEJ)
	{
		Sprite sprite = APCFNMEIDEM.MGDHICNJGFG(HOMJKCMHFCE.JCJLGIDCOMG(PAKJNBLLJEJ).CLPIBAHMDDP);
		JLAOPHIJGLJ.sprite = sprite;
	}

	public void IEGOCCLLFME(bool JMIBAFKJDJF)
	{
		ALECGJNLLNK.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}

	public KEJPPILPAHO(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
		GBPKIOJKBPO = component.GMBACJEEACH<Image>("mImg_Bg");
		JLAOPHIJGLJ = component.GMBACJEEACH<Image>("mImg_Avatar");
		EBENKLBMMKK = component.GMBACJEEACH<Image>("mImg_TeamBg");
		BHMBNPHKLKN = component.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(HOODHEPCCMM.gameObject);
	}

	public void JINJIGPGHJA(bool JLDANEKNAAH)
	{
		BHMBNPHKLKN.enabled = JLDANEKNAAH;
	}
}
